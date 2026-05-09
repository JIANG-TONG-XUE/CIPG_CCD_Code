using EvtApp.Controller.Bus;
using EvtApp.modle.HpSocketModel;
using EvtApp.modle.Vision;
using HPSocket;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Security.Cryptography;
using EvtApp.Tools;

namespace EvtApp.Controller.Drivers {

    [Bean(Type = typeof(IDeviceDriver), Name = "HpClientDriver", LifeTime = LifeTime.Transient)]
    [Param("ServerResource", DataType.String, "192.168.52.81:705")]
    [Param("LocalResource", DataType.String, "192.168.52.81:65")]
    public class HpClientDriver : DeviceDriver {
        
        private string Resource = "";
        private string LocalInfo;
        private List<string> Servers = new List<string>();
        private List<HpHeader> Packets = new List<HpHeader>();
        private string MainServer;
        private Hp_Socket_Pack_Client Client;
        private bool con => (Client == null? false: Client.IsConnected);
        private long id = 0;
        private double speed = 0;

        public double UploadSpeed {
            set {
                speed = Math.Round(value, 2);
            }
            get => speed;         
        }

        public HpClientDriver() {
            base.DriverType = DriverType.HalconClient;
        }

        public override void Initialize(IDriverModel model) {
            
            base.Initialize(model);
            this.Resource = model.Param("ServerResource").Val<string>();
            this.LocalInfo = model.Param("LocalResource").Val<string>();

            var temp = Resource.Split(';');
            if (temp.Length > 0) {

                for (int i = 0; i < temp.Length; i++) {
                    Servers.Add(temp[i]);
                }
                MainServer = temp[0];
            }
        }
        public override void Connect() {
            
            try {
                var client = LocalInfo.Split(':');

                if (Client == null) {
                    var server = MainServer.Split(':');
                    Client = new Hp_Socket_Pack_Client(server[0], ushort.Parse(server[1]));
                }

                if (Client != null) {

                    //设置性能属性等
                    Client.SocketBufferSize = 4*1024;
                    Client.BindAddr = client[0];  // 本地绑定到哪个ip
                    Client.BindPort = ushort.Parse(client[1]);  // 本地绑定到哪个端口

                    //注册通信事件
                    Client.OnPrepareConnect += OnPrepareConnect;
                    Client.OnConnect += OnConnect;
                    Client.OnHandShake += OnHandShake;
                    Client.OnSend += OnSend;
                    Client.OnReceive += OnReceive;
                    Client.OnClose += OnClose;
                }

                Connected = true;
            } catch (Exception ex) {

                Log.LogError($"VisionClientDriver Connect Error,{ex}");
            }
        }
        public override void Disconnect() {
            
            try {

                if (Client != null ) {
                    Client.OnPrepareConnect -= OnPrepareConnect;
                    Client.OnConnect -= OnConnect;
                    Client.OnHandShake -= OnHandShake;
                    Client.OnSend -= OnSend;
                    Client.OnReceive -= OnReceive;
                    Client.OnClose -= OnClose;
                }

                if (con) {
                    Client.Stop();
                }

            } catch (Exception ex) {
                Log.LogError($"VisionClientDriver Disconnect Error,{ex}");
            }
        }
        public override void Dispose() {
            
            try {
                //Do Nothing
            } catch (Exception ex) {
                Log.LogError($"VisionClientDriver Dispose Error,{ex}");
            }
        }
        public override void EmcStop() {
            //Do Nothing
        }

