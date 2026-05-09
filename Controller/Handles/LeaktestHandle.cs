using EvtApp.Controller.Drivers;
using EvtApp.Execption;
using EvtApp.modle.Atfeq;
using EvtApp.modle.Common;
using EvtApp.Tools;
using EvtApp.Ui.Common;
using EvtApp.Ui.SysConfig;
using EvtApp.UI.Process;
using EvtApp.UiModle;
using hzevt.Public.Model.Model.IPC;
using hzevt.Public.Model.Request;
using Newtonsoft.Json;
using Sunny.UI.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;

namespace EvtApp.Controller.Handles {


    public class TestRecord{

        public int LimitTimes { set; get; }
        public DateTime LastTestTime { set; get; }
        public bool Result { set; get; }

        public TestRecord(int count,bool result,DateTime time) {


            this.LimitTimes = count;
            this.Result = result;
            this.LastTestTime = time;
        }
    }

    [Bean(Type = typeof(IProcessController), Name = nameof(LeaktestHandle))]
    [StationType(StationType.LeakTest)]
    [ProcessController("LeaktestHandle", "气密测试")]
    public class LeaktestHandle:BaseDriverManager, IProcessController  {

        public static bool FirstCheck = true;
        public bool NeedSoptCheck = false;
        public static int TestTimes = 0;
        public static string LastCode = "";
        public DateTime SoptTime;
        public int FailTimes = 1;
        public Dictionary<string, List<TestItemModel>> ResultCheck = new Dictionary<string, List<TestItemModel>>();
        private bool FirstChose = true;
        private bool IsDoubleWorkStation = false;
        private bool loadParams = true;
        private bool loadParamsResult = false;
        private Dictionary<string, DateTime> LeakTestResult = new Dictionary<string, DateTime>();
        private DateTime TestStart = DateTime.Now;
        private float TestTimeMin = 0;
        private List<string> ToolsSn = new List<string>();

        private void LeakTestResultClear()
        {
            try {

                DateTime currentTime = DateTime.Now;
                DateTime today = currentTime.Date;

                // 定义班次时间
                DateTime dayShiftStart = today.AddHours(8.5);    // 08:30
                DateTime dayShiftEnd = today.AddHours(20.5);     // 20:30
                DateTime nightShiftStart = today.AddHours(20.5); // 20:30
                DateTime nightShiftEnd = today.AddDays(1).AddHours(8.5); // 次日08:30

                // 判断当前属于哪个班次
                bool isDayShift = currentTime >= dayShiftStart && currentTime < dayShiftEnd;

                foreach (var item in LeakTestResult.ToList()) { 
                    
                    DateTime testTime = item.Value; 
                    if (isDayShift)
                    {
                        // 当前是白班，保留白班时间范围内的数据
                        if (testTime < dayShiftStart || testTime >= dayShiftEnd)
                        {
                            LeakTestResult.Remove(item.Key);
                        }
                    }
                    else
                    {
                        // 当前是夜班，保留夜班时间范围内的数据
                        if (testTime < nightShiftStart || testTime >= nightShiftEnd)
                        {
                            LeakTestResult.Remove(item.Key);
                        }
                    }
                }
            }
            catch(Exception e) {

                LeakTestResult.Clear();
            }
        }
        private string LeakTestResultMsg() {

            var msg = $"{(DateTime.Now - SoptTime).Hours}(h)内累计已经有 {LeakTestResult.Count} 台气密不良:";
            var dic = new Dictionary<string, int>();
            var tmp = "";
            
            foreach (var item in LeakTestResult.ToList()) {

                if (dic.ContainsKey(item.Key.Substring(18, 9)))
                {
                    dic[item.Key.Substring(18, 9)] += 1;
                }
                else {
                    dic.Add(item.Key.Substring(18, 9),1);
                }
            }

            foreach (var it in dic) {

                tmp += $"料号【{it.Key}】:{it.Value}(台);";
            }
            

            return msg + tmp ;
        }
        private void RecordNgResult(string sn,string station,string code) {

            LeakTestResult.Add(sn, DateTime.Now);
            if (LeakTestResult.Count % 5 == 0)
            {

                Task.Run(() => {
                    var evt = new EvtDriver();
                    evt.SendDingdingMessageFromStation(
                                new ParamValue("ProductCode", code),
                                new ParamValue("MsgType", "1"),
                                new ParamValue("Station", station),
                                new ParamValue("Msg", LeakTestResultMsg()));
                });
            }
        }

