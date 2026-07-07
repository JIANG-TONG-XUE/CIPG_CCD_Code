using EvtApp.Common.Config;
using EvtApp.modle.ScrewData;
using EvtApp.modle.Vision;
using EvtApp.Tools;
using EvtApp.Ui.Common;
using EvtLib.hzevt;
using hzevt.Public.Base;
using hzevt.Public.Model.Model;
using hzevt.Public.Model.Model.IPC;
using hzevt.Public.Model.Request;
using Newtonsoft.Json;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller.Drivers {
    
    [Bean(Type = typeof(IDeviceDriver), Name = "EvtDriver", LifeTime = LifeTime.Transient)]
    [Param("RobotAddr", DataType.String, "https://oapi.dingtalk.com/robot/send?access_token=d1cd118d64c464b0689463a837ec7c6fa8ed5b8e9fd51456c09ab1b3d0e22744", Description = "modbus tcp connection resource")]
    public class EvtDriver : DeviceDriver {

        private static bool _init = false;
        public DateTime ServerTime = new DateTime();
        HzevtRequest hzevtRequest = new HzevtRequest();
        //HzEvtHelps hzevtRequest = new HzEvtHelps();
        HzevtRequestV2 hzevtRequestV2 = new HzevtRequestV2();
        Dictionary<string, DateTime> _sendMsg = new Dictionary<string, DateTime>();

        //string Resource = "https://oapi.dingtalk.com/robot/send?access_token=400bdb3b05bc4188efd714522ccbf7390ba2b623d3ebeed5b233ebaad3a70096";
        string Resource = "https://oapi.dingtalk.com/robot/send?access_token=d1cd118d64c464b0689463a837ec7c6fa8ed5b8e9fd51456c09ab1b3d0e22744";

        public EvtDriver() {

            //if (!_init) {

            //    _init = true;
            //    SysServerTime2Pc();//同步本地时间为服务器时间
            //}

            base.DriverType = DriverType.EvtServer;
        }

        public override void Initialize(IDriverModel model) {
            base.Initialize(model);
            Resource = model.Param("RobotAddr").Val<string>();
        }
        public override void Connect() {
            try {
                var timeStr = hzevtRequest.GetServerTime();
                if (timeStr.Contains("本地错误")) {
                    throw new Exception(timeStr);
                } else {
                    var resultModel = JsonConvert.DeserializeObject<ResultModel>(timeStr);
                    if (resultModel.state == 1) {
                        DateTime servetime = DateTime.Parse(resultModel.obj.ToString());
                        ServerTime = servetime.AddHours(8);
                    }
                }
            } catch (Exception) {
                //Log.LogError($"EvtDriver Connect Error,{ex}");
            }
        }
        public override void Disconnect() {
            try {
                //Do Nothing
            } catch (Exception ex) {
                Log.LogError($"EvtDriver Disconnect Error,{ex}");
            }
        }
        public override void Dispose() {
            try {
                //Do Nothing
            } catch (Exception ex) {
                Log.LogError($"EvtDriver Dispose Error,{ex}");
            }
        }
        public override void EmcStop() {
            //Do Nothing
        }

        #region InsideDriver
        public class TimeSync {
            [StructLayout(LayoutKind.Sequential)]
            private struct Systemtime {
                public short year;
                public short month;
                public short dayOfWeek;
                public short day;
                public short hour;
                public short minute;
                public short second;
                public short milliseconds;
            }

            [DllImport("kernel32.dll")]
            private static extern bool SetLocalTime(ref Systemtime time);

            private static uint swapEndian(ulong x) {
                return (uint)(((x & 0x000000ff) << 24) +
                ((x & 0x0000ff00) << 8) +
                ((x & 0x00ff0000) >> 8) +
                ((x & 0xff000000) >> 24));
            }

            public static bool SetLocalDateTime(DateTime dt) {
                Systemtime st;
                st.year = (short)dt.Year;
                st.month = (short)dt.Month;
                st.dayOfWeek = (short)dt.DayOfWeek;
                st.day = (short)dt.Day;
                st.hour = (short)dt.Hour;
                st.minute = (short)dt.Minute;
                st.second = (short)dt.Second;
                st.milliseconds = (short)dt.Millisecond;
                bool rt = SetLocalTime(ref st);
                return rt;
            }
        }
        #endregion

        #region Drivers

        [DriverHandler("GetMateriasWeight", "获取物料信息")]
        [Param("materialCode", DataType.String, "xxxxx", Description = "")]
        public DriverHandlerResult GetMateriasWeight(ParamValue materialCode)
        {
            try
            {
                var returnData = hzevtRequest.GetMaterialByCode(materialCode);
                var resultModel = JsonConvert.DeserializeObject<ResultModel>(returnData);
                if (resultModel.state == 1)
                {
                    var material = JsonConvert.DeserializeObject<Material>(resultModel.obj.ToString());

                    return new DriverHandlerResult(true, material.WEIGHT.ToString(), material);
                }
                else
                {
                    return new DriverHandlerResult(false, $"0");
                }

            }
            catch (Exception ex) {

                Log.LogError("[数字化车间]方法（hzevtRequest.GetMaterialByCode）异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"数字化车间[GetMateriasWeight]:" + ex.ToString());
            }
        }

        [DriverHandler("AddFixtureUseTimes", "治工具寿命上传+1")]
        [Param("FixtureSn", DataType.String, "xxxxx", Description = "FixtureSn")]
        public DriverHandlerResult AddFixtureUseTimes(ParamValue FixtureSn) {

            try {

                Log.LogInfo("[数字化车间]方法（hzevtRequest.AddFixtureUseTimes）请求：" + FixtureSn);
                var res = hzevtRequest.AddFixtureUseTimes(FixtureSn,1);
                Log.LogInfo("[数字化车间]方法（hzevtRequest.AddFixtureUseTimes）结果：" + JsonConvert.SerializeObject(res));

                if (res.state == 1) {
                    return new DriverHandlerResult(true, JsonConvert.SerializeObject(res.obj), res.obj);
                } else {
                    return new DriverHandlerResult(false, $"数字化车间[AddFixtureUseTimes]:" +
                        $"res.state:{res.state},res.msg:{res.msg}");
                }

            } catch (Exception ex) {
                Log.LogError("[数字化车间]方法（hzevtRequest.AddFixtureUseTimes）异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"数字化车间[AddFixtureUseTimes]:" + ex.ToString());
            }

        }

        [DriverHandler("AddFixtureUseTimesV1", "治工具寿命上传+N")]
        [Param("FixtureSn", DataType.String, "xxxxx", Description = "FixtureSn")]
        [Param("Counts", DataType.String, "xxxxx", Description = "FixtureSn")]
        public DriverHandlerResult AddFixtureUseTimesV1(ParamValue FixtureSn, ParamValue Counts)
        {

            try
            {

                Log.LogInfo("[数字化车间]方法（hzevtRequest.AddFixtureUseTimes）请求：" + FixtureSn);
                var res = hzevtRequest.AddFixtureUseTimes(FixtureSn, int.Parse(Counts));
                Log.LogInfo("[数字化车间]方法（hzevtRequest.AddFixtureUseTimes）结果：" + JsonConvert.SerializeObject(res));

                if (res.state == 1)
                {
                    return new DriverHandlerResult(true, JsonConvert.SerializeObject(res.obj), res.obj);
                }
                else
                {
                    return new DriverHandlerResult(false, $"数字化车间[AddFixtureUseTimes]:" +
                        $"res.state:{res.state},res.msg:{res.msg}");
                }

            }
            catch (Exception ex)
            {
                Log.LogError("[数字化车间]方法（hzevtRequest.AddFixtureUseTimes）异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"数字化车间[AddFixtureUseTimes]:" + ex.ToString());
            }

        }

        [DriverHandler("FtpUploadFiles")]
        [Param("Station", DataType.String, "JASS09-05")]
        [Param("Directory", DataType.String, "Soft")]
        [Param("FilePath", DataType.String, "xxxxxxx")]
        [Param("FileName", DataType.String, "xxxxxxx")]
        public DriverHandlerResult FtpUploadFiles(ParamValue Station, ParamValue Directory,
            ParamValue FilePath, ParamValue FileName) {
            try {

                //创建FTP
                FTPHelper ftphelper = new FTPHelper("192.168.105.17", "IPCBackup", "IPCUser", "IPC123!");

                #region Step1:切到工站下目录
                //判断工站文件夹是否存在，不存在创建
                var WorkcenterFileftphelperList = ftphelper.GetFilesDetailList();
                if (!WorkcenterFileftphelperList.Contains(Station)) {
                    ftphelper.MakeDir(Station);
                }

                //切换到指定的文件夹
                ftphelper.GotoDirectory("/" + Station, false);
                #endregion

                #region Step2:切到二级目录
                //判断工站文件夹是否存在，不存在创建
                WorkcenterFileftphelperList = ftphelper.GetFilesDetailList();
                if (!WorkcenterFileftphelperList.Contains(Directory)) {
                    ftphelper.MakeDir(Directory);
                }

                //切换到指定的文件夹
                ftphelper.GotoDirectory("/" + Directory, false);
                #endregion

                #region Step3:上传文件
                var uploadres = ftphelper.Upload(FilePath, FileName);
                #endregion

                return new DriverHandlerResult(true, "");
            } 
            catch (Exception ex) {

                Log.LogError("[FTP]方法(FtpUploadFiles)异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"[FTP](FtpUploadFiles):" + ex.ToString());
            }
        }

        [DriverHandler("FtpDownloadFiles")]
        [Param("Station", DataType.String, "JASS09-05")]
        [Param("Directory", DataType.String, "Soft")]
        [Param("FilePath", DataType.String, "xxxx")]
        [Param("FileName", DataType.String, "xxxxxxx")]
        public DriverHandlerResult FtpDownloadFiles(ParamValue Station, ParamValue Directory,
            ParamValue FilePath, ParamValue FileName) {
            try {

                //创建FTP
                var url = $"ftp://192.168.105.17/IPC/{Station}/{Directory}";
                FTPHelper ftphelper = new FTPHelper("192.168.105.17", "IPCBackup", "IPCUser", "IPC123!");

                #region Step1:切到工站下目录
                //判断工站文件夹是否存在，不存在创建
                var WorkcenterFileftphelperList = ftphelper.GetFilesDetailList().ToList();
                if (!WorkcenterFileftphelperList.Exists(t => t.Contains(Station))) {
                    ftphelper.MakeDir(Station);
                }

                //切换到指定的文件夹
                ftphelper.GotoDirectory("/" + Station, false);
                #endregion

                #region Step2:切到二级目录
                //判断工站文件夹是否存在，不存在创建
                WorkcenterFileftphelperList = ftphelper.GetFilesDetailList().ToList();
                if (!WorkcenterFileftphelperList.Exists(t => t.Contains(Directory))) {
                    ftphelper.MakeDir(Directory);
                }

                //切换到指定的文件夹
                ftphelper.GotoDirectory("/" + Directory, false);
                #endregion

                #region Step3:遍历文件夹并下载
                ftphelper.Download(FilePath, FileName);
                #endregion

                return new DriverHandlerResult(true, "");
            } catch (Exception ex) {

                Log.LogError("[FTP]方法(FtpUploadFiles)异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"[FTP](FtpUploadFiles):" + ex.ToString());
            }
        }

        [DriverHandler("GetHalconFunc")]
        [Param("Station", DataType.String, "JASS09-05")]
        [Param("Code", DataType.String, "10.90.90.00000234L")]
        [Param("Step", DataType.String, "1")]
        public DriverHandlerResult GetHalconFunc(ParamValue Station, ParamValue Code, ParamValue Step) {
            try {

                var step = int.Parse(Step);
                HzevtRequest req = new HzevtRequest();
                var res = req.GetHalconFunction(Station, Code, step);

                if (res.state == 1) {

                    var list = JsonConvert.DeserializeObject<List<HalconFunction>>
                        (JsonConvert.SerializeObject(res.obj));
                    
                    //正式版本信息
                    var formalversion = list.SingleOrDefault(t => t.ASTATE == 1);           
                    if (formalversion != null) {
                        //无正式版本
                        return new DriverHandlerResult(true,JsonConvert.SerializeObject(formalversion));
                    }

                    ////待审批版本信息
                    var waitversion = list.SingleOrDefault(t => t.ASTATE == 2);
                    if (waitversion != null) {
                        //无待审批版本
                        return new DriverHandlerResult(true, JsonConvert.SerializeObject(formalversion));
                    }

                    return new DriverHandlerResult(true, "");

                } else {

                    return new DriverHandlerResult(false, $"数字化车间[hzevtRequest.zhGetHalconFunc]:Stat({res.state};Msg:{res.msg})");
                }
            } 
            catch (Exception ex) {

                Log.LogError("[数字化车间]方法（hzevtRequest.zhGetHalconFunc）异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"数字化车间[hzevtRequest.zhGetHalconFunc]:" + ex.ToString());
            }
        }

        [DriverHandler("GetStationConfigs", "获取工站的工艺配置")]
        [Param("Station", DataType.String, "JASS09-05", Description = "Station")]
        public DriverHandlerResult GetStationConfigs(ParamValue Station) {

            try
            {
                Log.LogInfo("[数字化车间]方法（hzevtRequest.GetProcessConfigsByWorkcenter）请求：" + Station);
                var res = hzevtRequest.GetProcessConfigsByWorkcenter(Station);
                Log.LogInfo("[数字化车间]方法（hzevtRequest.GetProcessConfigsByWorkcenter）结果：" + JsonConvert.SerializeObject(res));

                if (res.state == 1)
                {
                    return new DriverHandlerResult(true, JsonConvert.SerializeObject(res.obj), res.obj);
                }
                else
                {
                    return new DriverHandlerResult(false, $"数字化车间[GetProcessConfigsByWorkcenter]:" +
                        $"res.state:{res.state},res.msg:{res.msg}");
                }

            }
            catch (Exception ex)
            {
                Log.LogError("[数字化车间]方法（hzevtRequest.GetProcessConfigsByWorkcenter）异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"数字化车间[GetProcessConfigsByWorkcenter]:" + ex.ToString());
            }
           
        }

        [DriverHandler("CheckWorkcenterSN", "校验工站的点检SN")]
        [Param("Sn", DataType.String, "cdsjofdjvoifdsovejfsovjofdjoejf", Description = "Sn")]
        [Param("Station", DataType.String, "JASS09-05", Description = "Station")]
        public DriverHandlerResult CheckWorkcenterSN(ParamValue Sn,ParamValue Station) {

            try {
                
                Log.LogInfo($"[数字化车间]方法（hzevtRequest.CheckWorkcenterSN）请求：SN={Sn}" + Station);
                var res = hzevtRequest.CheckWorkcenterSN(Sn,Station);
                Log.LogInfo("[数字化车间]方法（hzevtRequest.CheckWorkcenterSN）结果：" + JsonConvert.SerializeObject(res));

                if (res.state == 1) {
                    return new DriverHandlerResult(true, JsonConvert.SerializeObject(res.obj), res.obj);
                } else {
                    return new DriverHandlerResult(false, $"数字化车间[CheckWorkcenterSN]:" +
                        $"res.state:{res.state},res.msg:{res.msg}");
                }

            } catch (Exception ex) {
                Log.LogError("[数字化车间]方法（hzevtRequest.GetProcessConfigsByWorkcenter）异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"数字化车间[GetProcessConfigsByWorkcenter]:" + ex.ToString());
            }

        }

        [DriverHandler("SyncEquipMentInstantInfo", "同步设备信息到主服务器")]
        [Param("einfo", DataType.String, "", Description = "einfo")]
        public DriverHandlerResult SyncEquipMeInstantInfo(ParamValue einfo)
        {

            try
            {             
                var res = hzevtRequest.SyncEquipMentInstantInfo(JsonConvert.DeserializeObject<List<EquipMentInstantInfo>>(einfo));
   
                if (res.state == 1)
                {
                    return new DriverHandlerResult(true, JsonConvert.SerializeObject(res.obj), res.obj);
                }
                else
                {
                    return new DriverHandlerResult(false, $"数字化车间[SyncEquipMentInstantInfo]:" +
                    $"res.state:{res.state},res.msg:{res.msg}");
                }

            }
            catch (Exception ex)
            {
                Log.LogError("[数字化车间]方法（hzevtRequest.SyncEquipMentInstantInfo）异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"数字化车间[hzevtRequest.SyncEquipMentInstantInfo]:" + ex.ToString());
            }
        }

        [DriverHandler("AddEquipmentMessage","设备报警信息")]
        [Param("alarminfo", DataType.String, "", Description = "alarminfo")]
        public DriverHandlerResult AddEquipmentMessage(ParamValue alarminfo)
        {
            try
            {
                var res = JsonConvert.DeserializeObject<ResultModel>(
                    hzevtRequest.AddEquipmentMessage(
                        JsonConvert.DeserializeObject<EquipmentMessage>(
                            alarminfo)));

                if (res.state == 1)
                {
                    return new DriverHandlerResult(true, JsonConvert.SerializeObject(res.obj), res.obj);
                }
                else
                {
                    return new DriverHandlerResult(false, $"数字化车间[AddEquipmentMessage]:" +
                    $"res.state:{res.state},res.msg:{res.msg}");
                }

            }
            catch (Exception ex)
            {
                Log.LogError("[数字化车间]方法（hzevtRequest.AddEquipmentMessage）异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"数字化车间[hzevtRequest.AddEquipmentMessage]:" + ex.ToString());
            }
        }

        [DriverHandler("AddEquipmentMessageTest", "设备报警信息")]
        public DriverHandlerResult AddEquipmentMessageTest()
        {
            try
            {
                AlarmFrom from = new AlarmFrom(AlarmType.NgMateriasFull);
                from.ShowDialog();

                return new DriverHandlerResult(true);

            }
            catch (Exception ex)
            {
                Log.LogError("[数字化车间]方法（hzevtRequest.AddEquipmentMessage）异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"数字化车间[hzevtRequest.AddEquipmentMessage]:" + ex.ToString());
            }
        }

        [DriverHandler("GetEquipmentInstance")]
        [Param("Station", DataType.String, "", Description = "station")]
        public DriverHandlerResult GetEquipmentInstance(ParamValue station)
        {
            try
            {
                //Log.LogInfo("[数字化车间]方法（hzevtRequest.GetEquipmentInstance）请求：" + station);
                var res = hzevtRequest.GetEquipmentInstance(station);
                //Log.LogInfo("[数字化车间]方法（hzevtRequest.GetEquipmentInstance）结果：" + JsonConvert.SerializeObject(res));

                if (res.state == 1)
                {
                    return new DriverHandlerResult(true, JsonConvert.SerializeObject(res.obj), res.obj);
                }
                else
                {
                    return new DriverHandlerResult(false, $"数字化车间[GetEquipmentInstance]:" +
                    $"res.state:{res.state},res.msg:{res.msg}");
                }

            }
            catch (Exception ex)
            {
                Log.LogError("[数字化车间]方法（hzevtRequest.GetEquipmentInstance）异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"数字化车间[hzevtRequest.GetEquipmentInstance]:" + ex.ToString());
            }
        }

        [DriverHandler("IsUnlockV3")]
        [Param("staton", DataType.String, "", Description = "station")]
        public DriverHandlerResult IsUnlockV3(ParamValue station)
        {
            try
            {
                Log.LogInfo("[数字化车间]方法（hzevtRequest.IsUnlockV3）请求：" + station);
                var res = hzevtRequest.IsUnlockV3(station);
                Log.LogInfo("[数字化车间]方法（hzevtRequest.IsUnlockV3）结果：" + JsonConvert.SerializeObject(res));

                if (res.state == 1)
                {
                    return new DriverHandlerResult(true, JsonConvert.SerializeObject(res.obj), res.obj);
                }
                else
                {
                    return new DriverHandlerResult(false, $"数字化车间[IsUnlockV3]:" +
                    $"res.state:{res.state},res.msg:{res.msg}");
                }

            }
            catch (Exception ex)
            {
                Log.LogError("[数字化车间]方法（hzevtRequest.IsUnlockV3）异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"数字化车间[hzevtRequest.IsUnlockV3]:" + ex.ToString());
            }
        }

        [DriverHandler("CheckFixtureUseTime")]
        [Param("Code", DataType.String, "", Description = "station")]
        public DriverHandlerResult CheckFixtureUseTime(ParamValue Code)
        {
            try
            {
                //Log.LogInfo("[数字化车间]方法（hzevtRequest.CheckFixtureUseTime）请求：" + station);
                var res = hzevtRequest.CheckFixtureUseTime(Code);
                //Log.LogInfo("[数字化车间]方法（hzevtRequest.CheckFixtureUseTime）结果：" + JsonConvert.SerializeObject(res));

                if (res.state != 2)
                {
                    return new DriverHandlerResult(true, JsonConvert.SerializeObject(res.obj), res.obj);
                }
                else
                {
                    return new DriverHandlerResult(false, $"数字化车间[CheckFixtureUseTime]:" +
                    $"res.state:{res.state},res.msg:{res.msg}");
                }

            }
            catch (Exception ex)
            {
                Log.LogError("[数字化车间]方法（hzevtRequest.CheckFixtureUseTime）异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"数字化车间[hzevtRequest.CheckFixtureUseTime]:" + ex.ToString());
            }
        }

        [DriverHandler("SendMsg")]
        [Param("Station", DataType.String, "JASS05-19", Description = "station")]
        [Param("Msg", DataType.String, "Test", Description = "station")]
        public DriverHandlerResult SendMsg(ParamValue Station, ParamValue Msg) {
            try {

                var msg = $"{Station}:\n\n{Msg}";

                if (_sendMsg.Count > 100) {

                    _sendMsg.Clear();
                }

                if (_sendMsg.ContainsKey(msg)) {

                    if ((DateTime.Now - _sendMsg[msg]).TotalSeconds < 120) {
                        return new DriverHandlerResult(true, "已经推送，请勿连续重复推送");
                    }

                    _sendMsg[msg] = DateTime.Now;

                } 
                else {

                    _sendMsg.Add(msg, DateTime.Now);
                }

                //Log.LogInfo("[数字化车间]方法（hzevtRequest.SendDingdingMessageToGroup）请求：" + Msg);
                var res = hzevtRequest.SendDingdingMessageToGroup(Resource, $"{Station}设备通知",msg);
                //Log.LogInfo("[数字化车间]方法（h/zevtRequest.SendDingdingMessageToGroup）结果：" + JsonConvert.SerializeObject(res));

                if (res.state == 1) {
                    return new DriverHandlerResult(true, JsonConvert.SerializeObject(res.obj), res.obj);
                } else {
                    return new DriverHandlerResult(false, $"数字化车间[SendDingdingMessageToGroup]:" +
                    $"res.state:{res.state},res.msg:{res.msg}");
                }

            } catch (Exception ex) {
                Log.LogError("[数字化车间]方法（hzevtRequest.SendDingdingMessageToGroup）异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"数字化车间[hzevtRequest.SendDingdingMessageToGroup]:" + ex.ToString());
            }
        }

        [DriverHandler("SendMsgV2")]
        [Param("RobotApi", DataType.String, "JASS05-19", Description = "station")]
        [Param("Station", DataType.String, "JASS05-19", Description = "station")]
        [Param("Msg", DataType.String, "Test", Description = "station")]
        public DriverHandlerResult SendMsgV2(ParamValue RobotApi, ParamValue Station, ParamValue Msg)
        {
            try
            {

                var msg = $"{Station}:\n\n{Msg}";
                var res = hzevtRequest.SendDingdingMessageToGroup(RobotApi, $"{Station}工站通知", msg);
                if (res.state == 1)
                {
                    return new DriverHandlerResult(true, JsonConvert.SerializeObject(res.obj), res.obj);
                }
                else
                {
                    return new DriverHandlerResult(false, $"数字化车间[SendDingdingMessageToGroup]:" +
                    $"res.state:{res.state},res.msg:{res.msg}");
                }

            }
            catch (Exception ex)
            {
                Log.LogError("[数字化车间]方法（hzevtRequest.SendDingdingMessageToGroup）异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"数字化车间[hzevtRequest.SendDingdingMessageToGroup]:" + ex.ToString());
            }
        }

        [DriverHandler("SendDingdingMessageFromStation")]
        [Param("ProductCode", DataType.String, "JASS05-19", Description = "station")]
        [Param("MsgType", DataType.String, "1", Description = "station")]
        [Param("Station", DataType.String, "JASS05-19", Description = "station")]
        [Param("Msg", DataType.String, "Test", Description = "station")]
        public DriverHandlerResult SendDingdingMessageFromStation(ParamValue ProductCode, ParamValue MsgType, ParamValue Station, ParamValue Msg)
        {
            try
            {
                var data = new SendDingdingMessageFromStationReq()
                {
                    messagetype = (DingdingMessageFromStationType)int.Parse(MsgType),
                    message = Msg,
                    workcenter = Station,
                    productcode = ProductCode
                };

                var res = hzevtRequest.SendDingdingMessageFromStation(data, "");

                Log.LogInfo($"[SendDingdingMessageFromStation]:data:{JsonConvert.SerializeObject(data)}res:{JsonConvert.SerializeObject(res)}");
                if (res.state == 1)
                {
                    return new DriverHandlerResult(true, JsonConvert.SerializeObject(res.obj), res.obj);
                }
                else
                {
                    return new DriverHandlerResult(false, $"数字化车间[SendDingdingMessageToGroup]:" +
                    $"res.state:{res.state},res.msg:{res.msg}");
                }

            }
            catch (Exception ex)
            {
                Log.LogError("[数字化车间]方法（hzevtRequest.SendDingdingMessageToGroup）异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"数字化车间[hzevtRequest.SendDingdingMessageToGroup]:" + ex.ToString());
            }
        }

        [DriverHandler("SendErrMsg")]
        [Param("Station", DataType.String, "JASS05-19", Description = "station")]
        [Param("Code", DataType.String, "Test", Description = "station")]
        public DriverHandlerResult SendErrMsg(ParamValue Station, ParamValue Code) {
            try {

                //Log.LogInfo($"[数字化车间]方法（hzevtRequest.zhSendErrMsg）请求({Station})：{Code}");
                var res = hzevtRequest.AddEquipmentFault(Station.Value,Code.Value);
                //Log.LogInfo("[数字化车间]方法（hzevtRequest.zhSendErrMsg）结果：" + JsonConvert.SerializeObject(res));

                if (res.state == 1) {
                    return new DriverHandlerResult(true, JsonConvert.SerializeObject(res.obj), res.obj);
                } else {
                    return new DriverHandlerResult(false, $"数字化车间[SendDingdingMessageToGroup]:" +
                    $"res.state:{res.state},res.msg:{res.msg}");
                }

            } catch (Exception ex) {
                Log.LogError("[数字化车间]方法（hzevtRequest.SendDingdingMessageToGroup）异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"数字化车间[hzevtRequest.SendDingdingMessageToGroup]:" + ex.ToString());
            }
        }

        //[DriverHandler("UploadVisualAlarmV2")]
        //[Param("visualalarm", DataType.String, "", Description = "visualalarm")]
        //public DriverHandlerResult UploadVisualAlarmV2(ParamValue visualalarm)
        //{
        //    try
        //    {
        //        Log.LogInfo("[数字化车间]方法（hzevtRequest.UploadVisualAlarmV2）请求：" + visualalarm);
        //        var res = JsonConvert.DeserializeObject<ResultModel>(
        //            hzevtRequest.UploadVisualAlarmV2(
        //                JsonConvert.DeserializeObject<VisualAlarm>(
        //                    visualalarm)));
        //        Log.LogInfo("[数字化车间]方法（hzevtRequest.UploadVisualAlarmV2）结果：" + JsonConvert.SerializeObject(res));
                
        //        if (res.state == 1)
        //        {
        //            return new DriverHandlerResult(true, JsonConvert.SerializeObject(res.obj), res.obj);
        //        }
        //        else
        //        {
        //            return new DriverHandlerResult(false, $"数字化车间[UploadVisualAlarmV2]:" +
        //            $"res.state:{res.state},res.msg:{res.msg}");
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        Log.LogError("[数字化车间]方法（hzevtRequest.UploadVisualAlarmV2）异常：" + ex.ToString());
        //        return new DriverHandlerResult(false, $"数字化车间[hzevtRequest.UploadVisualAlarmV2]:" + ex.ToString());
        //    }
        //}

        //[DriverHandler("UploadVisualAlarm")]
        //[Param("visualalarm", DataType.String, "", Description = "visualalarm")]
        //public DriverHandlerResult UploadVisualAlarm(ParamValue visualalarm)
        //{
        //    try
        //    {
        //        Log.LogInfo("[数字化车间]方法（hzevtRequest.UploadVisualAlarm）请求：" + visualalarm);
        //        var res = JsonConvert.DeserializeObject<ResultModel>(
        //            hzevtRequest.UploadVisualAlarm(
        //                JsonConvert.DeserializeObject<VisualAlarm>(
        //                    visualalarm)));
        //        Log.LogInfo("[数字化车间]方法（hzevtRequest.UploadVisualAlarm）结果：" + JsonConvert.SerializeObject(res));

        //        if (res.state == 1)
        //        {
        //            return new DriverHandlerResult(true, JsonConvert.SerializeObject(res.obj), res.obj);
        //        }
        //        else
        //        {
        //            return new DriverHandlerResult(false, $"数字化车间[UploadVisualAlarm]:" +
        //            $"res.state:{res.state},res.msg:{res.msg}");
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        Log.LogError("[数字化车间]方法（hzevtRequest.UploadVisualAlarm）异常：" + ex.ToString());
        //        return new DriverHandlerResult(false, $"数字化车间[hzevtRequest.UploadVisualAlarm]:" + ex.ToString());
        //    }
        //}


        //[DriverHandler("UpdateVisualAlarm")]
        //[Param("visualalarm", DataType.String, "", Description = "visualalarm")]
        //public DriverHandlerResult UpdateVisualAlarm(ParamValue visualalarm)
        //{
        //    try
        //    {
        //        Log.LogInfo("[数字化车间]方法（hzevtRequest.UpdateVisualAlarm）请求：" + visualalarm);
        //        var res = JsonConvert.DeserializeObject<ResultModel>(
        //            hzevtRequest.UpdateVisualAlarm(
        //                JsonConvert.DeserializeObject<VisualAlarm>(
        //                    visualalarm)));
        //        Log.LogInfo("[数字化车间]方法（hzevtRequest.UpdateVisualAlarm）结果：" + JsonConvert.SerializeObject(res));

        //        if (res.state == 1)
        //        {
        //            return new DriverHandlerResult(true, JsonConvert.SerializeObject(res.obj), res.obj);
        //        }
        //        else
        //        {
        //            return new DriverHandlerResult(false, $"数字化车间[UpdateVisualAlarm]:" +
        //            $"res.state:{res.state},res.msg:{res.msg}");
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        Log.LogError("[数字化车间]方法（hzevtRequest.UpdateVisualAlarm）异常：" + ex.ToString());
        //        return new DriverHandlerResult(false, $"数字化车间[hzevtRequest.UpdateVisualAlarm]:" + ex.ToString());
        //    }
        //}

        //[DriverHandler("zhGetVisualAlarm")]
        //[Param("ImageId", DataType.Int32, "", Description = "ImageId")]
        //public DriverHandlerResult GetVisualAlarm(ParamValue ImageId)
        //{
        //    try
        //    {
        //        Log.LogInfo("[数字化车间]方法（hzevtRequest.GetVisualAlarm）请求：" + ImageId);
        //        var res = JsonConvert.DeserializeObject<ResultModel>(
        //            hzevtRequest.GetVisualAlarm(ImageId));
        //        Log.LogInfo("[数字化车间]方法（hzevtRequest.GetVisualAlarm）结果：" + JsonConvert.SerializeObject(res));

        //        if (res.state == 1)
        //        {
        //            return new DriverHandlerResult(true, JsonConvert.SerializeObject(res.obj), res.obj);
        //        }
        //        else
        //        {
        //            return new DriverHandlerResult(false, $"数字化车间[GetVisualAlarm]:" +
        //            $"res.state:{res.state},res.msg:{res.msg}");
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        Log.LogError("[数字化车间]方法（hzevtRequest.GetVisualAlarm）异常：" + ex.ToString());
        //        return new DriverHandlerResult(false, $"数字化车间[hzevtRequest.GetVisualAlarm]:" + ex.ToString());
        //    }
        //}

        [DriverHandler("V2UploadPassStationData")]
        [Param("padata", DataType.String, "", Description = "padata")]
        public DriverHandlerResult V2UploadPassStationData(ParamValue padata)
        {
            try
            {
                Log.LogInfo("[数字化车间]方法（hzevtRequestV2.UploadPassStationData）请求：" + padata);
                var res = hzevtRequestV2.UploadPassStationData(
                    JsonConvert.DeserializeObject<PassStationData>(
                        padata));
                Log.LogInfo("[数字化车间]方法（hzevtRequestV2.UploadPassStationData）结果：" + JsonConvert.SerializeObject(res));

                if (res.state == 1)
                {
                    return new DriverHandlerResult(true, JsonConvert.SerializeObject(res.obj), res.obj);
                }
                else
                {
                    return new DriverHandlerResult(false, $"数字化车间[hzevtRequestV2.UploadPassStationData]:" +
                    $"res.state:{res.state},res.msg:{res.msg}");
                }

            }
            catch (Exception ex)
            {
                Log.LogError("[数字化车间]方法（hzevtRequestV2.UploadPassStationData）异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"数字化车间[hzevtRequestV2.UploadPassStationData]:" + ex.ToString());
            }
        }

        [DriverHandler("GetMainProductByCodeV2")]
        [Param("ty", DataType.String, "", Description = "料号ty")]
        [Param("staton", DataType.String, "", Description = "station")]
        public DriverHandlerResult GetMainProductByCodeV2(ParamValue ty,ParamValue station)
        {
            try
            {
                var re = hzevtRequest.GetMainProductByCodeV2(ty, station);
                var res = JsonConvert.DeserializeObject<ResultModel>(re);

                if (res.state == 1)
                {
                    return new DriverHandlerResult(true, re, res.obj);
                }
                else
                {
                    return new DriverHandlerResult(false, $"数字化车间[GetMainProductByCodeV2]:" +
                    $"res.state:{res.state},res.msg:{res.msg}");
                }

            }
            catch (Exception ex)
            {
                Log.LogError("[数字化车间]方法（hzevtRequest.GetMainProductByCodeV2）异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"数字化车间[hzevtRequest.GetMainProductByCodeV2]:" + ex.ToString());
            }
        }

        [DriverHandler("UploadSystemFileV2")]
        [Param("ParamStr", DataType.String, "")]
        public DriverHandlerResult UploadSystemFileV2(ParamValue ParamStr) {
            try {

                if (string.IsNullOrEmpty(ParamStr)) {
                    return new DriverHandlerResult(false,"参数不合法");
                }

                var modle = JsonConvert.DeserializeObject<ImagesModle>(ParamStr);
                var res = hzevtRequest.UploadSystemFileV2(modle.Path, modle.ProductSn,
                    modle.Code, "", modle.Station, Convert.ToDateTime(modle.Time) , modle.Type);

                Log.LogInfo($"上传产品{modle.ProductSn}-》图片{modle.Path};上传结果：{JsonConvert.SerializeObject(res)}");
                if (res.state == 1) {
                    return new DriverHandlerResult(true, JsonConvert.SerializeObject(res.obj), res.obj);
                } 
                else {

                    return new DriverHandlerResult(false, $"数字化车间[zhUploadSystemFileV2]:" +
                    $"res.state:{res.state},res.msg:{res.msg}");
                }

            } catch (Exception ex) {
                
                Log.LogError("[数字化车间]方法（hzevtRequest.zhUploadSystemFileV2）异常：" + ex.ToString());
                
                return new DriverHandlerResult(false, $"数字化车间[hzevtRequest.zhUploadSystemFileV2]:" + ex.ToString());
            }
        }

        [DriverHandler("UploadSystemFileV2ForQMS2Async")]
        [Param("ParamStr", DataType.String, "")]
        public DriverHandlerResult UploadSystemFileV2ForQMS2Async(ParamValue ParamStr)
        {
            try
            {

                if (string.IsNullOrEmpty(ParamStr))
                {
                    return new DriverHandlerResult(false, "参数不合法");
                }

                var modle = JsonConvert.DeserializeObject<ImagesModleOutFacSn>(ParamStr);
                var res = hzevtRequest.UploadSystemFileV2ForQMS(modle.Path, modle.ProductSn, modle.OutFacSn,
                    modle.Code, "", modle.Station, Convert.ToDateTime(modle.Time), modle.Type).GetAwaiter().GetResult();
                Log.LogInfo(JsonConvert.SerializeObject(ParamStr.Value));
                Log.LogInfo($"上传产品{modle.ProductSn}-》场外码：{modle.OutFacSn} 图片{modle.Path};上传结果：{JsonConvert.SerializeObject(res)}");

                if (res.state == 1)
                {
                    File.Delete(modle.Path);
                    Log.LogInfo($"上传成功并删除: {modle.Path}");
                    return new DriverHandlerResult(true, JsonConvert.SerializeObject(res.obj), res.obj);
                }
                else
                {

                    Log.LogInfo($"上传失败: {modle.Path} res.state:{res.state},res.msg:{res.msg}");
                    return new DriverHandlerResult(false, $"数字化车间[UploadSystemFileV2ForQMS2Async]:" +
                    $"res.state:{res.state},res.msg:{res.msg}");
                }

            }
            catch (Exception ex)
            {

                Log.LogError("[数字化车间]方法（hzevtRequest.zhUploadSystemFileV2）异常：" + ex.ToString());

                return new DriverHandlerResult(false, $"数字化车间[hzevtRequest.zhUploadSystemFileV2]:" + ex.ToString());
            }
        }

        [DriverHandler("SysServerTime2Pc")]
        public DriverHandlerResult SysServerTime2Pc() {
            
            try {
               
                //获取服务器当前时间
                var timeStr = hzevtRequest.GetServerTime();
                var resultModel = JsonConvert.DeserializeObject<ResultModel>(timeStr);
                if (resultModel.state == 1) {
                    
                    //服务器时间
                    DateTime servetime = DateTime.Parse(resultModel.obj.ToString());
                    DateTime Time = servetime.AddHours(8);
                    bool ret = TimeSync.SetLocalDateTime(Time);
                    Log.LogInfo("本机同步服务器时间：" + Time.ToString() + " 结果：" + ret.ToString());
                }

                return new DriverHandlerResult(true,"Success");
            } catch (Exception ex) {

                Log.LogError($"获取服务器时间调用异常：{ex.Message};{ex.StackTrace}");
                return new DriverHandlerResult(false, $"获取服务器时间调用异常：{ex.Message};{ex.StackTrace}");
            }
        }

        [DriverHandler("evtsendDing")]
        [Param("Msg", DataType.String, "cccccc")]
        public DriverHandlerResult evtsendDing(ParamValue Msg) {

            try {

                //发送ding消息
                var msg = $"设备验证码：{Msg}。可能借此验证码完成设备流程、参数等变更，请勿轻易提供给现场人员。";
               
                Log.LogInfo($"evtsendDing：{msg}");
                var res = hzevtRequest.SendDingByAutoLine(6, msg);
                Log.LogInfo($"evtsendDing：{msg};res.state :{res.state };res.msg:{res.msg}");

                if (res.state == 1) {
                    return new DriverHandlerResult(true, "Success");
                }

                return new DriverHandlerResult(false, $"evtsendDing failed;Stat:{res.state};Msg:{res.msg}");
            } catch (Exception ex) {

                Log.LogError($"evtsendDing：{ex.Message};{ex.StackTrace}");
                return new DriverHandlerResult(false, $"evtsendDing：{ex.Message};{ex.StackTrace}");
            }
        }

        [DriverHandler("EvtGetLockInfos")]
        [Param("Station", DataType.String, "JTES08-01")]
        public DriverHandlerResult EvtGetLockInfos(ParamValue Station) {

            try {

                var ret = "";
                var wcwaningsStr = hzevtRequest.GetWorkcenterLockInfos(Station);
                var wcwaningsResult = JsonConvert.DeserializeObject<ResultModel>(wcwaningsStr);
                if (wcwaningsResult.state == 1) {
                    //所有的报警信息
                    var list = JsonConvert.DeserializeObject<List<EquipmentMessage>>(wcwaningsResult.obj.ToString());
                    if (list.Count > 0) {
                        ret = list[0].FAULTDESCRIPTION;
                    }
                }

                return new DriverHandlerResult(true, ret);
            } catch (Exception ex) {

                Log.LogError($"获取设备锁定信息异常：{ex.Message};{ex.StackTrace}");
                return new DriverHandlerResult(false, $"获取设备锁定信息异常：{ex.Message};{ex.StackTrace}");
            }
        }

        [DriverHandler("LoadProject")]
        [Param("Station", DataType.String, "JTES08-01")]
        [Param("ProductCode", DataType.String, "10.81.07.000001232")]
        public DriverHandlerResult LoadProject(ParamValue Station, ParamValue ProductCode) {

            try {

                var retmsg = hzevtRequest.GetWorkProduce(Station, ProductCode);

                return new DriverHandlerResult(true, JsonConvert.SerializeObject(retmsg));
            } 
            catch (Exception ex) {

                Log.LogError($"获取设备锁定信息异常：{ex.Message};{ex.StackTrace}");
                return new DriverHandlerResult(false, $"获取设备锁定信息异常：{ex.Message};{ex.StackTrace}");
            }
        }

        [DriverHandler("LoadEsopUrl")]
        [Param("Station", DataType.String, "JTES08-01")]
        [Param("ProductCode", DataType.String, "10.81.07.000001232")]
        public DriverHandlerResult LoadEsopUrl(ParamValue Station, ParamValue ProductCode) {

            try
            {

                var a = hzevtRequest.GetSopPngByWorkproduceV2(ProductCode, Station, "A");

                return new DriverHandlerResult(true, a);
            }
            catch (Exception ex)
            {

                Log.LogError($"获取异常：{ex.Message};{ex.StackTrace}");
                return new DriverHandlerResult(false, $"获取异常：{ex.Message};{ex.StackTrace}");
            }

        }

        [DriverHandler("UploadIngersollRandScrewData")]
        [Param("ScrewData", DataType.String, "")]
        public DriverHandlerResult UploadIngersollRandScrewData(ParamValue ScrewData) {

            try {

                var basic = new BasicModle();
                var ret = "";
                var dianPiJinGuData = new DianPiJinGuData();

                if (string.IsNullOrEmpty(ScrewData.Value)) {
                    return new DriverHandlerResult(false, ret);
                }

                var data = JsonConvert.DeserializeObject<OpReturnData>(ScrewData.Value);
                dianPiJinGuData.PRODUCTSN = data.ProductSn;
                dianPiJinGuData.ORDERMAKINGCODE = data.Mo;
                dianPiJinGuData.WORKCENTER = basic.Station;
                dianPiJinGuData.TIGHTENINGSEQ = data.Num;
                dianPiJinGuData.TOOLSERIALNUMBER = data.High;
                dianPiJinGuData.MAXTORSION = data.TorqueMax;
                dianPiJinGuData.MINTORSION = data.TorqueMin;
                dianPiJinGuData.TORSIONUNIT = "Nm";
                dianPiJinGuData.TORSIONVALUE = data.Torque;
                dianPiJinGuData.MAXANGLE = data.AngleMax;
                dianPiJinGuData.MINANGLE = data.AngleMin;
                dianPiJinGuData.ANGLEUNIT = "°";
                dianPiJinGuData.ANGLEVALUE = data.Angle;
                dianPiJinGuData.TESTRESULT = data.Result;
                dianPiJinGuData.TESTER = "202102006";
                dianPiJinGuData.ADDDATE = (DateTime.Parse(data.Time)).ToString("yyyy-MM-dd HH:mm:ss") ;
                dianPiJinGuData.ELECTRICBATCHNUMBER = " ";
                dianPiJinGuData.PROGRAMNAME = data.PestStr;
                dianPiJinGuData.PROGRAMCODE = data.PestStr;

                List<DianPiJinGuData> dianPiJinGuDatas = new List<DianPiJinGuData>();
                dianPiJinGuDatas.Add(dianPiJinGuData);
                ResultModel resultModel = hzevtRequest.AddDianPiJinGuData(dianPiJinGuDatas);

                Log.LogInfo($"[数字化车间]上传数据{JsonConvert.SerializeObject(dianPiJinGuDatas)};" +
                    $"结果:{JsonConvert.SerializeObject(resultModel)}");
                if (resultModel.state == 1) {

                    return new DriverHandlerResult(true, ret);
                }

                return new DriverHandlerResult(false, ret);
            } 
            catch (Exception ex) {

                Log.LogError($"UploadScrewData异常：{ex.Message};{ex.StackTrace}");
                return new DriverHandlerResult(false, $"UploadScrewData异常：{ex.Message};{ex.StackTrace}");
            }
        }

        ////[DriverHandler("GetAllips")]
        ////public DriverHandlerResult GetAllips()
        ////{
        ////    try
        ////    {

        ////        var res = hzevtRequest.GetAllIps();
        ////        if (res.state != 2)
        ////        {
        ////            return new DriverHandlerResult(true, JsonConvert.SerializeObject(res.obj), res.obj);
        ////        }
        ////        else
        ////        {
        ////            return new DriverHandlerResult(false, $"数字化车间[GetAllips]:" +
        ////            $"res.state:{res.state},res.msg:{res.msg}");
        ////        }

        ////    }
        ////    catch (Exception ex)
        ////    {
        ////        Log.LogError("[数字化车间]方法（hzevtRequest.GetAllips）异常：" + ex.ToString());
        ////        return new DriverHandlerResult(false, $"数字化车间[hzevtRequest.GetAllips]:" + ex.ToString());
        ////    }
        ////}
        #endregion
    }

}
