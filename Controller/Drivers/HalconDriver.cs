using EvtApp.Controller.Bus;
using EvtApp.Execption;
using EvtApp.modle.Common;
using EvtApp.modle.HpSocketModel;
using EvtApp.modle.Vision;
using EvtApp.Tools;
using HPSocket;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;


namespace EvtApp.Controller.Drivers {

    [Bean(Type = typeof(IDeviceDriver), Name = "HalconDriver", LifeTime = LifeTime.Transient)]
    [Param("Resource", DataType.String, "192.168.52.81:49160", Description = "Socket tcp connection resource")]
    public class HalconDriver : DeviceDriver {

        private string[] Resource;

        private Dictionary<string, string> _msgs = new Dictionary<string, string>();
        private List<Hp_Socket_Pack_Server> Servers = new List<Hp_Socket_Pack_Server>();
        private Dictionary<string, StationInfoModle> StationInfos = new Dictionary<string, StationInfoModle>();
        private Dictionary<string, ClientInfo> _clients = new Dictionary<string, ClientInfo>();
        private Dictionary<long, List<HpHeader>> Packets = new Dictionary<long, List<HpHeader>>();

        public HalconDriver() {
            base.DriverType = DriverType.HalconServer;
        }

        public override void Initialize(IDriverModel model) {
            
            base.Initialize(model);
            this.Resource = model.Param("Resource").Val<string>().Split(':');
        }
        public override void Connect() {
            try {

                if (!Connected) {

                    ushort ports = ushort.Parse(Resource[1]);

                    for (ushort i = ports; i < (ports + 10); i++) {

                        var Server = new Hp_Socket_Pack_Server(Resource[0], i, 30);

                        //注册通信事件
                        Server.OnAccept += OnAccept;
                        Server.OnHandShake += OnHandShake;
                        Server.OnPrepareListen += OnPrepareListen;
                        Server.OnSend += OnSend;
                        Server.OnReceive += OnReceive;
                        Server.OnClose += OnClose;
                        Server.OnShutdown += OnShutdown;

                        //启动服务器
                        Server.Start();
                        Servers.Add(Server);
                    }

                    Connected = true;
                }
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                Log.LogError($"HalconDriver Connect Error,{ex}");
            }
        }
        public override void Disconnect() {
            try {

                for (int i = 0; i< Servers.Count; i++) {
                    
                    Servers[i]?.Stop();
                    Servers[i] = null;
                }

                _clients.Clear();
                Connected = false;
            } catch (Exception ex) {
                Log.LogError($"HalconDriver Disconnect Error,{ex}");
            }
        }
        public override void Dispose() {
            try {
               //Do Nothing
            } catch (Exception ex) {
                Log.LogError($"HalconDriver Dispose Error,{ex}");
            }
        }
        public override void EmcStop() {
            //Do Nothing
        }

        #region 内部处理方法
        private int FileTransferHandle(HpHeader header,string clientinfo) {

            try {

                //报文加入
                if (Packets.ContainsKey(header.Guid)) {

                    Packets[header.Guid].Add(header);
                } 
                else {
                    
                    List<HpHeader> headers = new List<HpHeader>();
                    headers.Add(header);
                    Packets.Add(header.Guid, headers);
                }

                if (header.Frags == header.FragIndex + 1) {

                    //创建文件夹 && 文件
                    var fileName = header.FileName;
                    var temp = header.Extrastring.Split(';');
                    var station = temp[0];
                    var productsn = temp[1];
                    var md5 = temp[2];

                    string Folder = AppDomain.CurrentDomain.BaseDirectory + @"\客户端文件";
                    if (Directory.Exists(Folder) == false) {
                        Directory.CreateDirectory(Folder);
                        Log.LogInfo("创建文件夹:" + Folder);
                    }

                    var path = Path.Combine(Folder, station);
                    if (!Directory.Exists(Folder)) {

                        Directory.CreateDirectory(path);
                        Directory.CreateDirectory(Path.Combine(path, productsn));
                    } else if (!Directory.Exists(Path.Combine(path, productsn))) {

                        Directory.CreateDirectory(Path.Combine(path, productsn));
                    }

                    path = Path.Combine(path, productsn, fileName);
                    if (File.Exists(path)) {
                        File.Delete(path);
                    }

                    using (FileStream targetStream = new FileStream(path, FileMode.Create)) {

                        //重新排序
                        var templist = Packets[header.Guid].OrderBy(p => p.FragIndex).Distinct().ToList();

                        // 在循环中逐个写入分片数据到缓存文件
                        for (int i = 0; i < templist.Count; i++) {

                            if (templist[i].Extrastring == header.Extrastring) {
                                targetStream.Write(templist[i].Data, 0, templist[i].Data.Length);
                            }
                        }

                        Packets[header.Guid].Clear();
                        Packets.Remove(header.Guid);
                    }

                    if (_clients.ContainsKey(clientinfo)) {

                        var clien = _clients[clientinfo];
                        var ackheader = new HpHeader(HpMessageType.Ack);
                        ackheader.Guid = header.Guid;

                        if (clien != null) {

                            for (int i = 0; i < Servers.Count; i++) {

                                if (Servers[i].Port == clien._serverport) {

                                    Servers[i].Send(clien._client, ackheader.ToByteArray(), HpHeader.HeadSize);
                                    break;
                                }
                            }
                        }
                    }

                    return 0;
                } 
                else {
                    return 1;
                }
            }
            catch(Exception ex) {

                Log.LogError($"写入文件失败：{ex}！");
                return -1;
            }
        }
        #endregion

