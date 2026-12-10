using EvtApp.Controller.Drivers;
using EvtApp.Execption;
using EvtApp.modle.AOI;
using EvtApp.modle.Common;
using EvtApp.modle.IOModle;
using EvtApp.modle.MOMInfoModel;
using EvtApp.Tools;
using EvtApp.Ui.Common;
using EvtApp.UI.Process;
using hzevt.Public.Model.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Handles {

    [Bean(Type = typeof(IProcessController), Name = nameof(LabelingHandle))]
    [StationType(StationType.Labeling)]
    [ProcessController("LabelingHandle", "自动贴标工序")]
    public class LabelingHandle : BaseDriverManager, IProcessController {

        private static bool sendprint = false;
        private int failTimes = 0;

        [ProcessHandler("LabelPhotoTrigger", "拍照触发")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult PhotoTrigger(IProcedureContext context) {
            try {

                var Output = new LabellerOut();

                Output.PhotoTrigger = false;

                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                Thread.Sleep(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("LabelPrint", "标签打印")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult LabelPrint(IProcedureContext context) {
            try {

                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                if (failProcessIndex < 0)
                {

                    failProcessIndex = context.CurrentProcIndex;
                }

                if (context.StationInfo.SpotCheck)
                {

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                if (!sendprint) {
               
                    //发送打印请求
                    var Msg = new ParamValue("Msg", $"print;{context.StationInfo.ProductSn}");
                    var ret = driver.TcpClienSendMsg(Msg);
                    if (!ret.Success) {

                        //通知
                        ErrHandle.SendWarnMsg($"发送打印失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                        return new ProcessResult(context.CurrentProcIndex);
                    } 
                    else {
                        sendprint = true;
                    }
                }
                if (failTimes++ >= 30) {

                    //通知&报警
                    ErrHandle.SendWarnMsg($"接收打印完成通知超时：{failTimes} S,请检查标签是否打印完成", context.BasicConfig.Station);
                    AlarmFrom from = new AlarmFrom(AlarmType.LablePrintNG,context.BasicConfig.Station,
                        $"接收打印完成通知超时，请确认标签打印是否完成，" +
                        $"如果完成请点击确认,系统继续下一步，并重置连接;" +
                        $"如果未完成，建议联系测试工程部，并重开软件");
                    from.ShowDialog();

                    //如果标签打印完成，可以直接判定跳入下一步取标签;并重连TCP服务端
                    MessageBoxButtons messButton = MessageBoxButtons.YesNo;
                    DialogResult result = MessageBox.Show($"请检查标签是否打印完成", "提示", messButton);
                    if (result == DialogResult.Yes) {

                        ////客户端重连
                        //driver?.Disconnect();
                        //driver?.Connect();
                        //MessageBox.Show($"Socket:本台做完后请重启富特测试平台 && 上位机");

                        failTimes = 0;
                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                    else
                    {
                        failTimes = 0;
                        context.CurrentProc.Result = ProcessStatus.NoFound;
                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
         
                }

                UtilsTools.Delay(1000);

                //判断是否打印完成
                var res = driver.TcpClientGetMsg();
                if (res.Success) {
                    var msgs = JsonConvert.DeserializeObject<List<string>>(res.Message);
                    for (int j = 0; j < msgs.Count; j++) {
                        if (msgs[j].Contains("SUCCESS;")) {

                            var tem = msgs[j].Split(';');

                            context.StationInfo.ProductSn = tem[1];
                            driver.TcpClientCleMsg();
                            sendprint = false;
                            failTimes = 0;

                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }
                        else if ((msgs[j].Contains("FAIL;")))
                        {
                            AlarmFrom from = new AlarmFrom(AlarmType.LablePrintNG, context.BasicConfig.Station,
                              $"接收打印请求被测试平台拒绝。\r\nSN:{ context.StationInfo.ProductSn}\r\n请确认该SN是否在黑名单，工艺流程是否正确" );   
                            from.ShowDialog();
                            MessageBox.Show($"点击确认后，本台产品往下流，确认后无误后重新回流");
                            driver.TcpClientCleMsg();
                            sendprint = false;
                            failTimes = 0;

                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }
                    }
                }

                return new ProcessResult(context.CurrentProcIndex);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {

                    errorProcessIndex = context.CurrentProcIndex;
                }
                ErrHandle.ReportWarn(ex);
                Thread.Sleep(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("LabelPrintV2", "标签打印，取消弹窗确认")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult LabelPrintV2(IProcedureContext context)
        {
            try
            {

                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                if (failProcessIndex < 0)
                {

                    failProcessIndex = context.CurrentProcIndex;
                }

                if (context.StationInfo.SpotCheck)
                {

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                //发送打印请求
                if (!sendprint)
                {  
                    
                    //步骤状态还原
                    if (context.CurrentProc.Result == ProcessStatus.NoFound)
                    {
                        context.CurrentProc.Result = ProcessStatus.Found;
                    }

                    var Msg = new ParamValue("Msg", $"print;{context.StationInfo.ProductSn}");
                    var ret = driver.TcpClienSendMsg(Msg);
                    if (!ret.Success)
                    {

                        //通知
                        ErrHandle.SendWarnMsg($"发送打印失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                        return new ProcessResult(context.CurrentProcIndex);
                    }
                    else
                    {
                        sendprint = true;
                    }
                }
                if (failTimes++ >= 30)
                {

                  
                    failTimes = 0;
                    context.CurrentProc.Result = ProcessStatus.NoFound;
                    context.Log.LogInfo($"打印失败");

                    return new ProcessResult(context.CurrentProcIndex + 1);

                }

                UtilsTools.Delay(1000);

                //判断是否打印完成
                var res = driver.TcpClientGetMsg();
                if (res.Success)
                {
                    var msgs = JsonConvert.DeserializeObject<List<string>>(res.Message);
                    for (int j = 0; j < msgs.Count; j++)
                    {
                        if (msgs[j].Contains("SUCCESS;"))
                        {

                            var tem = msgs[j].Split(';');

                            context.StationInfo.ProductSn = tem[1];
                            driver.TcpClientDelMsg(new ParamValue("Msg", msgs[j]));
                            sendprint = false;
                            failTimes = 0;

                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }
                    }
                }

                return new ProcessResult(context.CurrentProcIndex);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0)
                {

                    errorProcessIndex = context.CurrentProcIndex;
                }
                ErrHandle.ReportWarn(ex);
                Thread.Sleep(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("LabelChange", "标签转换")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult LabelChange(IProcedureContext context) {
            try {

                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;

                //查询是否符合条码转换： AOI已过站才可以条码转换
                var tools = new UtilsTools();
                var database = tools.GetDatabaseDriver();
                if (!database.GetPassProduct(new ParamValue("ProductSN", context.StationInfo.ProductSn))) {

                    tools.SetAlarm(false, false, true, true);
                    MessageBoxButtons messButton = MessageBoxButtons.OKCancel;
                    DialogResult result = MessageBox.Show($"未查询到该{context.StationInfo.ProductSn}, 在本机的作业记录，请确认，确认后进行条码转换，取消则直接放行。", "提示", messButton);
                   if (result == DialogResult.Cancel) {
                        tools.SetAlarm(true, false, false, false);
                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                   
                    //return new ProcessResult(context.CurrentProcIndex + 1);
                }
                    tools.SetAlarm(true, false, false, false);
                    //发送打印请求
                     driver.TcpClientCleMsg();
                    var Msg = new ParamValue("Msg", $"print;{context.StationInfo.ProductSn}");
                    var ret = driver.TcpClienSendMsg(Msg);
                    context.Log.LogInfo($"发送条码转换请求：print;{context.StationInfo.ProductSn}；状态：{ret.Success}");
                    if (!ret.Success) {

                        //通知
                        ErrHandle.SendWarnMsg($"发送打印失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                        return new ProcessResult(context.CurrentProcIndex);
                    } else {
                        sendprint = true;
                    }

                    var from = new CountdownFrom(5,"回流产品，条码转换中...");
                    from.ShowDialog();

                do {

                    if (failTimes++ >= 300) {

                        failTimes = 0;

                        //通知&报警
                        ErrHandle.SendWarnMsg($"接收转换完成通知超时：{failTimes / 10} S,请检查标签是否转换完成", context.BasicConfig.Station);
                        AlarmFrom from1 = new AlarmFrom(AlarmType.LablePrintNG,
                            context.BasicConfig.Station,
                            $"接收转换完成通知超时，请确认标签转换完成是否完成，" +
                            $"如果转换完成请点击确认,系统继续下一步，并重置连接;" +
                            $"如果未完成，建议联系测试工程部，并重开软件");
                        from1.ShowDialog();

                        //如果标签打印完成，可以直接判定跳入下一步取标签
                        MessageBoxButtons messButton = MessageBoxButtons.YesNo;
                        DialogResult result = MessageBox.Show($"请检查标签是否转换完成", "提示", messButton);
                        if (result == DialogResult.Yes) {

                            //客户端重连
                            MessageBox.Show($"Socket:本台做完后请重启富特测试平台 && 上位机");
                            sendprint = false;//失败之后下次可以继续测试

                            return new ProcessResult(context.CurrentProcIndex + 1);
                        } else {

                            break;
                        }
                    }

                    Thread.Sleep(100);

                    var res = driver.TcpClientGetMsg();
                    if (res.Success) {
                        var msgs = JsonConvert.DeserializeObject<List<string>>(res.Message);
                        for (int j = 0; j < msgs.Count; j++) {
                            if (msgs[j].Contains("SUCCESS;")) {

                                var tem = msgs[j].Split(';');

                                context.StationInfo.ProductSn = tem[1];
                                driver.TcpClientDelMsg(new ParamValue("Msg", msgs[j]));
                                sendprint = false;
                                failTimes = 0;

                                return new ProcessResult(context.CurrentProcIndex + 1);
                            } else if (msgs[j].Contains("FAIL")) {

                                sendprint = false;//失败之后下次可以继续测试
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }
                        }

                    }
                }
                while (true);


                return new ProcessResult(context.CurrentProcIndex);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                Thread.Sleep(1000);
                sendprint = false;//失败之后下次可以继续测试

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("SendPrint", "发送打印")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult SendPrint(IProcedureContext context) {
            try {

                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;

                //发送打印请求
                var Msg = new ParamValue("Msg", $"print;{context.StationInfo.ProductSn}");
                var ret = driver.TcpClienSendMsg(Msg);
                context.Log.LogInfo($"发送数据：print;{context.StationInfo.ProductSn}；状态：{ret.Success}");
                if (!ret.Success) {

                    context.Result = ProcessStatus.Fail;
                    //通知
                    ErrHandle.SendWarnMsg($"发送打印失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                    
                    return new ProcessResult(context.CurrentProcIndex);
                } else {

                    sendprint = true;
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                Thread.Sleep(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("LabelLowerReflux", "自动贴标机下层回流")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult LabelLowerReflux(IProcedureContext context)
        {
            try
            {

                var Input = new LabellerIn();
                var Output = new LabellerOut();
                var evtdriver = new EvtDriver();
                var FlagNextUpRequre = false;

                if (!string.IsNullOrEmpty(context.BasicConfig.LastStion)) {

                    var ret = evtdriver.GetEquipmentInstance(new ParamValue("station", context.BasicConfig.LastStion));
                    if (ret.Success) {

                        var equipMentInstantInfo = JsonConvert.DeserializeObject<EquipMentInstantInfo>(ret.Message);
                        if (equipMentInstantInfo != null) {
                            if (equipMentInstantInfo.produceInfo != null) {

                                FlagNextUpRequre = Convert.ToBoolean(equipMentInstantInfo.equipmentInfo.DemandStatus2);
                            }
                        }

                    }
                }

                if (Input.LowLight == true && (Input.LowRequestCome || FlagNextUpRequre))//下层到位且要料
                {
                    Output.CatchStopLow = true;
                }
                else//下层不到位
                {
                    Output.CatchStopLow = false;//下层阻挡
                }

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
        
        [ProcessHandler("Labeluploadself", "自动贴标机上传设备信息")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult Labeluploadself(IProcedureContext context)
        {
            try
            {
                var Input = new LabellerIn();
                var Output = new LabellerOut();
                var evtdriver = new EvtDriver();

                EquipMentInstantInfo equipMentInstantInfo = new EquipMentInstantInfo();
                List<EquipMentInstantInfo> equipMentInstantInfos = new List<EquipMentInstantInfo>();
                EquipmentInfo equipmentInfo = new EquipmentInfo();
                UserInfo userInfo = new hzevt.Public.Model.Model.UserInfo();
                ProduceInfo produceInfo = new hzevt.Public.Model.Model.ProduceInfo();

                equipmentInfo.WorkstatioName = context.BasicConfig.Station;
                equipmentInfo.DemandStatus1 = Convert.ToInt32(!Input.CatchSensor);
                equipmentInfo.DemandStatus2 = Convert.ToInt32(!Input.LowLight);

                userInfo.Account = context.StationInfo.Worker;
                equipMentInstantInfo.equipmentInfo = equipmentInfo;
                equipMentInstantInfo.UpdateTime = DateTime.Now;
                equipMentInstantInfo.produceInfo = produceInfo;
                equipMentInstantInfo.userInfo = userInfo;

                equipMentInstantInfos.Add(equipMentInstantInfo);

                
                evtdriver.SyncEquipMeInstantInfo(new ParamValue("einfo", JsonConvert.SerializeObject(equipMentInstantInfos)));
                Thread.Sleep(100);

                //硬接线要料
                if (!Input.CatchSensor) {
                    Output.UpAllowCome = true;
                } else {
                    Output.UpAllowCome = false;
                }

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
        
        [ProcessHandler("LabelWaitProduct", "自动贴标机等待产品到位")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult LabelWaitProduct(IProcedureContext context)
        {
            try
            {

                var Input = new LabellerIn();
                var Output = new LabellerOut();

                ////上下层倍速链打开
                Output.WorkUp = false;
                Output.WorkLow = true;
                Output.TowerGreen = true;
                Output.UpChainMotor = true;
                Output.LowerChainMotor = true;
                Output.WorkCatchStopUP = false;
                //Output.CatchStopUP = false;

                //工作位有产品
                if (Input.WorkSensor) {

                    Output.CatchStopUP = false;

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                if (Input.CatchSensor && !Input.WorkSensor)
                {
                    Output.CatchStopUP = true;
                    UtilsTools.Delay(2000);
                    Output.CatchStopUP = false;//防连扳

                    if (!Input.CatchSensor) {
                        Output.CatchStopUP = false;

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                }

                return new ProcessResult(context.CurrentProcIndex);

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

        [ProcessHandler("LabelProductUp", "自动贴标机工作顶升")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult LabelProductUp(IProcedureContext context)
        {
            try
            {

                var Input = new LabellerIn();
                var Output = new LabellerOut();
                Thread.Sleep(2000);
                Output.WorkUp = true;
                Output.WorkLow = false;
                if (Input.WorkJackUPSensor)
                {
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }
                return new ProcessResult(context.CurrentProcIndex);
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

        [ProcessHandler("LabelRelease", "自动贴标机放行")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult LabelRelease(IProcedureContext context)
        {
            try
            {

                var Input = new LabellerIn();
                var Output = new LabellerOut();
                var evtdriver = new EvtDriver();
                bool NextUpRequre = false;
                var _start = DateTime.Now;

                //判断上站下层是否要料
                var ret = evtdriver.GetEquipmentInstance(new ParamValue("station", context.BasicConfig.NextStation));
                if (ret.Success)
                {

                    var equipMentInstantInfo = JsonConvert.DeserializeObject<EquipMentInstantInfo>(ret.Message);
                    if(equipMentInstantInfo!=null)
                    {
                        if (equipMentInstantInfo.equipmentInfo != null)
                        {
                            NextUpRequre = Convert.ToBoolean(equipMentInstantInfo.equipmentInfo.DemandStatus1);
                            if (NextUpRequre) {

                                Output.WorkUp = false;
                                Output.WorkLow = true;
                                Output.WorkCatchStopUP = true;

                                do {

                                    UtilsTools.Delay(10);

                                    // 离开接近（光电）需要 从无-》有-》无；放行超过10s 默认恢复正常
                                    if ((DateTime.Now - _start).TotalSeconds > 3) {
                                        break;
                                    }
                                }
                                while (!Input.ReleaseSensor);

                                Output.WorkCatchStopUP = false;

                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }
                        }
                    }
                    
                }

                return new ProcessResult(context.CurrentProcIndex);
            }
            catch (Exception ex)
            {
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                Thread.Sleep(1000);

                return new ProcessResult(context.CurrentProcIndex);
            }
        }

        [ProcessHandler("GetRobotResult", "自动贴标机判断取标签是否失败")]
        [Param("RobotName", DataType.String, "FancRobot", Description = "The Name of Robot")]
        [Param("BackStep", DataType.String, "GetOffseData", Description = "返回处理逻辑")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult GetRobotResult(IProcedureContext context) {
            try {

                var Output = new LabellerOut();
                var driver = Driver(context.CurrentProc.Param("RobotName")) as FanacRobotDriver;

                if (driver == null) {

                    context.Message = $"机械臂未配置！！！";
                    context.CurrentProc.Result = ProcessStatus.Error;
                    var errorProcess = context.CurrentProc.Param("ErrorProcess");
                    var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                var result = driver.ReadInputBit(new ParamValue("Command", 53));
                if (result.Success && (bool)result.Obj) {

                    ErrHandle.SendWarnMsg("取料失败", context.StationInfo.Station);
                    var from = new AlarmFrom(AlarmType.Material_Retrieval_Failed, context.StationInfo.Station);
                    from.ShowDialog();

                    var Process = context.CurrentProc.Param("BackStep");
                    var ProcessIndex = context.GetProcessIndexByName(Process.Value);

                    return new ProcessResult(ProcessIndex);
                }


                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                ErrHandle.ReportWarn(ex);
                Thread.Sleep(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("GetOffseData", "自动贴标机获取偏移数据")]
        [Param("Step", DataType.String, "0")]
        [Param("TcpServer", DataType.String, "TcpServer", Description = "The Name of Robot")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult GetOffseData(IProcedureContext context) {
            try {

                var Output = new LabellerOut();
                var driver = Driver(context.CurrentProc.Param("TcpServer")) as TcpServerDriver;
                if (driver == null) {

                    var Message = $"上位机服务端未配置，无法发送偏移数据！！！";
                    ErrHandle.SendWarnMsg(Message, context.BasicConfig.Station);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                driver.TcpServerClearMsg();

                var result = driver.TcpServerGetClients();
                if (result.Success) {

                    Dictionary<string, Socket> lists = (Dictionary<string, Socket>)result.Obj;
                    foreach (var dr in lists) {
                        driver.TcpServerSendMsg(new ParamValue("Client", dr.Key), context.CurrentProc.Param("Step"));
                    }
                }

                Output.PhotoTrigger = true;
                Thread.Sleep(2000);
                Output.PhotoTrigger = false;
                Thread.Sleep(200);

                result = driver.TcpServerGetMsg();
                if (result.Success) {

                    var msg = JsonConvert.DeserializeObject<Dictionary<string, string>>(result.Message);
                    if (msg.Count > 0) {

                        foreach (var dir in msg) {

                            if (dir.Key.Contains("camera")) {

                                var temp = dir.Key.Split(';');
                                context.RobotOffset.XOffset = double.Parse(temp[1]);
                                context.RobotOffset.YOffset = double.Parse(temp[2]);
                                context.RobotOffset.AOffset = double.Parse(temp[3]);

                                driver.TcpServerRemoveMsg(new ParamValue("Msg", dir.Key));
                                if (context.RobotOffset.XOffset == 0 
                                    && context.RobotOffset.YOffset == 0
                                    && context.RobotOffset.AOffset == 0) {

                                    AlarmFrom from = new AlarmFrom(AlarmType.Visual_Guide_NG,context.BasicConfig.Station,"视觉引导未找到,请取掉高压标签或者调整标签位置");
                                    from.ShowDialog();

                                    return new ProcessResult(context.CurrentProcIndex);
                                }

                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }
                        }
                    }
                }

                return new ProcessResult(context.CurrentProcIndex);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                ErrHandle.ReportWarn(ex);
                Thread.Sleep(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("SupplyBreathable", "透气阀供应")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult SupplyBreathable(IProcedureContext context) {
            try {

                var Input = new LabellerIn();
                var Output = new LabellerOut();


                //伸出状态
                if (Input.VibrationPlatePushWorkStat) {

                    //且有料
                    if (Input.VibrationPlateCorrelation1) {
                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }

                    UtilsTools.Delay(2000);

                    Output.VibrationPlatePushWork = false;
                    Output.VibrationPlateRetractWork = true;

                } 
                else {

                    UtilsTools.Delay(3000);

                    //缩回状态且有料
                    if (Input.VibrationPlateCorrelation2) {

                        Output.VibrationPlatePushWork = true;
                        Output.VibrationPlateRetractWork = false;
                    } else {

                        AlarmFrom alarm = new AlarmFrom(
                            AlarmType.SingnalTimeOut,
                            context.BasicConfig.Station,
                            "透气阀供料气缸不在伸出状态或没有透气阀请检查");
                        alarm.ShowDialog();
                    }

                }

                UtilsTools.Delay(2000);

                return new ProcessResult(context.CurrentProcIndex);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                Thread.Sleep(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("JudgeResult", "人工判定")]
        [Param("SuccessProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("CheckDesc", DataType.String, "Finalize", Description = "nest step if process error")]
        [Param("SuccessDesc", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("FailDesc", DataType.String, "Finalize", Description = "nest step if process error")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult JudgeResult(IProcedureContext context) {
            try {

                var checkdesc = $"{ context.CurrentProc.Param("CheckDesc")}";
                var successdesc = $"{ context.CurrentProc.Param("SuccessDesc")}";
                var faildesc = $"{ context.CurrentProc.Param("FailDesc")}";


                AlarmFrom alarm = new AlarmFrom(
                    AlarmType.Visual_Inspection_NG,
                    context.BasicConfig.Station,
                    "透气阀检测NG，请检测是否安装");
                alarm.ShowDialog();

                MessageBoxButtons messButton = MessageBoxButtons.OKCancel;
                DialogResult result = MessageBox.Show($"{checkdesc}:\n\r" +
                    $"确认 ---》{successdesc}\n\r" +
                    $"取消 ---》 {faildesc}", $"提示", messButton);
                if (result == DialogResult.OK) {
                    var successProcess = context.CurrentProc.Param("SuccessProcess");
                    var successIndex = context.GetProcessIndexByName(successProcess.Value);
                    if (successIndex > 0) {
                        return new ProcessResult(successIndex);
                    }

                } else {

                    var failProcess = context.CurrentProc.Param("FailProcess");
                    var failIndex = context.GetProcessIndexByName(failProcess.Value);
                    if (failIndex > 0) {
                        return new ProcessResult(failIndex);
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

        [ProcessHandler("SendVisionCheck", "获取检测结果")]
        [Param("Step", DataType.String, "0")]
        [Param("TcpServer", DataType.String, "TcpServer")]
        [Param("CheckMsg", DataType.String, "TcpServer")]
        [Param("SuccessProcess", DataType.String, "TcpServer")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult SendVisionCheck(IProcedureContext context) {
            try {

                var driver = Driver(context.CurrentProc.Param("TcpServer")) as TcpServerDriver;
                if (driver == null) {

                    var Message = $"上位机服务端未配置，无法发送偏移数据！！！";
                    ErrHandle.SendWarnMsg(Message, context.BasicConfig.Station);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                driver.TcpServerClearMsg();

                var result = driver.TcpServerGetClients();
                if (result.Success) {

                    Dictionary<string, Socket> lists = (Dictionary<string, Socket>)result.Obj;
                    foreach (var dr in lists) {
                        driver.TcpServerSendMsg(
                            new ParamValue("Client", dr.Key), 
                            context.CurrentProc.Param("Step")
                            );
                    }
                }

                UtilsTools.Delay(2000);

                result = driver.TcpServerGetMsg();
                if (result.Success) {

                    var msg = JsonConvert.DeserializeObject<Dictionary<string, string>>(result.Message);
                    if (msg.Count > 0) {

                        foreach (var dir in msg) {

                            if (dir.Key == context.CurrentProc.Param("CheckMsg")) {

                                var successProcees = context.CurrentProc.Param("SuccessProcess");
                                var successProcessIndex = context.GetProcessIndexByName(successProcees.Value);
                                if (successProcessIndex > 0) {
                                    return new ProcessResult(successProcessIndex);
                                }
                            } else {

                                var failProcees = context.CurrentProc.Param("FailProcess");
                                var failProcessIndex = context.GetProcessIndexByName(failProcees.Value);
                                if (failProcessIndex > 0) {
                                    return new ProcessResult(failProcessIndex);
                                }

                            }
                        }
                    }
                }

                return new ProcessResult(context.CurrentProcIndex);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                ErrHandle.ReportWarn(ex);
                Thread.Sleep(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("ClientSendVisionCheck", "客户端获取检测结果")]
        [Param("Step", DataType.String, "0")]
        [Param("TcpClient", DataType.String, "TcpClient")]
        [Param("CheckMsg", DataType.String, "TcpServer")]
        [Param("SuccessProcess", DataType.String, "TcpServer")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult ClientSendVisionCheck(IProcedureContext context) {
            try {

                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                if (driver == null) {

                    var Message = $"上位机服务端未配置，无法发送偏移数据！！！";
                    ErrHandle.SendWarnMsg(Message, context.BasicConfig.Station);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                var result = driver.TcpClientCleMsg();
                
                do {

                    result = driver.TcpClienSendMsg(context.CurrentProc.Param("Step"));
                    UtilsTools.Delay(500);
                    result = driver.TcpClientGetMsg();
                    if (result.Success) {

                        var msg = JsonConvert.DeserializeObject<List<string>>(result.Message);
                        if (msg.Count > 0) {

                            foreach (var dir in msg) {

                                if (dir == context.CurrentProc.Param("CheckMsg")) {

                                    var successProcees = context.CurrentProc.Param("SuccessProcess");
                                    var successProcessIndex = context.GetProcessIndexByName(successProcees.Value);
                                    if (successProcessIndex > 0) {
                                        return new ProcessResult(successProcessIndex);
                                    }

                                }
                            }

                            var failProcees = context.CurrentProc.Param("FailProcess");
                            var failProcessIndex = context.GetProcessIndexByName(failProcees.Value);
                            if (failProcessIndex > 0) {
                                return new ProcessResult(failProcessIndex);
                            }
                        }
                    }
                }
                while (!result.Success);

                return new ProcessResult(context.CurrentProcIndex);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                ErrHandle.ReportWarn(ex);
                Thread.Sleep(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("ClientGetOffseData", "自动贴标机客户端获取偏移数据")]
        [Param("Step", DataType.String, "0")]
        [Param("TcpClient", DataType.String, "TcpClient")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult ClientGetOffseData(IProcedureContext context) {
            try {

                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                if (driver == null) {

                    var Message = $"上位机服务端未配置，无法发送偏移数据！！！";
                    ErrHandle.SendWarnMsg(Message, context.BasicConfig.Station);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                var result = driver.TcpClientCleMsg();
                do {

                    result = driver.TcpClienSendMsg(context.CurrentProc.Param("Step"));
                    UtilsTools.Delay(500);
                    result = driver.TcpClientGetMsg();
                    if (result.Success) {

                        var msg = JsonConvert.DeserializeObject<List<string>>(result.Message);
                        if (msg.Count > 0) {

                            foreach (var dir in msg) {

                                if (dir.Contains("camera")) {

                                    var temp = dir.Split(';');
                                    context.RobotOffset.XOffset = double.Parse(temp[1]);
                                    context.RobotOffset.YOffset = double.Parse(temp[2]);
                                    context.RobotOffset.AOffset = double.Parse(temp[3]);

                                    driver.TcpClientDelMsg(new ParamValue("Msg", dir));
                                    if (context.RobotOffset.XOffset == 0
                                        && context.RobotOffset.YOffset == 0
                                        && context.RobotOffset.AOffset == 0) {

                                        AlarmFrom from = new AlarmFrom(AlarmType.Visual_Guide_NG, context.BasicConfig.Station, "视觉引导未找到,请取掉高压标签或者调整标签位置");
                                        from.ShowDialog();

                                        return new ProcessResult(context.CurrentProcIndex);
                                    }

                                    return new ProcessResult(context.CurrentProcIndex + 1);
                                }
                            }

                            var failProcees = context.CurrentProc.Param("FailProcess");
                            var failProcessIndex = context.GetProcessIndexByName(failProcees.Value);
                            if (failProcessIndex > 0) {
                                return new ProcessResult(failProcessIndex);
                            }
                        }
                    }
                }
                while (!result.Success);

                return new ProcessResult(context.CurrentProcIndex);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                ErrHandle.ReportWarn(ex);
                Thread.Sleep(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("UploadTableData", "标签信息检测")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "")]
        [Param("IsPass", DataType.String, "1", Description = "process Pass，1跳过，0不跳过")]
        [Param("Msg", DataType.String, "CodeMessage", Description = "CodeMessage")]
        [Param("SuccessProcess", DataType.String, "next", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult UploadTableData(IProcedureContext context)
        {
            try
            {
                var tools = new UtilsTools();
                var pass = int.Parse(context.CurrentProc.Param("IsPass"));
                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                var msg = int.Parse(context.CurrentProc.Param("Msg"));
                var mes = new MesDriver();

                driver.TcpClientCleMsg();

                if (pass == 0)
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

                    //发送检测
                    //var ret = driver.TcpClienSendMsg(
                    //    new ParamValue("Msg",
                    //    $"{context.StationInfo.ProductCode},"));
                    var ret = driver.TcpClienSendMsg(
                      new ParamValue("Msg",
                      $"{context.StationInfo.ProductCode}{context.CurrentProc.Param("Msg")},")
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

                                context.Log.LogInfo($"接收到OCR检测结果：{str}");
                                //var strs = str.Split(',');
                                //if (strs.Length > 5)
                                //{
                                //    context.StationInfo.OutSideProductSn = strs[3];
                                //}
                                string s = str.Replace("-", "");

                                //标签信息描述
                                if (!string.IsNullOrEmpty(res.Message))
                                {

                                    //测试
                                    TestAOIDataModle modle = new TestAOIDataModle(
                                        "默认标签",
                                        context.StationInfo.ProductSn,
                                       s.Split(';')
                                        );
                                    var labledata = new ParamValue("data", JsonConvert.SerializeObject(modle));
                                    var result = mes.Test_Upload_Lable(labledata);

                                    context.Log.LogInfo($"上传数据{JsonConvert.SerializeObject(modle)}\n\r" +
                                        $"返回结果{JsonConvert.SerializeObject(result.Message)}");

                                    if (!result.Success)
                                    {

                                        MessageBox.Show($"上传标签数据异常，{result.Message}");

                                        return new ProcessResult(context.CurrentProcIndex);
                                    }
                                }
                                return new ProcessResult(context.CurrentProcIndex + 1);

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
                if (errorProcessIndex < 0)
                {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                ErrHandle.ReportWarn(ex);
                Thread.Sleep(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }


        [ProcessHandler("FirstProductManualJudge", "首件品质判定")]
        [Param("SuccessProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("CheckDesc", DataType.String, "开换线，品质标签信息确认", Description = "nest step if process error")]
        [Param("SuccessDesc", DataType.String, "判定标签信息OK", Description = "next process if fail")]
        [Param("FailDesc", DataType.String, "判定标签信息NG，产品将打不良", Description = "nest step if process error")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult FirstProductManualJudge(IProcedureContext context)
        {
            try
            {
                var tools = new UtilsTools();
                var database = tools.GetDatabaseDriver();

                var checkdesc = $"{ context.CurrentProc.Param("CheckDesc")}";
                var successdesc = $"{ context.CurrentProc.Param("SuccessDesc")}";
                var faildesc = $"{ context.CurrentProc.Param("FailDesc")}";
                int FinishCount = 0;
                var res = database.GetFiniCount();
                if (res.Success && !string.IsNullOrEmpty(res.Message))
                {
                    var datas = JsonConvert.DeserializeObject<List<ProductFinInfos>>(res.Message)
                        .Where(a => a.SN.Substring(9, 18) == context.StationInfo.ProductSn.Substring(9, 18)).ToList();
                    FinishCount = datas.Count;
                }
                else if (!res.Success)
                {
                    MessageBox.Show("获取历史过站信息失败,本次无法推送品质检验标签信息");
                }
                if ((FinishCount <= 0 || string.IsNullOrEmpty(res.Message))
                    && !context.StationInfo.SpotCheck)
                {

                    AlarmFrom alarm = new AlarmFrom(
                    AlarmType.IPQCCheck,
                    context.BasicConfig.Station,
                    "开换线首件标签品质确认");
                    alarm.ShowDialog();

                    MessageBoxButtons messButton = MessageBoxButtons.OKCancel;
                    DialogResult result = MessageBox.Show($"{checkdesc}:\n\r" +
                        $"确认 ---》{successdesc}\n\r" +
                        $"取消 ---》 {faildesc}", $"提示", messButton);
                    if (result != DialogResult.OK)
                    {
                        context.Result = ProcessStatus.NG;
                    }

                    return new ProcessResult(context.CurrentProcIndex + 1);

                }
                else
                {
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }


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

        [ProcessHandler("TriggerDetection", "触发标签检测")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult TriggerDetection(IProcedureContext context)
        {
            try
            {

                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                if (failProcessIndex < 0)
                {

                    failProcessIndex = context.CurrentProcIndex;
                }

                if (context.StationInfo.SpotCheck)
                {
                    
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                if (!sendprint)
                {
                    //发送触发标签检测请求
                    var Msg = new ParamValue("Msg", $"print;{context.StationInfo.ProductSn}");
                    var ret = driver.TcpClienSendMsg(Msg);
                    if (!ret.Success)
                    {

                        //通知
                        ErrHandle.SendWarnMsg($"发送触发标签检测失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                        return new ProcessResult(context.CurrentProcIndex);
                    }
                    else
                    {
                        sendprint = true;
                    }
                }

                if (failTimes++ >= 30)
                {

                    //通知&报警
                    ErrHandle.SendWarnMsg($"接收触发标签检测通知超时：{failTimes} S,请检查标签检测方案是否执行完成", context.BasicConfig.Station);
                    AlarmFrom from = new AlarmFrom(AlarmType.StayTimeOver, context.BasicConfig.Station,
                        $"接收触发标签检测完成通知超时，请确认是否完成，" +
                        $"如果完成请点击确认,系统继续下一步，并重置连接;" +
                        $"如果未完成，建议联系测试工程部，并重开软件");
                    from.ShowDialog();

                    //如果标签打印完成，可以直接判定跳入下一步取标签;并重连TCP服务端
                    MessageBoxButtons messButton = MessageBoxButtons.YesNo;
                    DialogResult result = MessageBox.Show($"请检查触发标签检测方案是否执行完成", "提示", messButton);
                    if (result == DialogResult.Yes)
                    {

                        ////客户端重连
                        //driver?.Disconnect();
                        //driver?.Connect();
                        MessageBox.Show($"Socket:本台做完后请重启富特测试平台 && 上位机");
                        failTimes = 0;

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                    else
                    {
                       

                        failTimes = 0;
                        context.CurrentProc.Result = ProcessStatus.NoFound;
                        return new ProcessResult(context.CurrentProcIndex);
                    }

                }

                UtilsTools.Delay(1000);

                //判断触发标签检测完成
                var res = driver.TcpClientGetMsg();
                if (res.Success)
                {
                    var msgs = JsonConvert.DeserializeObject<List<string>>(res.Message);
                    for (int j = 0; j < msgs.Count; j++)
                    {
                        if (msgs[j].Contains("SUCCESS;"))
                        {

                            var tem = msgs[j].Split(';');

                            context.StationInfo.ProductSn = tem[1];
                            driver.TcpClientCleMsg();
                            sendprint = false;
                            failTimes = 0;

                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }
                        else
                        {
                            failTimes = 0;
                            AlarmFrom from = new AlarmFrom(AlarmType.Visual_Inspection_NG, context.BasicConfig.Station,
                             $"本台产品标签信息与模板信息不匹配");                           
                            from.ShowDialog();
                            MessageBoxButtons messButton = MessageBoxButtons.YesNo;
                            DialogResult result = MessageBox.Show($"标签内容是否正确\n\r" +
                            $"点击确认--->判断OK\n\r" +
                            $"点击取消--->判定NG\n\r","提示", messButton);
                            if (result == DialogResult.Yes)
                            {
                                driver.TcpClientCleMsg();
                                sendprint = false;//失败之后下次可以继续测试
                                context.Result = ProcessStatus.Pass;
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }
                            else
                            {
                                
                                driver.TcpClientCleMsg();
                                sendprint = false;//失败之后下次可以继续测试
                                context.Result = ProcessStatus.Fail;
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }

                        }
                    }
                }

                return new ProcessResult(context.CurrentProcIndex);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0)
                {

                    errorProcessIndex = context.CurrentProcIndex;
                }
                ErrHandle.ReportWarn(ex);
                Thread.Sleep(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("TriggerDetectionV2", "触发标签检测,加转码和过站")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult TriggerDetectionV2(IProcedureContext context)
        {
            try
            {
                var mom = new MomDriver();
                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                if (failProcessIndex < 0)
                {

                    failProcessIndex = context.CurrentProcIndex;
                }

                if (context.StationInfo.SpotCheck)
                {

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                if (!sendprint)
                {
                    //发送触发标签检测请求
                    var Msg = new ParamValue("Msg", $"print;{context.StationInfo.ProductSn}");
                    var ret = driver.TcpClienSendMsg(Msg);
                    if (!ret.Success)
                    {

                        //通知
                        ErrHandle.SendWarnMsg($"发送触发标签检测失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                        return new ProcessResult(context.CurrentProcIndex);
                    }
                    else
                    {
                        sendprint = true;
                    }
                }

                if (failTimes++ >= 30)
                {

                    //通知&报警
                    ErrHandle.SendWarnMsg($"接收触发标签检测通知超时：{failTimes} S,请检查标签检测方案是否执行完成", context.BasicConfig.Station);
                    AlarmFrom from = new AlarmFrom(AlarmType.StayTimeOver, context.BasicConfig.Station,
                        $"接收触发标签检测完成通知超时，请确认是否完成，" +
                        $"如果完成请点击确认,系统继续下一步，并重置连接;" +
                        $"如果未完成，建议联系测试工程部，并重开软件");
                    from.ShowDialog();

                    //如果标签打印完成，可以直接判定跳入下一步取标签;并重连TCP服务端
                    MessageBoxButtons messButton = MessageBoxButtons.YesNo;
                    DialogResult result = MessageBox.Show($"请检查触发标签检测方案是否执行完成", "提示", messButton);
                    if (result == DialogResult.Yes)
                    {

                        ////客户端重连
                        //driver?.Disconnect();
                        //driver?.Connect();
                        MessageBox.Show($"Socket:本台做完后请重启富特测试平台 && 上位机");
                        failTimes = 0;

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                    else
                    {


                        failTimes = 0;
                        context.CurrentProc.Result = ProcessStatus.NoFound;
                        return new ProcessResult(context.CurrentProcIndex);
                    }

                }

                UtilsTools.Delay(1000);

                //判断触发标签检测完成
                var res = driver.TcpClientGetMsg();
                if (res.Success)
                {
                    var msgs = JsonConvert.DeserializeObject<List<string>>(res.Message);
                    for (int j = 0; j < msgs.Count; j++)
                    {
                        if (msgs[j].Contains("SUCCESS;"))
                        {

                            var tem = msgs[j].Split(';');

                            context.StationInfo.ProductSn = tem[1];
                            driver.TcpClientCleMsg();
                            sendprint = false;
                            failTimes = 0;

                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }
                        else
                        {
                            failTimes = 0;
                            AlarmFrom from = new AlarmFrom(AlarmType.Visual_Inspection_NG, context.BasicConfig.Station,
                             $"本台产品标签信息与模板信息不匹配");
                            from.ShowDialog();
                            MessageBoxButtons messButton = MessageBoxButtons.YesNo;
                            DialogResult result = MessageBox.Show($"标签内容是否正确\n\r" +
                            $"点击确认--->判断OK\n\r" +
                            $"点击取消--->判定NG\n\r", "提示", messButton);
                            if (result == DialogResult.Yes)
                            {
                                driver.TcpClientCleMsg();
                                sendprint = false;//失败之后下次可以继续测试
                                context.Result = ProcessStatus.Pass;

                                //过站
                                var snpass = mom.DevicePassSnAct(
                                              new ParamValue("DeviceSn", " "),
                                              new ParamValue("WorkSn", "JTES07-01"),
                                              new ParamValue("ProgramName", " "),
                                              new ParamValue("ProSn", context.StationInfo.ProductSn),
                                              new ParamValue("Result", "OK"),
                                              new ParamValue("OpTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
                                              new ParamValue("OpUser", context.StationInfo.Worker),
                                              new ParamValue("DataAuth", "1001")
                                          );

                                // 解析返回结果
                                var response = JsonConvert.DeserializeObject<MomResponsecs<object>>(snpass.Message);
                                if (!response.IsSuccess)
                                {
                                    context.Message = $"Mes SN过站失败：{response.Msg}";
                                    MessageBox.Show($"{context.Message},点击确认后,将自动放行");

                                    return new ProcessResult(context.CurrentProcIndex + 1);

                                }


                                //转码
                                var bindInfo = mom.GetProOutBindInfo(
                                new ParamValue("DataAuth", "1001"),
                                new ParamValue("ProSn", context.StationInfo.ProductSn),
                                new ParamValue("OutSn", " ")); // 如果只查产品SN，出厂条码传空

                                // 解析绑定记录结果
                                var bindResponse = JsonConvert.DeserializeObject<MomResponsecs<ProOutBindData>>(bindInfo.Message);
                                if (bindResponse == null
                                    && !bindResponse.IsSuccess)
                                {
                                    context.Message = $"Mes 出厂条码查询失败：{bindResponse.Msg}";
                                    var from1= new CountdownFrom(3, $"{ context.Message}");
                                    from1.ShowDialog();

                                }

                                if (bindResponse.IsSuccess && bindResponse.Data != null)
                                {

                                    var snList = bindResponse.Data.SnList.OrderByDescending(a => a.BingTime).ToList();

                                    if (snList != null && snList.Count > 0)
                                    {
                                        // 获取第一个绑定项
                                        var firstItem = snList[0];
                                        string outSn = firstItem.OutSn;
                                        var bindActInfo = mom.DeviceProOutSnBindAct(
                                            new ParamValue("DeviceSn", " "),
                                            new ParamValue("WorkSn", "JTES07-01"),
                                            new ParamValue("ProSn", context.StationInfo.ProductSn),
                                            new ParamValue("OutSn", outSn),
                                            new ParamValue("OpTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
                                            new ParamValue("OpUser", context.StationInfo.Worker),
                                            new ParamValue("DataAuth", "1001"));

                                        // 解析绑定结果
                                        var bindActResponse = JsonConvert.DeserializeObject<MomResponsecs<object>>(bindActInfo.Message);
                                        if (!bindActResponse.IsSuccess)
                                        {
                                            context.Message = $"Mes 出厂条码绑定失败：{bindActResponse.Msg}";
                                            var from2 = new CountdownFrom(3, $"{ context.Message}");
                                            from2.ShowDialog();
                                           
                                        }
                                        else
                                        {
                                            context.Message = $"Mes 出厂条码绑定成功";
                                            var from3= new CountdownFrom(3, context.Message);
                                            from3.ShowDialog();

                                            return new ProcessResult(context.CurrentProcIndex + 1);

                                        }
                                    }


                                }

                                // 解析返回结果
                                var response1 = JsonConvert.DeserializeObject<MomResponsecs<object>>(snpass.Message);
                                if (!response1.IsSuccess)
                                {

                                    context.Message = $"Mes SN过站失败：{response.Msg}";
                                    MessageBox.Show($"{context.Message},点击确认后，将自动放行");

                                    return new ProcessResult(context.CurrentProcIndex + 1);
                                }

                              
                            }
                            else
                            {

                                driver.TcpClientCleMsg();
                                sendprint = false;//失败之后下次可以继续测试
                                context.Result = ProcessStatus.Fail;
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }

                        }
                    }
                }

                return new ProcessResult(context.CurrentProcIndex);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0)
                {

                    errorProcessIndex = context.CurrentProcIndex;
                }
                ErrHandle.ReportWarn(ex);
                Thread.Sleep(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("TriggerDetectionV3", "触发标签检测,加过站")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult TriggerDetectionV3(IProcedureContext context)
        {
            try
            {
                var mom = new MomDriver();
                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                if (failProcessIndex < 0)
                {

                    failProcessIndex = context.CurrentProcIndex;
                }

                if (context.StationInfo.SpotCheck)
                {

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                if (!sendprint)
                {
                    //发送触发标签检测请求
                    var Msg = new ParamValue("Msg", $"print;{context.StationInfo.ProductSn}");
                    var ret = driver.TcpClienSendMsg(Msg);
                    if (!ret.Success)
                    {

                        //通知
                        ErrHandle.SendWarnMsg($"发送触发标签检测失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                        return new ProcessResult(context.CurrentProcIndex);
                    }
                    else
                    {
                        sendprint = true;
                    }
                }

                if (failTimes++ >= 30)
                {

                    //通知&报警
                    ErrHandle.SendWarnMsg($"接收触发标签检测通知超时：{failTimes} S,请检查标签检测方案是否执行完成", context.BasicConfig.Station);
                    AlarmFrom from = new AlarmFrom(AlarmType.StayTimeOver, context.BasicConfig.Station,
                        $"接收触发标签检测完成通知超时，请确认是否完成，" +
                        $"如果完成请点击确认,系统继续下一步，并重置连接;" +
                        $"如果未完成，建议联系测试工程部，并重开软件");
                    from.ShowDialog();

                    //如果标签打印完成，可以直接判定跳入下一步取标签;并重连TCP服务端
                    MessageBoxButtons messButton = MessageBoxButtons.YesNo;
                    DialogResult result = MessageBox.Show($"请检查触发标签检测方案是否执行完成", "提示", messButton);
                    if (result == DialogResult.Yes)
                    {

                        ////客户端重连
                        //driver?.Disconnect();
                        //driver?.Connect();
                        MessageBox.Show($"Socket:本台做完后请重启富特测试平台 && 上位机");
                        failTimes = 0;

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                    else
                    {


                        failTimes = 0;
                        context.CurrentProc.Result = ProcessStatus.NoFound;
                        return new ProcessResult(context.CurrentProcIndex);
                    }

                }

                UtilsTools.Delay(1000);

                //判断触发标签检测完成
                var res = driver.TcpClientGetMsg();
                if (res.Success)
                {
                    var msgs = JsonConvert.DeserializeObject<List<string>>(res.Message);
                    for (int j = 0; j < msgs.Count; j++)
                    {
                        if (msgs[j].Contains("SUCCESS;"))
                        {

                            var tem = msgs[j].Split(';');

                            context.StationInfo.ProductSn = tem[1];
                            driver.TcpClientCleMsg();
                            sendprint = false;
                            failTimes = 0;

                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }
                        else
                        {
                            failTimes = 0;
                            AlarmFrom from = new AlarmFrom(AlarmType.Visual_Inspection_NG, context.BasicConfig.Station,
                             $"本台产品标签信息与模板信息不匹配");
                            from.ShowDialog();
                            MessageBoxButtons messButton = MessageBoxButtons.YesNo;
                            DialogResult result = MessageBox.Show($"标签内容是否正确\n\r" +
                            $"点击确认--->判断OK\n\r" +
                            $"点击取消--->判定NG\n\r", "提示", messButton);
                            if (result == DialogResult.Yes)
                            {
                                driver.TcpClientCleMsg();
                                sendprint = false;//失败之后下次可以继续测试
                                context.Result = ProcessStatus.Pass;

                                //过站
                                var snpass = mom.DevicePassSnAct(
                                              new ParamValue("DeviceSn", " "),
                                              new ParamValue("WorkSn", "JTES07-01"),
                                              new ParamValue("ProgramName", " "),
                                              new ParamValue("ProSn", context.StationInfo.ProductSn),
                                              new ParamValue("Result", "OK"),
                                              new ParamValue("OpTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
                                              new ParamValue("OpUser", context.StationInfo.Worker),
                                              new ParamValue("DataAuth", "1001")
                                          );

                                // 解析返回结果
                                var response = JsonConvert.DeserializeObject<MomResponsecs<object>>(snpass.Message);
                                if (!response.IsSuccess)
                                {
                                    context.Message = $"Mes SN过站失败：{response.Msg}";
                                    MessageBox.Show($"{context.Message},点击确认后,将自动放行");

                                    return new ProcessResult(context.CurrentProcIndex + 1);

                                }


                            }
                            else
                            {

                                driver.TcpClientCleMsg();
                                sendprint = false;//失败之后下次可以继续测试
                                context.Result = ProcessStatus.Fail;
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }

                        }
                    }
                }

                return new ProcessResult(context.CurrentProcIndex);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0)
                {

                    errorProcessIndex = context.CurrentProcIndex;
                }
                ErrHandle.ReportWarn(ex);
                Thread.Sleep(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }
    }

}