        #region 事件
        private HandleResult OnPrepareConnect(IClient sender, IntPtr socket) {

            sender.ExtraData = string.Empty;  // 设置附加数据（用来做粘包处理）
            return HandleResult.Ok;
        }
        private HandleResult OnConnect(IClient sender) {
            return HandleResult.Ok;
        }
        private HandleResult OnHandShake(IClient sender) {
            return HandleResult.Ok;
        }
        private HandleResult OnSend(IClient sender, byte[] data) {
            return HandleResult.Ok;
        }
        private HandleResult OnReceive(IClient sender, byte[] data) {
            
            byte[] headerBytes = new byte[HpHeader.HeadSize];
            if (data.Length < headerBytes.Length) {
                return HandleResult.Error;
            }

            Array.Copy(data, headerBytes, HpHeader.HeadSize);
            HpHeader header = new HpHeader();
            header.FromByteArray(data);

            switch (header.MessageType) {

                case HpMessageType.FileTransfer:
                    FileTransferHandle(header);
                    break;

                case HpMessageType.Control:
                    int actualLength = Array.FindLastIndex(header.Data, b => b != 0) + 1;
                    byte[] trimmedData = new byte[actualLength];
                    Array.Copy(header.Data, trimmedData, actualLength);
                    var msg = Encoding.UTF8.GetString(trimmedData).Trim();
                    Log.LogInfo($"接收消息{msg.Length}：{msg}，附加信息：{header.Extrastring}");
                    break;

                default:
                    break;
            }

            //响应报文,不响应 响应回复本身
            if (header.MessageType != HpMessageType.Ack) {
                var Ack = new HpHeader(HpMessageType.Ack, header.Id);
                this.Client.Send(Ack.ToByteArray(), HpHeader.HeadSize);
            }

            return HandleResult.Ok;
        }
        private HandleResult OnClose(IClient sender, SocketOperation socketOperation, int errorCode) {
            
            sender.ExtraData = null;  // 删除附加数据
            return HandleResult.Ok;
        }
        #endregion 事件

        #region 内部处理
        private bool FileTransferHandle(HpHeader header) {

            var ret = false;
            try {

                //报文加入
                Packets.Add(header);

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

                        // 在循环中逐个写入分片数据到缓存文件
                        for (int i = 0; i < Packets.Count; i++) {

                            if (Packets[i].Extrastring == header.Extrastring) {
                                targetStream.Write(Packets[i].Data, 0, Packets[i].Data.Length);
                            }
                            Packets.RemoveAt(i--);
                        }
                    }

                    if (UtilsTools.CalculateMD5(path) == md5) {
                        Log.LogInfo($"写入文件{path}成功！");
                    }
                }
            } catch (Exception ex) {

                Log.LogError($"写入文件失败：{ex}！");
            }

            return ret;
        }
        #endregion

        [DriverHandler("VisionClientSendMsg")]
        [Param("Msg", DataType.String, "Test!!!", Description = "Commad")]
        public IDriverHandlerResult VisionClientSendMsg(ParamValue Msg) {
            try {

                var ret = false;
                if (!con) {
                    Client.Connect();
                }

                HpHeader header = new HpHeader();
                header.Data = Encoding.UTF8.GetBytes(Msg);
                header.MessageType = HpMessageType.Control;
                header.Extrastring = DateTime.Now.ToString();
                header.Id = id++;

                ret = Client.Send(header.ToByteArray(), HpHeader.HeadSize);

                return new DriverHandlerResult(ret, Msg);
            } catch (Exception ex) {
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("FileStreamTrans")]
        [Param("File", DataType.String, "E:\\Temp\\1.jpg")]
        [Param("Station", DataType.String, "JASS09-10")]
        [Param("SN", DataType.String, "V2.8-EVT-10.80.10.000001287202402030559")]
        [Param("Name", DataType.String, "1.jpg", Description = "Commad")]
        public IDriverHandlerResult FileStreamTrans(ParamValue FilePath, ParamValue Station, ParamValue Sn, ParamValue Name) {
            try {

                var ret = false;
                if (!con) {
                   Client.Connect();
                }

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
                
                var MD5VAL = UtilsTools.CalculateMD5(FilePath);
                header.MessageType = HpMessageType.FileTransfer;
                header.FileName = Name.Value;
                header.Extrastring = $"{Station};{Sn};{MD5VAL}";
                header.Id = id++;
                header.Frags = images.Count;
                DateTime Start = DateTime.Now;

                foreach (KeyValuePair<int, byte[]> kvp in images) {
                    
                    header.FragIndex = kvp.Key;
                    header.Data = kvp.Value;

                    ret = Client.Send(header.ToByteArray(), HpHeader.HeadSize);
                    if (!ret) {
                        if (!Client.Send(header.ToByteArray(), HpHeader.HeadSize)) {
                            return new DriverHandlerResult(ret, FilePath);
                        }
                    }
                }

                UploadSpeed = (2*images.Count) / ((DateTime.Now - Start).TotalSeconds * 1024);

                Log.LogDebug($"上传速度：{UploadSpeed} M/s");

                return new DriverHandlerResult(ret, FilePath);
            } catch (Exception ex) {
                return new DriverHandlerResult(false, ex.ToString());
            }
        }
    }
}