        #region TCP事件
        private HandleResult OnAccept(IServer sender, IntPtr connId, IntPtr client) {
            try {
               
                // 获取客户端地址
                if (!sender.GetRemoteAddress(connId, out string ip, out ushort port)) {
                    return HandleResult.Error;
                }

                if (!sender.GetListenAddress(out string serverip, out ushort serverport)) {
                    return HandleResult.Error;
                }

                //更新客户端列表
                var clientinfo = $"{ip};{port}";
                if (_clients.ContainsKey(clientinfo)) {
                    _clients[clientinfo] = new ClientInfo(serverip, serverport,connId);
                } else {
                    _clients.Add(clientinfo, new ClientInfo(serverip, serverport, connId));
                }

                // 设置附加数据（用来做粘包处理）
                //sender.SetExtra(connId, DateTime.Now.ToString());  // 初始化附加信息

            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                Log.LogError($"OnAccept: {ex}");
            }

            return HandleResult.Ok;
        }
        private HandleResult OnHandShake(IServer sender, IntPtr connId) {
            // 一般用不到
            return HandleResult.Ok;
        }
        private HandleResult OnPrepareListen(IServer server, IntPtr intPtr) {
            return HandleResult.Ok;
        }
        private HandleResult OnSend(IServer sender, IntPtr connId, byte[] data) {

            sender.GetRemoteAddress(connId, out string ip, out ushort port);  // 获取客户端地址
            return HandleResult.Ok;
        }
        private HandleResult OnReceive(IServer sender, IntPtr connId, byte[] data) {
            try {

                if (!sender.GetRemoteAddress(connId, out string ip, out ushort port)) {
                    return HandleResult.Error;
                }

                var clientinfo = $"{ip};{port}";
                byte[] headerBytes = new byte[HpHeader.HeadSize];
                if (data.Length < headerBytes.Length) {
                    return HandleResult.Error;
                }

                //解析信息
                Array.Copy(data, headerBytes, HpHeader.HeadSize);
                HpHeader header = new HpHeader();
                header.FromByteArray(data);

                //处理消息
                switch (header.MessageType) {

                    case HpMessageType.Ack:
                        break;

                    case HpMessageType.FileTransfer:
                        if (FileTransferHandle(header, clientinfo) == 0) {
                            var Ack = new HpHeader(HpMessageType.Ack, header.Id);
                            Ack.Guid = header.Guid;
                            //Server.Send(connId, Ack.ToByteArray(), HpHeader.HeadSize);
                        }
                        break;

                    case HpMessageType.Message:

                        break;

                    case HpMessageType.SendSense:
                        
                        int actualLength = Array.FindLastIndex(header.Data, b => b != 0) + 1;
                        byte[] trimmedData = new byte[actualLength];
                        Array.Copy(header.Data, trimmedData, actualLength);
                        var msg = Encoding.UTF8.GetString(trimmedData).Trim();                       
                        Log.LogInfo($"接收{clientinfo}，消息{msg.Length}：{msg}，附加信息：{header.Extrastring}");

                        lock (_msgs) {
                            _msgs.Add(JsonConvert.SerializeObject(header), clientinfo);
                        }
                        break;

                    default:
                        break;
                }

                return HandleResult.Ok;
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                Log.LogError($"处理接收{sender.Address};{sender.Port};数据出现了错误：{ex}");
                return HandleResult.Error;
            }
        }
        private HandleResult OnClose(IServer sender, IntPtr connId, SocketOperation socketOperation, int errorCode) {
            
            // <1> 获取客户端地址
            if (!sender.GetRemoteAddress(connId, out string ip, out ushort port)) {
                return HandleResult.Ignore;
            }

            // <2> 释放附加数据
            if (sender.GetExtra<string>(connId) != null) {
                sender.RemoveExtra(connId);  // 删除附加数据
            }

            // <3> 删除客户端
            var clientresource = $"{ip};{port}";
            _clients.Remove(clientresource);

            return HandleResult.Ok;
        }
        private HandleResult OnShutdown(IServer sender) {
            return HandleResult.Ok;
        }
        #endregion

