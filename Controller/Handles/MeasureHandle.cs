using EvtApp.Controller.Drivers;
using EvtApp.Execption;
using EvtApp.modle.MOMInfoModel;
using EvtApp.Tools;
using EvtApp.Ui.Common;
using EvtApp.UI.Process;
using hzevt.Public.Model.Model;
using hzevt.Public.Model.Request;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Handles {

    [Bean(Type = typeof(IProcessController), Name = nameof(MeasureHandle))]
    [StationType(StationType.Common)]
    [ProcessController("MeasureHandle", "测量测距模块流程")]
    public class MeasureHandle : BaseDriverManager, IProcessController {

        private int CheckValuebyServer(string Station, string ProductCode, ProcessConfigType type, int num, ref double Max, ref double Min)
        {
            HzevtRequest hzevt = new HzevtRequest();
            int ret = 0;
            var res = hzevt.GetProcessConfigsByWorkcenter(Station);
            if (res.state == 1)
            {
                var list = JsonConvert.DeserializeObject<List<ProcessConfig>>(JsonConvert.SerializeObject(res.obj));
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].PRODUCTCODE == ProductCode && list[i].CONFIGTYPE == (int)type
                        && list[i].SORT == num)
                    {
                        Max = (double)list[i].MAXVALUE;
                        Min = (double)list[i].MINVALUE;
                        ret = 1;
                        break;
                    }
                }

            }

            return ret;
        }
        [ProcessHandler("Adam6217HeightMeasure", "6217高度测量")]
        [Param("DriverName", DataType.String, "Adam6217")]
        [Param("Num", DataType.String, "1")]
        [Param("Channel", DataType.String, "0")]
        [Param("MaxHigh", DataType.String, "100.0")]
        [Param("MinHigh", DataType.String, "68.0")]
        [Param("M", DataType.String, "68.0")]
        [Param("B", DataType.String, "-200.05")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult Adam6217HeightMeasure(IProcedureContext context) {
            try {

                var DriverName = context.CurrentProc.Param("DriverName");
                var Num = int.Parse(context.CurrentProc.Param("Num"));
                var Channel = int.Parse(context.CurrentProc.Param("Channel"));
                var MaxHigh = double.Parse(context.CurrentProc.Param("MaxHigh"));
                var MinHigh = double.Parse(context.CurrentProc.Param("MinHigh"));
                var M = double.Parse(context.CurrentProc.Param("M"));
                var B = double.Parse(context.CurrentProc.Param("B"));

                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                if (failProcessIndex < 0) {

                    failProcessIndex = context.CurrentProcIndex;
                }

                var driver = Driver(DriverName) as Adam6217Driver;
                if (driver == null) {

                    context.Message = $"Adam6217 {DriverName}：未配置，未找到！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                //如果EVT后台有配置优先从后台获取                
                var codee = context.StationInfo.ProductCode;
                var datalimit = CheckValuebyServer(
                    context.StationInfo.Station,
                    codee,
                    ProcessConfigType.PCBAHeight,
                    Num,
                    ref MaxHigh,
                    ref MinHigh
                    );
                if (datalimit == 0)
                {

                    var datalimitfrom = new CountdownFrom(3, $"数字化车间参数，工艺未配置，料号：{codee}  PCBAHeight,点位:{Num} 使用本地默认值");
                    datalimitfrom.ShowDialog();
                }
                else {

                    context.Log.LogInfo($" 激光检测服务端参数：{context.StationInfo.ProductCode},Num:{Num}，Max:{MaxHigh},Min:{MinHigh}");
                }

                //获取测量值
                var value = new ParamValue("Value", 80);
                var ret = driver.GetData(new ParamValue("Channel", Channel), value);
                if (ret.Success) {

                    var temp = double.Parse(value);
                    var data = M * temp + B;

                    context.Log.LogInfo($"{context.StationInfo.ProductSn}:点位：{Num}；High：{data}");
                    
                    //插入数据库
                    var tools = new UtilsTools();
                    var database = tools.GetDatabaseDriver();
                    database.RecordMeasureData(                              
                        new ParamValue("ProductSn", context.StationInfo.ProductSn),                                
                        new ParamValue("Adam6217", "Adam6217"),                                
                        context.CurrentProc.Param("Num"),                               
                        context.CurrentProc.Param("MaxHigh"),         
                        context.CurrentProc.Param("MinHigh"),
                        new ParamValue("Data", $"{data}")        
                        );

                    //点激光测量流程通过
                    if (data >= MinHigh && data <= MaxHigh) {

                        context.Result = ProcessStatus.Pass;
                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }

                    //报警解锁
                    AlarmFrom Alarm = new AlarmFrom(AlarmType.PointLaser_Measurement_NG, context.StationInfo.Station);
                    Alarm.ShowDialog();
                    context.Result = ProcessStatus.Fail;

                    //未配置失败流程允许品质手动判定OK
                    if (failProcessIndex == context.CurrentProcIndex) {

                        MessageBoxButtons messButton = MessageBoxButtons.YesNo;
                        DialogResult result = MessageBox.Show($"测量异常或线路异常，是否请求品质(只有品质有权限，谢谢)人工确认复判放行\n\r" +
                            $"是 -------> 联系品质人工确认放行\n\r" +
                            $"否 -------> 系统重测", "提示", messButton);
                        if (result == DialogResult.Yes) {

                            Alarm = new AlarmFrom(AlarmType.PointLaser_Measurement_Judge, context.StationInfo.Station);
                            Alarm.ShowDialog();

                            result = MessageBox.Show($"人工判定是否符合范围\n\r" +
                                $"是 -------> 确认无误，系统正常进行下一步\n\r" +
                                $"否 -------> 系统判定NG", "提示", messButton);
                            if (result == DialogResult.Yes) {

                                context.Result = ProcessStatus.Pass;
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            } 
                            else {

                                var mes = new MesDriver();
                                do
                                {
                                    var ress = mes.Sn_Pass_Staion(
                                    new ParamValue("ModelNo", context.StationInfo.Mo),
                                    new ParamValue("SerialNo", context.StationInfo.ProductSn),
                                    new ParamValue("Station", context.StationInfo.Station),
                                    new ParamValue("ResultStr", "NG"),
                                    new ParamValue("Ng_Code", "A01"),
                                    new ParamValue("Ng_Info", "测量NG"),
                                    new ParamValue("PersonName", context.StationInfo.Worker)
                                );
                                    if (ress.Success && ress.Message.Contains("OK"))
                                    {

                                        context.Result = ProcessStatus.Pass;

                                        return new ProcessResult(0);
                                    }

                                    var from = new  CountdownFrom(5, $"NG 过站失败 {ress.Message} 重新尝试");
                                    from.ShowDialog();
                                }
                                while (true);
                            }
                        }
                    }

                } 
                else {

                    MessageBox.Show("点激光测量异常！！！");
                    ErrHandle.SendWarnMsg($"点激光6217测量报错：{ret.Message}", context.BasicConfig.Station);
                }

                context.Result = ProcessStatus.Fail;
                
                return new ProcessResult(failProcessIndex);

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("Adam6217tMeasure", "6217模块测量,优先使用该模块")]
        [Param("DriverName", DataType.String, "Adam6217")]
        [Param("MeasureName", DataType.String, "1号点激光")]
        [Param("Num", DataType.String, "1")]
        [Param("Channel", DataType.String, "0")]
        [Param("MaxHigh", DataType.String, "100.0")]
        [Param("MinHigh", DataType.String, "68.0")]
        [Param("M", DataType.String, "68.0")]
        [Param("B", DataType.String, "-200.05")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult Adam6217Measure(IProcedureContext context) {
            try {

                var DriverName = context.CurrentProc.Param("DriverName");
                var Num = int.Parse(context.CurrentProc.Param("Num"));
                var Channel = int.Parse(context.CurrentProc.Param("Channel"));
                var MaxHigh = double.Parse(context.CurrentProc.Param("MaxHigh"));
                var MinHigh = double.Parse(context.CurrentProc.Param("MinHigh"));
                var M = double.Parse(context.CurrentProc.Param("M"));
                var B = double.Parse(context.CurrentProc.Param("B"));

                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                if (failProcessIndex < 0) {

                    failProcessIndex = context.CurrentProcIndex;
                }

                var driver = Driver(DriverName) as Adam6217Driver;
                if (driver == null) {

                    context.Message = $"Adam6217 {DriverName}：未配置，未找到！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                //如果EVT后台有配置优先从后台获取                

                //获取测量值
                var value = new ParamValue("Value", 80);
                var ret = driver.GetData(new ParamValue("Channel", Channel), value);
                if (ret.Success) {

                    var temp = double.Parse(value);
                    var data = M * temp + B;

                    context.Log.LogInfo($"{context.StationInfo.ProductSn}:点位：{Num}；High：{data}");

                    //插入数据库
                    var tools = new UtilsTools();
                    var database = tools.GetDatabaseDriver();
                    database.RecordMeasureData(
                        new ParamValue("ProductSn", context.StationInfo.ProductSn),
                        context.CurrentProc.Param("MeasureName"),
                        context.CurrentProc.Param("Num"),
                        context.CurrentProc.Param("MaxHigh"),
                        context.CurrentProc.Param("MinHigh"),
                        new ParamValue("Data", $"{data}")
                        );

                    //测量流程通过
                    if (data >= MinHigh && data <= MaxHigh) {

                        context.Result = ProcessStatus.Pass;
                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }

                    //报警解锁
                    AlarmFrom Alarm = new AlarmFrom(AlarmType.PointLaser_Measurement_NG, context.StationInfo.Station);
                    Alarm.ShowDialog();
                    context.Result = ProcessStatus.Fail;

                    //未配置失败流程允许品质手动判定OK
                    if (failProcessIndex == context.CurrentProcIndex) {

                        MessageBoxButtons messButton = MessageBoxButtons.YesNo;
                        DialogResult result = MessageBox.Show($"测量异常或线路异常，是否请求品质(只有品质有权限，谢谢)人工确认复判放行\n\r" +
                            $"是 -------> 联系品质人工确认放行\n\r" +
                            $"否 -------> 系统重测", "提示", messButton);
                        if (result == DialogResult.Yes) {

                            Alarm = new AlarmFrom(AlarmType.PointLaser_Measurement_Judge, context.StationInfo.Station);
                            Alarm.ShowDialog();

                            result = MessageBox.Show($"人工判定是否符合范围\n\r" +
                                $"是 -------> 确认无误，系统正常进行下一步\n\r" +
                                $"否 -------> 系统判定NG", "提示", messButton);
                            if (result == DialogResult.Yes) {

                                context.Result = ProcessStatus.Pass;
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            } else {

                                var mes = new MesDriver();
                                mes.Sn_Pass_Staion(
                                    new ParamValue("ModelNo", context.StationInfo.Mo),
                                    new ParamValue("SerialNo", context.StationInfo.ProductSn),
                                    context.CurrentProc.Param("Station"),
                                    new ParamValue("ResultStr", "NG"),
                                    new ParamValue("Ng_Code", "A01"),
                                    new ParamValue("Ng_Info", "测量异常，人工判定NG"),
                                    new ParamValue("PersonName", context.StationInfo.UnlockUser)
                                );
                                context.Result = ProcessStatus.Pass;

                                return new ProcessResult(0);
                            }
                        }
                    }

                } else {

                    MessageBox.Show("点激光测量异常！！！");
                    ErrHandle.SendWarnMsg($"点激光6217测量报错：{ret.Message}", context.BasicConfig.Station);
                }

                context.Result = ProcessStatus.Fail;

                return new ProcessResult(failProcessIndex);

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("KeyenceDLENMeasure", "基恩士线激光测量")]
        [Param("DriverName", DataType.String, "KeyenceDLE")]
        [Param("Num", DataType.String, "1")]
        [Param("Program", DataType.String, "1")]
        [Param("WaitSeconds", DataType.String, "3")]
        [Param("ToolsCount", DataType.String, "1")]
        [Param("MaxHigh", DataType.String, "100.0")]
        [Param("MinHigh", DataType.String, "68.0")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult KeyenceDLENMeasure(IProcedureContext context) {
            try {

                var DriverName = context.CurrentProc.Param("DriverName");
                var Num = int.Parse(context.CurrentProc.Param("Num"));
                var MaxHigh = double.Parse(context.CurrentProc.Param("MaxHigh"));
                var MinHigh = double.Parse(context.CurrentProc.Param("MinHigh"));
                var ToolsCount = double.Parse(context.CurrentProc.Param("ToolsCount"));
                var waittime = int.Parse(context.CurrentProc.Param("WaitSeconds"));


                List<string> msgs;
                var delmsg = "";

                var driver = Driver(DriverName) as TcpClientDriver;
                if (driver == null) {

                    context.Message = $"TcpClientDriver {DriverName}：未配置，未找到！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                //清除历史数据
                driver.TcpClientCleMsg();

                //获取测量值
                var commod = int.Parse(context.CurrentProc.Param("Program").Value);
                var setprogram = $"SW,01,163,+0000000{commod.ToString("00")}\r\n";
                var failtimes = 0;

                //Step1:设置切换线激光程序
                driver.TcpClienSendMsg(new ParamValue("Msg", setprogram));
                context.Log.LogInfo($"发送线激光切换指令：{setprogram}");              
                do {
                    
                    var temp = driver.TcpClientGetMsg().Message;
                    if (!string.IsNullOrEmpty(temp)) {
                        msgs = JsonConvert.DeserializeObject<List<string>>(temp);
                        if (UtilsTools.CheckTcpMsg(msgs, "SW,01,163", ref delmsg)) {

                            context.Log.LogInfo($"接收线激光切换响应：{delmsg}");
                            //driver.TcpClientCleMsg();
                            failtimes = 0;
                            break;
                        }
                    }
                    UtilsTools.Delay(100);

                    if (failtimes == 90) {

                        //MessageBox.Show("发送线激光切换指令未响应");
                    }
                }
                while (failtimes++ < 100);

                //Step2:等待激光测量完毕
                UtilsTools.Delay(waittime*1000);

                //Step3:读取测量结果               
                driver.TcpClienSendMsg(new ParamValue("Msg", "SR,01,036\r\n"));
                context.Log.LogInfo($"发送读取检测检测结果：SR,01,036");
                var trytimes = 0;
                do {
                    
                    var temp = driver.TcpClientGetMsg().Message;
                    if (!string.IsNullOrEmpty(temp)) {
                        
                        msgs = JsonConvert.DeserializeObject<List<string>>(temp);
                        if (UtilsTools.CheckTcpMsg(msgs, "SR,01,036,+000000001", ref delmsg)) {

                            context.Log.LogInfo($"接收线激光检测结果：{delmsg}");
                            failtimes = 0;
                            break;
                        }

                        if ((UtilsTools.CheckTcpMsg(msgs, "SR,01,036,+000000000", ref delmsg) 
                            && trytimes >= 50) || failtimes >= 90) {

                            if (failtimes == 90) {

                                MessageBox.Show("未收到检测结果");
                            }

                            //context.Log.LogInfo($"接收线激光切换响应：{delmsg}");
                            //driver.TcpClientCleMsg();
                            failtimes = 0;

                            AlarmFrom alarm = new AlarmFrom(
                                AlarmType.PointLaser_Measurement_Judge,
                                context.StationInfo.Station,
                                $"线激光检测NG，请人工介入判定，如不合格或者无法调整请打不良!");
                            alarm.ShowDialog();

                            MessageBoxButtons messButton = MessageBoxButtons.YesNo;
                            var result = MessageBox.Show($"人工判定是否符合范围\n\r" +
                                $"是 -------> 确认无误，系统正常进行下一步\n\r" +
                                $"否 -------> 系统判定NG", "提示", messButton);
                            if (result == DialogResult.Yes) {

                                context.Result = ProcessStatus.Pass;
                            }
                            else {

                                var mes = new MesDriver();
                                do {
                                    
                                    var ress = mes.Sn_Pass_Staion(
                                        new ParamValue("ModelNo", context.StationInfo.Mo),
                                        new ParamValue("SerialNo", context.StationInfo.ProductSn),
                                        new ParamValue("Station", context.StationInfo.Station),
                                        new ParamValue("ResultStr", "NG"),
                                        new ParamValue("Ng_Code", "A01"),
                                        new ParamValue("Ng_Info", "线激光测量异常，人工判定NG"),
                                        new ParamValue("PersonName", context.StationInfo.UnlockUser)
                                    );
                                    if (ress.Message.Contains("NG"))
                                    {

                                        MessageBox.Show($"打不良失败：{ress.Message}");
                                    }
                                    else {

                                        break;
                                    }
                                }
                                while (true);

                                context.Result = ProcessStatus.Pass;

                                return new ProcessResult(0);
                            }

                            break;
                        }
                    }

                    UtilsTools.Delay(100);
                    trytimes++;
                }
                while (failtimes++ < 100);

                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(context.CurrentProcIndex);
            }
        }

        [ProcessHandler("KeyenceDLENMeasureV2", "基恩士线激光测量")]
        [Param("DriverName", DataType.String, "KeyenceDLE")]
        [Param("Num", DataType.String, "1")]
        [Param("Program", DataType.String, "1")]
        [Param("WaitSeconds", DataType.String, "3")]
        [Param("ToolsCount", DataType.String, "1")]
        [Param("MaxHigh", DataType.String, "100.0")]
        [Param("MinHigh", DataType.String, "68.0")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult KeyenceDLENMeasureV2(IProcedureContext context)
        {
            try
            {

                var DriverName = context.CurrentProc.Param("DriverName");
                var Num = int.Parse(context.CurrentProc.Param("Num"));
                var MaxHigh = double.Parse(context.CurrentProc.Param("MaxHigh"));
                var MinHigh = double.Parse(context.CurrentProc.Param("MinHigh"));
                var ToolsCount = double.Parse(context.CurrentProc.Param("ToolsCount"));
                var waittime = int.Parse(context.CurrentProc.Param("WaitSeconds"));

                double min = 0;
                double max = 0;
                double measurement = 0;

                List<string> msgs;
                var delmsg = "";

                var driver = Driver(DriverName) as TcpClientDriver;
                if (driver == null)
                {

                    context.Message = $"TcpClientDriver {DriverName}：未配置，未找到！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                //清除历史数据
                driver.TcpClientCleMsg();

                //获取测量值
                var commod = int.Parse(context.CurrentProc.Param("Program").Value);
                var setprogram = $"SW,01,163,+0000000{commod.ToString("00")}\r\n";
                var failtimes = 0;

                //Step1:设置切换线激光程序
                driver.TcpClienSendMsg(new ParamValue("Msg", setprogram));
                context.Log.LogInfo($"发送线激光切换指令：{setprogram}");
                do
                {

                    var temp = driver.TcpClientGetMsg().Message;
                    if (!string.IsNullOrEmpty(temp))
                    {
                        msgs = JsonConvert.DeserializeObject<List<string>>(temp);
                        if (UtilsTools.CheckTcpMsg(msgs, "SW,01,163", ref delmsg))
                        {

                            context.Log.LogInfo($"接收线激光切换响应：{delmsg}");
                            //driver.TcpClientCleMsg();
                            failtimes = 0;
                            break;
                        }
                    }
                    UtilsTools.Delay(100);

                    if (failtimes == 90)
                    {

                        //MessageBox.Show("发送线激光切换指令未响应");
                    }
                }
                while (failtimes++ < 100);

                //Step2:等待激光测量完毕
                UtilsTools.Delay(waittime * 1000);

                //Step3:读取最大值      
                driver.TcpClienSendMsg(new ParamValue("Msg", "SW,01,165,+000000005\r\n"));
                context.Log.LogInfo($"发送读取检测检测结果：SW,01,165,+000000005");
                var trytimes = 0;
                UtilsTools.Delay(500);
                driver.TcpClientCleMsg();
                driver.TcpClienSendMsg(new ParamValue("Msg", "SR,01,167\r\n"));
                UtilsTools.Delay(500);
                do
                {
                    var temp = driver.TcpClientGetMsg().Message;
                    if (!string.IsNullOrEmpty(temp))
                    {
                        var getstat = false;
                        msgs = JsonConvert.DeserializeObject<List<string>>(temp);
                        foreach (var tmpstr in msgs)
                        {
                            
                            string[] data = tmpstr.Split(',');
                            if (data.Length >= 3)
                            {
                                if (data[2] == "167")
                                {
                                    string thresholdStr = data.Last().Replace("\r\n", "");
                                    max = Convert.ToDouble(thresholdStr) / 100.0;
                                    getstat = true;
                                    break;
                                }
                            }
                        }

                        if (getstat)
                        {
                            break;
                        }


                        if (failtimes >= 90)
                        {

                            if (failtimes == 90)
                            {

                                MessageBox.Show("未收到检测结果");
                            }

                            context.Log.LogInfo($"接收线激光切换响应：{delmsg}");
                            //driver.TcpClientCleMsg();
                            failtimes = 0;

                            AlarmFrom alarm = new AlarmFrom(
                                AlarmType.PointLaser_Measurement_Judge,
                                context.StationInfo.Station,
                                $"线激光检测NG，请人工介入判定，如不合格或者无法调整请打不良!");
                            alarm.ShowDialog();

                            MessageBoxButtons messButton = MessageBoxButtons.YesNo;
                            var result = MessageBox.Show($"人工判定是否符合范围\n\r" +
                                $"是 -------> 确认无误，系统正常进行下一步\n\r" +
                                $"否 -------> 系统判定NG", "提示", messButton);
                            if (result == DialogResult.Yes)
                            {

                                context.Result = ProcessStatus.Pass;
                            }
                            else
                            {

                                var mes = new MesDriver();
                                do
                                {
                                    if (context.StationInfo.SpotCheck)
                                    {

                                        MessageBox.Show("点检产品无需过站");
                                        context.Log.LogInfo("点检产品无需过站：" + " SN：" + context.StationInfo.ProductSn);
                                        break;
                                    }

                                    var ress = mes.Sn_Pass_Staion(
                                        new ParamValue("ModelNo", context.StationInfo.Mo),
                                        new ParamValue("SerialNo", context.StationInfo.ProductSn),
                                        new ParamValue("Station", context.StationInfo.Station),
                                        new ParamValue("ResultStr", "NG"),
                                        new ParamValue("Ng_Code", "A01"),
                                        new ParamValue("Ng_Info", "线激光测量异常，人工判定NG"),
                                        new ParamValue("PersonName", context.StationInfo.UnlockUser)
                                    );
                                    if (ress.Message.Contains("NG"))
                                    {

                                        MessageBox.Show($"打不良失败：{ress.Message}");
                                    }
                                    else
                                    {

                                        break;
                                    }
                                }
                                while (true);

                                context.Result = ProcessStatus.Pass;

                                return new ProcessResult(0);
                            }

                            break;
                        }
                    }

                    UtilsTools.Delay(100);
                    trytimes++;
                }
                while (failtimes++ < 100);

                //Step4:读取最小值      
                driver.TcpClienSendMsg(new ParamValue("Msg", "SW,01,165,+000000004\r\n"));
                context.Log.LogInfo($"发送读取检测检测结果：SW,01,165,+000000004");
                trytimes = 0;
                UtilsTools.Delay(500);
                driver.TcpClientCleMsg();
                driver.TcpClienSendMsg(new ParamValue("Msg", "SR,01,167\r\n"));
                UtilsTools.Delay(500);
                do
                {
                    var getstat = false;
                    var temp = driver.TcpClientGetMsg().Message;
                    if (!string.IsNullOrEmpty(temp))
                    {
                        msgs = JsonConvert.DeserializeObject<List<string>>(temp);
                        foreach (var tmpstr in msgs) {

                            string[] data = tmpstr.Split(',');
                            if (data.Length >= 3)
                            {
                                if (data[2] == "167")
                                {
                                    string thresholdStr = data.Last().Replace("\r\n", "");
                                    min = Convert.ToDouble(thresholdStr) / 100.0;
                                    getstat = true;
                                    break;
                                }
                            }
                        }

                        if (getstat) {
                            break;
                        }

                        if (failtimes >= 90)
                        {

                            if (failtimes == 90)
                            {

                                MessageBox.Show("未收到检测结果");
                            }

                            context.Log.LogInfo($"接收线激光切换响应：{delmsg}");
                            //driver.TcpClientCleMsg();
                            failtimes = 0;

                            AlarmFrom alarm = new AlarmFrom(
                                AlarmType.PointLaser_Measurement_Judge,
                                context.StationInfo.Station,
                                $"线激光检测NG，请人工介入判定，如不合格或者无法调整请打不良!");
                            alarm.ShowDialog();

                            MessageBoxButtons messButton = MessageBoxButtons.YesNo;
                            var result = MessageBox.Show($"人工判定是否符合范围\n\r" +
                                $"是 -------> 确认无误，系统正常进行下一步\n\r" +
                                $"否 -------> 系统判定NG", "提示", messButton);
                            if (result == DialogResult.Yes)
                            {

                                context.Result = ProcessStatus.Pass;
                            }
                            else
                            {

                                var mes = new MesDriver();
                                do
                                {
                                    if (context.StationInfo.SpotCheck)
                                    {

                                        MessageBox.Show("点检产品无需过站");
                                        context.Log.LogInfo("点检产品无需过站：" + " SN：" + context.StationInfo.ProductSn);
                                        break;
                                    }

                                    var ress = mes.Sn_Pass_Staion(
                                        new ParamValue("ModelNo", context.StationInfo.Mo),
                                        new ParamValue("SerialNo", context.StationInfo.ProductSn),
                                        new ParamValue("Station", context.StationInfo.Station),
                                        new ParamValue("ResultStr", "NG"),
                                        new ParamValue("Ng_Code", "A01"),
                                        new ParamValue("Ng_Info", "线激光测量异常，人工判定NG"),
                                        new ParamValue("PersonName", context.StationInfo.UnlockUser)
                                    );
                                    if (ress.Message.Contains("NG"))
                                    {

                                        MessageBox.Show($"打不良失败：{ress.Message}");
                                    }
                                    else
                                    {

                                        break;
                                    }
                                }
                                while (true);

                                context.Result = ProcessStatus.Pass;

                                return new ProcessResult(0);
                            }

                            break;
                        }
                    }

                    UtilsTools.Delay(100);
                    trytimes++;
                }
                while (failtimes++ < 100);

                //获取数据
                driver.TcpClientCleMsg();
                driver.TcpClienSendMsg(new ParamValue("Msg", "m0\r\n"));
                trytimes = 0;
                do
                {
                    var getstat = false;
                    var temp = driver.TcpClientGetMsg().Message;
                    if (!string.IsNullOrEmpty(temp))
                    {

                        msgs = JsonConvert.DeserializeObject<List<string>>(temp);
                        foreach (var tmpstr in msgs)
                        {
                            string measurementStr3 = "";
                            string measurementStr5 = "";
                            double measurement3 = 0;
                            double measurement5 = 0;
                            if (tmpstr.Length >= 57)
                            {
                                measurementStr3 = tmpstr.Substring(25, 10);
                                measurementStr5 = tmpstr.Substring(47, 10);
                                measurement3 = Convert.ToDouble(measurementStr3) / 100;
                                measurement5 = Convert.ToDouble(measurementStr5) / 100;
                                measurement = (measurement3 + measurement5) / 2;
                                getstat = true;
                            }
                        }

                        if (getstat)
                        {
                            break;
                        }

                        if (failtimes >= 90)
                        {

                            if (failtimes == 90)
                            {

                                MessageBox.Show("未收到检测结果");
                            }

                            context.Log.LogInfo($"接收线激光切换响应：{delmsg}");
                            //driver.TcpClientCleMsg();
                            failtimes = 0;

                            AlarmFrom alarm = new AlarmFrom(
                                AlarmType.PointLaser_Measurement_Judge,
                                context.StationInfo.Station,
                                $"线激光检测NG，请人工介入判定，如不合格或者无法调整请打不良!");
                            alarm.ShowDialog();

                            MessageBoxButtons messButton = MessageBoxButtons.YesNo;
                            var result = MessageBox.Show($"人工判定是否符合范围\n\r" +
                                $"是 -------> 确认无误，系统正常进行下一步\n\r" +
                                $"否 -------> 系统判定NG", "提示", messButton);
                            if (result == DialogResult.Yes)
                            {

                                context.Result = ProcessStatus.Pass;
                            }
                            else
                            {

                                var mes = new MesDriver();
                                do
                                {
                                    if (context.StationInfo.SpotCheck)
                                    {

                                        MessageBox.Show("点检产品无需过站");
                                        context.Log.LogInfo("点检产品无需过站：" + " SN：" + context.StationInfo.ProductSn);
                                        break;
                                    }

                                    var ress = mes.Sn_Pass_Staion(
                                        new ParamValue("ModelNo", context.StationInfo.Mo),
                                        new ParamValue("SerialNo", context.StationInfo.ProductSn),
                                        new ParamValue("Station", context.StationInfo.Station),
                                        new ParamValue("ResultStr", "NG"),
                                        new ParamValue("Ng_Code", "A01"),
                                        new ParamValue("Ng_Info", "线激光测量异常，人工判定NG"),
                                        new ParamValue("PersonName", context.StationInfo.UnlockUser)
                                    );
                                    if (ress.Message.Contains("NG"))
                                    {

                                        MessageBox.Show($"打不良失败：{ress.Message}");
                                    }
                                    else
                                    {

                                        break;
                                    }
                                }
                                while (true);

                                context.Result = ProcessStatus.Pass;

                                return new ProcessResult(0);
                            }

                            break;
                        }
                    }

                    UtilsTools.Delay(100);
                    trytimes++;
                }
                while (failtimes++ < 100);

                context.Log.LogInfo($"{context.StationInfo.ProductSn}->{Num}号线激光:" +
                    $"Max:{max}；Min:{min}；Measurement：{measurement}");

                var tools = new UtilsTools();
                var database = tools.GetDatabaseDriver();
                database.RecordMeasureData(
                    new ParamValue("ProductSn", context.StationInfo.ProductSn),
                    new ParamValue("MeasureName", "线激光"),
                    context.CurrentProc.Param("Num"),
                    new ParamValue("Max", $"{max}"),
                    new ParamValue("Min", $"{min}"),
                    new ParamValue("Data", $"{measurement}")
                    );

                if (measurement > max || measurement < min) {

                    AlarmFrom alarm = new AlarmFrom(
                                AlarmType.PointLaser_Measurement_Judge,
                                context.StationInfo.Station,
                                $"线激光检测NG，请人工介入判定，如不合格或者无法调整请打不良!");
                    alarm.ShowDialog();

                    MessageBoxButtons messButton = MessageBoxButtons.YesNo;
                    var result = MessageBox.Show($"人工判定是否符合范围\n\r" +
                        $"是 -------> 确认无误，系统正常进行下一步\n\r" +
                        $"否 -------> 系统判定NG", "提示", messButton);
                    if (result == DialogResult.Yes)
                    {
                        
                        context.Result = ProcessStatus.Pass;
                    }
                    else
                    {

                        var mes = new MesDriver();
                        do
                        {
                            if (context.StationInfo.SpotCheck)
                            {

                                MessageBox.Show("点检产品无需过站");
                                context.Log.LogInfo("点检产品无需过站：" + " SN：" + context.StationInfo.ProductSn);
                                break;
                            }
                            var ress = mes.Sn_Pass_Staion(
                                new ParamValue("ModelNo", context.StationInfo.Mo),
                                new ParamValue("SerialNo", context.StationInfo.ProductSn),
                                new ParamValue("Station", context.StationInfo.Station),
                                new ParamValue("ResultStr", "NG"),
                                new ParamValue("Ng_Code", "A01"),
                                new ParamValue("Ng_Info", "线激光测量异常，人工判定NG"),
                                new ParamValue("PersonName", context.StationInfo.UnlockUser)
                            );
                            if (ress.Message.Contains("NG"))
                            {

                                MessageBox.Show($"打不良失败：{ress.Message}");
                            }
                            else
                            {

                                break;
                            }
                        }
                        while (true);

                        context.Result = ProcessStatus.Pass;

                        return new ProcessResult(0);
                    }
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(context.CurrentProcIndex);
            }
        }

        [ProcessHandler("KeyenceDLENOpen", "基恩士线激光开启")]
        [Param("DriverName", DataType.String, "KeyenceDLE")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult KeyenceDLENOpen(IProcedureContext context) {
            try {

                List<string> msgs;
                var delmsg = "";

                var DriverName = context.CurrentProc.Param("DriverName");
                var driver = Driver(DriverName) as TcpClientDriver;
                if (driver == null) {

                    context.Message = $"TcpClientDriver {DriverName}：未配置，未找到！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                //清除历史数据
                driver.TcpClientCleMsg();

                //获取测量值
                var opencmd = "SW,01,162,+000000000\r\n";
                var failtimes = 0;

                //打开线激光
                driver.TcpClienSendMsg(new ParamValue("Msg", opencmd));
                context.Log.LogInfo($"发送线激光开启指令：{opencmd}");
                do {

                    UtilsTools.Delay(100);
                    var temp = driver.TcpClientGetMsg().Message;
                    if (!string.IsNullOrEmpty(temp)) {
                        msgs = JsonConvert.DeserializeObject<List<string>>(temp);
                        if (UtilsTools.CheckTcpMsg(msgs, "SW,01,162", ref delmsg)) {

                            context.Log.LogInfo($"接收线激光开启响应：{delmsg}");
                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }
                    }

                    if (failtimes == 100) {
                        MessageBox.Show("开启线激光未响应");
                    }
                }
                while (failtimes++ < 100);

                return new ProcessResult(context.CurrentProcIndex);
            } 
            catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(context.CurrentProcIndex);
            }
        }

        [ProcessHandler("KeyenceDLENClose", "基恩士线激光关闭")]
        [Param("DriverName", DataType.String, "KeyenceDLE")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult KeyenceDLENClose(IProcedureContext context) {
            try {

                List<string> msgs;
                var delmsg = "";

                var DriverName = context.CurrentProc.Param("DriverName");
                var driver = Driver(DriverName) as TcpClientDriver;
                if (driver == null) {

                    context.Message = $"TcpClientDriver {DriverName}：未配置，未找到！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                //清除历史数据
                driver.TcpClientCleMsg();

                //获取测量值
                var closecmd = "SW,01,162,+000000001\r\n";
                var failtimes = 0;

                //关闭线激光
                do {


                    driver.TcpClienSendMsg(new ParamValue("Msg", closecmd));
                    UtilsTools.Delay(100);

                    var temp = driver.TcpClientGetMsg().Message;
                    if (!string.IsNullOrEmpty(temp)) {
                        msgs = JsonConvert.DeserializeObject<List<string>>(temp);
                        if (UtilsTools.CheckTcpMsg(msgs, "SW,01,162", ref delmsg)) {

                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }
                    }

                    if (failtimes == 90) {


                    }
                }
                while (failtimes++ < 100);

                return new ProcessResult(context.CurrentProcIndex);
            } 
            catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(context.CurrentProcIndex);
            }
        }


        [ProcessHandler("Keyence3DMeasure", "基恩士3D激光测量")]
        [Param("DriverName", DataType.String, "Keyence3D")]
        [Param("Program", DataType.String, "1")]
        [Param("WaitSeconds", DataType.String, "1")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult Keyence3DMeasure(IProcedureContext context)
        {
            try
            {
                var DriverName = context.CurrentProc.Param("DriverName");
                var program = int.Parse(context.CurrentProc.Param("Program"));
                var waittime = int.Parse(context.CurrentProc.Param("WaitSeconds")); 

                var driver = Driver(DriverName) as TcpClientDriver;
                if (driver == null)
                {

                    context.Message = $"TcpClientDriver {DriverName}：未配置，未找到！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                //清除历史数据
                driver.TcpClientCleMsg();
                var failtimes = 0;
                bool isOK = false;

                //Step1:设置切换线激光程序
                // 方式1：完全对应的匿名类型
                var rangeCmd = new RangeCmd();
                rangeCmd.cmd = "TS" + program;
                if (!driver.Connected)
                {
                    driver.Connect();
                }

                var ret = driver.TcpClienSendMsg(new ParamValue("Msg", JsonConvert.SerializeObject(rangeCmd)));
                if (!ret.Success)
                {

                    //通知
                    ErrHandle.SendWarnMsg($"发送视觉检测失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                    return new ProcessResult(context.CurrentProcIndex);
                }

                context.Log.LogInfo($"发送激光检测指令：{JsonConvert.SerializeObject(rangeCmd)}");
                do
                {

                    var temp = driver.TcpClientGetMsg().Message;
                    if (!string.IsNullOrEmpty(temp))
                    {
                        // 第一步：直接解析接收到的字符串
                        string jsonString = temp; // 这里可能已经是正确的 JSON 字符串

                        // 第二步：解析为字符串数组
                        List<string> stringArray = JsonConvert.DeserializeObject<List<string>>(jsonString);

                        // 第三步：解析每个内部 JSON 字符串
                        List<Result> results = new List<Result>();

                        foreach (string innerJson in stringArray)
                        {
                            Result result = JsonConvert.DeserializeObject<Result>(innerJson);
                            if (result != null)
                            {
                                isOK = result.isOK; 
                            }
                          
                        }
                        break;
                    }
                    UtilsTools.Delay(100);

                    if (failtimes >0 && failtimes % 180 == 0 )
                    {

                        MessageBox.Show("发送激光指令未响应");

                        //客户端重连
                        driver?.Disconnect();
                        driver?.Connect();

                        driver.TcpClienSendMsg(new ParamValue("Msg", JsonConvert.SerializeObject(rangeCmd)));

                    }
                    failtimes++;
                }
                while (failtimes / 180 <= 3);

                //Step2:等待激光测量完毕
                UtilsTools.Delay(waittime * 1000);


                if (!isOK)
                {

                    AlarmFrom alarm = new AlarmFrom(
                                AlarmType.PointLaser_Measurement_Judge,
                                context.StationInfo.Station,
                                $"3D激光检测NG，请人工介入判定，如不合格或者无法调整请打不良!");
                    alarm.ShowDialog();

                    MessageBoxButtons messButton = MessageBoxButtons.YesNo;
                    var result = MessageBox.Show($"人工判定是否符合范围\n\r" +
                        $"是 -------> 确认无误，系统正常进行下一步\n\r" +
                        $"否 -------> 系统判定NG", "提示", messButton);
                    if (result == DialogResult.Yes)
                    {

                        context.Result = ProcessStatus.Pass;
                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                    else
                    {

                        var mes = new MesDriver();
                        var mom = new MomDriver();
                        do
                        {
                            if (context.StationInfo.SpotCheck)
                            {

                                MessageBox.Show("点检产品无需过站");
                                context.Log.LogInfo("点检产品无需过站：" + " SN：" + context.StationInfo.ProductSn);
                                break;
                            }
                            #region MOM
                            if (context.StationInfo.UseNewMes)
                            {
                                for (int i = 0; i < 3; i++)
                                {

                                    var snpass = mom.DevicePassSnAct(
                                          new ParamValue("DeviceSn", " "),
                                          new ParamValue("WorkSn", context.StationInfo.Station),
                                          new ParamValue("ProgramName", " "),
                                          new ParamValue("ProSn", context.StationInfo.ProductSn),
                                          new ParamValue("Result", "NG"),
                                          new ParamValue("OpTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
                                          new ParamValue("OpUser", context.StationInfo.Worker),
                                          new ParamValue("DataAuth", "1001")
                                      );

                                    // 解析返回结果
                                    var response = JsonConvert.DeserializeObject<MomResponsecs<object>>(snpass.Message);
                                    if (!response.IsSuccess)
                                    {

                                        context.Message = $"Mes SN过站失败：{response.Msg}";
                                        MessageBox.Show($"{context.Message},点击确认后，会继续尝试过站，当尝试{i + 1}/3次后，将自动放行");
                                    }
                                    else
                                    {
                                      
                                        Task.Run(() => {

                                            var from = new CountdownFrom(3, $"[{context.StationInfo.ProductSn}]测试完成进行{result}过站：{snpass.Message}");
                                            from.ShowDialog();
                                        });



                                        context.Result = ProcessStatus.Pass;
                                        return new ProcessResult(context.CurrentProcIndex + 1);
                                    }
                                }

                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }
                            #endregion

                            #region MES
                            for (int i = 0; i < 3; i++)
                            {


                                var snpass = mes.Sn_Pass_Staion(
                                    new ParamValue("ModelNo", context.StationInfo.Mo),
                                    new ParamValue("SerialNo", context.StationInfo.ProductSn),
                                    new ParamValue("StationSN", context.StationInfo.Station),
                                    new ParamValue("ResultStr", "NG"),
                                    new ParamValue("Ng_Code", "A8"),
                                    new ParamValue("Ng_Info", "CCD检测NG"),
                                    new ParamValue("PersonName", context.StationInfo.Worker)
                                    );

                                if (snpass.Message.Contains("NG"))
                                {

                                    context.Message = $"Mes SN过站失败：{snpass.Message}";
                                    context.Log.LogInfo($"Mes SN过站失败：{snpass.Message}" + " SN：" + context.StationInfo.ProductSn);

                                    var from = new CountdownFrom(5, $"{context.Message},点击确认后，会继续尝试过站{i + 1}/3次");
                                    from.ShowDialog();

                                }
                                else
                                {

                                    if (snpass.Message.Contains("OK"))
                                    {
                             
                                        context.Log.LogInfo($"{context.StationInfo.ProductSn} 测试完成进行NG过站。\n\rMES 过站返回：{snpass.Message}");


                                        Task.Run(() => {

                                            var from = new CountdownFrom(3, $"[{context.StationInfo.ProductSn}]测试完成进行NG过站：{snpass.Message}");
                                            from.ShowDialog();
                                        });

                                        return new ProcessResult(context.CurrentProcIndex + 1);
                                    }

                                }
                            }

                            #endregion
                        }
                        while (true);

                        context.Result = ProcessStatus.Pass;

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(context.CurrentProcIndex);
            }
        }

    }

}
