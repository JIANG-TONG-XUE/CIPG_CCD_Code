using EvtLib.hzevt;
using EvtLib.user;
using hzevt.Public.Base;
using hzevt.Public.Model.Model;
using Newtonsoft.Json;
using Sygole.HFReader;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace EvtApp.Controller.Drivers
{
    [Bean(Type = typeof(IDeviceDriver), Name = "EHttpServerDriver", LifeTime = LifeTime.Transient)]
    [Param("Ip", DataType.String, "192.168.1.1", Description = "The Ip of The HttpServerDriver")]
    [Param("Port", DataType.Int16, 10081, Description = "The Port of The HttpServerDriver")]
    [Param("externalIp", DataType.String, "192.168.50.1", Description = "The Ip of The HttpServerDriver")]
    [Param("externalPort", DataType.Int16, 10081, Description = "The Port of The HttpServerDriver")]
    public class EHttpServerDriver : DeviceDriver
    {
        private string ip  = string.Empty;
        private short port = 0;
        private string eip = string.Empty;
        private short eport = 0;

        private List<string> blackurl = new List<string>();
        private WorkshopServerInfo workshopServerInfo = new WorkshopServerInfo();
        private hp_server _Server = null;
        private hp_server _EServer = null;

        private bool _ServerStat = false;
        private bool _EServerStat = false;

        
        private EvtWebapi webapi = new EvtWebapi();
        private HzEvtCatchData EvtCatchData = new HzEvtCatchData();

        public EHttpServerDriver()
        {

            base.DriverType = DriverType.TcpIp;
        }

        public override void Initialize(IDriverModel model)
        {

            base.Initialize(model);
            ip = model.Param("Ip").Val<string>();
            port = model.Param("Port").Val<Int16>();
            eip = model.Param("externalIp").Val<string>();
            eport = model.Param("externalPort").Val<Int16>();

            this.workshopServerInfo = new WorkshopServerInfo(
                ip,
                eip,
                (ushort)port,
                (ushort)eport,
                DateTime.Now
            );
        }
        public override void Connect()
        {
            try
            {
                //关闭连接
                _EServer?.stop();
                _Server?.stop();

                if (_EServer == null) {

                    _EServer = new hp_server(eip, (ushort)eport);
                }

                if (_Server == null)
                {
                    _Server = new hp_server(ip, (ushort)port);
                }

                //注册方法
                _Server?.registerHandles(HttpMethod.POST, "UnlockLogin", webapi.UnlockLogin);
                _Server?.registerHandles(HttpMethod.POST, "Unlock", webapi.Unlock);
                _Server?.registerHandles(HttpMethod.POST, "Login", webapi.Login);
                _Server?.registerHandles(HttpMethod.GET, "getVideos", webapi.GetVideoList);
                _Server?.registerHandles(HttpMethod.POST, "SyncWorkCenterIp", webapi.SyncWorkCenterIp);
                _Server?.registerHandles(HttpMethod.GET, "GetEquipmentInstance", webapi.GetEquipmentInstance);

                //保活机制
                _Server?.registerHandles(HttpMethod.GET, "KeepAlive", webapi.KeepAlive);

                //车间服务器
                _Server?.registerHandles(HttpMethod.POST, "PushWorkshopServers", webapi.PushWorkshopServers);
                _Server?.registerHandles(HttpMethod.GET, "GetWorkshopServers", webapi.GetWorkshopServers);

                //注册方法
                _EServer?.registerHandles(HttpMethod.POST, "UnlockLogin", webapi.UnlockLogin);
                _EServer?.registerHandles(HttpMethod.POST, "Unlock", webapi.Unlock);
                _EServer?.registerHandles(HttpMethod.POST, "Login", webapi.Login);
                _EServer?.registerHandles(HttpMethod.GET, "getVideos", webapi.GetVideoList);
                _EServer?.registerHandles(HttpMethod.POST, "SyncWorkCenterIp", webapi.SyncWorkCenterIp);
                _EServer?.registerHandles(HttpMethod.GET, "GetEquipmentInstance", webapi.GetEquipmentInstance);

                //保活机制
                _EServer?.registerHandles(HttpMethod.GET, "KeepAlive", KeepAlive);

                //注册页面
                _EServer?.registerHtmls("/login", "login.html");
                _EServer?.registerHtmls("/player", "player.html");
                _EServer?.registerHtmls("/unlock", "unlock.html");
                _EServer?.registerHtmls("/suggestion", "Suggestion.html");

                _ServerStat = _Server.start();
                _EServerStat = _EServer.start();

                Connected = _ServerStat && _EServerStat;
            }
            catch (Exception ex)
            {
                Log.LogError($"EHttpServer Connect Error,{ex}");
                Connected = false;
                throw ex;
            }
        }
        public override void Disconnect()
        {
            try
            {
               
            }
            catch (Exception ex)
            {
                Log.LogError($"EHttpServer Disconnect Error,{ex}");
            }
        }
        public override void Dispose()
        {
            try
            {
                //Do Nothing
            }
            catch (Exception ex)
            {
                Log.LogError($"EHttpServer Dispose Error,{ex}");
            }
        }
        public override void EmcStop()
        {
            //Do Nothing
        }

        public ResultModel KeepAlive(object obj)
        {
            try
            {
                var context = (RequestContext)obj;

                if (context.QueryParams.ContainsKey("workStation") &&
                    !EvtCatchData.WorkCenterIP.ContainsKey(context.QueryParams["workStation"]))
                {

                    EvtCatchData.WorkCenterIP.Add(context.QueryParams["workStation"], context.QueryParams["ip"]);
                }

                if (blackurl.Contains($"{context.QueryParams["ip"]}")) {

                    blackurl.Remove($"{context.QueryParams["ip"]}");
                }

                return ResultModel.Success();
            }
            catch (Exception ex)
            {

                Logger._.Error(ex);
            }

            return ResultModel.Error();
        }

        [DriverHandler("PushServerInfo", "推送指定网段")]
        [Param("GetWay", DataType.String, "192.168.1", Description = "GetWay")]
        public IDriverHandlerResult PushServerInfo(ParamValue GetWay)
        {
            try
            {

                for (int i = 255; i >= 0; i--)
                {
                    var ippoit = $"{GetWay}.{i}";
                    var url = $"http://{ippoit}:10086/api/PushWorkshopServers?";
                    if (!blackurl.Contains(ippoit)) {

                        try
                        {

                            // 构建键值对参数
                            var parameters = new Dictionary<string, string>
                            {
                                { "IpAddress", this.workshopServerInfo.IpAddress},
                                { "Port", this.workshopServerInfo.Port.ToString() },
                                { "ExternalIp", this.workshopServerInfo.ExternalIp},
                                { "ExternalPort", this.workshopServerInfo.ExternalPort.ToString() },
                            };

                            var resstr2 = HttpHelper.HttpPost(url, JsonConvert.SerializeObject(parameters));
                            var result = JsonConvert.DeserializeObject<ResultModel>(resstr2);
                            if (result.state == 1) {

                                if (result.obj != null && !EvtCatchData.WorkCenterIP.ContainsKey((string)result.obj)) {

                                    EvtCatchData.WorkCenterIP.Add((string)result.obj, ippoit);
                                }                        
                            }
                        }
                        catch (Exception){ blackurl.Add(ippoit); }
                    }
                }

                return new DriverHandlerResult(true, $"同步成功");
            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"PushServerInfo 失败，系统报错：{ex}");
            }
        }

        [DriverHandler("PushServerInfobyIp", "推送指定客户端")]
        [Param("IP", DataType.String, "192.168.155.100", Description = "Ip")]
        public IDriverHandlerResult PushServerInfobyIp(ParamValue IP)
        {
            try
            {

                var url = $"http://{IP}:10086/api/PushWorkshopServers?";

                // 构建键值对参数
                var parameters = new Dictionary<string, string>
                {
                    { "IpAddress", this.workshopServerInfo.IpAddress},
                    { "Port", this.workshopServerInfo.Port.ToString() },
                    { "ExternalIp", this.workshopServerInfo.ExternalIp},
                    { "ExternalPort", this.workshopServerInfo.ExternalPort.ToString() },
                };
                var resstr2 = HttpHelper.HttpPost(url, JsonConvert.SerializeObject(parameters));
                var result = JsonConvert.DeserializeObject<ResultModel>(resstr2);

                return new DriverHandlerResult(true, $"传入：{JsonConvert.SerializeObject(parameters)}结果：{resstr2}");
            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"PushServerInfobyIp 写入失败，系统报错：{ex}");
            }
        }

        [DriverHandler("GetStationIps", "返回本地所有的ip")]
        public IDriverHandlerResult GetStationIps()
        {
            try
            {                
                return new DriverHandlerResult(true, JsonConvert.SerializeObject(EvtCatchData.WorkCenterIP));
            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"GetStationIps 失败，系统报错：{ex}");
            }
        }

        [DriverHandler("GetBlackUrl", "返回黑名单Url")]
        public IDriverHandlerResult GetBlackUrl()
        {
            try
            {
                return new DriverHandlerResult(true, JsonConvert.SerializeObject(blackurl));
            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"GetStationIps 失败，系统报错：{ex}");
            }
        }

        [DriverHandler("ClearBlackUrl", "返回黑名单Url")]
        public IDriverHandlerResult ClearBlackUrl()
        {
            try
            {
                lock (blackurl) {

                    blackurl.Clear();
                }

                return new DriverHandlerResult(true, JsonConvert.SerializeObject(blackurl));
            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"GetStationIps 失败，系统报错：{ex}");
            }
        }

        [DriverHandler("Get_EServerStat", "获取服务器状态")]
        public IDriverHandlerResult Get_EServerStat()
        {
            try
            {
                return new DriverHandlerResult(true, $"{_EServerStat}:{_EServerStat}");
            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"Get_EServerStat 失败，系统报错：{ex}");
            }
        }

        [DriverHandler("Get_ServerStat", "获取服务器状态")]
        public IDriverHandlerResult Get_ServerStat()
        {
            try
            {
                return new DriverHandlerResult(true, $"{_ServerStat}:{_ServerStat}");
            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"Get_EServerStat 失败，系统报错：{ex}");
            }
        }

        [DriverHandler("GetIpByStation", "获取工站IP")]
        [Param("Sation", DataType.String, "JASS05-01", Description = "GetWay")]
        public IDriverHandlerResult GetIpByStation(ParamValue Station)
        {
            try
            {
                var ip = "Unknow";
                if (EvtCatchData.WorkCenterIP.ContainsKey(Station)) {

                    ip = EvtCatchData.WorkCenterIP[Station.Value];
                }


                return new DriverHandlerResult(true, JsonConvert.SerializeObject(ip));
            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"GetStationIps 失败，系统报错：{ex}");
            }
        }


        [DriverHandler("ConfirmConflictIp", "检测冲突IP")]
        public IDriverHandlerResult ConfirmConflictIp()
        {
            try
            {
                var msg = "";
                var ret = false;
                var station = "";

                foreach (var itm1 in EvtCatchData.WorkCenterIP) {

                    foreach (var itm2 in EvtCatchData.WorkCenterIP) {

                        if (itm1.Key != itm2.Key
                            && itm1.Value == itm2.Value) {

                            station = itm1.Key;
                            ret = true;
                            msg = $"工站：{itm1.Key} 与 工站{itm2.Key} ip：{itm1.Value} 冲突";
                            break;
                        }
                    }
                }

                return new DriverHandlerResult(ret, msg, station);
            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"GetStationIps 失败，系统报错：{ex}");
            }
        }
    }
}
