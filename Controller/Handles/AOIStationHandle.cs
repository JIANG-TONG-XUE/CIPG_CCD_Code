using EvtApp.Controller.Drivers;
using EvtApp.Execption;
using EvtApp.modle.Common;
using EvtApp.modle.IOModle;
using EvtApp.modle.Vision;
using EvtApp.Tools;
using EvtApp.Ui.Common;
using EvtApp.UI.Process;
using hzevt.Public.Model.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Handles {

    [Bean(Type = typeof(IProcessController), Name = nameof(AOIStationHandle))]
    [StationType(StationType.AOI)]
    [ProcessController("AOIStationHandle", "AOI检测工站")]
    public class AOIStationHandle : BaseDriverManager, IProcessController {

        [ProcessHandler("AOISpotCheck", "AOI点检")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult AOISpotCheck(IProcedureContext context) {
            
            try {

                var tools = new UtilsTools();
                var database = tools.GetDatabaseDriver();
                var failProcess = context.CurrentProc.Param("ErrorProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);

                if (context.StationInfo.SpotCheck) {

                    //记录点检数据
                    database.RecordSpotCheck(
                        new ParamValue("ProductName", context.StationInfo.ProductName),
                        new ParamValue("CheckName", "AOISoptCheck"),
                        new ParamValue("CheckResult", "OK"));
                    context.StationInfo.BackUpConfig = true;

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                var spotcheckresult = database.GetSpotCheck(
                    new ParamValue("ProductName", context.StationInfo.ProductName),
                    new ParamValue("CheckName", "AOISoptCheck"));
                if (spotcheckresult.Success) {

                    double minutes = 10000000000000;
                    var time = DateTime.Now;

                    List<SpotCheckModle> spotchecks = JsonConvert.DeserializeObject<List<SpotCheckModle>>(spotcheckresult.Message);
                    for (int i = 0; i < spotchecks.Count; i++) {

                        var temp = (DateTime.Now - spotchecks[i].CheckTime).TotalMinutes;
                        if (temp < minutes) {
                            minutes = temp;
                            time = spotchecks[i].CheckTime;
                        }
                    }

                    if (minutes >= 720) {

                        var tool = new UtilsTools();
                        tool.SetAlarm(false, false, true, true);
                        MessageBox.Show($"友情提示已经12小时没有点检过了，系统不久后将停止作业");
                        tool.SetAlarm(true, false, false, false);
                    }

                    if (minutes < 780) {

                        context.Log.LogInfo($"最近有点检时间：{time},至今：{minutes / 60}H 记录，无需点检");
                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }

                } else {

                    MessageBox.Show($"查询点检记录失败：{spotcheckresult.Message}");
                }

                MessageBox.Show("超时未点检！！！确认进行载板放行");

                return new ProcessResult(failProcessIndex);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                Thread.Sleep(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("AOILowerReflux", "AOI下层回流")]
        [Param("ExposureTime", DataType.String, "10000")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult AOILowerReflux(IProcedureContext context) {
            try {

                var Input = new AOIInput();
                var Output = new AOIOutput();
                var evtdriver = new EvtDriver();
                var FlagNextUpRequre = false;
                var exposuretime = int.Parse(context.CurrentProc.Param("ExposureTime"));

                //下层无载板
                if (!Input.LowerWorkSensor)
                {
                    Output.LowerCatchStopUP = false;
                    //上游下层允许进料
                    Output.LastStationLowCanIn = true;
                    //下游下层进料完成
                    Output.NextStationLowRelseeFin = false;                  
                }

                //下层到位
                if (Input.LowerWorkSensor)
                {
                    //上游下层允许进料
                    Output.LastStationLowCanIn = false;
                    //下游下层进料完成
                    Output.NextStationLowRelseeFin = true;
                    //下层请求出料
                    Output.LowerRequestRelease = true;

                    //判断上站下层是否要料
                    var ret = evtdriver.GetEquipmentInstance(new ParamValue("station", context.BasicConfig.LastStion));
                    if (ret.Success)
                    {

                        var equipMentInstantInfo = JsonConvert.DeserializeObject<EquipMentInstantInfo>(ret.Message);
                        if (equipMentInstantInfo!=null)
                        {
                            if (equipMentInstantInfo.produceInfo != null)
                            {

                                FlagNextUpRequre = Convert.ToBoolean(equipMentInstantInfo.equipmentInfo.DemandStatus2);
                            }
                        }
                       
                    }

                    if (FlagNextUpRequre || Input.LowerNextAsk)
                    {
                        Output.LowerCatchStopUP = true;
                        DateTime begintime = DateTime.Now;

                        do
                        {
                            if ((DateTime.Now-begintime).TotalMilliseconds > exposuretime)
                            {
                                //提示拍照异常和处理手段
                                //ErrHandle.SendWarnMsg($"下层放板：下层离开位光电感应超时", context.BasicConfig.Station);
                                Output.LowerCatchStopUP = false;
                                //跳转异常
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }
                            else
                            {
                                Thread.Sleep(100);
                            }    
                        } while (!Input.LowerReleaseSensor);

                        Output.LowerCatchStopUP = false;

                        do
                        {
                            if ((DateTime.Now - begintime).TotalMilliseconds > exposuretime)
                            {
                                //提示拍照异常和处理手段
                                //ErrHandle.SendWarnMsg($"下层放板：上站下层进料完成信号超时", context.BasicConfig.Station);
                                //跳转异常
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }
                            else
                            {
                                Thread.Sleep(100);
                            }
                        } while (!Input.LowerLastReleaseFin);
                    }
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                Thread.Sleep(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("AOIUpProduct", "AOI顶升")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult AOIUpProduct(IProcedureContext context) {
            try {

                var Input = new AOIInput();
                var Output = new AOIOutput();

                var start = DateTime.Now;
                do {

                    Output.WorkUp = true;
                    Output.WorkDown = false;

                    if (Input.WorkJackUPSensor) {
                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }

                    if ((DateTime.Now - start).TotalSeconds > 15) {

                        Output.WorkUp = false;
                        Output.WorkDown = true;

                        AlarmFrom alarm = new AlarmFrom(
                            AlarmType.SingnalTimeOut,
                            context.StationInfo.Station,
                            "顶升异常请检查后解锁重新顶升");
                        alarm.ShowDialog();
                        break;
                    }
                } 
                while (true);

                return new ProcessResult(context.CurrentProcIndex);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                Thread.Sleep(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("AOICatchAsk", "AOI上层缓存位要料")]
        [Param("ExposureTime", DataType.String, "10000")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult AOICatchAsk(IProcedureContext context)
        {
            try
            {
                var Input = new AOIInput();
                var Output = new AOIOutput();
                var evtdriver = new EvtDriver();
                var equipMentInstantInfo = new EquipMentInstantInfo();
                var equipMentInstantInfos = new List<EquipMentInstantInfo>();
                var equipmentInfo = new EquipmentInfo();
                var userInfo = new UserInfo();
                var produceInfo = new ProduceInfo();

                equipmentInfo.WorkstatioName = context.BasicConfig.Station;
                equipmentInfo.DemandStatus1 = Convert.ToInt32(!Input.CacheInPlace);
                equipmentInfo.DemandStatus2 = Convert.ToInt32(!Input.LowerWorkSensor);

                userInfo.Account = context.StationInfo.Worker;
                equipMentInstantInfo.equipmentInfo = equipmentInfo;
                equipMentInstantInfo.UpdateTime = DateTime.Now;
                equipMentInstantInfo.produceInfo = produceInfo;
                equipMentInstantInfo.userInfo = userInfo;

                equipMentInstantInfos.Add(equipMentInstantInfo);

                
                evtdriver.SyncEquipMeInstantInfo(new ParamValue("einfo", JsonConvert.SerializeObject(equipMentInstantInfos)));

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                Thread.Sleep(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("AOIWaitProduct", "AOI等待产品到位")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult AOIWaitProduct(IProcedureContext context) {
            try {

                var Input = new AOIInput();
                var Output = new AOIOutput();

                Output.WorkUp = false;
                Output.WorkDown = true;
                Output.WorkCatchStopUP = false;

                ////上下层倍速链打开
                Output.TowerGreen = true;
                Output.UpChainMotor = true;
                Output.LowerChainMotor = true;

                //工作位有产品
                if (Input.WorkSensor) {

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                if (Input.CacheInPlace && !Input.WorkSensor) {

                    Output.CatchStopUP = true;
                    UtilsTools.Delay(1000);
                    Output.CatchStopUP = false;//缓存抬起防连扳

                    if (!Input.CacheInPlace) {
                        Output.CatchStopUP = false;//缓存抬起防连扳
                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                }

                return new ProcessResult(context.CurrentProcIndex);

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                Thread.Sleep(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("BoardRotate", "载板旋转")]
        [Param("Driver", DataType.String, "Gtn", Description = "硬件配置名称")]
        [Param("Speed", DataType.String, "100", Description = "速度")]
        [Param("PAngle", DataType.String, "5000", Description = "角度")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult BoardRotate(IProcedureContext context) {
            try {
                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);

                var DriverName = context.CurrentProc.Param("Driver");
                var driver = Driver(DriverName) as GtnDriver;
                if (driver!=null) {
                    driver.GtnMoveOneAix(
                        new ParamValue("Profile",1),
                        new ParamValue("Acc", 10),
                        new ParamValue("Dec", 10),
                        new ParamValue("V", int.Parse(context.CurrentProc.Param("Speed"))),
                        new ParamValue("P", int.Parse(context.CurrentProc.Param("PAngle"))),
                        new ParamValue("SmoothTime", 200),
                        new ParamValue("VelStart", 10)
                        );

                    var ret = driver.GetMoveOneAixDone(new ParamValue("Profile", 1));
                    if (!ret.Success)
                    {

                        ErrHandle.SendWarnMsg($"模组移动失败：{ret.Message}", context.BasicConfig.Station);

                        return new ProcessResult(failProcessIndex);
                    }
                } 
                else {

                    ErrHandle.SendWarnMsg($"BoardRotate获取驱动名称：{DriverName}未查询到，请确认配置",context.BasicConfig.Station);
                    return new ProcessResult(context.CurrentProcIndex);
                }
                Thread.Sleep(2000);
                return new ProcessResult(context.CurrentProcIndex +1 );
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                Thread.Sleep(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("AOIRelease", "AOI放行")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult AOIRelease(IProcedureContext context) {
            try {

                var Input = new AOIInput();
                var Output = new AOIOutput();
                var evtdriver = new EvtDriver();

                do
                {

                    Output.WorkUp = false;
                    Output.WorkDown = true;
                    Output.UpRequestRelease = true;

                    Thread.Sleep(100);
                } 
                while (!Input.LowerCanIn);

                Output.WorkCatchStopUP = true;
                Output.UpRequestRelease = false;

                do
                {
                    Thread.Sleep(100);
                } 
                while (!Input.UpNextReleaseFin);

                Output.WorkCatchStopUP = false;

                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                Thread.Sleep(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("NiVisionSend", "VBAI视觉检测")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("IsPass", DataType.String, "1", Description = "process Pass")]
        [Param("Msg", DataType.String, "1", Description = "next process if fail")]
        [Param("SuccessProcess", DataType.String, "next", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult NiVisionSend(IProcedureContext context) {
            try {

                var tools = new UtilsTools();
                var pass = int.Parse(context.CurrentProc.Param("IsPass"));
                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;

                driver.TcpClientCleMsg();

                if (pass == 0 || context.Result == ProcessStatus.Fail) {

                    var failProcess = context.CurrentProc.Param("FailProcess");
                    var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                    if (failProcessIndex < 0) {
                        failProcessIndex = context.CurrentProcIndex;
                    }

                    var successProcess = context.CurrentProc.Param("SuccessProcess");
                    var successProcessIndex = context.GetProcessIndexByName(successProcess.Value);
                    if (successProcessIndex < 0) {
                        successProcessIndex = context.CurrentProcIndex + 1;
                    }

                    //发送检测
                    var ret = driver.TcpClienSendMsg(
                        new ParamValue("Msg", 
                        $"{context.CurrentProc.Param("Msg")},")
                        );
                    if (!ret.Success) {

                        //通知
                        ErrHandle.SendWarnMsg($"发送视觉检测失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                        return new ProcessResult(context.CurrentProcIndex);
                    }

                    var start = DateTime.Now;
                    do {
                        //接受检测
                        var res = driver.TcpClientGetMsg();
                        if (res.Success) {
                            var msgs = JsonConvert.DeserializeObject<List<string>>(res.Message);
                            foreach (var str in msgs) {

                                context.Log.LogInfo($"接收到视觉检测结果：{str}");
                                var strs = str.Split(',');
                                if (strs.Length > 2) {
                                    context.StationInfo.OutSideProductSn = strs[2];
                                }

                                var CheckFilePath = Path.Combine(@"E:\Image", "Temp", $"{context.CurrentProc.Param("Msg")}A.jpg");
                                if (File.Exists(CheckFilePath)) {
                                    
                                    VisionCheckShowModel visionCheckShow = new VisionCheckShowModel(context.StationInfo.ProductSn, CheckFilePath);
                                    VisionCheckShowModel.VisionInfos.Add(visionCheckShow);

                                    //展示图片
                                    if (MainCore.MainPicture != null) {

                                        MainCore.MainPicture.Image?.Dispose();
                                        MainCore.MainPicture.Image = null;
                                        MainCore.MainPicture.Image = Image.FromFile(CheckFilePath);  // 替换为你的图片路径
                                        MainCore.MainPicture.SizeMode = PictureBoxSizeMode.Zoom;  // 设置图片显示模式为缩放以填充PictureBox
                                    }


                                    string date = DateTime.Now.ToString("yyyyMMdd");
                                    string FloderPath = Path.Combine(@"E:\Image", date, context.StationInfo.ProductSn);
                                    if (Directory.Exists(FloderPath) == false) {
                                        Directory.CreateDirectory(FloderPath);
                                    }

                                    string FilePath = Path.Combine(FloderPath,
                                        $"{context.CurrentProc.Param("Msg")}A.jpg");
                                    if (File.Exists(FilePath)) {
                                        File.Delete(FilePath);
                                    }

                                    File.Copy(
                                        CheckFilePath,
                                        FilePath,
                                        true
                                        );

                                    var database = tools.GetDatabaseDriver();
                                    var imagedata = new ImagesModle();
                                    imagedata.ProductSn = context.StationInfo.ProductSn;
                                    imagedata.Path = FilePath;
                                    imagedata.Code = context.StationInfo.ProductCode;
                                    imagedata.Station = context.BasicConfig.Station;
                                    imagedata.Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                    imagedata.Type = 2;

                                    database.InsertImagePath(new ParamValue("PathMsg", JsonConvert.SerializeObject(imagedata)));

                                }

                                var _Path = Path.Combine(@"E:\Image", "Temp1layout", $"{context.CurrentProc.Param("Msg")}.jpg"); ;
                                if (MainCore.MainPicture != null && File.Exists(_Path))
                                {

                                    MainCore.MainPicture.Image?.Dispose();
                                    MainCore.MainPicture.Image = null;
                                    MainCore.MainPicture.Image = Image.FromFile(_Path);  // 替换为你的图片路径
                                    MainCore.MainPicture.SizeMode = PictureBoxSizeMode.Zoom;  // 设置图片显示模式为缩放以填充PictureBox
                                }

                                if (str.Contains("OK")) {

                                    driver.TcpClientCleMsg();
                                    context.Result = ProcessStatus.Pass;
                                    tools.SetAlarm(true, false, false, false);

                                    return new ProcessResult(successProcessIndex);
                                }

                                if (str.Contains("NG")) {

                                    driver.TcpClientCleMsg();
                                    AlarmFrom Alarm = new AlarmFrom(AlarmType.Visual_Inspection_NG, context.StationInfo.Station);
                                    Alarm.ShowDialog();

                                    context.Result = ProcessStatus.Pass;

                                    MessageBoxButtons messButton = MessageBoxButtons.YesNo;
                                    DialogResult result = MessageBox.Show($"视觉检测NG，是否判定不良", "提示", messButton);
                                    if (result == DialogResult.Yes)
                                    {
                                        context.Result = ProcessStatus.NG;
                                        tools.SetAlarm(true, false, false, false);

                                        return new ProcessResult(context.CurrentProcIndex + 1);
                                    }
                                    else {
                                        
                                        result = MessageBox.Show($"视觉检测NG，是否人工判定OK", "提示", messButton);
                                        if (result == DialogResult.Yes)
                                        {
                                            tools.SetAlarm(true, false, false, false);

                                            return new ProcessResult(context.CurrentProcIndex + 1);
                                        }
                                    }

                                    return new ProcessResult(failProcessIndex);
                                }
                            }
                        }

                        UtilsTools.Delay(300);
                    }
                    while ((DateTime.Now - start).TotalSeconds < 10);

                    tools.SetAlarm(false,false,true,true);
                    ErrHandle.SendWarnMsg(
                        $"未收到视觉检测回复,请检查处理视觉软件是否正常开启", 
                        context.BasicConfig.Station);
                    var from1 = new CountdownFrom(5, "未收到有效的视觉检测结果");
                    from1.ShowDialog();
                    tools.SetAlarm(true, false, false, false);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("NiVisionSendV2", "VBAI视觉检测")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("IsPass", DataType.String, "1", Description = "process Pass")]
        [Param("Msg", DataType.String, "1", Description = "send message")]
        [Param("SuccessProcess", DataType.String, "next", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult NiVisionSendV2(IProcedureContext context)
        {
            try
            {

                var tools = new UtilsTools();
                var pass = int.Parse(context.CurrentProc.Param("IsPass"));
                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;

                driver.TcpClientCleMsg();

                if (pass == 0 || context.Result == ProcessStatus.Fail)
                {

                    var failProcess = context.CurrentProc.Param("FailProcess");
                    var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                    if (failProcessIndex < 0)
                    {
                        failProcessIndex = context.CurrentProcIndex;
                    }

                    var successProcess = context.CurrentProc.Param("SuccessProcess");
                    var successProcessIndex = context.GetProcessIndexByName(successProcess.Value);
                    if (successProcessIndex < 0)
                    {
                        successProcessIndex = context.CurrentProcIndex + 1;
                    }

                    ////发送检测
                    var ret = driver.TcpClienSendMsg(
                        new ParamValue("Msg",
                        $"{context.StationInfo.ProductSn.Substring(9, 18)},")
                        );
                    //var ret = driver.TcpClienSendMsg(
                    //    new ParamValue("Msg",
                    //    $"{context.CurrentProc.Param("Msg")},")
                    //    );
                    if (!ret.Success)
                    {

                        //通知
                        ErrHandle.SendWarnMsg($"发送视觉检测失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                        return new ProcessResult(context.CurrentProcIndex);
                    }

                    var start = DateTime.Now;
                    do
                    {
                        //接受检测
                        var res = driver.TcpClientGetMsg();
                        if (res.Success)
                        {
                            var msgs = JsonConvert.DeserializeObject<List<string>>(res.Message);
                            foreach (var str in msgs)
                            {

                                //context.Log.LogInfo($"接收到视觉检测结果：{str}");
                                //var strs = str.Split(',');
                                //if (strs.Length > 2)
                                //{
                                //    context.StationInfo.OutSideProductSn = strs[2];
                                //}

                                var CheckFilePath = Path.Combine(@"E:\Image", "Temp", $"{context.StationInfo.ProductCode}A.jpg");
                                if (File.Exists(CheckFilePath))
                                {

                                    VisionCheckShowModel visionCheckShow = new VisionCheckShowModel(context.StationInfo.ProductSn, CheckFilePath);
                                    VisionCheckShowModel.VisionInfos.Add(visionCheckShow);
                          
                                    string date = DateTime.Now.ToString("yyyyMMdd");
                                    string FloderPath = Path.Combine(@"E:\Image", date, context.StationInfo.ProductSn);
                                    if (Directory.Exists(FloderPath) == false)
                                    {
                                        Directory.CreateDirectory(FloderPath);
                                    }

                                    string FilePath = Path.Combine(FloderPath,
                                        $"{context.StationInfo.ProductCode}A.jpg");
                                    if (File.Exists(FilePath))
                                    {
                                        File.Delete(FilePath);
                                    }

                                    File.Copy(
                                        CheckFilePath,
                                        FilePath,
                                        true
                                        );

                                    var database = tools.GetDatabaseDriver();
                                    var imagedata = new ImagesModle();
                                    imagedata.ProductSn = context.StationInfo.ProductSn;
                                    imagedata.Path = FilePath;
                                    imagedata.Code = context.StationInfo.ProductCode;
                                    imagedata.Station = context.BasicConfig.Station;
                                    imagedata.Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                    imagedata.Type = 2;

                                    database.InsertImagePath(new ParamValue("PathMsg", JsonConvert.SerializeObject(imagedata)));

                                }

                                var _Path = Path.Combine(@"E:\Image", "Temp1layout", $"{context.CurrentProc.Param("Msg")}.jpg"); ;
                                if (MainCore.MainPicture != null && File.Exists(_Path))
                                {
                                    //MainCore.MainPicture.Image?.Dispose();
                                    //MainCore.MainPicture.Image = null;
                                    //MainCore.MainPicture.Image = Image.FromFile(_Path);
                                    //MainCore.MainPicture.SizeMode = PictureBoxSizeMode.Zoom;
                                }

                                if (str.Contains("OK"))
                                {

                                    driver.TcpClientCleMsg();
                                    context.Result = ProcessStatus.Pass;
                                    UtilsTools.SaveImage("OK",context.StationInfo.ProductSn);
                                    tools.SetAlarm(true, false, false, false);

                                    return new ProcessResult(successProcessIndex);
                                }

                                if (str.Contains("NG"))
                                {
                                  
                                    driver.TcpClientCleMsg();

                                    VisualAlarmForm visualAlarmForm = new VisualAlarmForm("视觉检测NG，请人工介入判定，如不合格或者无法调整请打不良!");
                                    visualAlarmForm.ShowDialog();

                                    bool ok = visualAlarmForm.HandleResultOK;
                                    bool ng = visualAlarmForm.HandleResultNG;
                                    bool again = visualAlarmForm.TestAgain;

                                    context.Result = ProcessStatus.Pass;
                                    if (ng)
                                    {
                                        MessageBoxButtons messButton = MessageBoxButtons.YesNo;
                                        DialogResult result = MessageBox.Show($"视觉检测NG，是否判定不良", "提示", messButton);
                                        if (result == DialogResult.Yes)
                                        {
                                            context.Result = ProcessStatus.NG;

                                            context.Log.LogInfo($"保存NG图片，SN:{context.StationInfo.ProductSn}");
                                            UtilsTools.SaveImage("NG", context.StationInfo.ProductSn);
                                            tools.SetAlarm(true, false, false, false);

                                            return new ProcessResult(context.CurrentProcIndex + 1);
                                        }
                                        else
                                        {

                                            result = MessageBox.Show($"视觉检测NG，是否人工判定OK", "提示", messButton);
                                            if (result == DialogResult.Yes)
                                            {
                                                context.Log.LogInfo($"保存OK图片，SN:{context.StationInfo.ProductSn}");
                                                UtilsTools.SaveImage("OK", context.StationInfo.ProductSn);
                                                tools.SetAlarm(true, false, false, false);

                                                return new ProcessResult(context.CurrentProcIndex + 1);
                                            }
                                        }
                                    }

                                    if (ok)
                                    {
                                        context.Log.LogInfo($"保存OK图片，SN:{context.StationInfo.ProductSn}");
                                        UtilsTools.SaveImage("OK", context.StationInfo.ProductSn);
                                        tools.SetAlarm(true, false, false, false);

                                        return new ProcessResult(context.CurrentProcIndex + 1);
                                    }

                                    if (again)
                                    {
                                        CountdownFrom countdownFrom = new CountdownFrom(3, $"即将重测");
                                        countdownFrom.ShowDialog();
                                        tools.SetAlarm(true, false, false, false);

                                        return new ProcessResult(failProcessIndex);
                                    }

                                    return new ProcessResult(failProcessIndex);                           
                                }
                            }
                        }

                        UtilsTools.Delay(300);
                    }
                    while ((DateTime.Now - start).TotalSeconds < 15);

                    tools.SetAlarm(false, false, true, true);
                    ErrHandle.SendWarnMsg(
                        $"未收到视觉检测回复,请检查处理视觉软件是否正常开启",
                        context.BasicConfig.Station);
                    var from1 = new CountdownFrom(5, "未收到有效的视觉检测结果");
                    from1.ShowDialog();
                    tools.SetAlarm(true, false, false, false);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("NiVisionSendV3", "VBAI视觉检测")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("IsPass", DataType.String, "1", Description = "process Pass")]
        [Param("Msg", DataType.String, "1", Description = "send message")]
        [Param("SuccessProcess", DataType.String, "next", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult NiVisionSendV3(IProcedureContext context)

        {
            try
            {

                var tools = new UtilsTools();
                var pass = int.Parse(context.CurrentProc.Param("IsPass"));
                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;

                driver.TcpClientCleMsg();

                if (pass == 0 || context.Result == ProcessStatus.Fail)
                {

                    var failProcess = context.CurrentProc.Param("FailProcess");
                    var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                    if (failProcessIndex < 0)
                    {
                        failProcessIndex = context.CurrentProcIndex;
                    }

                    var successProcess = context.CurrentProc.Param("SuccessProcess");
                    var successProcessIndex = context.GetProcessIndexByName(successProcess.Value);
                    if (successProcessIndex < 0)
                    {
                        successProcessIndex = context.CurrentProcIndex + 1;
                    }

                    var ret = driver.TcpClienSendMsg(
                        new ParamValue("Msg",
                        $"{context.CurrentProc.Param("Msg")},")
                        );
                    if (!ret.Success)
                    {

                        //通知
                        ErrHandle.SendWarnMsg($"发送视觉检测失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                        return new ProcessResult(context.CurrentProcIndex);
                    }

                    var start = DateTime.Now;
                    do
                    {
                        //接受检测
                        var res = driver.TcpClientGetMsg();
                        if (res.Success)
                        {
                            var msgs = JsonConvert.DeserializeObject<List<string>>(res.Message);
                            foreach (var str in msgs)
                            {

                                //context.Log.LogInfo($"接收到视觉检测结果：{str}");
                                //var strs = str.Split(',');
                                //if (strs.Length > 2)
                                //{
                                //    context.StationInfo.OutSideProductSn = strs[2];
                                //}

                                var CheckFilePath = Path.Combine(@"E:\Image", "Temp", $"{context.StationInfo.ProductCode}A.jpg");
                                if (File.Exists(CheckFilePath))
                                {

                                    VisionCheckShowModel visionCheckShow = new VisionCheckShowModel(context.StationInfo.ProductSn, CheckFilePath);
                                    VisionCheckShowModel.VisionInfos.Add(visionCheckShow);

                                    //展示图片
                                    if (MainCore.MainPicture != null)
                                    {

                                        MainCore.MainPicture.Image?.Dispose();
                                        MainCore.MainPicture.Image = null;
                                        MainCore.MainPicture.Image = Image.FromFile(CheckFilePath);  // 替换为你的图片路径
                                        MainCore.MainPicture.SizeMode = PictureBoxSizeMode.Zoom;  // 设置图片显示模式为缩放以填充PictureBox
                                    }


                                    string date = DateTime.Now.ToString("yyyyMMdd");
                                    string FloderPath = Path.Combine(@"E:\Image", date, context.StationInfo.ProductSn);
                                    if (Directory.Exists(FloderPath) == false)
                                    {
                                        Directory.CreateDirectory(FloderPath);
                                    }

                                    string FilePath = Path.Combine(FloderPath,
                                        $"{context.StationInfo.ProductCode}A.jpg");
                                    if (File.Exists(FilePath))
                                    {
                                        File.Delete(FilePath);
                                    }

                                    File.Copy(
                                        CheckFilePath,
                                        FilePath,
                                        true
                                        );

                                    var database = tools.GetDatabaseDriver();
                                    var imagedata = new ImagesModle();
                                    imagedata.ProductSn = context.StationInfo.ProductSn;
                                    imagedata.Path = FilePath;
                                    imagedata.Code = context.StationInfo.ProductCode;
                                    imagedata.Station = context.BasicConfig.Station;
                                    imagedata.Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                    imagedata.Type = 2;

                                    database.InsertImagePath(new ParamValue("PathMsg", JsonConvert.SerializeObject(imagedata)));

                                }

                                var _Path = Path.Combine(@"E:\Image", "Temp1layout", $"{context.CurrentProc.Param("Msg")}.jpg"); ;
                                if (MainCore.MainPicture != null && File.Exists(_Path))
                                {

                                    //MainCore.MainPicture.Image?.Dispose();
                                    //MainCore.MainPicture.Image = null;
                                    //MainCore.MainPicture.Image = Image.FromFile(_Path);  // 替换为你的图片路径
                                    //MainCore.MainPicture.SizeMode = PictureBoxSizeMode.Zoom;  // 设置图片显示模式为缩放以填充PictureBox
                                }

                                if (str.Contains("OK"))
                                {

                                    driver.TcpClientCleMsg();
                                    context.Result = ProcessStatus.Pass;
                                    UtilsTools.SaveImage("OK", context.StationInfo.ProductSn);
                                    tools.SetAlarm(true, false, false, false);

                                    return new ProcessResult(successProcessIndex);
                                }

                                if (str.Contains("NG"))
                                {
                                    //MessageBox.Show("收到NG信号");
                                    driver.TcpClientCleMsg();

                                    VisualAlarmForm visualAlarmForm = new VisualAlarmForm("视觉检测NG，请人工介入判定，如不合格或者无法调整请打不良!");
                                    visualAlarmForm.ShowDialog();

                                    bool ok = visualAlarmForm.HandleResultOK;
                                    bool ng = visualAlarmForm.HandleResultNG;
                                    bool again = visualAlarmForm.TestAgain;

                                    context.Result = ProcessStatus.Pass;
                                    if (ng)
                                    {
                                        MessageBoxButtons messButton = MessageBoxButtons.YesNo;
                                        DialogResult result = MessageBox.Show($"视觉检测NG，是否判定不良", "提示", messButton);
                                        if (result == DialogResult.Yes)
                                        {
                                            context.Result = ProcessStatus.NG;

                                            context.Log.LogInfo($"保存NG图片，SN:{context.StationInfo.ProductSn}");
                                            UtilsTools.SaveImage("NG", context.StationInfo.ProductSn);
                                            tools.SetAlarm(true, false, false, false);

                                            return new ProcessResult(context.CurrentProcIndex + 1);
                                        }
                                        else
                                        {

                                            result = MessageBox.Show($"视觉检测NG，是否人工判定OK", "提示", messButton);
                                            if (result == DialogResult.Yes)
                                            {
                                                context.Log.LogInfo($"保存OK图片，SN:{context.StationInfo.ProductSn}");
                                                UtilsTools.SaveImage("OK", context.StationInfo.ProductSn);
                                                tools.SetAlarm(true, false, false, false);

                                                return new ProcessResult(context.CurrentProcIndex + 1);
                                            }
                                        }
                                    }

                                    if (ok)
                                    {
                                        context.Log.LogInfo($"保存OK图片，SN:{context.StationInfo.ProductSn}");
                                        UtilsTools.SaveImage("OK", context.StationInfo.ProductSn);
                                        tools.SetAlarm(true, false, false, false);
                                        return new ProcessResult(context.CurrentProcIndex + 1);
                                    }

                                    if (again)
                                    {
                                        CountdownFrom countdownFrom = new CountdownFrom(3, $"即将重测");
                                        countdownFrom.ShowDialog();
                                        tools.SetAlarm(true, false, false, false);

                                        return new ProcessResult(failProcessIndex);
                                    }

                                    return new ProcessResult(failProcessIndex);
                                }
                            }
                        }

                        UtilsTools.Delay(300);
                    }
                    while ((DateTime.Now - start).TotalSeconds < 10);

                    tools.SetAlarm(false, false, true, true);
                    ErrHandle.SendWarnMsg(
                        $"未收到视觉检测回复,请检查处理视觉软件是否正常开启",
                        context.BasicConfig.Station);
                    var from1 = new CountdownFrom(5, "未收到有效的视觉检测结果");
                    from1.ShowDialog();
                    tools.SetAlarm(true, false, false, false);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("NiVisionSendNoHumanIntervention", "VBAI视觉检测，无人工介入")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("IsPass", DataType.String, "1", Description = "process Pass")]
        [Param("Msg", DataType.String, "1", Description = "send message")]
        [Param("SuccessProcess", DataType.String, "next", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult NiVisionSendNoHumanIntervention(IProcedureContext context)
        {
            try
            {

                var tools = new UtilsTools();
                var pass = int.Parse(context.CurrentProc.Param("IsPass"));
                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;

                driver.TcpClientCleMsg();

                if (pass == 0 || context.Result == ProcessStatus.Fail)
                {

                    var failProcess = context.CurrentProc.Param("FailProcess");
                    var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                    if (failProcessIndex < 0)
                    {
                        failProcessIndex = context.CurrentProcIndex;
                    }

                    var successProcess = context.CurrentProc.Param("SuccessProcess");
                    var successProcessIndex = context.GetProcessIndexByName(successProcess.Value);
                    if (successProcessIndex < 0)
                    {
                        successProcessIndex = context.CurrentProcIndex + 1;
                    }

                    ////发送检测
                    var ret = driver.TcpClienSendMsg(
                        new ParamValue("Msg",
                        $"{context.CurrentProc.Param("Msg")},")
                        );
                    if (!ret.Success)
                    {

                        //通知
                        ErrHandle.SendWarnMsg($"发送视觉检测失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                        return new ProcessResult(context.CurrentProcIndex);
                    }

                    var start = DateTime.Now;
                    do
                    {
                        //接受检测
                        var res = driver.TcpClientGetMsg();
                        if (res.Success)
                        {
                            var msgs = JsonConvert.DeserializeObject<List<string>>(res.Message);
                            foreach (var str in msgs)
                            {

                                var _Path = Path.Combine(@"E:\Image", "Temp1layout", $"{context.CurrentProc.Param("Msg")}.jpg"); ;
                                if (MainCore.MainPicture != null && File.Exists(_Path))
                                {
                                    //MainCore.MainPicture.Image?.Dispose();
                                    //MainCore.MainPicture.Image = null;
                                    //MainCore.MainPicture.Image = Image.FromFile(_Path);
                                    //MainCore.MainPicture.SizeMode = PictureBoxSizeMode.Zoom;
                                }

                                if (str.Contains("OK"))
                                {

                                    driver.TcpClientCleMsg();
                                    context.Result = ProcessStatus.Pass;
                                    //UtilsTools.SaveImage("OK", context.StationInfo.ProductSn);
                                    tools.SetAlarm(true, false, false, false);

                                    return new ProcessResult(successProcessIndex);
                                }

                                if (str.Contains("NG"))

                                    tools.SetAlarm(false, false, true, true);
                                    MessageBox.Show("本次螺丝漏检检测结果为NG，即将打不良");
                                    driver.TcpClientCleMsg();
                                    context.Result = ProcessStatus.NG;
                                    context.Log.LogInfo($"保存NG图片，SN:{context.StationInfo.ProductSn}");
                                  
                                    tools.SetAlarm(true, false, false, false);
                                    if (context.StationInfo.SpotCheck)//如果是点检，则需要到下一步检测
                                    {

                                        return new ProcessResult(context.CurrentProcIndex + 1);
                                    }
                                    UtilsTools.SaveImage("NG", context.StationInfo.ProductSn);
                                    return new ProcessResult(failProcessIndex);
                                }
                            }
                    
                        UtilsTools.Delay(300);
                    }
                    while ((DateTime.Now - start).TotalSeconds < 10);

                    tools.SetAlarm(false, false, true, true);
                    ErrHandle.SendWarnMsg(
                        $"未收到视觉检测回复,请检查处理视觉软件是否正常开启",
                        context.BasicConfig.Station);
                    var from1 = new CountdownFrom(5, "未收到有效的视觉检测结果");
                    from1.ShowDialog();
                    tools.SetAlarm(true, false, false, false);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }


        [ProcessHandler("SnMesCheck", "厂内外SN校验")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult SnMesCheck(IProcedureContext context) {
            try {

                var mes = new MesDriver();
                var ret = mes.EVT_GET_REALSE_SN(new ParamValue("SerialNo", context.StationInfo.ProductSn));
                if (ret.Success) {

                    context.Log.LogInfo($"场内码：{context.StationInfo.ProductSn}；场外码：{context.StationInfo.OutSideProductSn};mes：{ret.Message}");

                    if (context.StationInfo.OutSideProductSn != ret.Message.Substring(3, ret.Message.Length - 3)) {

                        var from = new AlarmFrom(AlarmType.Visual_Inspection_NG, context.StationInfo.Station,
                            $"场内码：{context.StationInfo.ProductSn}；场外码：{context.StationInfo.OutSideProductSn};" +
                            $"mes：{ret.Message}");
                        from.ShowDialog();

                        //点检放走
                        if (context.StationInfo.SpotCheck) {
                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }

                        MessageBoxButtons messButton = MessageBoxButtons.OKCancel;
                        DialogResult result = MessageBox.Show($"是否打不良流走", "提示", messButton);
                        if (result == DialogResult.OK) {

                            context.Result = ProcessStatus.NG;
                            var failProcess = context.CurrentProc.Param("ErrorProcess");
                            var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);

                            return new ProcessResult(failProcessIndex);
                        }

                    } else {

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }

                }

                return new ProcessResult(context.CurrentProcIndex);

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("SgVisionCheck")]
        [Param("TcpClient", DataType.String, "VisionClient")]
        [Param("TimeOut", DataType.String, "10")]
        [Param("Step", DataType.String, "1")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult SgVisionCheck(IProcedureContext context) {

            try {

                var DriverName = context.CurrentProc.Param("VisionClient");
                var driver = Driver(DriverName) as TcpClientDriver;
                var timeout = int.Parse(context.CurrentProc.Param("TimeOut"));
                var tools = new UtilsTools();

                //预处理，清除消息、拷贝图片
                driver.TcpClientCleMsg();

                //Step2:发送检测消息
                var ret = driver.TcpClienSendMsg(
                        new ParamValue("Msg",$"{context.CurrentProc.Param("Step")}")
                    );
                if (!ret.Success) {

                    tools.SetAlarm(false,false,true,true);
                    MessageBox.Show("发送检测请求失败，请关闭软件重新建联");
                    tools.SetAlarm(true, false, false, false);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                //Step3:等待接受消息
                var starttime = DateTime.Now;
                do {

                    var res = driver.TcpClientGetMsg();
                    if (res.Success) {

                        var lists = JsonConvert.DeserializeObject<List<string>>(res.Message);
                        foreach (var str in lists) {

                            var strs = str.Split(',');
                            if (strs.Length > 2) {
                                context.StationInfo.OutSideProductSn = strs[2];
                            }

                            if (strs.Length > 1) {

                                //拷贝图片并将检测结果图片插入数据库
                                var database = tools.GetDatabaseDriver();
                                var imagedata = new ImagesModle();

                                imagedata.ProductSn = context.StationInfo.ProductSn;
                                //imagedata.Path = FilePath;
                                imagedata.Code = context.StationInfo.ProductCode;
                                imagedata.Station = context.BasicConfig.Station;
                                imagedata.Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                imagedata.Type = 2;
                                //database.InsertImagePath(
                                //new ParamValue("PathMsg", JsonConvert.SerializeObject(imagedata))
                                //);


                                if (strs[1].Contains("1")) { 
                                    
                                    return new ProcessResult(context.CurrentProcIndex + 1);
                                }

                                if (context.StationInfo.MesCheckIn) {

                                    var from = new AlarmFrom(AlarmType.Visual_Inspection_NG, context.StationInfo.Station);
                                    from.ShowDialog();

                                    MessageBoxButtons messButton = MessageBoxButtons.OKCancel;
                                    DialogResult result = MessageBox.Show($"请确认是否打不良：\n\r" +
                                        $"确认 ---> 打不良\n\r" +
                                        $"取消 ---> 系统误判进行下一步", "提示", messButton);
                                    if (result == DialogResult.OK) {

                                        var mes = new MesDriver();
                                        mes.Sn_Pass_Staion(
                                           new ParamValue("ModelNo", context.StationInfo.Mo),
                                           new ParamValue("SerialNo", context.StationInfo.ProductSn),
                                           new ParamValue("Station", context.StationInfo.Station),
                                           new ParamValue("ResultStr", "NG"),
                                           new ParamValue("Ng_Code", "A01"),
                                           new ParamValue("Ng_Info", "视觉检测NG，人工判定NG"),
                                           new ParamValue("PersonName", context.StationInfo.UnlockUser)
                                       );
                                        context.Result = ProcessStatus.Pass;

                                        return new ProcessResult(0);
                                    } else {
                                        return new ProcessResult(context.CurrentProcIndex + 1);
                                    }
                                }

                            }
                        }
                    }

                    UtilsTools.Delay(300);
                }
                while ((DateTime.Now - starttime).TotalSeconds < timeout);

                tools.SetAlarm(false, false, true, true);
                ErrHandle.SendWarnMsg(
                    "未收到有效的视觉检测结果",
                    context.StationInfo.Station
                    );
                var from1 = new CountdownFrom(5, "未收到有效的视觉检测结果");
                from1.ShowDialog();
                tools.SetAlarm(true, false, false, false);

                return new ProcessResult(context.CurrentProcIndex);
            } 
            catch (Exception ex) {

                context.Log.LogError($"调用方法报错：{ex}");
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
        }

        [ProcessHandler("LightOn", "灯源亮")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult LightOn(IProcedureContext context)
        {
            try
            {

                var tools = new UtilsTools();
                var failProcess = context.CurrentProc.Param("ErrorProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                var Input = new AOIInput();
                var Output = new AOIOutput();

                Output.LightEnable = true;

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                Thread.Sleep(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("LightOff", "灯源灭")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult LightOff(IProcedureContext context)
        {
            try
            {

                var tools = new UtilsTools();
                var failProcess = context.CurrentProc.Param("ErrorProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                var Input = new AOIInput();
                var Output = new AOIOutput();

                Output.LightEnable = false;

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                Thread.Sleep(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }
    }
}
