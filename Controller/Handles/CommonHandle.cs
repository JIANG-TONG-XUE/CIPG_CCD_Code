using EvtApp.Controller.Drivers;
using EvtApp.Execption;
using EvtApp.modle.AOI;
using EvtApp.modle.Common;
using EvtApp.modle.MOMInfoModel;
using EvtApp.modle.PumpingModel;
using EvtApp.modle.Vision;
using EvtApp.Tools;
using EvtApp.Ui.Common;
using EvtApp.UI.Process;
using EvtApp.UiModle;
using EvtLib.hzevt;
using hzevt.Public.Model.Model;
using hzevt.Public.Model.Request;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Handles {

    [Bean(Type = typeof(IProcessController), Name = nameof(CommonHandle))]
    [StationType(StationType.Common)]
    [ProcessController("CommonHandle", "MainlogicFlowContorller")]
    public class CommonHandle : BaseDriverManager, IProcessController {

        private List<KeyToolsModle> FixtureTools = new List<KeyToolsModle>();
        private string _writeMo = "";
        private List<Task> uploadTasks = new List<Task>();
        private int loadesop = 0;

        [ProcessHandler("WriteMoNumber", "手动输入工单")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult WriteMoNumber(IProcedureContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(_writeMo))
                {

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                var Ui = new ProductInfoModel();
                WriteCodeFrom from = new WriteCodeFrom("请手动输入工单，按回车确认");
                from.ShowDialog();
                _writeMo = from.ProductSN;
                Ui.Mo = _writeMo;

                return new ProcessResult(context.CurrentProcIndex);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("SetDelay", "设定延时")]
        [Param("DelayTime", DataType.String, "60")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult SetDelay(IProcedureContext context) {
            try {

                var seconds = int.Parse(context.CurrentProc.Param("DelayTime"));
                
                CountdownFrom from = new CountdownFrom(seconds,"倒计时完成自动关闭，并进入下一步流程");
                from.ShowDialog();

                return new ProcessResult(context.CurrentProcIndex + 1);

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("SetMessage", "设置提示")]
        [Param("Note", DataType.String, "xxxx")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult SetMessage(IProcedureContext context)
        {
            try
            {

                MessageBox.Show($"{context.CurrentProc.Param("Note")}");

                return new ProcessResult(context.CurrentProcIndex + 1);

            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("MonitorProductStayTime", "产品停留时间")]
        [Param("DelayTime", DataType.String, "60")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult MonitorProductStayTime(IProcedureContext context) {
            try {

                var seconds = int.Parse(context.CurrentProc.Param("DelayTime"));
                if (((DateTime.Now - context.StationInfo.StartWork).TotalSeconds > seconds 
                    && (DateTime.Now - context.StationInfo.StartWork).TotalSeconds < 3600)
                    && context.StationInfo.ProductExit) {

                    AlarmFrom alarm = new AlarmFrom(
                        AlarmType.StayTimeOver,
                        context.StationInfo.Station, 
                        "系统会记录解锁人员信息，谁（生产/设备）解锁，谁负责（生产/设备）跟踪异常进度");
                    alarm.ShowDialog();

                    context.StationInfo.StartWork = DateTime.Now;
                }

                return new ProcessResult(context.CurrentProcIndex + 1);

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("MonitorSnChange", "监控产品是否切换")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult MonitorSnChange(IProcedureContext context) {
            try {

                var modle = new StationInfoModle();

                if (!string.IsNullOrEmpty(modle.ProductSn) 
                    &&(modle.ProductSn != context.StationInfo.ProductSn)) {

                    context.StationInfo.ProductSn = modle.ProductSn;
                    return new ProcessResult(context.CurrentProcIndex+1);
                }

                return new ProcessResult(context.CurrentProcIndex);

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("UploadImage", "上传图片视频")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult UploadImage(IProcedureContext context) {
     
            try {

                try
                {
                    var evtdriver = new EvtDriver();
                    var tools = new UtilsTools();
                    var driver = tools.GetDatabaseDriver();

                    //Step1：获取图片路径
                    var ret = driver.GetImagePath();
                    if (ret.Success)
                    {

                        var lists = JsonConvert.DeserializeObject<List<ImagesModle>>(ret.Message);

                        //Step2：上传图片、视频
                        for (int i = 0; i < lists.Count; i++)
                        {
                            //上传3天以上的图片
                            if ((DateTime.Now - Convert.ToDateTime(lists[i].Time)).TotalDays > 3) {
                                
                                var res = evtdriver.UploadSystemFileV2(
                                    new ParamValue("ParamStr", JsonConvert.SerializeObject(lists[i])));
                                if (res.Success)
                                {

                                    //context.Log.LogInfo($"成功上传图像：{JsonConvert.SerializeObject(lists[i])}, 系统并自动删除");
                                    driver.DelImagePath(new ParamValue("PathMsg", JsonConvert.SerializeObject(lists[i])));
                                }
                                else
                                {
                                    var modle = JsonConvert.DeserializeObject<ImagesModle>(JsonConvert.SerializeObject(lists[i]));
                                    if (!File.Exists(modle.Path))
                                    {
                                        //context.Log.LogInfo($"文件路径不存在，系统进行删除：{modle.Path}");
                                        driver.DelImagePath(new ParamValue("PathMsg", JsonConvert.SerializeObject(lists[i])));
                                    }

                                }
                            }
                            
                        }
                    }
                }
                catch (Exception ex)
                {

                    ErrHandle.ReportWarn(ex);
                }

                return new ProcessResult(context.CurrentProcIndex + 1);

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("NewLandVisionQR", "新大陆读二维码")]
        [Param("NlTcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("TryTimes", DataType.String, "3", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult NewLandVisionQR(IProcedureContext context) {

            try {

                var driver = Driver(context.CurrentProc.Param("NlTcpClient")) as TcpClientDriver;
                var failtimes = int.Parse(context.CurrentProc.Param("TryTimes"));

                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                if (failProcessIndex < 0) {
                    failProcessIndex = context.CurrentProcIndex;
                }

                //清除历史消息
                driver.TcpClientCleMsg();

                //读取二维码
                do {

                    var temp = driver.TcpClientGetMsg().Message;
                    if (!string.IsNullOrEmpty(temp)) {

                        var msgs = JsonConvert.DeserializeObject<List<string>>(temp);
                        for (int j = 0; j < msgs.Count; j++) {

                            if (msgs[j].Length > 8 && msgs[j].Contains("EVT")) {

                                //MessageBox.Show($"读取到二维码:{msgs[j]}");
                                context.KeyMateriaSn = msgs[j];
                                driver.TcpClientDelMsg(new ParamValue("Msg", msgs[j]));
                                //UtilsTools.AddKeymateria(context.KeyMateriaSn);

                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }
                        }
                    }

                    UtilsTools.Delay(100);
                }
                while (failtimes-- > 0);


                //ErrHandle.SendWarnMsg($"视觉未读到第{context.StationInfo.MatriaIndex}块二维码，系统进行匹配失败流程，重新对下一块进行：读码、引导", context.BasicConfig.Station);

                return new ProcessResult(failProcessIndex);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("MonitorHardDisk", "监控内存容量")]
        [Param("HardDisk", DataType.String, "E")]
        [Param("Capacity", DataType.String, "15")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult MonitorHardDisk(IProcedureContext context) {

            try {

                long freeSpace = new long();
                var str_HardDiskName = $"{context.CurrentProc.Param("HardDisk")}:\\";
                var capacity = int.Parse(context.CurrentProc.Param("Capacity"));
                System.IO.DriveInfo[] drives = System.IO.DriveInfo.GetDrives();

                foreach (System.IO.DriveInfo drive in drives) {
                    if (drive.Name == str_HardDiskName) {
                        freeSpace = drive.TotalFreeSpace / (1024 * 1024 * 1024);
                    }
                }

                if (freeSpace < capacity) {

                    var alarm = new AlarmFrom(AlarmType.InsufficientHardDiskCapacity,
                        context.BasicConfig.Station, 
                        $"{context.CurrentProc.Param("HardDisk")}容量不足，仅剩：{freeSpace}G,请立即处理，否则可能导致作业中途异常卡死停机");
                    alarm.ShowDialog();
                }

                return new ProcessResult(context.CurrentProcIndex + 1);

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("LoadEsop", "加载ESOP")]
        [Param("UseDefaultProduct", DataType.String, "0")]
        [Param("ProductCode", DataType.String, "10.90.90.00000039L")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult LoadEsop(IProcedureContext context) {

            try {

                if (loadesop++ % 1000 == 0) {

                    try
                    {

                        var type = int.Parse(context.CurrentProc.Param("UseDefaultProduct"));
                        var productcode = context.CurrentProc.Param("ProductCode");
                        var hzevtRequest = new HzEvtHelps();
                        var esopmodle = new EsopModle();
                        var tools = new UtilsTools();

                        if (type == 1 && !string.IsNullOrEmpty(context.StationInfo.ProductCode))
                        {

                            productcode = new ParamValue("Code", context.StationInfo.ProductCode);
                        }

                        var req = hzevtRequest.GetMainProductByCodeV2(productcode, context.BasicConfig.Station);
                        var reqobj = JsonConvert.DeserializeObject<ResultModel>(req);
                        if (reqobj.state == 1)
                        {
                            var products = JsonConvert.DeserializeObject<List<Product>>(reqobj.obj.ToString());
                            if (products.Count > 0)
                            {

                                var a = hzevtRequest.GetSopPngByWorkproduceV2(products[0].CODE, context.BasicConfig.Station, "");
                                var resa = JsonConvert.DeserializeObject<ResultModel>(a);
                                if (resa.state == 1)
                                {
                                    esopmodle.EsopPath = tools.DownloadImage(resa.msg);
                                    loadesop = 1;
                                }

                            }
                        }
                    }
                    catch (Exception)
                    {


                    }
                }

                return new ProcessResult(context.CurrentProcIndex + 1);

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                //ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("SsanCodeV2", "产品扫码")]
        [Param("Message", DataType.String, "xwwww")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult SsanCodeV2(IProcedureContext context)
        {
            try
            {

                WriteCodeFrom from = new WriteCodeFrom(context.CurrentProc.Param("Message"));
                from.ShowDialog();

                return new ProcessResult(context.CurrentProcIndex + 1);

            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("SsanCode", "产品扫码")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult SsanCode(IProcedureContext context) {
            try {

                WriteCodeFrom from = new WriteCodeFrom();
                from.ShowDialog();
                if (!string.IsNullOrEmpty(from.ProductSN) && from.ProductSN.Length >=39) {

                    context.StationInfo.WaitWriteSN = from.ProductSN;
                    context.Log.LogInfo("扫码成功：" + from.ProductSN);

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                return new ProcessResult(context.CurrentProcIndex);

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("SyncScanSN", "产品扫码写入系统")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult SyncScanSN(IProcedureContext context) {
            try {

                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                var Ui = new ProductInfoModel();

                if (!string.IsNullOrEmpty(context.StationInfo.WaitWriteSN)) {

                    context.StationInfo.ProductSn = context.StationInfo.WaitWriteSN;
                    context.StationInfo.WaitWriteSN = "";
                    Ui.Sn = context.StationInfo.ProductSn;
                    Ui.Type = context.StationInfo.ProductSn.Substring(9, 18); 
                    context.StationInfo.ProductCode = context.StationInfo.ProductSn.Substring(18, 9);

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                return new ProcessResult(failProcessIndex);
            } 
            catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("RecordFixtureToolsSn", "记录治工具SN")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult RecordFixtureToolsSn(IProcedureContext context) {
            try {

                var tools = new UtilsTools();
                var database = tools.GetDatabaseDriver();
                var evtdriver = new EvtDriver();

                if (!string.IsNullOrEmpty(context.KeyMateriaSn) &&
                    context.StationInfo.FixtureToolsSn != context.KeyMateriaSn) {

                    context.StationInfo.FixtureToolsSn = context.KeyMateriaSn;

                    //Record to DataBase
                    var ret = database.UpdateFixtureToolsData(
                        new ParamValue("FixtureToolsSn", context.StationInfo.FixtureToolsSn),
                        new ParamValue("Counts", 1)
                        );

                    evtdriver.AddFixtureUseTimes( new ParamValue("FixtureToolsSn", context.StationInfo.FixtureToolsSn));
                    if (ret.Success) {

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("AddKeyMateriasSn", "添加关键件SN")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult AddKeyMateriasSn(IProcedureContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.KeyMateriaSn)) {

                    UtilsTools.AddKeymateria(context.KeyMateriaSn);
                }
                
                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("AutoRecordFixtureToolsSn", "记录治工具SN")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult AutoRecordFixtureToolsSn(IProcedureContext context)
        {
            try
            {

                var tools = new UtilsTools();
                var database = tools.GetDatabaseDriver();
                var evtdriver = new EvtDriver();

                FixtureTools.Clear();

                var res = database.GetKeyTools(new ParamValue("ToolsCode", "All"));
                if (res.Success)
                {

                    var lists = JsonConvert.DeserializeObject<List<string>>(res.Message);
                    for (int i = 0; i < lists.Count; i++)
                    {

                        FixtureTools.Add(JsonConvert.DeserializeObject<KeyToolsModle>(lists[i]));
                    }
                }

                if (FixtureTools.Count > 0)
                {

                    for (int i = 0; i < FixtureTools.Count; i++) {

                        var modle = FixtureTools[i];

                        modle.KeyToolsUseTimes++;
                        modle.LastUseTime = DateTime.Now;

                        //Record to DataBase
                        database.RecordKeyTools(
                           new ParamValue("ToolsCode", modle.KeyToolsCode),
                           new ParamValue("ToolsInfo", JsonConvert.SerializeObject(modle)));

                        //上传数字化车间
                        evtdriver.AddFixtureUseTimesV1(
                            new ParamValue("FixtureToolsSn", modle.KeyToolsCode),
                            new ParamValue("Counts", modle.OneProductUseTimes)
                            );

                        //刷新页面
                        var mainCore = new MainCore();
                        var hook = mainCore.CallBack("UpdateKeyToolsManager");
                        if (hook != null)
                        {
                            hook.call(JsonConvert.SerializeObject(modle));
                        }
                    }

                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("CheckFixtureTools", "校验关键件寿命")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult CheckFixtureTools(IProcedureContext context)
        {
            try
            {
                var tools = new UtilsTools();
                var database = tools.GetDatabaseDriver();
                var evtdriver = new EvtDriver();

                FixtureTools.Clear();

                var res = database.GetKeyTools(new ParamValue("ToolsCode", "All"));
                if (res.Success)
                {

                    var lists = JsonConvert.DeserializeObject<List<string>>(res.Message);
                    for (int i = 0; i < lists.Count; i++)
                    {

                        FixtureTools.Add(JsonConvert.DeserializeObject<KeyToolsModle>(lists[i]));
                    }
                }

                for (int i = 0; i < FixtureTools.Count; i++) {

                    res = evtdriver.CheckFixtureUseTime(new ParamValue("Code", FixtureTools[i].KeyToolsCode));
                    if (!res.Success) {

                        MessageBox.Show($"治工具：{FixtureTools[i].KeyToolsCode}\n\r在数字化车间寿命已经达到上限，" +
                            $"请检查或者联系治工具维护、数字化车间人员");
                    }
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("SendVisionTcpMsg", "发送视觉")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("Msg", DataType.String, "SN+", Description = "引导命令")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult SendVisionTcpMsg(IProcedureContext context)
        {

            try
            {

                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                var temp = context.CurrentProc.Param("Msg").Value;
                var guidemsgs = $"{temp}{context.StationInfo.ProductSn}";

                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);

                //Step1:发送
                driver.TcpClientCleMsg();
                var Msg = new ParamValue("Msg", guidemsgs);
                var ret = driver.TcpClienSendMsg(Msg);
                if (!ret.Success)
                {

                    ErrHandle.SendWarnMsg($"引导视觉命令发送失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                    context.Result = ProcessStatus.NoFound;

                    return new ProcessResult(context.CurrentProcIndex);
                }

                UtilsTools.Delay(2000);

                var tempmsg = driver.TcpClientGetMsg();
                if (tempmsg.Success)
                {

                    var msgs = JsonConvert.DeserializeObject<List<string>>(tempmsg.Message);
                    for (int j = 0; j < msgs.Count; j++)
                    {


                        if (msgs[j].Contains("NG"))
                        {

                            //删除信息
                            driver.TcpClientDelMsg(new ParamValue("Msg", msgs[j]));

                            //失败流程有走失败流程
                            if (failProcessIndex > 0)
                            {

                                //ErrHandle.SendWarnMsg($"视觉引导未找到{context.StationInfo.MatriaIndex}块，匹配失败流程会继续下一块进行：重新检测、引导", context.BasicConfig.Station);
                                context.Result = ProcessStatus.NoFound;

                                return new ProcessResult(failProcessIndex);
                            }

                            //没有失败流程走报警处理
                            AlarmFrom alarm = new AlarmFrom(AlarmType.Visual_Match_NG,
                                context.BasicConfig.Station,
                                "视觉接收SN异常");
                            alarm.ShowDialog();

                        }

                        if (msgs[j].Contains("OK")) {
                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }

                    }
                }
                else
                {
                    var from = new CountdownFrom(5, $"视觉未正确响应,重新尝试中...");
                    from.ShowDialog();
                }

                return new ProcessResult(context.CurrentProcIndex);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("MoveImageWithSN", "转移Temp文件夹的的图片")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult MoveImageWithSN(IProcedureContext context)
        {

            try
            {

                try
                {
                    var evtdriver = new EvtDriver();
                    var tools = new UtilsTools();
                    var result = (context.Result == ProcessStatus.NG) ? "NG" : "OK";
                    UtilsTools.SaveImage(result, context.StationInfo.ProductSn);
                }
                catch (Exception ex)
                {

                    ErrHandle.ReportWarn(ex);
                }

                return new ProcessResult(context.CurrentProcIndex + 1);

            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("UploadImageFiles", "上传图片视频文档")]
        [Param("RootPath", DataType.String, "", Description = "根目录路径")]
        [Param("BatchSize", DataType.Int32, "50", Description = "每次轮询上传数量")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]

        public IProcessResult UploadImageFiles(IProcedureContext context)
        {
            try
            {
                string rootPath = context.CurrentProc.Param("RootPath").Val<string>();
                int batchSize = context.CurrentProc.Param("BatchSize").Val<int>();
                if (batchSize <= 0) batchSize = 10;

                if (string.IsNullOrEmpty(rootPath) || !Directory.Exists(rootPath))
                {
                    context.Log.LogError($"根目录不存在: {rootPath}");
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                var evtdriver = new EvtDriver();
                var filesToUpload = new List<ImagesModle>();

                // 局部递归函数
                void ScanDirectory(string currentPath)
                {
                    try
                    {
                        foreach (var file in Directory.GetFiles(currentPath))
                        {
                            string ext = Path.GetExtension(file).ToLower();
                            if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".bmp" ||
                                ext == ".mp4" || ext == ".avi" || ext == ".mov" || ext == ".txt")
                            {

                                string fileName = Path.GetFileName(file);
                                string sn = null;

                                // 情况1：从文件名中提取SN（格式：V1.0-EVT-xxx_时间戳）
                                var match = Regex.Match(fileName, @"(V\d+\.\d+-EVT-\d+)(?=_)");
                                if (match.Success)
                                {
                                    sn = match.Groups[1].Value;
                                }
                                else
                                {
                                    // 情况2：从路径中提取SN（SN作为文件夹名）
                                    var dirs = file.Split(Path.DirectorySeparatorChar);
                                    foreach (var dir in dirs)
                                    {
                                        match = Regex.Match(dir, @"(V\d+\.\d+-EVT-\d+)");
                                        if (match.Success)
                                        {
                                            sn = match.Groups[1].Value;
                                            break;
                                        }
                                    }
                                }

                                if (!string.IsNullOrEmpty(sn))
                                {
                                    DateTime time = File.GetLastWriteTime(file);
                                    if ((DateTime.Now - time) < new TimeSpan(1,0,0))
                                    {
                                        continue;
                                    }
                                    int type = ext == ".mp4" || ext == ".avi" || ext == ".mov" ? 1 : (ext == ".txt" ? 2 : 0);
                                    filesToUpload.Add(new ImagesModle
                                    {
                                        Path = file,
                                        ProductSn = sn,
                                        Code = sn.Substring(18,9),
                                        Station =context.StationInfo.Station,
                                        Time = File.GetLastWriteTime(file).ToString("yyyy-MM-dd HH:mm:ss"),
                                        Type = type
                                    });
                                }
                            }
                        }

                        foreach (var dir in Directory.GetDirectories(currentPath))
                        {
                            ScanDirectory(dir);
                        }
                    }
                    catch (Exception ex)
                    {
                        context.Log.LogError($"扫描失败: {currentPath}, {ex.Message}");
                    }
                }

                // 开始扫描
                ScanDirectory(rootPath);

                if (filesToUpload.Count == 0)
                {
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                // 只取一批文件上传
                var batch = filesToUpload.Take(batchSize).ToList();
                context.Log.LogInfo($"本次轮询找到 {filesToUpload.Count} 个文件，将上传 {batch.Count} 个");

                int successCount = 0;
                foreach (var file in batch)
                {
                    try
                    {
                        if (!File.Exists(file.Path)) continue;

                        var res = evtdriver.UploadSystemFileV2(new ParamValue("ParamStr", JsonConvert.SerializeObject(file)));
                        if (res.Success)
                        {
                            successCount++;
                            File.Delete(file.Path);
                            context.Log.LogInfo($"上传成功并删除: {file.Path}");
                        }
                        else
                        {
                            context.Log.LogError($"上传失败: {file.Path}, {res.Message}");
                        }
                        Thread.Sleep(1000);
                    }
                    catch (Exception ex)
                    {
                        context.Log.LogError($"上传异常: {file.Path}, {ex.Message}");
                    }
                }

                context.Log.LogInfo($"本次上传完成: 成功={successCount}, 失败={batch.Count - successCount}");


                return new ProcessResult(context.CurrentProcIndex + 1);

            }
            catch (Exception ex)
            {
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);
                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("UploadImageFilesWithOutSNForQMSAsync", "上传图片视频文档")]
        [Param("RootPath", DataType.String, "", Description = "根目录路径")]
        [Param("BatchSize", DataType.Int32, "50", Description = "每次轮询上传数量")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]

        public IProcessResult UploadImageFilesWithOutSNForQMSAsync(IProcedureContext context)
        {
            try
            {
                string rootPath = context.CurrentProc.Param("RootPath").Val<string>();
                int batchSize = context.CurrentProc.Param("BatchSize").Val<int>();
                if (batchSize <= 0) batchSize = 10;

                if (string.IsNullOrEmpty(rootPath) || !Directory.Exists(rootPath))
                {
                    context.Log.LogError($"根目录不存在: {rootPath}");
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                var evtdriver = new EvtDriver();
                var mes = new MesDriver();
                var mom = new MomDriver();
                var filesToUpload = new List<ImagesModleOutFacSn>();

                // 局部递归函数
                void ScanDirectory(string currentPath)
                {
                    try
                    {
                        foreach (var file in Directory.GetFiles(currentPath))
                        {
                            string ext = Path.GetExtension(file).ToLower();
                            if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".bmp" ||
                                ext == ".mp4" || ext == ".avi" || ext == ".mov" || ext == ".txt")
                            {

                                string fileName = Path.GetFileName(file);
                                string sn = null;

                                // 情况1：从文件名中提取SN（格式：V1.0-EVT-xxx_时间戳）
                                var match = Regex.Match(fileName, @"(V\d+\.\d+-EVT-\d+)(?=_)");
                                if (match.Success)
                                {
                                    sn = match.Groups[1].Value;
                                }
                                else
                                {
                                    // 情况2：从路径中提取SN（SN作为文件夹名）
                                    var dirs = file.Split(Path.DirectorySeparatorChar);
                                    foreach (var dir in dirs)
                                    {
                                        match = Regex.Match(dir, @"(V\d+\.\d+-EVT-\d+)");
                                        if (match.Success)
                                        {
                                            sn = match.Groups[1].Value;
                                            break;
                                        }
                                    }
                                }

                                if (!string.IsNullOrEmpty(sn))
                                {
                                    DateTime time = File.GetLastWriteTime(file);
                                    if ((DateTime.Now - time) < new TimeSpan(2, 0, 0))
                                    {
                                        continue;
                                    }
                                    int type = ext == ".mp4" || ext == ".avi" || ext == ".mov" ? 1 : (ext == ".txt" ? 2 : 0);
                                    if (context.StationInfo.UseNewMes)
                                    {
                                        var bindInfo = mom.GetProOutBindInfo(
                                               new ParamValue("DataAuth", "1001"),
                                               new ParamValue("ProSn", sn),
                                               new ParamValue("OutSn", " ")); // 如果只查产品SN，出厂条码传空

                                        // 解析绑定记录结果
                                        var bindResponse = JsonConvert.DeserializeObject<MomResponsecs<ProOutBindData>>(bindInfo.Message);
                                        if (bindResponse == null
                                            && !bindResponse.IsSuccess)
                                        {
                                            context.Message = $"Mes 出厂条码查询失败：{bindResponse.Msg}";
                                            continue;
                                        }

                                        if (bindResponse.IsSuccess && bindResponse.Data != null)
                                        {

                                            var snList = bindResponse.Data.SnList.OrderByDescending(a => a.BingTime).ToList();

                                            if (snList != null && snList.Count > 0)
                                            {
                                                // 获取第一个绑定项
                                                var firstItem = snList[0];
                                                string realseSn = firstItem.OutSn;
                                                filesToUpload.Add(new ImagesModleOutFacSn
                                                {
                                                    Path = file,
                                                    ProductSn = sn,
                                                    OutFacSn = realseSn,
                                                    Code = sn.Substring(18, 9),
                                                    Station = context.StationInfo.Station,
                                                    Time = File.GetLastWriteTime(file).ToString("yyyy-MM-dd HH:mm:ss"),
                                                    Type = type
                                                });
                                            }
                                        }
                                        else
                                        {
                                            var realseSnRes = mes.EVT_GET_REALSE_SN(new ParamValue("sn", sn));
                                            if (realseSnRes.Success
                                                && realseSnRes.Message.Contains("OK"))
                                            {
                                                string realseSn = realseSnRes.Message.Split(':')[1];
                                                filesToUpload.Add(new ImagesModleOutFacSn
                                                {
                                                    Path = file,
                                                    ProductSn = sn,
                                                    OutFacSn = realseSn,
                                                    Code = sn.Substring(18, 9),
                                                    Station = context.StationInfo.Station,
                                                    Time = File.GetLastWriteTime(file).ToString("yyyy-MM-dd HH:mm:ss"),
                                                    Type = type
                                                });
                                            }
                                        }

                                    }
                                }

                            }

                            //foreach (var dir in Directory.GetDirectories(currentPath))
                            //{
                            //    ScanDirectory(dir);
                            //}
                        }

                        // 再递归处理子目录（移到外面）
                        foreach (var dir in Directory.GetDirectories(currentPath))
                        {
                            ScanDirectory(dir);
                        }
                    }
                    catch (Exception ex)
                    {
                        context.Log.LogError($"扫描失败: {currentPath}, {ex.Message}");
                    }
                }

                // 开始扫描
                ScanDirectory(rootPath);

                if (filesToUpload.Count == 0)
                {
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                // 只取一批文件上传
                //var batch = filesToUpload.Take(batchSize).ToList();
                var rng = new Random();
                int total = filesToUpload.Count;
                int need = Math.Min(batchSize, total);
                var indices = new HashSet<int>();
                while (indices.Count < need)
                {
                    indices.Add(rng.Next(total));
                }
                var batch = indices.Select(i => filesToUpload[i]).ToList();
                context.Log.LogInfo($"本次轮询找到 {filesToUpload.Count} 个文件，将上传 {batch.Count} 个");

                int successCount = 0;
                foreach (var file in batch)
                {
                    try
                    {
                        if (!File.Exists(file.Path)) continue;
                        var res = evtdriver.UploadSystemFileV2ForQMS2Async(new ParamValue("ParamStr", JsonConvert.SerializeObject(file)));
                        if (res.Success)
                        {
                            successCount++;
                            //File.Delete(file.Path);
                            //context.Log.LogInfo($"上传成功并删除: {file.Path}");
                        }
                        else
                        {
                            //context.Log.LogInfo($"上传失败: {file.Path}, {res.Message}");
                        }
                        Thread.Sleep(1000);

                    }
                    catch (Exception ex)
                    {
                        context.Log.LogError($"上传异常: {file.Path}, {ex.Message}");
                    }
                }
                context.Log.LogInfo($"本次上传完成: 成功={successCount}, 失败={batch.Count - successCount}");

                return new ProcessResult(context.CurrentProcIndex + 1);

            }
            catch (Exception ex)
            {
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);
                return new ProcessResult(errorProcessIndex);
            }
        }

       
        [ProcessHandler("DeleteEmptyFolders", "删除空文件夹")]
        [Param("RootPath", DataType.String, "", Description = "根目录路径")]
        [Param("DaysTokeep", DataType.Int32, "7", Description = "保留天数")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]

        public IProcessResult DeleteEmptyFolders(IProcedureContext context)
        {
            try
            {
                string rootPath = context.CurrentProc.Param("RootPath").Val<string>();
                int daysTokeep = context.CurrentProc.Param("DaysTokeep").Val<int>();
                if (daysTokeep <= 0) daysTokeep = 7;

                if (string.IsNullOrEmpty(rootPath) || !Directory.Exists(rootPath))
                {
                    context.Log.LogError($"根目录不存在: {rootPath}");
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                // 只删除超过7天的空文件夹
                foreach (var dir in Directory.GetDirectories(rootPath, "*", SearchOption.AllDirectories))
                {
                    var dirInfo = new DirectoryInfo(dir);
                    if (dirInfo.CreationTime < DateTime.Now.AddDays(-daysTokeep) &&
                        !Directory.EnumerateFileSystemEntries(dir).Any())
                    {
                        context.Log.LogInfo($"删除目录: {dir}");
                        Directory.Delete(dir);
                    }
                }


                return new ProcessResult(context.CurrentProcIndex + 1);

            }
            catch (Exception ex)
            {
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);
                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("TEST1", "删除空文件夹")]
        [Param("RootPath", DataType.String, "", Description = "根目录路径")]
        [Param("DaysTokeep", DataType.Int32, "7", Description = "保留天数")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]

        public IProcessResult TEST1(IProcedureContext context)
        {
            try
            {

                context.StationInfo.ProductSn = "222";
                return new ProcessResult(context.CurrentProcIndex + 1);

            }
            catch (Exception ex)
            {
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);
                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("TEST2", "删除空文件夹")]
        [Param("RootPath", DataType.String, "", Description = "根目录路径")]
        [Param("DaysTokeep", DataType.Int32, "7", Description = "保留天数")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]

        public IProcessResult TEST2(IProcedureContext context)
        {
            try
            {

                context.StationInfo.ProductSn= "111";
                return new ProcessResult(context.CurrentProcIndex + 1);

            }
            catch (Exception ex)
            {
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);
                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("JudgeSpotCheck", "判断是否为点检")]
        [Param("Station", DataType.String, "JASS04-01A")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult JudgeSpotCheck(IProcedureContext context)
        {

            try
            {

                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                var mes = new MesDriver();
                var mom = new MomDriver();

                if (context.StationInfo.MesCheckIn)
                {

                    //判断是否是点检产品
                    context.StationInfo.SpotCheck = false;

                    string WorkCenter = context.CurrentProc.Param("Station");
                    if (context.StationInfo.UseDefaultStation)
                    {
                        WorkCenter = context.BasicConfig.Station;
                    }

                    var evtdriver = new EvtDriver();
                    var evtret = evtdriver.CheckWorkcenterSN(
                        new ParamValue("Sn", context.StationInfo.WaitWriteSN),
                        new ParamValue("Station", WorkCenter));
                    if (evtret.Success)
                    {

                        context.StationInfo.SpotCheck = true;
                        MessageBox.Show("点检产品！");

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }

                    if (int.Parse(context.RFID.CheckType) == 1)
                    {

                        //var from = new CountdownFrom(15, $"点检载板，直接放行");
                        //from.ShowDialog();
                        //return new ProcessResult(failProcessIndex);
                        context.StationInfo.SpotCheck = true;
                        MessageBox.Show("点检产品！");

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }

                    return new ProcessResult(context.CurrentProcIndex + 1);

                }
                else
                {

                    //提示MES被屏蔽确认
                    context.CurrentProc.Result = ProcessStatus.Error;
                    context.Message = $"MES校验被屏蔽确认,请确认";
                    //MessageBox.Show(context.Message);

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

             

            }
            catch (Exception ex)
            {

                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);
                MessageBox.Show(ex.Message);

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("VerificationBlacklist", "校验黑名单")]
        [Param("Process", DataType.String, "标签打印1(出厂)测试")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult VerificationBlacklist(IProcedureContext context)
        {

            try
            {
                string process = context.CurrentProc.Param("Process").Val<string>();

                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                var mes = new MesDriver();

                if (context.StationInfo.MesCheckIn)
                {

                    if (context.StationInfo.SpotCheck)
                    {

                        context.StationInfo.SpotCheck = true;
                        MessageBox.Show("点检产品！");

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                    // 调用黑名单查询方法
                    var blacklistResult = mes.GetBlacklist(
                        new ParamValue("process", process),
                        new ParamValue("sn", context.StationInfo.WaitWriteSN)
                    );

                    if (blacklistResult.Success)
                    {
                        // 解析黑名单数据
                        var response = JsonConvert.DeserializeObject<ModResponseResult>(
                            blacklistResult.Message
                        );

                        if (response?.Success == true && response.Data != null)
                        {
                            // 检查是否在黑名单中且被禁止测试
                            if (response.Data.DisableTest
                                || response.Data.DisableMes)
                            {
                                context.Log.LogInfo(
                                    $"产品 {context.StationInfo.WaitWriteSN} 在测试黑名单中，禁止测试。" +
                                    $"原因：{response.Data.Note}"
                                );
                                MessageBox.Show(
                                $"产品 {context.StationInfo.WaitWriteSN} 在测试黑名单中，禁止测试。" +
                                $"原因：{response.Data.Note}"
                                ,"警告");

                                return new ProcessResult(failProcessIndex);
                            }
                        }
                    }else 
                    {
                        MessageBox.Show($"校验黑名单接口调取失败，{blacklistResult.Message}");
                    }

                    return new ProcessResult(context.CurrentProcIndex + 1);

                }
                else
                {

                    //提示MES被屏蔽确认
                    context.CurrentProc.Result = ProcessStatus.Error;
                    context.Message = $"MES校验被屏蔽确认,请确认";
                    MessageBox.Show(context.Message);

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }



            }
            catch (Exception ex)
            {

                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);
                MessageBox.Show(ex.Message);

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                return new ProcessResult(errorProcessIndex);
            }
        }

    }
}