        #region 内部类
        class ClientInfo{

            public string _serverip;
            public ushort _serverport;
            public IntPtr _client;

            public ClientInfo(string ip, ushort port, IntPtr ptr) {
                
                this._serverip = ip;
                this._serverport = port;
                this._client = ptr;
            }
        }
        #endregion

        #region 硬件驱动
        [DriverHandler("GetClients")]
        public IDriverHandlerResult GetClients() {
            try {
                
                var msg = $"Server Stat\n\r";
                foreach (KeyValuePair<string, ClientInfo> kvp in _clients) {
                    msg += $"{kvp.Key}\n\r";
                }

                return new DriverHandlerResult(true, msg);
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("GetMsg")]
        public IDriverHandlerResult GetMsg() {
            try {
                
                var msg = JsonConvert.SerializeObject(_msgs);

                return new DriverHandlerResult(true, msg);
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("RemoveMsg")]
        [Param("Msg", DataType.String, "cccccc")]
        public IDriverHandlerResult RemoveMsg(ParamValue Msg) {
            try {

                bool ret = _msgs.Remove(Msg.Value);

                return new DriverHandlerResult(ret, Msg);
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("SendMsg")]
        [Param("Client", DataType.String, "192.168.114.90:80")]
        [Param("Msg", DataType.String, "---")]
        public IDriverHandlerResult SendMsg(ParamValue Client, ParamValue Msg) {
            try {

                if (_clients.ContainsKey(Client.Value)) {
                    
                    var clien = _clients[Client.Value];
                    var header = JsonConvert.DeserializeObject<HpHeader>(Msg.Value);

                    if (clien != null) {
                        
                        for (int i = 0; i < Servers.Count; i++) {
                            
                            if (Servers[i].Port == clien._serverport) {

                                Servers[i].Send(clien._client, header.ToByteArray(), HpHeader.HeadSize);
                                return new DriverHandlerResult(true, Msg);
                            }
                        }
                    }
                }

                return new DriverHandlerResult(false, "未查询到客户端连接信息");
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("SendFile2Client")]
        [Param("Client", DataType.String, "192.168.114.90:80")]
        [Param("FilePath", DataType.String, "E:\\Temp\\1.jpg")]
        [Param("Name", DataType.String, "1.jpg", Description = "Commad")]
        public IDriverHandlerResult FileStreamTrans(ParamValue Client,ParamValue FilePath, ParamValue Name) {
            try {

                var ret = false;
                var clien = _clients[Client.Value];
                HpHeader header = new HpHeader();
                Dictionary<int, byte[]> images = new Dictionary<int, byte[]>();
                
                using (FileStream fileStream = new FileStream(FilePath, FileMode.Open)) {
                    int bytesRead = 0;
                    int counts = 0;
                    do {
                        byte[] chunk = new byte[DefineData.MsgLenth];
                        bytesRead = fileStream.Read(chunk, 0, DefineData.MsgLenth);
                        if (bytesRead > 0) {
                            images.Add(counts++, chunk.Take(bytesRead).ToArray());
                        }
                    } while (bytesRead > 0);
                }

                if (clien == null) {
                    return new DriverHandlerResult(false, "Not Found Client");
                }
                
                var MD5VAL = UtilsTools.CalculateMD5(FilePath);
                header.MessageType = HpMessageType.FileTransfer;
                header.FileName = Name.Value;
                header.Extrastring = $"{MD5VAL}";
                header.Frags = images.Count;
                DateTime Start = DateTime.Now;

                foreach (KeyValuePair<int, byte[]> kvp in images) {

                    header.FragIndex = kvp.Key;
                    header.Data = kvp.Value;

                    for (int i = 0; i < Servers.Count; i++) {

                        if (Servers[i].Port == clien._serverport) {

                            Servers[i].Send(clien._client, header.ToByteArray(), HpHeader.HeadSize);
                        }
                    }
                }

                var UploadSpeed = (2 * images.Count) / ((DateTime.Now - Start).TotalSeconds * 1024);

                Log.LogDebug($"上传速度：{UploadSpeed} M/s");

                return new DriverHandlerResult(ret, FilePath);
            } catch (Exception ex) {

                return new DriverHandlerResult(false, ex.ToString());
            }
        }
        #endregion

    }
}