        [ProcessHandler("IsDoubleWork", "是否双工位")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult IsDoubleWork(IProcedureContext context)
        {
            try
            {
                if (FirstChose) {

                    MessageBoxButtons messButton = MessageBoxButtons.YesNo;
                    DialogResult result = MessageBox.Show(
                        $"是否开启双工位测试，确认后取消需要重启软件", "提示", messButton);
                    if (result == DialogResult.Yes)
                    {
                        IsDoubleWorkStation = true;
                    }

                    FirstChose = false;
                }


                if (IsDoubleWorkStation) {

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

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

        [ProcessHandler("SetProgramParams", "设定程序参数")]
        [Param("DriverName", DataType.String, "AteqF6", Description = "the name of Driver")]
        [Param("TestProgram", DataType.String, "1", Description = "test program sequence, must be 1 to 15")]
        [Param("PressureValue", DataType.String, "250", Description = "fill pressure value")]
        [Param("PressureMax", DataType.String, "253", Description = "fill pressure max value")]
        [Param("PressureMin", DataType.String, "247", Description = "fill pressure min value")]
        [Param("PressureUnit", DataType.String, "kpa", Description = "pressure unit, pa, kpa, mpa")]
        [Param("LeakValue", DataType.String, "160", Description = "test pressure leak max value")]
        [Param("RefLeakValue", DataType.String, "40", Description = "test pressure leak max value")]
        [Param("LeakUnit", DataType.String, "pa", Description = "test pressure leak value unit, pa, kpa, mpa")]
        [Param("FillTime", DataType.String, "10", Description = "air fill time(s)")]
        [Param("HoldTime", DataType.String, "30", Description = "pressure hold time(s)")]
        [Param("TestTime", DataType.String, "30", Description = "leak test time(s)")]
        [Param("DumpTime", DataType.String, "2", Description = "pressure release time(s)")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult SetProgramParams(IProcedureContext context) {
            
            try {

                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                var DriverName = context.CurrentProc.Param("DriverName");
                var TestProgram = context.CurrentProc.Param("TestProgram");

                //从数据库查询料号
                var tools = new UtilsTools();
                var database = tools.GetDatabaseDriver();
                AtfeqParamsModle atfeqParams = new AtfeqParamsModle();
                
                //开换线从服务器加载
                if (FirstCheck || (DateTime.Now - SoptTime).Hours > 12
                    || LastCode != context.StationInfo.ProductCode) {

                    loadParams = true;
                    LeakTestResultClear();
                }

                //重启软件会从数字化加载一次最新工艺配置
                if (loadParams) {

                    loadParamsResult = false;
                    context.StationInfo.ChangeToOutSN = false;

                    var helper = new HzevtRequest();
                    var ress = helper.GetWorkcenterParams(context.StationInfo.Station, 1, context.StationInfo.ProductCode);
                    context.Log.LogInfo($"[GetWorkcenterParams]({context.StationInfo.Station};{context.StationInfo.ProductCode}):{JsonConvert.SerializeObject(ress)}");
                    if (ress.state == 1)
                    {

                        //参数列表，具体参数定义详见数字化车间后台-工艺管理-工艺参数管理 模块
                        var paramlist = JsonConvert.DeserializeObject<List<WorkcenterParam>>(JsonConvert.SerializeObject(ress.obj));
                        context.Log.LogInfo("[GetWorkcenterParams]序列化成功");

                        try{
                            //解析参数存入数据库
                            foreach (var it in paramlist)
                            {

                                switch (it.PARAMCODE)
                                {

                                    //点检程序
                                    case "QM-01":
                                        atfeqParams.SoptCheckProgram = string.IsNullOrEmpty(it.PARAMVALUE) ? "100" : it.PARAMVALUE;
                                        break;

                                    //充气时间
                                    case "QM-02":
                                        atfeqParams.FillTime = float.Parse(string.IsNullOrEmpty(it.PARAMVALUE) ? "9999" : it.PARAMVALUE);
                                        break;

                                    //充气上限
                                    case "QM-03":
                                        atfeqParams.PressureMax = float.Parse(string.IsNullOrEmpty(it.PARAMVALUE) ? "5" : it.PARAMVALUE);
                                        break;

                                    //充气下限
                                    case "QM-04":
                                        atfeqParams.PressureMin = float.Parse(string.IsNullOrEmpty(it.PARAMVALUE) ? "0" : it.PARAMVALUE);
                                        break;

                                    //平衡时间
                                    case "QM-05":
                                        atfeqParams.HoldTime = float.Parse(string.IsNullOrEmpty(it.PARAMVALUE) ? "0" : it.PARAMVALUE);
                                        break;

                                    //测试时间
                                    case "QM-06":
                                        atfeqParams.TestTime = float.Parse(string.IsNullOrEmpty(it.PARAMVALUE) ? "0" : it.PARAMVALUE);
                                        break;

                                    //充气标准值
                                    case "QM-08":
                                        atfeqParams.PressureValue = float.Parse(string.IsNullOrEmpty(it.PARAMVALUE) ? "0" : it.PARAMVALUE);
                                        break;

                                    //放气时间
                                    case "QM-09":
                                        atfeqParams.DumpTime = float.Parse(string.IsNullOrEmpty(it.PARAMVALUE) ? "0" : it.PARAMVALUE);
                                        break;

                                    //充气单位
                                    case "QM-10":
                                        atfeqParams.PressureUnit = string.IsNullOrEmpty(it.PARAMVALUE)?"kpa": it.PARAMVALUE;
                                        break;

                                    //容积
                                    case "QM-11":
                                        atfeqParams.Size = float.Parse(string.IsNullOrEmpty(it.PARAMVALUE) ? "0" : it.PARAMVALUE);
                                        break;

                                    //泄漏量上限
                                    case "QM-12":
                                        atfeqParams.LeakValue = float.Parse(string.IsNullOrEmpty(it.PARAMVALUE) ? "0" : it.PARAMVALUE);
                                        break;

                                    //泄漏量下限
                                    case "QM-13":
                                        atfeqParams.RefLeakValue = float.Parse(string.IsNullOrEmpty(it.PARAMVALUE) ? "0" : it.PARAMVALUE);
                                        break;

                                    //泄漏量单位
                                    case "QM-14":
                                        atfeqParams.LeakUnit = string.IsNullOrEmpty(it.PARAMVALUE) ? "pa" : it.PARAMVALUE;
                                        break;

                                    //气密工装数量
                                    case "QM-16":
                                        
                                        ToolsSn.Clear();
                                        var count = int.Parse(it.PARAMVALUE);
                                        if (count > 0) {
                                            KeyToolsBind toolsBind = new KeyToolsBind(count,context.StationInfo.ProductSn,context.StationInfo.Station, context.StationInfo.ProductSn);
                                            toolsBind.ShowDialog();

                                            foreach (var itm in toolsBind.Tools) {
                                                ToolsSn.Add(itm);
                                            }
                                        }
                                        break;

                                    //条码转换
                                    case "QM-17":
                                        if (!string.IsNullOrEmpty(it.PARAMVALUE)) {

                                            context.StationInfo.ChangeToOutSN = (it.PARAMVALUE == "是") ? true : false;
                                        }
                                        break;

                                    default:
                                        break;
                                }
                            }
                        }
                        catch (Exception ex) {

                            MessageBox.Show($"加载气密参数异常：{ex.StackTrace};{ex.Message}");
                        }

                        var re = database.RecordAteqParams(new ParamValue("ProductCode", context.StationInfo.ProductCode)
                        , new ParamValue("AteqParams", JsonConvert.SerializeObject(atfeqParams)));
                        context.Log.LogInfo($"保存服务器气密参数：{JsonConvert.SerializeObject(atfeqParams)}");
                        if (!re.Success)
                        {
                            MessageBox.Show($"{re.Message}");
                        }

                        loadParamsResult = true;
                    }
                    else
                    {

                        //未在服务器配置参数  条码转换默认关闭
                        context.StationInfo.ChangeToOutSN = false;

                        var note = new CountdownFrom(30, 
                            "工艺未在数字化车间配置气密参数，采用本地数据库默认配置。" +
                            "如本地配置不对，请联系技术员更改后通知IPQC解锁，后联系工艺确认、谢谢。");
                        note.ShowDialog();

                        Task.Run(() => {
                            
                            var evt = new EvtDriver();
                            evt.SendDingdingMessageFromStation(
                                new ParamValue("ProductCode", context.StationInfo.ProductCode),
                                new ParamValue("MsgType","2"),
                                new ParamValue("Station", context.StationInfo.Station),
                                new ParamValue("Msg", $"工艺未在数字化车间配置料号：{context.StationInfo.ProductCode}的气密参数。" +
                                $"当前班次内采用本地数据库默认配置;烦请尽快配置！！！"));
                        });
                    }

                    loadParams = false;
                }
                
                var res = database.GetAteqParams(new ParamValue("ProductCode", context.StationInfo.ProductCode));
                if (!res.Success)
                {

                    //调出配置页面
                    AteqParamsSet from = new AteqParamsSet(context.StationInfo.ProductCode, atfeqParams,false, loadParamsResult);
                    from.ShowDialog();

                    if (!from.Exitstat)
                    {
                        return new ProcessResult(context.CurrentProcIndex);
                    }

                    return new ProcessResult(context.CurrentProcIndex);
                }
                else
                {
                    atfeqParams = JsonConvert.DeserializeObject<AtfeqParamsModle>(res.Message);
                }


                if (FirstCheck || (DateTime.Now - SoptTime).Hours > 12
                    || LastCode != context.StationInfo.ProductCode) {

                    tools.SetAlarm(false, true, false, true);
                    AteqParamsSet from = new AteqParamsSet(context.StationInfo.ProductCode, atfeqParams,true,loadParamsResult);
                    from.ShowDialog();
                    tools.SetAlarm(true, false, false, false);

                    if (!from.Exitstat)
                    {
                        return new ProcessResult(context.CurrentProcIndex);
                    }

                    if (from.ParamsChange) {

                        return new ProcessResult(context.CurrentProcIndex);
                    }

                    SoptTime = DateTime.Now;
                    FirstCheck = false;
                }

                //foreach (var toolsn in ToolsSn) {

                //    var hzevtRequest = new HzevtRequest();
                //    var result1 = hzevtRequest.CheckFixtureStatus(toolsn, context.StationInfo.ProductSn, context.StationInfo.Station); 
                //    if (result1.state != 1) {

                //        MessageBox.Show($"工装：{toolsn} ；校验作业失败{result1.msg};请联系数字化车间、工艺、治工具确认");
                //    }
                //}

                //压力&泄露量设置
                var PressureValue = new ParamValue("PressureValue", (atfeqParams.PressureValue * 1000).ToString());
                var PressureMax = new ParamValue("PressureValue", (atfeqParams.PressureMax * 1000).ToString());
                var PressureMin = new ParamValue("PressureMin", (atfeqParams.PressureMin * 1000).ToString());
                var PressureUnit = new ParamValue("PressureUnit", atfeqParams.PressureUnit);
                var LeakValue = new ParamValue("LeakValue", (atfeqParams.LeakValue * 1000).ToString());
                var RefLeakValue = new ParamValue("RefLeakValue", (atfeqParams.RefLeakValue * 1000).ToString());
                var LeakUnit = new ParamValue("LeakUnit", atfeqParams.LeakUnit);

                //设定时间
                var FillTime = new ParamValue("FillTime", (atfeqParams.FillTime * 1000).ToString());
                var HoldTime = new ParamValue("HoldTime", (atfeqParams.HoldTime * 1000).ToString());
                var TestTime = new ParamValue("TestTime", (atfeqParams.TestTime *1000).ToString());
                var DumpTime = new ParamValue("DumpTime", (atfeqParams.DumpTime *1000).ToString());

                TestTimeMin = atfeqParams.FillTime + atfeqParams.HoldTime + atfeqParams.TestTime + atfeqParams.DumpTime;

                var driver = Driver(DriverName) as AteqF6Driver;
                if (!driver.SetCycleParam(TestProgram, FillTime, HoldTime, TestTime, DumpTime).Success) {

                    MessageBox.Show("设置气密程序时间失败，请检查通信线无误，" +
                        "如仍然无法下发，请手动修改该程序后再试");
                    context.Log.LogError("设置气密程序失败");

                    return new ProcessResult(failProcessIndex);
                }

                if (!driver.SetProgramParam(TestProgram, PressureValue, PressureMax,
                    PressureMin, PressureUnit, LeakValue, RefLeakValue, LeakUnit).Success)
                {

                    MessageBox.Show("设置气密程序参数失败,请检查通信线无误，如仍然无法下发，请手动修改该程序后再试");
                    context.Log.LogError("设置气密程序失败");

                    return new ProcessResult(failProcessIndex);
                }

                //设置容积
                if (atfeqParams.LeakUnit == "mlmin") {

                    if (!driver.SetSizeparams(TestProgram,new ParamValue("Size",atfeqParams.Size * 1000)).Success) {

                        MessageBox.Show("设置气密程序容积失败！！！");

                        return new ProcessResult(failProcessIndex);
                    }
                }

                LastCode = context.StationInfo.ProductCode;
                context.Log.LogError($"设置气密程序{TestProgram},{atfeqParams}");

                TestStart = DateTime.Now;
                UtilsTools.Delay(300);                

                return new ProcessResult(context.CurrentProcIndex + 1);

            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                MessageBox.Show($"{ex.Message}");
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("StartTest", "设置启动")]
        [Param("DriverName", DataType.String, "AteqF6", Description = "the name of Driver")]
        [Param("TestProgram", DataType.String, "1", Description = "test program sequence, 1 to 15")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "next process if error")]
        public IProcessResult StartTest(IProcedureContext context) {

            try {

                var driver = Driver(context.CurrentProc.Param("DriverName")) as AteqF6Driver;
                driver.StartCycle(context.CurrentProc.Param("TestProgram"));
                context.CurrentProc.Result = ProcessStatus.Pass;
                context.Message = $"leak test start success";

                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception exception) {

                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = exception;
                context.Message = exception.Message;
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("WaitFinish", "等待气密测试完成")]
        [Param("DriverName", DataType.String, "AteqF6", Description = "the name of Driver")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "next process if error")]
        public IProcessResult WaitFinish(IProcedureContext context) {
            
            try {

                var driver = Driver(context.CurrentProc.Param("DriverName")) as AteqF6Driver;
                //var driver = Driver(context.CurrentProc.Driver) as AteqF6Driver;

                var result = driver.IsFinished();
                if (result.Success) {
                    
                    driver.StopCycle();
                    context.CurrentProc.Result = ProcessStatus.Pass;
                    context.Message = $"test finished, {result.Message}";

                    //记录治工具使用次数
                    foreach (var itm in ToolsSn) {

                        Task.Run(() => {

                            var mes = new MesDriver();
                            var evt = new EvtDriver();

                            var res = mes.Add_FixTools(
                                new ParamValue("projectSN", context.StationInfo.ProductSn),
                                new ParamValue("fixSn", itm),
                                new ParamValue("qty", "1")
                            );
                            
                            if (res.Success && res.Obj != null) {

                                var from = new CountdownFrom(15, $"工装异常提示：{(string)res.Obj};断线前、尽快退回保养！！！勿谓言之不预");
                                from.ShowDialog();
                            }

                            evt.AddFixtureUseTimes(new ParamValue("FixtureSn",itm));
                        });
                    }

                    return new ProcessResult(context.CurrentProcIndex + 1);
                } else {

                    return new ProcessResult(context.CurrentProcIndex);
                }

            } catch (Exception exception) {

                var driver = Driver(context.CurrentProc.Driver) as AteqF6Driver;
                driver.StopCycle();
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = exception;
                context.Message = exception.Message;
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(exception);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("LoadTestItem", "加载气密测试结果(MES-Enable下会上传)")]
        [Param("DriverName", DataType.String, "AteqF6", Description = "the name of Driver")]
        [Param("Station", DataType.String, "JASS04A-01A", Description = "name of procedure param")]
        [Param("TestLimitNum", DataType.String, "2", Description = "the limit of leaktest times")]
        [Param("FailProcess", DataType.String, "Finalize", Description = "next process if error")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "next process if error")]
        public IProcessResult LoadTestItem(IProcedureContext context) {

            try {

                var tools = new UtilsTools();
                var driver = Driver(context.CurrentProc.Param("DriverName")) as AteqF6Driver;
                MesDriver mesDriver = new MesDriver();
                var mesenable = bool.Parse(context.BasicConfig.CheckIN);
                var LimitTImes = 1;
                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);

                TestTimes = 1;
                var result = driver.LoadTestItemResult(new ParamValue("ItemName", "PressureFill"));
                if (result.Success)
                {

                    var testItem = JsonConvert.DeserializeObject<TestItemModel>(result.Message);
                    context.Log.LogInfo($"{context.StationInfo.ProductSn}->:气密数据(PressureFill)气压数据：{result.Message}");

                    if (mesenable)
                    {
                        if ((DateTime.Now - TestStart).TotalSeconds < TestTimeMin
                            && testItem.Result != "NG") {

                            testItem.Result = "NG";
                            testItem.ItemName = $"TestStop";
                            context.Log.LogInfo($"人工手动停止测试");
                        }

                        var res = mesDriver.UploadTestResult(
                            new ParamValue("StationCode", context.BasicConfig.Station),
                            new ParamValue("UserAccount", context.StationInfo.Worker),
                            new ParamValue("WorkNo", context.StationInfo.Mo),
                            new ParamValue("SerialNo", context.StationInfo.ProductSn),
                            new ParamValue("TestData", JsonConvert.SerializeObject(testItem))
                        );
                        if (res.Success) {

                            if (!ResultCheck.ContainsKey(context.StationInfo.ProductSn)) {

                                var lists = new List<TestItemModel>();
                                ResultCheck.Add(context.StationInfo.ProductSn, lists);
                            }
                            ResultCheck[context.StationInfo.ProductSn].Add(testItem);
                        }
                        else
                        {

                            tools.SetAlarm(false, false, true, true);
                            MessageBox.Show($"MES上传气密数据异常:{res.Message}");
                            tools.SetAlarm(true, false, false, false);
                        }
                    }

                    if (testItem.Result == "NG")
                    {

                        //testRecord[context.StationInfo.ProductSn].Result = false;
                        if (LimitTImes > TestTimes)
                        {
                            return new ProcessResult(failProcessIndex);
                        }

                        context.Result = ProcessStatus.NG;
                        context.NgMessage = "气密测试不良";

                        if (!LeakTestResult.ContainsKey(context.StationInfo.ProductSn)) {

                            RecordNgResult(context.StationInfo.ProductSn, context.StationInfo.Station, context.StationInfo.ProductCode);
                        }
                    }
                }
                else {

                    return new ProcessResult(context.CurrentProcIndex);
                }

                result = driver.LoadTestItemResult(new ParamValue("ItemName", "LeakTest"));
                if (result.Success)
                {

                    var testItem = JsonConvert.DeserializeObject<TestItemModel>(result.Message);
                    context.Log.LogInfo($"{context.StationInfo.ProductSn}->:气密数据(LeakTest)泄漏量：{result.Message}");
                    if (mesenable)
                    {
                        if ((DateTime.Now - TestStart).TotalSeconds < TestTimeMin
                            && testItem.Result != "NG")
                        {

                            testItem.Result = "NG";
                            testItem.ItemName = $"TestStop";
                            context.Log.LogInfo($"人工手动停止测试");
                        }

                        var res = mesDriver.UploadTestResult(
                            new ParamValue("StationCode", context.BasicConfig.Station),
                            new ParamValue("UserAccount", context.StationInfo.Worker),
                            new ParamValue("WorkNo", context.StationInfo.Mo),
                            new ParamValue("SerialNo", context.StationInfo.ProductSn),
                            new ParamValue("TestData", JsonConvert.SerializeObject(testItem))
                        );
                        if (res.Success)
                        {

                            if (!ResultCheck.ContainsKey(context.StationInfo.ProductSn))
                            {

                                var lists = new List<TestItemModel>();
                                ResultCheck.Add(context.StationInfo.ProductSn, lists);
                            }
                            ResultCheck[context.StationInfo.ProductSn].Add(testItem);
                        }
                        else {

                            tools.SetAlarm(false,false,true,true);
                            MessageBox.Show($"MES上传气密数据异常:{res.Message}");
                            tools.SetAlarm(true, false, false, false);
                        }
                    }

                    if (testItem.Result == "NG")
                    {
                        if (!LeakTestResult.ContainsKey(context.StationInfo.ProductSn)) {

                            RecordNgResult(context.StationInfo.ProductSn, context.StationInfo.Station, context.StationInfo.ProductCode);
                        }

                        if (LimitTImes > TestTimes)
                        {

                            context.Result = ProcessStatus.NG;
                            context.NgMessage = "气密测试不良";

                            return new ProcessResult(failProcessIndex);
                        }
                    }
                }
                else {

                    return new ProcessResult(context.CurrentProcIndex);
                }

                TestTimes = 0;
                context.CurrentProc.Result = ProcessStatus.Pass;
                context.Message = $"test item {result} load success";

                if (FirstCheck)
                {

                    FirstCheck = false;
                }

                //上传数据确认
                if (ResultCheck.ContainsKey(context.StationInfo.ProductSn) 
                    || !context.StationInfo.MesCheckOut)
                {

                    //删除记录
                    ResultCheck.Remove(context.StationInfo.ProductSn);

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }
                else {

                    var from = new AlarmFrom(

                                AlarmType.UploadDataCheck,
                                context.StationInfo.Station,
                                $"{context.StationInfo.ProductSn}：气密上传数据记录为空,不允许过站，请重新测试");
                    from.ShowDialog();

                    return new ProcessResult(failProcessIndex);
                }

            } catch (Exception exception) {

                ErrHandle.ReportWarn(exception);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = exception;
                context.Message = exception.Message;
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                
                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("LeakTestSoptCheck", "气密点检")]
        [Param("DriverName", DataType.String, "AteqF6", Description = "the name of Driver")]
        [Param("TestProgram", DataType.String, "1", Description = "test program sequence, 1 to 15")]
        [Param("FailProcess", DataType.String, "Finalize", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "next process if error")]
        public IProcessResult LeakTestSoptCheck(IProcedureContext context)
        {

            try
            {
                var driver = Driver(context.CurrentProc.Param("DriverName")) as AteqF6Driver;
                var tools = new UtilsTools();
                var database = tools.GetDatabaseDriver();
                MesDriver mesDriver = new MesDriver();
                var mesenable = bool.Parse(context.BasicConfig.CheckIN);
                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                double FirstLeak = 0;
                double LeakStand = 0;

                if (context.StationInfo.NeedSoptCheck) {

                    NeedSoptCheck = context.StationInfo.NeedSoptCheck;
                    context.StationInfo.NeedSoptCheck = false;
                }

                AtfeqParamsModle atfeqParams = new AtfeqParamsModle();
                var ess = database.GetAteqParams(new ParamValue("ProductCode", context.StationInfo.ProductCode));
                if (ess.Success)
                {
                    atfeqParams = JsonConvert.DeserializeObject<AtfeqParamsModle>(ess.Message);
                } 
                
                if (string.IsNullOrEmpty(atfeqParams.SoptCheckProgram)) {

                    MessageBox.Show("未配置点检程序，请联系设备,配置方法:\n\r" +
                        "1、重启上位机，进入参数设置页面时候有一个点检程序，需要在上位机端配置\n\r" +
                        "2、在气密仪上确认或者新增上一步配置的点检程序(这步不会配置可以联系兵哥)");

                    return new ProcessResult(0);
                }

                #region 点检逻辑
                if (context.StationInfo.SpotCheck 
                    || NeedSoptCheck)
                {
                    if (FailTimes > 2) {

                        MessageBoxButtons messButton = MessageBoxButtons.YesNoCancel;
                        DialogResult ressss = MessageBox.Show(
                            $"点检不过：\n\r" +
                            $"是否申请屏蔽气密强制点检？？？\n\r" +
                            $"是--->申请品质解锁\n\r" +
                            $"取消-->重新点检",
                             "点检提示", messButton);
                        if (ressss == DialogResult.Cancel)
                        {
                            return new ProcessResult(failProcessIndex);
                        }

                        AlarmFrom alarm = new AlarmFrom(
                            AlarmType.NoSoptCheck,
                            context.StationInfo.Station,
                            $"气密点检({atfeqParams.SoptCheckProgram}通道)不过，申请屏蔽强制点检");
                        alarm.ShowDialog();

                        database.RecordSpotCheck(
                                    new ParamValue("ProductName", context.StationInfo.ProductCode),
                                    new ParamValue("CheckName", "LeakTestSoptCheck"),
                                    new ParamValue("CheckResult", "OK"));

                        NeedSoptCheck = false;
                        FailTimes = 1;
                        context.StationInfo.BackUpConfig = true;

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }

                    for (int index = 0; index < 2; index++) {

                        //点检提示
                        if (index == 1)
                        {
                            tools.SetAlarm(false, false, true, true);
                            MessageBox.Show($"点检产品 请确认插上标漏 即将调用点检程序:" +
                                $"{atfeqParams.SoptCheckProgram}");
                            tools.SetAlarm(true, false, false, false);
                        }
                        else {

                            //输入标漏值
                            tools.SetAlarm(false, false, true, true);
                            do {

                                WriteCodeFrom from = new WriteCodeFrom("请输入标漏值");
                                from.ShowDialog();
                                try
                                {
                                    LeakStand = double.Parse(from.ProductSN);
                                    break;
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show($"输入标漏上的泄露规格值，" +
                                        $"输入格式有问题，" +
                                        $"请确认后重输入\n\r" +
                                        $"{ex}");
                                }
                            }
                            while (true);
                            tools.SetAlarm(true, false, false, false);
                        }

                        driver.StartCycle(new ParamValue("TestProgram", 
                            short.Parse(atfeqParams.SoptCheckProgram)));

                        context.CurrentProc.Result = ProcessStatus.Pass;
                        do
                        {

                            var ress = driver.IsFinished();
                            if (ress.Success)
                            {
                                driver.StopCycle();
                                break;
                            }
                        }
                        while (true);

                        var result = driver.LoadTestItemResult(new ParamValue("ItemName", "PressureFill"));
                        if (result.Success)
                        {
                            var testItem = JsonConvert.DeserializeObject<TestItemModel>(result.Message);
                            context.Log.LogInfo($"气密数据(PressureFill)气压数据：{result.Message}");
                            if (mesenable)
                            {

                                var res = mesDriver.UploadTestResult(
                                    new ParamValue("StationCode", context.BasicConfig.Station),
                                    new ParamValue("UserAccount", context.StationInfo.Worker),
                                    new ParamValue("WorkNo", "ASSEMBLE-SPOTCHECK"),
                                    new ParamValue("SerialNo", "ASSEMBLE-SPOTCHECK"),
                                    new ParamValue("TestData", result.Message)
                                );
                                if (res.Success)
                                {

                                    if (!ResultCheck.ContainsKey(context.StationInfo.ProductSn))
                                    {

                                        var lists = new List<TestItemModel>();
                                        ResultCheck.Add(context.StationInfo.ProductSn, lists);
                                    }
                                    ResultCheck[context.StationInfo.ProductSn].Add(testItem);

                                }
                                else
                                {

                                    tools.SetAlarm(false, false, true, true);
                                    MessageBox.Show($"MES上传气密数据异常:{res.Message}");
                                    tools.SetAlarm(true, false, false, false);
                                }
                            }

                            if (testItem.Result == "NG" && index == 0)
                            {
                                MessageBox.Show($"点检测试NG ---》 返回,测试：{FailTimes++}/2，" +
                                        $"超过2次可以申请屏蔽点检，请及时联系设备进行点检程序优化");

                                return new ProcessResult(failProcessIndex);
                            }
                        }

                        result = driver.LoadTestItemResult(new ParamValue("ItemName", "LeakTest"));
                        if (result.Success)
                        {
                            var testItem = JsonConvert.DeserializeObject<TestItemModel>(result.Message);
                            context.Log.LogInfo($"气密数据(LeakTest)泄漏量：{result.Message}");
                            if (mesenable)
                            {

                                var res = mesDriver.UploadTestResult(
                                    new ParamValue("StationCode", context.BasicConfig.Station),
                                    new ParamValue("UserAccount", context.StationInfo.Worker),
                                    new ParamValue("WorkNo", "ASSEMBLE-SPOTCHECK"),
                                    new ParamValue("SerialNo", "ASSEMBLE-SPOTCHECK"),
                                    new ParamValue("TestData", result.Message)
                                );
                                if (res.Success)
                                {

                                    if (!ResultCheck.ContainsKey(context.StationInfo.ProductSn))
                                    {

                                        var lists = new List<TestItemModel>();
                                        ResultCheck.Add(context.StationInfo.ProductSn, lists);
                                    }
                                    
                                    ResultCheck[context.StationInfo.ProductSn].Add(testItem);
                                }
                                else
                                {

                                    tools.SetAlarm(false, false, true, true);
                                    MessageBox.Show($"MES上传气密数据异常:{res.Message}");
                                    tools.SetAlarm(true, false, false, false);
                                }
                            }
                            
                            if (testItem.Result == "NG" && index == 0)
                            {
                                MessageBox.Show($"点检测试NG ---》 返回,测试：{FailTimes++}/2，" +
                                        $"超过2次可以申请屏蔽点检，请及时联系设备进行点检程序优化");

                                return new ProcessResult(failProcessIndex);
                            }

                            if (index == 1)
                            {
                                var data = double.Parse(testItem.Value);
                                if ((data - FirstLeak) > (LeakStand * 1.1)
                                    || (data - FirstLeak) < (LeakStand * 0.9))
                                {
                                    MessageBoxButtons messButton = MessageBoxButtons.YesNoCancel;
                                    DialogResult ressss = MessageBox.Show(
                                        $"强制点检结果不合格：\n\r" +
                                        $"标准泄露{LeakStand}ml/min\n\r" +
                                        $"泄露1：{FirstLeak}ml/min\n\r" +
                                        $"泄露2：{data}ml/min\n\r" +
                                        $"差值超上下限10%，不予通过\n\r" +
                                        $"是否申请屏蔽气密强制点检？？？\n\r" +
                                        $"是--->申请品质解锁\n\r" +
                                        $"取消-->重新点检",
                                         "点检提示", messButton) ;
                                    if (ressss == DialogResult.Cancel)
                                    {
                                        return new ProcessResult(failProcessIndex);
                                    }

                                    AlarmFrom alarm = new AlarmFrom(
                                        AlarmType.NoSoptCheck,
                                        context.StationInfo.Station,
                                        $"气密点检({atfeqParams.SoptCheckProgram}通道)不过，申请屏蔽强制点检");
                                    alarm.ShowDialog();
                                }
                                else {

                                    MessageBox.Show($"强制点检结果合格：\n\r" +
                                        $"标准泄露{LeakStand}ml/min\n\r" +
                                        $"泄露1：{FirstLeak}ml/min\n\r" +
                                        $"泄露2：{data}ml/min\n\r" +
                                        $"符合差值上下限10%，予以通过");
                                }


                                database.RecordSpotCheck(
                                    new ParamValue("ProductName", context.StationInfo.ProductCode),
                                    new ParamValue("CheckName", "LeakTestSoptCheck"),
                                    new ParamValue("CheckResult", "OK"));

                                context.StationInfo.BackUpConfig = true;

                                NeedSoptCheck = false;
                                FailTimes = 1;
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }
                            else {

                                FirstLeak = double.Parse(testItem.Value);
                            }
                        }
                    }
                }
                #endregion

                #region 获取点检记录
                var spotcheckresult = database.GetSpotCheck(
                    new ParamValue("ProductName", context.StationInfo.ProductCode),
                    new ParamValue("CheckName", "LeakTestSoptCheck"));
                if (spotcheckresult.Success)
                {

                    double minutes = 10000000000000;
                    var time = DateTime.Now;

                    List<SpotCheckModle> spotchecks = JsonConvert.DeserializeObject<List<SpotCheckModle>>(spotcheckresult.Message);
                    for (int i = 0; i < spotchecks.Count; i++)
                    {

                        var temp = (DateTime.Now - spotchecks[i].CheckTime).TotalMinutes;
                        if (temp < minutes)
                        {
                            minutes = temp;
                            time = spotchecks[i].CheckTime;
                        }
                    }

                    if (minutes >= 720)
                    {

                        var tool = new UtilsTools();
                        tool.SetAlarm(false, false, true, true);
                        MessageBox.Show($"友情提示已经12小时没有点检过了，系统即将强制点检");
                        NeedSoptCheck = true;
                        tool.SetAlarm(true, false, false, false);
                    }
                    else {

                        context.Log.LogInfo($"最近有点检时间：{time},至今：{minutes / 60}H 记录，无需点检");
                        NeedSoptCheck = false;

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                }
                else
                {
                    //第一次气密点检
                    MessageBox.Show($"查询料号：{context.StationInfo.ProductCode} " +
                        $"点检记录失败：{spotcheckresult.Message} 下一台进行点检");
                    NeedSoptCheck = true;

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }
                #endregion

                return new ProcessResult(failProcessIndex);               
            }
            catch (Exception exception)
            {

                var driver = Driver(context.CurrentProc.Driver) as AteqF6Driver;
                driver.StopCycle();

                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = exception;
                context.Message = exception.Message;
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(exception);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("CheckUploadData", "校验数据")]
        [Param("FailProcess", DataType.String, "Finalize", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "next process if error")]
        public IProcessResult CheckUploadData(IProcedureContext context)
        {

            try
            {
                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);

                if (ResultCheck.ContainsKey(context.StationInfo.ProductSn)) {

                    //删除记录
                    ResultCheck.Remove(context.StationInfo.ProductSn);

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                return new ProcessResult(failProcessIndex);
            }
            catch (Exception exception)
            {

                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = exception;
                context.Message = exception.Message;
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);

                return new ProcessResult(errorProcessIndex);
            }
        }


        [ProcessHandler("LeakTestSoptCheckV2", "气密点检")]
        [Param("DriverName", DataType.String, "AteqF6", Description = "the name of Driver")]
        [Param("SetProductCode", DataType.String, "AC3AutoLeakTest", Description = "test program sequence, 1 to 15")]
        [Param("FailProcess", DataType.String, "Finalize", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "next process if error")]
        public IProcessResult LeakTestSoptCheckV2(IProcedureContext context)
        {

            try
            {
                var driver = Driver(context.CurrentProc.Param("DriverName")) as AteqF6Driver;
                var tools = new UtilsTools();
                var database = tools.GetDatabaseDriver();
                MesDriver mesDriver = new MesDriver();
                var mesenable = bool.Parse(context.BasicConfig.CheckIN);
                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                double FirstLeak = 0;
                double LeakStand = 0;

                if (context.StationInfo.NeedSoptCheck)
                {

                    NeedSoptCheck = context.StationInfo.NeedSoptCheck;
                    context.StationInfo.NeedSoptCheck = false;
                }

                AtfeqParamsModle atfeqParams = new AtfeqParamsModle();
                var ess = database.GetAteqParams(new ParamValue("ProductCode", context.StationInfo.ProductCode));
                if (ess.Success)
                {
                    atfeqParams = JsonConvert.DeserializeObject<AtfeqParamsModle>(ess.Message);
                }

                if (string.IsNullOrEmpty(atfeqParams.SoptCheckProgram))
                {

                    MessageBox.Show("未配置点检程序，请联系设备,配置方法:\n\r" +
                        "1、重启上位机，进入参数设置页面时候有一个点检程序，需要在上位机端配置\n\r" +
                        "2、在气密仪上确认或者新增上一步配置的点检程序(这步不会配置可以联系兵哥)");

                    return new ProcessResult(0);
                }

                #region 点检逻辑
                if (context.StationInfo.SpotCheck
                    || NeedSoptCheck)
                {
                    if (FailTimes > 2)
                    {

                        MessageBoxButtons messButton = MessageBoxButtons.YesNoCancel;
                        DialogResult ressss = MessageBox.Show(
                            $"点检不过：\n\r" +
                            $"是否申请屏蔽气密强制点检？？？\n\r" +
                            $"是--->申请品质解锁\n\r" +
                            $"取消-->重新点检",
                             "点检提示", messButton);
                        if (ressss == DialogResult.Cancel)
                        {
                            return new ProcessResult(failProcessIndex);
                        }

                        AlarmFrom alarm = new AlarmFrom(
                            AlarmType.NoSoptCheck,
                            context.StationInfo.Station,
                            $"气密点检({atfeqParams.SoptCheckProgram}通道)不过，申请屏蔽强制点检");
                        alarm.ShowDialog();

                        database.RecordSpotCheck(
                                    new ParamValue("ProductName", context.StationInfo.ProductCode),
                                    new ParamValue("CheckName", "LeakTestSoptCheck"),
                                    new ParamValue("CheckResult", "OK"));

                        NeedSoptCheck = false;
                        FailTimes = 1;
                        context.StationInfo.BackUpConfig = true;

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }

                    for (int index = 0; index < 2; index++)
                    {

                        //点检提示
                        if (index == 1)
                        {
                            tools.SetAlarm(false, false, true, true);
                            MessageBox.Show($"点检产品 请确认插上标漏 即将调用点检程序:" +
                                $"{atfeqParams.SoptCheckProgram}");
                            tools.SetAlarm(true, false, false, false);
                        }
                        else
                        {

                            //输入标漏值
                            tools.SetAlarm(false, false, true, true);
                            do
                            {

                                WriteCodeFrom from = new WriteCodeFrom("请输入标漏值");
                                from.ShowDialog();
                                try
                                {
                                    LeakStand = double.Parse(from.ProductSN);
                                    break;
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show($"输入标漏上的泄露规格值，" +
                                        $"输入格式有问题，" +
                                        $"请确认后重输入\n\r" +
                                        $"{ex}");
                                }
                            }
                            while (true);
                            tools.SetAlarm(true, false, false, false);
                        }

                        driver.StartCycle(new ParamValue("TestProgram",
                            short.Parse(atfeqParams.SoptCheckProgram)));

                        context.CurrentProc.Result = ProcessStatus.Pass;
                        do
                        {

                            var ress = driver.IsFinished();
                            if (ress.Success)
                            {
                                driver.StopCycle();
                                break;
                            }
                        }
                        while (true);

                        var result = driver.LoadTestItemResult(new ParamValue("ItemName", "PressureFill"));
                        if (result.Success)
                        {
                            var testItem = JsonConvert.DeserializeObject<TestItemModel>(result.Message);
                            context.Log.LogInfo($"气密数据(PressureFill)气压数据：{result.Message}");
                            if (mesenable)
                            {
                                //点检参数上下限没有意义
                                testItem.LimitMax = "--";
                                testItem.LimitMin = "--";

                                var res = mesDriver.UploadTestResult(
                                    new ParamValue("StationCode", context.BasicConfig.Station),
                                    new ParamValue("UserAccount", context.StationInfo.Worker),
                                    new ParamValue("WorkNo", "ASSEMBLE-SPOTCHECK"),
                                    new ParamValue("SerialNo", "ASSEMBLE-SPOTCHECK"),
                                    new ParamValue("TestData", result.Message)
                                );
                                if (res.Success)
                                {

                                    if (!ResultCheck.ContainsKey(context.StationInfo.ProductSn))
                                    {

                                        var lists = new List<TestItemModel>();
                                        ResultCheck.Add(context.StationInfo.ProductSn, lists);
                                    }
                                    ResultCheck[context.StationInfo.ProductSn].Add(testItem);

                                }
                                else
                                {

                                    tools.SetAlarm(false, false, true, true);
                                    MessageBox.Show($"MES上传气密数据异常:{res.Message}");
                                    tools.SetAlarm(true, false, false, false);
                                }
                            }

                            if (testItem.Result == "NG" && index == 0)
                            {
                                MessageBox.Show($"点检测试NG ---》 返回,测试：{FailTimes++}/2，" +
                                        $"超过2次可以申请屏蔽点检，请及时联系设备进行点检程序优化");

                                return new ProcessResult(failProcessIndex);
                            }
                        }

                        result = driver.LoadTestItemResult(new ParamValue("ItemName", "LeakTest"));
                        if (result.Success)
                        {
                            var testItem = JsonConvert.DeserializeObject<TestItemModel>(result.Message);
                            context.Log.LogInfo($"气密数据(LeakTest)泄漏量：{result.Message}");
                            if (mesenable)
                            {
                                //点检参数上下限没有意义
                                testItem.LimitMax = $"-{LeakStand}-{index + 1}-";
                                testItem.LimitMin = $"-{LeakStand}-{index + 1}-";
                                
                                var res = mesDriver.UploadTestResult(
                                    new ParamValue("StationCode", context.BasicConfig.Station),
                                    new ParamValue("UserAccount", context.StationInfo.Worker),
                                    new ParamValue("WorkNo", "ASSEMBLE-SPOTCHECK"),
                                    new ParamValue("SerialNo", "ASSEMBLE-SPOTCHECK"),
                                    new ParamValue("TestData", result.Message)
                                );
                                if (res.Success)
                                {
                                    if (!ResultCheck.ContainsKey(context.StationInfo.ProductSn))
                                    {

                                        var lists = new List<TestItemModel>();
                                        ResultCheck.Add(context.StationInfo.ProductSn, lists);
                                    }

                                    ResultCheck[context.StationInfo.ProductSn].Add(testItem);
                                }
                                else
                                {

                                    tools.SetAlarm(false, false, true, true);
                                    MessageBox.Show($"MES上传气密数据异常:{res.Message}");
                                    tools.SetAlarm(true, false, false, false);
                                }
                            }

                            if (testItem.Result == "NG" && index == 0)
                            {
                                MessageBox.Show($"点检测试NG ---》 返回,测试：{FailTimes++}/2，" +
                                        $"超过2次可以申请屏蔽点检，请及时联系设备进行点检程序优化");

                                return new ProcessResult(failProcessIndex);
                            }

                            if (index == 1)
                            {
                                var data = double.Parse(testItem.Value);
                                if ((data - FirstLeak) > (LeakStand * 1.1)
                                    || (data - FirstLeak) < (LeakStand * 0.9))
                                {
                                    MessageBoxButtons messButton = MessageBoxButtons.YesNoCancel;
                                    DialogResult ressss = MessageBox.Show(
                                        $"强制点检结果不合格：\n\r" +
                                        $"标准泄露{LeakStand}ml/min\n\r" +
                                        $"泄露1：{FirstLeak}ml/min\n\r" +
                                        $"泄露2：{data}ml/min\n\r" +
                                        $"差值超上下限10%，不予通过\n\r" +
                                        $"是否申请屏蔽气密强制点检？？？\n\r" +
                                        $"是--->申请品质解锁\n\r" +
                                        $"取消-->重新点检",
                                         "点检提示", messButton);
                                    if (ressss == DialogResult.Cancel)
                                    {
                                        return new ProcessResult(failProcessIndex);
                                    }

                                    AlarmFrom alarm = new AlarmFrom(
                                        AlarmType.NoSoptCheck,
                                        context.StationInfo.Station,
                                        $"气密点检({atfeqParams.SoptCheckProgram}通道)不过，申请屏蔽强制点检");
                                    alarm.ShowDialog();
                                }
                                else
                                {

                                    MessageBox.Show($"强制点检结果合格：\n\r" +
                                        $"标准泄露{LeakStand}ml/min\n\r" +
                                        $"泄露1：{FirstLeak}ml/min\n\r" +
                                        $"泄露2：{data}ml/min\n\r" +
                                        $"符合差值上下限10%，予以通过");
                                }


                                database.RecordSpotCheck(
                                    context.CurrentProc.Param("SetProductCode"),
                                    new ParamValue("CheckName", "LeakTestSoptCheck"),
                                    new ParamValue("CheckResult", "OK"));

                                context.StationInfo.BackUpConfig = true;

                                NeedSoptCheck = false;
                                FailTimes = 1;
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }
                            else
                            {

                                FirstLeak = double.Parse(testItem.Value);
                            }
                        }
                    }
                }
                #endregion

                #region 获取点检记录
                var spotcheckresult = database.GetSpotCheck(
                    context.CurrentProc.Param("SetProductCode"),
                    new ParamValue("CheckName", "LeakTestSoptCheck"));
                if (spotcheckresult.Success)
                {

                    double minutes = 10000000000000;
                    var time = DateTime.Now;

                    List<SpotCheckModle> spotchecks = JsonConvert.DeserializeObject<List<SpotCheckModle>>(spotcheckresult.Message);
                    for (int i = 0; i < spotchecks.Count; i++)
                    {

                        var temp = (DateTime.Now - spotchecks[i].CheckTime).TotalMinutes;
                        if (temp < minutes)
                        {
                            minutes = temp;
                            time = spotchecks[i].CheckTime;
                        }
                    }

                    if (minutes >= 720)
                    {

                        var tool = new UtilsTools();
                        tool.SetAlarm(false, false, true, true);
                        MessageBox.Show($"友情提示已经12小时没有点检过了，系统即将强制点检");
                        NeedSoptCheck = true;
                        tool.SetAlarm(true, false, false, false);
                    }
                    else
                    {

                        context.Log.LogInfo($"最近有点检时间：{time},至今：{minutes / 60}H 记录，无需点检");
                        NeedSoptCheck = false;

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                }
                else
                {
                    //第一次气密点检
                    MessageBox.Show($"查询料号：{context.CurrentProc.Param("SetProductCode")} " +
                        $"点检记录失败：{spotcheckresult.Message} 下一台进行点检");
                    NeedSoptCheck = true;

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }
                #endregion

                return new ProcessResult(failProcessIndex);
            }
            catch (Exception exception)
            {

                var driver = Driver(context.CurrentProc.Driver) as AteqF6Driver;
                driver.StopCycle();

                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = exception;
                context.Message = exception.Message;
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(exception);

                return new ProcessResult(errorProcessIndex);
            }
        }
    }
}
