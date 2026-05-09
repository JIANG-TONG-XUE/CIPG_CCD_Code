using EvtApp.Common.Config;
using EvtApp.Config;
using EvtApp.Controller.Drivers;
using EvtApp.Execption;
using EvtApp.modle.Common;
using EvtApp.modle.IOModle;
using EvtApp.Tools;
using EvtApp.Ui.Common;
using EvtApp.UI.Process;
using hzevt.Public.Model.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Handles {

    [Bean(Type = typeof(IProcessController), Name = nameof(EmiMbHandle))]
    [StationType(StationType.EmiMb)]
    [ProcessController("EmiMbHandle", "EMI&&MB流程")]
    public class EmiMbHandle : BaseDriverManager, IProcessController {

        private bool IsBindKeys = false;
        private bool ExitLeaveCatch = false;
        private static bool ChoseVision = false;

        /// <summary>
        /// 切料队列
        /// </summary>
        private static Dictionary<int, FeederStatModle> CuttingQueue = new Dictionary<int, FeederStatModle>();
        public bool CuttingBackCall(object obj) {
            try {

                var str = (string)obj;
                
                if (!string.IsNullOrEmpty(str)) {

                    var index = int.Parse(str);
                    if (CuttingQueue.ContainsKey(index)) {
                        CuttingQueue[index].Cutting = true;
                    }
                }

                return true;
            } catch (Exception ex) {

                MessageBox.Show($"{ex}");
                return false;
            }
        }

        public EmiMbHandle() {

            var maincore = new MainCore();
            maincore.Register("CuttingBackCall", CuttingBackCall);
        }

        [ProcessHandler("MoveEmiMbBindTrayId", "移动到料盘二维码位置")]
        [Param("RobotName", DataType.String, "FancRobot", Description = "The Name of Robot")]
        [Param("SkipProcess", DataType.String, "FancRobot", Description = "The Name of Robot")]
        [Param("Command", DataType.String, "1", Description = "The Command of Robot")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult MoveEmiMbBindTrayId(IProcedureContext context)
        {
            try
            {
                var DriverName = context.CurrentProc.Param("RobotName");
                var Cmd = ushort.Parse(context.CurrentProc.Param("Command"));
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0)
                {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                var SkipProcess = context.CurrentProc.Param("SkipProcess");
                var SkipIndex = context.GetProcessIndexByName(SkipProcess.Value);
                if (SkipIndex < 0)
                {
                    SkipIndex = context.CurrentProcIndex;
                }

                //存在ID直接跳过
                if (!CuttingQueue.ContainsKey(context.StationInfo.FeedCutIndex)
                    || string.IsNullOrEmpty(CuttingQueue[context.StationInfo.FeedCutIndex].TrayId)) {

                    return new ProcessResult(SkipIndex);
                }

                var driver = Driver(DriverName) as FanacRobotDriver;
                if (driver == null)
                {

                    context.Message = $"机械臂{DriverName}：未配置，未找到！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step1:Set Move Cmd
                var ret = driver.SetOutputUshort(new ParamValue("Channel", 3), new ParamValue("Value", Cmd));
                if (!ret.Success)
                {

                    context.Message = $"机械臂{DriverName}：设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step2:Check Cmd
                for (int i = 0; i < 20; i++)
                {

                    var channel = new ParamValue("Channel", (ushort)3);
                    ret = driver.ReadInputUshort(channel);
                    if (ret.Success && (ushort.Parse(channel) == Cmd))
                    {

                        break;
                    }

                    if (i == 19)
                    {

                        context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                        return new ProcessResult(errorProcessIndex);
                    }

                    Thread.Sleep(50);
                }

                //Step3:Start Move
                ret = driver.SetOutPutBit(
                    new ParamValue("Channel", 65),
                    new ParamValue("Value", true));
                if (!ret.Success)
                {

                    context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                    Thread.Sleep(10000);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step4: Reset Cmd
                ret = driver.SetOutputUshort(new ParamValue("Channel", 3), new ParamValue("Value", (ushort)0));
                if (!ret.Success)
                {

                    context.Message = $"机械臂{DriverName}：设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step5:Check Move Is Finished?
                DateTime start = DateTime.Now;
                do
                {

                    ret = driver.ReadInputBit(new ParamValue("Channel", 65));
                    if (ret.Success && (bool)ret.Obj)
                    {
                        break;
                    }

                    if ((DateTime.Now - start).TotalSeconds > 60)
                    {

                        context.Message = $"机械臂{DriverName}：设置移动{Cmd}超时一分钟！！！";
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                        Thread.Sleep(10000);
                    }

                    Thread.Sleep(10);
                }
                while (true);

                //Step6:Reset Move
                ret = driver.SetOutPutBit(new ParamValue("Channel", 65), new ParamValue("Value", false));
                if (!ret.Success)
                {

                    context.Message = $"机械臂{DriverName}：设置移动停止失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }

                ret = driver.SetOutPutBit(new ParamValue("Channel", 66), new ParamValue("Value", true));
                if (!ret.Success)
                {

                    context.Message = $"机械臂{DriverName}：重置置移动失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }

                Thread.Sleep(100);

                ret = driver.SetOutPutBit(new ParamValue("Channel", 66), new ParamValue("Value", false));
                if (!ret.Success)
                {
                    context.Message = $"机械臂{DriverName}：重置置移动失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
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

        [ProcessHandler("EmiMbBindTrayId", "绑定料盘编号")]
        public IProcessResult EmiMbBindTrayId(IProcedureContext context)
        {
            try {

                CuttingQueue[context.StationInfo.FeedCutIndex].TrayId = context.KeyMateriaSn;

                //后续增加料盘管控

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

        [ProcessHandler("EMIMBMonitorAirPressure", "EMI&&MB监控气压")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult EMIMBMonitorAirPressure(IProcedureContext context) {
            try {

                var Input = new EMIMBIoIn();
           
                //缓存阻挡上升
                if (Input.PressureGaugeDetection) {

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                //气压报警
                AlarmFrom alarm = new AlarmFrom(AlarmType.Air_Pressure_Alarm, context.StationInfo.Station);
                alarm.ShowDialog();

                return new ProcessResult(context.CurrentProcIndex);

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("EMIMBLowerProductRelease", "EMI&&MB下层流板")]
        [Param("ExposureTime", DataType.String, "30000")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult EMIMBLowerProductRelease(IProcedureContext context) {
            try {

                var Input = new EMIMBIoIn();
                var Output = new EMIMBIoOut();

                var evtdriver = new EvtDriver();
                var FlagNextUpRequre = false;
                var exposuretime = int.Parse(context.CurrentProc.Param("ExposureTime"));

                #region 判断镜像下站
                try
                {
                    var NextUpRequre = false;
                    //判断下站是否要料
                    var ress = evtdriver.GetEquipmentInstance(new ParamValue("station", context.BasicConfig.NextStation));
                    if (ress.Success)
                    {

                        var equipMentInstantInfo = JsonConvert.DeserializeObject<EquipMentInstantInfo>(ress.Obj.ToString());
                        NextUpRequre = Convert.ToBoolean(equipMentInstantInfo.equipmentInfo.DemandStatus1);
                        if (NextUpRequre && Input.LeaveCatchSenior)
                        {
                            ExitLeaveCatch = true;
                            Output.LeaveCatch = true;
                            int times = 0;
                            do {

                                UtilsTools.Delay(100);
                                if (!Input.LeaveCatchSenior) {

                                    break;
                                }
                            }
                            while (times++ < 20);
                            Output.LeaveCatch = false;
                        }
                    }
                }
                catch (Exception) { 
                
                }
                #endregion

                //工作位后光电感应
                if (Input.UpperLayerWorkPositionRearPhotoelectric)
                {

                    Output.UpperLayerWorkPositionBlockAction = false;
                    IsBindKeys = false;

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                //下层无载板
                if (!Input.LowerLayerBlockFrontPhotoelectric) {

                    Output.LowerLayerBlockAction = false;
                    //上游下层允许进料
                    Output.LowerLayerAllowFeedInDownstream = true;
                    //下游下层进料完成
                    Output.LowerLayerFeedCompleteInDownstream = false;
                }

                //下层到位
                if (Input.LowerLayerBlockFrontPhotoelectric) {

                    //上游下层允许进料
                    Output.LowerLayerAllowFeedInDownstream = false;
                    //下游下层进料完成
                    Output.LowerLayerFeedCompleteInDownstream = true;
                    //下层请求出料
                    Output.UpperLayerRequestUnloadInDownstream = true;

                    //判断上站下层是否要料
                    var ret = evtdriver.GetEquipmentInstance(new ParamValue("station", context.BasicConfig.LastStion));
                    if (ret.Success) {

                        var equipMentInstantInfo = JsonConvert.DeserializeObject<EquipMentInstantInfo>(ret.Message);
                        if (equipMentInstantInfo != null) {
                            if (equipMentInstantInfo.produceInfo != null) {

                                FlagNextUpRequre = Convert.ToBoolean(equipMentInstantInfo.equipmentInfo.DemandStatus2);
                            }
                        }

                    }

                    if (FlagNextUpRequre) {

                        Output.LowerLayerBlockAction = true;
                        DateTime begintime = DateTime.Now;
                        do {
                            if ((DateTime.Now - begintime).TotalMilliseconds > exposuretime) {
                                //提示拍照异常和处理手段
                                //ErrHandle.SendWarnMsg($"下层放板：下层离开位光电感应超时", context.BasicConfig.Station);
                                Output.LowerLayerBlockAction = false;
                                //跳转异常
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            } else {
                                Thread.Sleep(100);
                            }
                        } while (!Input.LowerLayerBlockRearPhotoelectric);

                        Output.LowerLayerBlockAction = false;

                        do {
                            if ((DateTime.Now - begintime).TotalMilliseconds > exposuretime) {
                                //提示拍照异常和处理手段
                                //ErrHandle.SendWarnMsg($"下层放板：上站下层进料完成信号超时", context.BasicConfig.Station);
                                //跳转异常
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            } else {
                                Thread.Sleep(100);
                            }
                        } while (!Input.LowerLayerBlockRearPhotoelectric);
                    }
                }

                return new ProcessResult(context.CurrentProcIndex + 1);

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("EMIMBWaitProduct", "EMI&&MB等待产品到位")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult EMIMBWaitProduct(IProcedureContext context) {
            try {

                var Input = new EMIMBIoIn();
                var Output = new EMIMBIoOut();

                //工作顶升气缸下降 & 工作阻挡顶升
                Output.UpperLayerWorkPositionLiftAction = false;
                Output.UpperLayerWorkPositionLowerAction = true;
                Output.UpperLayerWorkPositionBlockAction = false;

                //上下层倍速链打开
                Output.LowerLayerSpeedMultiplierChainAction = true;
                Output.UpperLayerSpeedMultiplierChainAction = true;

                //设置运行灯
                Output.TowerGreen = true;

                //缓存位-》工作位
                if (Input.UpperLayerCachePositionFrontPhotoelectric 
                    &&!Input.UpperLayerCachePositionRearPhotoelectric 
                    && !Input.UpperLayerWorkPositionFrontPhotoelectric) {

                    Output.UpperLayerCachePositionBlockAction = true;
                }

                //缓存阻挡上升
                if (Input.UpperLayerCachePositionRearPhotoelectric 
                    || Input.UpperLayerWorkPositionFrontPhotoelectric) {

                    Output.UpperLayerCachePositionBlockAction = false;

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                return new ProcessResult(context.CurrentProcIndex);

            } 
            catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("EMIMBProductUp", "EMI&&MB工作顶升")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult EMIMBProductUp(IProcedureContext context) {
            try {

                var Input = new EMIMBIoIn();
                var Output = new EMIMBIoOut();

                //顶升气缸
                Output.UpperLayerWorkPositionLowerAction = false;
                Output.UpperLayerWorkPositionLiftAction = true;
                UtilsTools.Delay(3000);

                //判断是否顶升到位
                if (!Input.WorkPositionLiftAntiTopOffset1 || !Input.WorkPositionLiftAntiTopOffset2) {

                    //顶升异常
                    AlarmFrom alarm = new AlarmFrom(AlarmType.Jacking_In_Place_NG, context.StationInfo.Station);
                    alarm.ShowDialog();

                    return new ProcessResult(context.CurrentProcIndex);
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            } 
            catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(2000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("EMIMBNGMove", "NG料带移动")]
        [Param("Time", DataType.String, "3", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult EMIMBNGMove(IProcedureContext context) {
            try {

                var Input = new EMIMBIoIn();
                var Output = new EMIMBIoOut();
                var time = int.Parse(context.CurrentProc.Param("Time").Value) * 1000;

                if (Input.NGConveyorLineInterlockPhotoelectric3) {
                    
                    //报警
                    AlarmFrom alarm = new AlarmFrom(AlarmType.NgMateriasFull, context.BasicConfig.Station);
                    alarm.ShowDialog();

                    return new ProcessResult(context.CurrentProcIndex);
                }

                if (Input.NGConveyorLineInterlockPhotoelectric1)
                {

                    //报警
                    Output.NGConveyorBeltMotor = true;
                    UtilsTools.Delay(time);
                    Output.NGConveyorBeltMotor = false;
                }
                else {

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                return new ProcessResult(context.CurrentProcIndex);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(2000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("EMIMBProductRealse", "EMI&&MB产品放行")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult EMIMBProductRealse(IProcedureContext context) {
            
            try {

                var Input = new EMIMBIoIn();
                var Output = new EMIMBIoOut();
                var evtdriver = new EvtDriver();
                bool NextUpRequre = false;

                //判断下站是否要料
                var ret = evtdriver.GetEquipmentInstance(new ParamValue("station", context.BasicConfig.NextStation));
                if (ret.Success) {

                    var equipMentInstantInfo = JsonConvert.DeserializeObject<EquipMentInstantInfo>(ret.Obj.ToString());
                    NextUpRequre = Convert.ToBoolean(equipMentInstantInfo.equipmentInfo.DemandStatus1);
                }

                //工位没产品可以跳出当前放行逻辑
                if (!Input.UpperLayerWorkPositionFrontPhotoelectric)
                {
                    UtilsTools.Delay(5000);
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }


                //针对镜像线
                if (Input.LeaveCatchSenior)  {
                    ExitLeaveCatch = true;

                    return new ProcessResult(context.CurrentProcIndex);
                }
                else {
                    //存在离开缓存 所以可以放行
                    if (ExitLeaveCatch) {
                        NextUpRequre = ExitLeaveCatch;
                    }
                }

                if (NextUpRequre) {

                    //工作阻挡&工作位下降
                    Output.UpperLayerWorkPositionBlockAction = true;
                    Output.UpperLayerWorkPositionLiftAction = false;
                    Output.UpperLayerWorkPositionLowerAction = true;
                }

                //工作位后光电感应
                if (Input.UpperLayerWorkPositionRearPhotoelectric) {

                    Output.UpperLayerWorkPositionBlockAction = false;
                    IsBindKeys = false;

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                return new ProcessResult(context.CurrentProcIndex);
            } 
            catch (Exception ex) {

                context.Log.LogError($"{ex.Message}{ex.StackTrace}");
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(2000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("DannyColeVisionQR", "丹尼科尔读码")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("QRMsgs", DataType.String, "G;1_1_4;1", Description = "引导命令")]
        [Param ("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult DannyColeVisionQR(IProcedureContext context) {

            try {

                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                var Msg = new ParamValue("Msg", $"{context.CurrentProc.Param("QRMsgs").Value}");

                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                if (failProcessIndex < 0) {
                    failProcessIndex = context.CurrentProcIndex;
                }

                var ret = driver.TcpClienSendMsg(Msg);
                if (!ret.Success) {

                    ErrHandle.SendWarnMsg($"发送打印失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                    MessageBox.Show($"发送打印失败：{ret.Message},请检查处理");
                    return new ProcessResult(context.CurrentProcIndex);
                }

                UtilsTools.Delay(2000);

                var msgs = JsonConvert.DeserializeObject<List<string>>(driver.TcpClientGetMsg().Message);
                for (int j = 0; j < msgs.Count; j++) {

                    if (msgs[j].Length > 30 && msgs[j].Contains("EVT")) {

                        context.KeyMateriaSn = msgs[j];
                        driver.TcpClientDelMsg(new ParamValue("Msg", msgs[j]));
                        //UtilsTools.AddKeymateria(context.KeyMateriaSn);

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    } else if (msgs[j].Contains("NG;0;1")) {

                        driver.TcpClientDelMsg(new ParamValue("Msg", msgs[j]));
                    }
                }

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

        [ProcessHandler("DannyColeVisionGetMateria", "丹尼科尔视觉取料引导计算")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("RobotXposion", DataType.String, "1&", Description = "机械臂X偏移")]
        [Param("RobotYposion", DataType.String, "1&", Description = "机械臂Y偏移")]
        [Param("RobotAposion", DataType.String, "1&", Description = "机械臂A偏移")]
        [Param("GuideMsgs", DataType.String, "G;1_1_2;1;&G;1_1_2;1;", Description = "引导命令")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult DannyColeVisionGetMateria(IProcedureContext context) {

            try {

                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                var temp = context.CurrentProc.Param("GuideMsgs").Value.Split('&');
                var guidemsgs = "";

                double robotxp = 0;
                double robotyp = 0;
                double robotap = 0;

                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);

                if (temp.Length >= 2) {

                    var xstr = context.CurrentProc.Param("RobotXposion").Value.Split('&'); 
                    var ystr = context.CurrentProc.Param("RobotYposion").Value.Split('&');
                    var astr = context.CurrentProc.Param("RobotAposion").Value.Split('&');

                    if (context.StationInfo.FeedCutIndex == 1) {
                        guidemsgs = temp[0];
                        robotxp = double.Parse(xstr[0]);
                        robotyp = double.Parse(ystr[0]);
                        robotap = double.Parse(astr[0]);
                    } else {
                        guidemsgs = temp[1];
                        robotxp = double.Parse(xstr[1]);
                        robotyp = double.Parse(ystr[1]);
                        robotap = double.Parse(astr[1]);
                    }

                } else {

                    robotxp = double.Parse(context.CurrentProc.Param("RobotXposion").Value);
                    robotyp = double.Parse(context.CurrentProc.Param("RobotYposion").Value);
                    robotap = double.Parse(context.CurrentProc.Param("RobotAposion").Value);
                    guidemsgs = context.CurrentProc.Param("GuideMsgs").Value;
                }

                //Step1:发送
                driver.TcpClientCleMsg();

                var Msg = new ParamValue("Msg", guidemsgs);
                var ret = driver.TcpClienSendMsg(Msg);
                if (!ret.Success) {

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

                        if (msgs[j].Contains("OK;0;0;"))
                        {

                            var pmsg = msgs[j].Split(';');
                            var xp = double.Parse(pmsg[3]);
                            var yp = double.Parse(pmsg[4]);
                            var ap = double.Parse(pmsg[5]);

                            //Step4:计算偏移量
                            context.RobotOffset.XOffset = xp - robotxp;
                            context.RobotOffset.YOffset = yp - robotyp;
                            context.RobotOffset.AOffset = ap - robotap;
                            driver.TcpClientCleMsg();

                            context.Log.LogInfo($"{context.StationInfo.ProductSn},原始数据：{xp}；{yp}；{ap};机械标定：{robotxp}；{robotyp}；{robotap}");
                            context.Result = ProcessStatus.Found;

                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }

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
                                "视觉引导匹配失败，请联系视觉工程师，解锁后重新获取直至成功为止");
                            alarm.ShowDialog();
                        
                        }

                    }
                }
                else {
                    var from = new CountdownFrom( 5, $"视觉引导未正确响应,重新尝试中...");
                    from.ShowDialog();
                }

                context.Result = ProcessStatus.NoFound;

                return new ProcessResult(context.CurrentProcIndex);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("DannyColeVisionGetMateriaV2", "丹尼科尔视觉取料引导计算")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("RobotXposion", DataType.String, "1&", Description = "机械臂X偏移")]
        [Param("RobotYposion", DataType.String, "1&", Description = "机械臂Y偏移")]
        [Param("RobotAposion", DataType.String, "1&", Description = "机械臂A偏移")]
        [Param("GuideMsgs", DataType.String, "G;1_1_2;1;&G;1_1_2;1;", Description = "引导命令")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult DannyColeVisionGetMateriaV2(IProcedureContext context)
        {

            try
            {

                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                var temp = context.CurrentProc.Param("GuideMsgs").Value.Split('&');
                var guidemsgs = "";

                double robotxp = 0;
                double robotyp = 0;
                double robotap = 0;

                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);

                if (temp.Length >= 2)
                {

                    var xstr = context.CurrentProc.Param("RobotXposion").Value.Split('&');
                    var ystr = context.CurrentProc.Param("RobotYposion").Value.Split('&');
                    var astr = context.CurrentProc.Param("RobotAposion").Value.Split('&');

                    if (context.StationInfo.FeedCutIndex == 1)
                    {
                        guidemsgs = temp[0];
                        robotxp = double.Parse(xstr[0]);
                        robotyp = double.Parse(ystr[0]);
                        robotap = double.Parse(astr[0]);
                    }
                    else
                    {
                        guidemsgs = temp[1];
                        robotxp = double.Parse(xstr[1]);
                        robotyp = double.Parse(ystr[1]);
                        robotap = double.Parse(astr[1]);
                    }

                }
                else
                {

                    robotxp = double.Parse(context.CurrentProc.Param("RobotXposion").Value);
                    robotyp = double.Parse(context.CurrentProc.Param("RobotYposion").Value);
                    robotap = double.Parse(context.CurrentProc.Param("RobotAposion").Value);
                    guidemsgs = context.CurrentProc.Param("GuideMsgs").Value;
                }

                //Step1:发送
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

                        if (msgs[j].Contains("OK;0;0;"))
                        {

                            var pmsg = msgs[j].Split(';');
                            var xp = double.Parse(pmsg[3]);
                            var yp = double.Parse(pmsg[4]);
                            var ap = double.Parse(pmsg[5]);

                            //Step4:计算偏移量
                            context.RobotOffset.XOffset = xp - robotxp;
                            context.RobotOffset.YOffset = yp - robotyp;
                            context.RobotOffset.AOffset = ap - robotap;
                            driver.TcpClientCleMsg();

                            context.Log.LogInfo($"{context.StationInfo.ProductSn},原始数据：{xp}；{yp}；{ap};机械标定：{robotxp}；{robotyp}；{robotap}");
                            context.Result = ProcessStatus.Found;

                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }

                        if (msgs[j].Contains("NG"))
                        {

                            //删除信息
                            driver.TcpClientDelMsg(new ParamValue("Msg", msgs[j]));

                            //没有失败流程走报警处理
                            AlarmFrom alarm = new AlarmFrom(AlarmType.Visual_Match_NG,
                                context.BasicConfig.Station,
                                "视觉引导匹配失败，请联系设备技术员进行排查");
                            alarm.ShowDialog();

                            MessageBoxButtons messButton1 = MessageBoxButtons.OKCancel;
                            DialogResult result1 = MessageBox.Show($"视觉引导NG，请技术员处理排查：\n\r" +
                                $"1、手动重新调整被引导物的位置\n\r" +
                                $"2、查看视觉引导程序是否Mark点未找到\n\r" +
                                $"是 --》 再次引导尝试\n\r" +
                                $"取消--》 打不良", "提示", messButton1);
                            if (result1 == DialogResult.OK)
                            {
                                if (failProcessIndex > 0)
                                    return new ProcessResult(failProcessIndex);
                                else {

                                    return new ProcessResult(context.CurrentProcIndex);
                                }
                            }
                            else
                            {
                                var mes = new MesDriver();
                                var resss = mes.Sn_Pass_Staion(
                                    new ParamValue("ModelNo", context.StationInfo.Mo),
                                    new ParamValue("SerialNo", context.StationInfo.ProductSn),
                                    new ParamValue("StationSN", context.StationInfo.Station),
                                    new ParamValue("ResultStr", "NG"),
                                    new ParamValue("Ng_Code", "A08"),
                                    new ParamValue("Ng_Info", "引导异常"),
                                    new ParamValue("PersonName", context.StationInfo.Worker)
                                    );
                                var from = new CountdownFrom(5, $"MES NG过站:{resss.Message}");
                                from.ShowDialog();

                                return new ProcessResult(0);
                            }

                        }

                    }
                }
                else
                {
                    var from = new CountdownFrom(5, $"视觉引导未正确响应,重新尝试中...");
                    from.ShowDialog();
                }

                context.Result = ProcessStatus.NoFound;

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

        [ProcessHandler("FancRobotMoveByCfg", "发那科机械臂移动")]
        [Param("RobotName", DataType.String, "FancRobot", Description = "The Name of Robot")]
        [Param("Type", DataType.String, "1", Description = "0：扫码 1：视觉引导 2：取料  ")]
        [Param("FeedId", DataType.String, "0", Description = "供料机ID")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult FancRobotMoveByCfg(IProcedureContext context) {

            try {

                var Config = new BasicModle();
                var DriverName = context.CurrentProc.Param("RobotName");
                var type = int.Parse(context.CurrentProc.Param("Type"));
                var feederid = int.Parse(context.CurrentProc.Param("FeedId"));

                var errorProcess = context.CurrentProc.Param("FailProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                if (string.IsNullOrEmpty(Config.MateriaToltalNum) || string.IsNullOrEmpty(Config.FeederCounts)
                    || string.IsNullOrEmpty(Config.RobotCmdOffset) || string.IsNullOrEmpty(Config.MateriaIndexInfo)
                    || string.IsNullOrEmpty(Config.RobotCmdFeedOffset) || string.IsNullOrEmpty(Config.RobotStartCmd)
                    || string.IsNullOrEmpty(Config.RobotStartGetMateria) || string.IsNullOrEmpty(Config.RobotStartReadQr)) {

                    MessageBox.Show("料仓配置有问题！！！");
                    return new ProcessResult(errorProcessIndex);
                }

                var totalnum = int.Parse(Config.MateriaToltalNum);
                var feedcount = int.Parse(Config.FeederCounts);
                var robotoffset = int.Parse(Config.RobotCmdOffset);

                var materiaindexinfo = Config.MateriaIndexInfo.Split(';');
                var materiaindex = int.Parse(materiaindexinfo[feederid]);

                var robotfeedoffset = int.Parse(Config.RobotCmdFeedOffset);
                var robotstartcmd = int.Parse(Config.RobotStartCmd);
                var robotstartqrcmd = int.Parse(Config.RobotStartReadQr);
                var robotstartget = int.Parse(Config.RobotStartGetMateria);

                //料盘应该切料
                if (materiaindex >= totalnum) {

                    //var Output = new EMIMBIoOut();
                    //var Input = new EMIMBIoIn();

                    ////判断切料是否完成
                    //materiaindexinfo[feederid] = "0";
                    //var configinfo = "";
                    //for (int k = 0; k < materiaindexinfo.Length; k++) {
                    //    configinfo += materiaindexinfo[k];
                    //    if (k != materiaindexinfo.Length - 1) {
                    //        configinfo += ";";
                    //    }
                    //}

                    //Config.MateriaIndexInfo = configinfo;
                    //CfgHandle.write(Config);

                    return new ProcessResult(errorProcessIndex);
                }

                var Cmd = materiaindex * robotoffset + feederid * robotfeedoffset;
                if (type == 0) {
                    Cmd += robotstartqrcmd;
                } else if (type == 1) {
                    Cmd += robotstartcmd;
                } else if (type == 2) {
                    Cmd += robotstartget;
                }

                var driver = Driver(DriverName) as FanacRobotDriver;
                if (driver == null) {

                    context.Message = $"机械臂{DriverName}：未配置，未找到！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step1:Set Move Cmd
                var ret = driver.SetOutputUshort(new ParamValue("Channel", 3), new ParamValue("Value", Cmd));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step2:Check Cmd
                for (int i = 0; i < 20; i++) {

                    var channel = new ParamValue("Channel", (ushort)3);
                    ret = driver.ReadInputUshort(channel);
                    if (ret.Success && (ushort.Parse(channel) == Cmd)) {

                        break;
                    }

                    if (i == 19) {

                        context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);


                        return new ProcessResult(errorProcessIndex);
                    }

                    Thread.Sleep(50);
                }

                //Step3:Start Move
                ret = driver.SetOutPutBit(
                    new ParamValue("Channel", 65),
                    new ParamValue("Value", true));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step4: Reset Cmd
                ret = driver.SetOutputUshort(new ParamValue("Channel", 3), new ParamValue("Value", (ushort)0));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step5:Check Move Is Finished?
                DateTime start = DateTime.Now;
                do {

                    ret = driver.ReadInputBit(new ParamValue("Channel", 65));
                    if (ret.Success && (bool)ret.Obj) {
                        break;
                    }

                    if ((DateTime.Now - start).TotalSeconds > 60) {

                        context.Message = $"机械臂{DriverName}：设置移动{Cmd}超时一分钟！！！";
                        //context.Log.LogInfo(context.Message, logid);
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                        Thread.Sleep(10000);
                    }

                    Thread.Sleep(10);
                }
                while (true);

                //Step6:Reset Move
                ret = driver.SetOutPutBit(new ParamValue("Channel", 65), new ParamValue("Value", false));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动停止失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }
                ret = driver.SetOutPutBit(new ParamValue("Channel", 66), new ParamValue("Value", true));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：重置置移动失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }
                
                UtilsTools.Delay(100);

                ret = driver.SetOutPutBit(new ParamValue("Channel", 66), new ParamValue("Value", false));
                if (!ret.Success) {
                    context.Message = $"机械臂{DriverName}：重置置移动失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }

                if (type == 2) {

                    materiaindexinfo[feederid] = (materiaindex + 1).ToString();
                    var configinfo = "";
                    for (int k = 0; k < materiaindexinfo.Length; k++) {

                        configinfo += materiaindexinfo[k];
                        if (k != materiaindexinfo.Length - 1) {
                            configinfo += ";";
                        }
                    }

                    Config.MateriaIndexInfo = configinfo;
                    Config.RobotCmd = Cmd.ToString();
                    CfgHandle.write(Config);
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("EmiMbCheckMateriasPlace", "EMI&MB工站取料前检测")]
        [Param("RobotName", DataType.String, "FancRobot", Description = "The Name of Robot")]
        [Param("StartCmd", DataType.String, "1", Description = "初始步骤")]
        [Param("EndCmd", DataType.String, "25", Description = "结束步骤")]
        [Param("Step", DataType.String, "1", Description = "步长")]
        [Param("Cmd", DataType.String, "1", Description = "当前步")]
        [Param("FeederId", DataType.String, "1", Description = "当前供料机")]
        [Param("FeederCounts", DataType.String, "1", Description = "供料机数量")]
        [Param("FeederOfsset", DataType.String, "100", Description = "供料机间偏移数据")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult EmiMbCheckMateriasPlace(IProcedureContext context) {

            try {

                var DriverName = context.CurrentProc.Param("RobotName");
                var startcmd = int.Parse(context.CurrentProc.Param("StartCmd"));
                var endcmd = int.Parse(context.CurrentProc.Param("EndCmd"));
                var step = int.Parse(context.CurrentProc.Param("Step"));
                var cmd = int.Parse(context.CurrentProc.Param("Cmd"));
                var Input = new EMIMBIoIn();
                var Output = new EMIMBIoOut();

                var errorProcess = context.CurrentProc.Param("FailProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                var feederindex = int.Parse(context.CurrentProc.Param("FeederId"));
                var feedercount = int.Parse(context.CurrentProc.Param("FeederCounts"));
                var feederoffset = int.Parse(context.CurrentProc.Param("FeederOfsset"));

                //十分重要事情：切料状态 绝对 绝对 不能动机器臂
                do {

                    UtilsTools.Delay(100);
                    if (context.StationInfo.BanRobotMove) {

                        context.Log.LogInfo($"供料机在切料，停止运行机械臂取料 10s");
                        UtilsTools.Delay(10000);
                    }
                }
                while (context.StationInfo.BanRobotMove);

                //设置当前供料机的ID
                context.StationInfo.FeedCutIndex = feederindex;

                //判断当前供料机是否允许取料
                var allowget = false;
                for (int i = 0; i < feedercount; i++) {
                    
                    if (!CuttingQueue.ContainsKey(i+1)) {

                        if (i == 0) {

                            object obj = Input.LeftUpperExitRequestRobotPick;
                            CuttingQueue.Add(i + 1, new FeederStatModle(i + 1, feedercount, obj));
                        } else {

                            object obj = Input.RightUpperExitRequestRobotPick;
                            CuttingQueue.Add(i + 1, new FeederStatModle(i + 1, feedercount, obj));
                        }
                    }
                }

                if (!CuttingQueue.ContainsKey(feederindex)) {

                    CuttingQueue.Add(
                        feederindex,
                        new FeederStatModle(
                            feederindex,
                            feedercount,
                            Input.LeftUpperExitRequestRobotPick)
                        );
                } 
                
                do {

                    if (feederindex == 1) {
                        allowget = Input.LeftUpperExitRequestRobotPick;
                    } else {
                        allowget = Input.RightUpperExitRequestRobotPick;
                    }

                    if (allowget) {

                        if (cmd > endcmd)
                        {

                            //发起切料，等待12s后再次回来检查
                            CuttingQueue[feederindex].Cutting = true;
                            cmd = startcmd;
                            context.CurrentProc.SetParam("Cmd", cmd.ToString());
                            context.StationInfo.BanCutting = false;

                            //等待切料启动
                            do {

                                var from = new CountdownFrom(
                                    5,
                                    $"供料机{feederindex}，切换料盘中...\n\r等待取料信号消失中");
                                from.ShowDialog();

                                if (feederindex == 1)
                                {
                                    allowget = Input.LeftUpperExitRequestRobotPick;
                                }
                                else
                                {
                                    allowget = Input.RightUpperExitRequestRobotPick;
                                }
                            }
                            while (allowget);

                            //切到备用供料机
                            if (feedercount > 1)
                            {
                                break;
                            }

                            return new ProcessResult(context.CurrentProcIndex);
                        }
                        break;
                    } 
                    else {

                        CountdownFrom from;

                        //有备用供料机
                        if (feedercount > 1) {

                            from = new CountdownFrom(
                                5,
                                $"供料机{feederindex}不允许取料，切换供料机中...");
                            from.ShowDialog();
                            break;
                        }

                        //没有备用供料机就老实等着吧
                        from = new CountdownFrom(
                            10,
                            $"等待供料机取料信号...");
                        from.ShowDialog();
                    }
                }
                while (true);

                //当前供料机不允许取料条件下有备胎，备胎转正
                if (feedercount > 1 && !allowget) {

                    if (feederindex == 1) {

                        //切入下一个供料机程序
                        feederindex += 1;
                        context.CurrentProc.SetParam("StartCmd", (startcmd + feederoffset).ToString());
                        context.CurrentProc.SetParam("EndCmd", (endcmd + feederoffset).ToString());
                        context.CurrentProc.SetParam("Cmd", (startcmd + feederoffset).ToString());
                        context.CurrentProc.SetParam("FeederId", feederindex.ToString());
                    }
                    else {

                        //切回上一个供料机程序
                        feederindex = 1;
                        context.CurrentProc.SetParam("StartCmd", (startcmd - feederoffset).ToString());
                        context.CurrentProc.SetParam("EndCmd", (endcmd - feederoffset).ToString());
                        context.CurrentProc.SetParam("Cmd", (startcmd - feederoffset).ToString());
                        context.CurrentProc.SetParam("FeederId", feederindex.ToString());
                    }

                    return new ProcessResult(context.CurrentProcIndex);
                }

                //十分重要事情：取料状态 绝对 绝对 绝对不允许供料机动作
                context.StationInfo.BanCutting = true;

                var driver = Driver(DriverName) as FanacRobotDriver;
                if (driver == null) {

                    context.Message = $"机械臂{DriverName}：未配置，未找到！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step1:Set Move Cmd
                var ret = driver.SetOutputUshort(new ParamValue("Channel", 3), new ParamValue("Value", cmd));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step2:Check Cmd
                for (int i = 0; i < 20; i++) {

                    var channel = new ParamValue("Channel", (ushort)3);
                    ret = driver.ReadInputUshort(channel);
                    if (ret.Success && (ushort.Parse(channel) == cmd)) {

                        break;
                    }

                    if (i == 19) {

                        context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);


                        return new ProcessResult(errorProcessIndex);
                    }

                    Thread.Sleep(50);
                }

                //Step3:Start Move
                ret = driver.SetOutPutBit(
                    new ParamValue("Channel", 65),
                    new ParamValue("Value", true));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step4: Reset Cmd
                ret = driver.SetOutputUshort(new ParamValue("Channel", 3), new ParamValue("Value", (ushort)0));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step5:Check Move Is Finished?
                DateTime start = DateTime.Now;
                do {

                    ret = driver.ReadInputBit(new ParamValue("Channel", 65));
                    if (ret.Success && (bool)ret.Obj) {
                        break;
                    }

                    if ((DateTime.Now - start).TotalSeconds > 60) {

                        context.Message = $"机械臂{DriverName}：设置移动{cmd}超时一分钟！！！";
                        //context.Log.LogInfo(context.Message, logid);
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                        Thread.Sleep(10000);
                    }

                    Thread.Sleep(10);
                }
                while (true);

                //Step6:Reset Move
                ret = driver.SetOutPutBit(new ParamValue("Channel", 65), new ParamValue("Value", false));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动停止失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }
                ret = driver.SetOutPutBit(new ParamValue("Channel", 66), new ParamValue("Value", true));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：重置置移动失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }
                UtilsTools.Delay(100);
                ret = driver.SetOutPutBit(new ParamValue("Channel", 66), new ParamValue("Value", false));
                if (!ret.Success) {
                    context.Message = $"机械臂{DriverName}：重置置移动失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }

                //刷新步骤
                context.CurrentProc.SetParam("Cmd", (step + cmd).ToString());
                context.StationInfo.MatriaIndex = cmd - startcmd;
                CuttingQueue[feederindex].UseCount = endcmd - cmd;
                context.StationInfo.BanCutting = false;

                return new ProcessResult(context.CurrentProcIndex + 1);
            } 
            catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("EMIMBCuttingMaterias", "EMI&MB切料")]
        [Param("Time", DataType.String, "30", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult EMIMBCuttingMaterias(IProcedureContext context) {
            try {

                var Output = new EMIMBIoOut();
                var Input = new EMIMBIoIn();
                var time = int.Parse(context.CurrentProc.Param("Time").Value) * 1000;

                //禁止切料，下一轮再来
                if (context.StationInfo.BanCutting) {

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                CountdownFrom from;
                foreach (var temp in CuttingQueue) {
                    
                    //切料状态允许切料下
                    if (temp.Value.Cutting) {

                        var failtimes = 0;

                        if (temp.Value.FeederId == 1) {

                            //判断切料
                            if (Input.LeftUpperExitRequestRobotPick) {
                                
                                while (Input.LeftUpperExitRequestRobotPick 
                                    && !context.StationInfo.BanCutting){

                                    Output.LeftUpperExitComplete = true;
                                    context.StationInfo.BanRobotMove = true;
                                    context.Log.LogInfo($"1号供料机，发起自动切料中");
                                    from = new CountdownFrom(5, $"1号供料机，自动切料中");
                                    from.ShowDialog();
                                    context.Log.LogInfo($"1号供料机，发起切料结束");
                                    Output.LeftUpperExitComplete = false;
                                    context.StationInfo.BanRobotMove = false;

                                    if (failtimes++ > 3)
                                    {
                                        from = new CountdownFrom(5,
                                            $"对供料机{temp.Value.FeederId}:发起切料信号多次，" +
                                            $"供料机对应允许取料信号未消失,可能供料机异常或未开启；" +
                                            $"切料失败，请手动复位处理");
                                        from.ShowDialog();

                                        temp.Value.Cutting = false;
                                        break;
                                    }
                                }
                            } 
                            else {

                                from = new CountdownFrom(5,
                                           $"供料机{temp.Value.FeederId}：状态不适合切料状态，" +
                                            $"不允许取料状态下，系统无法设置切料;");
                                from.ShowDialog();
                            }
                        } 
                        else if (temp.Value.FeederId == 2) {

                            //判断切料
                            if (Input.RightUpperExitRequestRobotPick) {

                                while (Input.RightUpperExitRequestRobotPick
                                && !context.StationInfo.BanCutting) {

                                    Output.RightUpperExitComplete = true;
                                    context.Log.LogInfo($"2号供料机，发起自动切料中");
                                    context.StationInfo.BanRobotMove = true;
                                    from = new CountdownFrom(5, $"2号供料机，自动切料中");
                                    from.ShowDialog();
                                    context.Log.LogInfo($"2号供料机，发起切料结束");
                                    Output.RightUpperExitComplete = false;
                                    context.StationInfo.BanRobotMove = false;

                                    if (failtimes++ > 3)
                                    {

                                        from = new CountdownFrom(5,
                                            $"对供料机{temp.Value.FeederId}：" +
                                            $"发起切料信号多次，" +
                                            $"供料机对应允许取料信号未消失," +
                                            $"可能供料机异常或未开启；" +
                                            $"切料失败，请手动复位处理");
                                        from.ShowDialog();

                                        temp.Value.Cutting = false;
                                        break;
                                    }
                                }
                            } 
                            else {

                                from = new CountdownFrom(5,
                                           $"供料机{temp.Value.FeederId}：状态不适合切料状态，" +
                                            $"不允许取料状态下，系统无法设置切料;");
                                from.ShowDialog();
                            }
                        }

                        //等待切料完成
                        if (failtimes < 3) {

                            var waittimes = 0;
                            temp.Value.Cutting = false;

                            do {
                                
                                if ((bool)temp.Value.ReadyStat) {

                                    temp.Value.UseCount = temp.Value.FeederCount ;
                                    break;
                                }

                                UtilsTools.Delay(100);

                                if (waittimes++ > 200) {

                                    from = new CountdownFrom(5,
                                            $"供料机{temp.Value.FeederId}切料发起成功，切料超时{waittimes}s 未就位,请关注，" +
                                            $"系统自动发起{++temp.Value.CuttingFailTimes}次切料，" +
                                            $"长时间未完成切料将自动复位");
                                    from.ShowDialog();

                                    break;
                                }
                            }
                            while (true);


                            temp.Value.TrayId = "";
                            temp.Value.CutFinTime = DateTime.Now;//切料完成
                        }
                    }

                }

                return new ProcessResult(context.CurrentProcIndex + 1);

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(2000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("FancRobotMoveByAddOffset", "发那科机械臂步进式移动")]
        [Param("RobotName", DataType.String, "FancRobot", Description = "The Name of Robot")]
        [Param("StartCmd", DataType.String, "1", Description = "初始步骤")]
        [Param("EndCmd", DataType.String, "25", Description = "结束步骤")]
        [Param("ClearOffset", DataType.String, "1", Description = "结束步骤")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult FancRobotMoveByAddOffset(IProcedureContext context) {

            try {

                var DriverName = context.CurrentProc.Param("RobotName");
                var startcmd = int.Parse(context.CurrentProc.Param("StartCmd"));
                var endcmd = int.Parse(context.CurrentProc.Param("EndCmd"));
                var clear = int.Parse(context.CurrentProc.Param("ClearOffset"));
                var cmd = context.StationInfo.MatriaIndex + startcmd;

                if (clear > 0) {
                    
                    context.StationInfo.MatriaIndex = 0;
                }

                var errorProcess = context.CurrentProc.Param("FailProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                if (cmd > endcmd) {

                    ErrHandle.SendWarnMsg($"取料程序{cmd}超过设定范围{endcmd}", context.BasicConfig.Station);
                    return new ProcessResult(errorProcessIndex);
                }

                var driver = Driver(DriverName) as FanacRobotDriver;
                if (driver == null) {

                    context.Message = $"机械臂{DriverName}：未配置，未找到！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step1:Set Move Cmd
                var ret = driver.SetOutputUshort(new ParamValue("Channel", 3), new ParamValue("Value", cmd));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step2:Check Cmd
                for (int i = 0; i < 20; i++) {

                    var channel = new ParamValue("Channel", (ushort)3);
                    ret = driver.ReadInputUshort(channel);
                    if (ret.Success && (ushort.Parse(channel) == cmd)) {

                        break;
                    }

                    if (i == 19) {

                        context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);


                        return new ProcessResult(errorProcessIndex);
                    }

                    Thread.Sleep(50);
                }

                //Step3:Start Move
                ret = driver.SetOutPutBit(
                    new ParamValue("Channel", 65),
                    new ParamValue("Value", true));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step4: Reset Cmd
                ret = driver.SetOutputUshort(new ParamValue("Channel", 3), new ParamValue("Value", (ushort)0));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step5:Check Move Is Finished?
                DateTime start = DateTime.Now;
                do {

                    ret = driver.ReadInputBit(new ParamValue("Channel", 65));
                    if (ret.Success && (bool)ret.Obj) {
                        break;
                    }

                    if ((DateTime.Now - start).TotalSeconds > 60) {

                        context.Message = $"机械臂{DriverName}：设置移动{cmd}超时一分钟！！！";
                        //context.Log.LogInfo(context.Message, logid);
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                        Thread.Sleep(10000);
                    }

                    Thread.Sleep(10);
                }
                while (true);

                //Step6:Reset Move
                ret = driver.SetOutPutBit(new ParamValue("Channel", 65), new ParamValue("Value", false));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动停止失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }
                
                ret = driver.SetOutPutBit(new ParamValue("Channel", 66), new ParamValue("Value", true));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：重置置移动失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }
                
                UtilsTools.Delay(100);
                
                ret = driver.SetOutPutBit(new ParamValue("Channel", 66), new ParamValue("Value", false));
                if (!ret.Success) {
                    context.Message = $"机械臂{DriverName}：重置置移动失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }

                //if (clear > 0 && cmd == endcmd) {

                //    //料盘切料
                //    CuttingQueue[context.StationInfo.FeedCutIndex].Cutting = true;
                //}

                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("EmiMbInstallByAddOffset", "发那科机械臂步进式移动")]
        [Param("RobotName", DataType.String, "FancRobot", Description = "The Name of Robot")]
        [Param("StartCmd", DataType.String, "1", Description = "初始步骤")]
        [Param("FeederOffset", DataType.String, "1", Description = "结束步骤")]
        [Param("FeederCount", DataType.String, "1", Description = "结束步骤")]
        [Param("ClearOffset", DataType.String, "1", Description = "结束步骤")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult EmiMbInstallByAddOffset(IProcedureContext context) {

            try {

                var DriverName = context.CurrentProc.Param("RobotName");
                var startcmd = int.Parse(context.CurrentProc.Param("StartCmd"));
                var feederoffset = int.Parse(context.CurrentProc.Param("FeederOffset"));
                var feedercount = int.Parse(context.CurrentProc.Param("FeederCount"));
                var clear = int.Parse(context.CurrentProc.Param("ClearOffset"));
                var cmd = context.StationInfo.MatriaIndex + startcmd + (context.StationInfo.FeedCutIndex - 1) * feederoffset;
                var data = context.StationInfo.MatriaIndex;

                if (clear > 0) {
                    context.StationInfo.MatriaIndex = 0;
                }

                var errorProcess = context.CurrentProc.Param("FailProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                var driver = Driver(DriverName) as FanacRobotDriver;
                if (driver == null) {

                    context.Message = $"机械臂{DriverName}：未配置，未找到！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step1:Set Move Cmd
                var ret = driver.SetOutputUshort(new ParamValue("Channel", 3), new ParamValue("Value", cmd));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step2:Check Cmd
                for (int i = 0; i < 20; i++) {

                    var channel = new ParamValue("Channel", (ushort)3);
                    ret = driver.ReadInputUshort(channel);
                    if (ret.Success && (ushort.Parse(channel) == cmd)) {

                        break;
                    }

                    if (i == 19) {

                        context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);


                        return new ProcessResult(errorProcessIndex);
                    }

                    Thread.Sleep(50);
                }

                //Step3:Start Move
                ret = driver.SetOutPutBit(
                    new ParamValue("Channel", 65),
                    new ParamValue("Value", true));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step4: Reset Cmd
                ret = driver.SetOutputUshort(new ParamValue("Channel", 3), new ParamValue("Value", (ushort)0));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step5:Check Move Is Finished?
                DateTime start = DateTime.Now;
                do {

                    ret = driver.ReadInputBit(new ParamValue("Channel", 65));
                    if (ret.Success && (bool)ret.Obj) {
                        break;
                    }

                    if ((DateTime.Now - start).TotalSeconds > 60) {

                        context.Message = $"机械臂{DriverName}：设置移动{cmd}超时一分钟！！！";
                        //context.Log.LogInfo(context.Message, logid);
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                        Thread.Sleep(10000);
                    }

                    Thread.Sleep(10);
                }
                while (true);

                //Step6:Reset Move
                ret = driver.SetOutPutBit(new ParamValue("Channel", 65), new ParamValue("Value", false));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动停止失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }

                ret = driver.SetOutPutBit(new ParamValue("Channel", 66), new ParamValue("Value", true));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：重置置移动失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }

                UtilsTools.Delay(100);

                ret = driver.SetOutPutBit(new ParamValue("Channel", 66), new ParamValue("Value", false));
                if (!ret.Success) {
                    context.Message = $"机械臂{DriverName}：重置置移动失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }

                if (clear >0 && (data == (feedercount - 1))) {

                    //料盘切料
                    CuttingQueue[context.StationInfo.FeedCutIndex].Cutting = true;
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("EmiMbInstallByAddOffsetV2", "发那科机械臂步进式移动")]
        [Param("RobotName", DataType.String, "FancRobot", Description = "The Name of Robot")]
        [Param("StartCmd", DataType.String, "1", Description = "初始步骤")]
        [Param("Offset", DataType.String, "2", Description = "初始步骤")]
        [Param("FeederOffset", DataType.String, "1", Description = "结束步骤")]
        [Param("FeederCount", DataType.String, "1", Description = "结束步骤")]
        [Param("ClearOffset", DataType.String, "1", Description = "结束步骤")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult EmiMbInstallByAddOffsetV2(IProcedureContext context)
        {

            try
            {

                var DriverName = context.CurrentProc.Param("RobotName");
                var startcmd = int.Parse(context.CurrentProc.Param("StartCmd"));
                var feederoffset = int.Parse(context.CurrentProc.Param("FeederOffset"));
                var cmdOffset = int.Parse(context.CurrentProc.Param("Offset"));
                var feedercount = int.Parse(context.CurrentProc.Param("FeederCount"));
                var clear = int.Parse(context.CurrentProc.Param("ClearOffset"));
                var cmd = context.StationInfo.MatriaIndex * 2 + cmdOffset + startcmd + (context.StationInfo.FeedCutIndex - 1) * feederoffset;
                var data = context.StationInfo.MatriaIndex;

                if (clear > 0)
                {
                    context.StationInfo.MatriaIndex = 0;
                }

                var errorProcess = context.CurrentProc.Param("FailProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0)
                {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                var driver = Driver(DriverName) as FanacRobotDriver;
                if (driver == null)
                {

                    context.Message = $"机械臂{DriverName}：未配置，未找到！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step1:Set Move Cmd
                var ret = driver.SetOutputUshort(new ParamValue("Channel", 3), new ParamValue("Value", cmd));
                if (!ret.Success)
                {

                    context.Message = $"机械臂{DriverName}：设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step2:Check Cmd
                for (int i = 0; i < 20; i++)
                {

                    var channel = new ParamValue("Channel", (ushort)3);
                    ret = driver.ReadInputUshort(channel);
                    if (ret.Success && (ushort.Parse(channel) == cmd))
                    {

                        break;
                    }

                    if (i == 19)
                    {

                        context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);


                        return new ProcessResult(errorProcessIndex);
                    }

                    Thread.Sleep(50);
                }

                //Step3:Start Move
                ret = driver.SetOutPutBit(
                    new ParamValue("Channel", 65),
                    new ParamValue("Value", true));
                if (!ret.Success)
                {

                    context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step4: Reset Cmd
                ret = driver.SetOutputUshort(new ParamValue("Channel", 3), new ParamValue("Value", (ushort)0));
                if (!ret.Success)
                {

                    context.Message = $"机械臂{DriverName}：设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step5:Check Move Is Finished?
                DateTime start = DateTime.Now;
                do
                {

                    ret = driver.ReadInputBit(new ParamValue("Channel", 65));
                    if (ret.Success && (bool)ret.Obj)
                    {
                        break;
                    }

                    if ((DateTime.Now - start).TotalSeconds > 60)
                    {

                        context.Message = $"机械臂{DriverName}：设置移动{cmd}超时一分钟！！！";
                        //context.Log.LogInfo(context.Message, logid);
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                        Thread.Sleep(10000);
                    }

                    Thread.Sleep(10);
                }
                while (true);

                //Step6:Reset Move
                ret = driver.SetOutPutBit(new ParamValue("Channel", 65), new ParamValue("Value", false));
                if (!ret.Success)
                {

                    context.Message = $"机械臂{DriverName}：设置移动停止失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }

                ret = driver.SetOutPutBit(new ParamValue("Channel", 66), new ParamValue("Value", true));
                if (!ret.Success)
                {

                    context.Message = $"机械臂{DriverName}：重置置移动失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }

                UtilsTools.Delay(100);

                ret = driver.SetOutPutBit(new ParamValue("Channel", 66), new ParamValue("Value", false));
                if (!ret.Success)
                {
                    context.Message = $"机械臂{DriverName}：重置置移动失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }

                if (clear > 0 && (data == (feedercount - 1)))
                {

                    //料盘切料
                    CuttingQueue[context.StationInfo.FeedCutIndex].Cutting = true;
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
                UtilsTools.Delay(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("EmiMbBindCode", "EMIMB绑定关键件")]
        [Param("RobotName", DataType.String, "FancRobot", Description = "The Name of Robot")]
        [Param("DropCommand", DataType.String, "1", Description = "The Command of Robot")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult EmiMbBindCode(IProcedureContext context) {
            try {

                var DriverName = context.CurrentProc.Param("RobotName");
                var Cmd = ushort.Parse(context.CurrentProc.Param("DropCommand"));
                var mes = new MesDriver();
                var bindstat = true;

                if (!bool.Parse(context.BasicConfig.CheckIN)) {

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                if (failProcessIndex < 0) {
                    failProcessIndex = context.CurrentProcIndex;
                }

                if (UtilsTools.Keymaterias.Count > 0)
                {

                    for (var j = 0; j < UtilsTools.Keymaterias.Count; j++)
                    {

                        keyinfo _key = UtilsTools.Keymaterias[0];

                        for (var i = 0; i < UtilsTools.Keymaterias.Count; i++)
                        {
                            if (UtilsTools.Keymaterias[i].createtime > _key.createtime)
                            {

                                _key = UtilsTools.Keymaterias[i];
                            }
                        }

                        //绑定最早加入的关键件
                        var res = mes.Check_Keyitem_Sn_Mode(
                                new ParamValue("PRODUCT_MODE", context.StationInfo.ProductSn.Substring(9, 18)),
                                new ParamValue("WORKSTATION_SN", context.StationInfo.Station),
                                new ParamValue("M_MO", context.StationInfo.Mo),
                                new ParamValue("KEY_ITEM_SN", $"{_key.keysn}"),
                                new ParamValue("Product_SN", context.StationInfo.ProductSn),
                                new ParamValue("M_EMP_NO", context.StationInfo.Worker)
                                );

                        context.Log.LogInfo($"关键件绑定：{context.StationInfo.ProductSn} <- {_key.keysn} : {res.Message}");

                        if (!res.Success || res.Message.Contains("NG"))
                        {
                            AlarmFrom alarm = new AlarmFrom(
                                AlarmType.BindCodeError,
                                context.StationInfo.Station,
                                $"关键件:{_key.keysn}绑定失败：{res.Message}");
                            alarm.ShowDialog();

                            MessageBoxButtons messButton1 = MessageBoxButtons.OKCancel;
                            DialogResult result1 = MessageBox.Show($"是否重新绑定该块？\n\r" +
                                $"点击确认--->继续尝试绑定\n\r" +
                                $"点击取消--->丢弃重新取板绑定\n\r" +
                                $"\n\r请注意：如果你选择取消(重新取板安装)需要手动解绑所有关键件才能作业\n\r" +
                                $"如有疑问和困难,请联系以下人员之一支持：品质、生产干部、工艺", "提示", messButton1);
                            if (result1 == DialogResult.OK)
                            {
                                //重新绑定
                                return new ProcessResult(context.CurrentProcIndex);
                            }
                            else
                            {
                                //丢弃所有板子
                                bindstat = false;
                            }
                        }
                    }
                }
                else {

                    //绑定最早加入的关键件
                    var res = mes.Check_Keyitem_Sn_Mode(
                            new ParamValue("PRODUCT_MODE", context.StationInfo.ProductSn.Substring(9, 18)),
                            new ParamValue("WORKSTATION_SN", context.StationInfo.Station),
                            new ParamValue("M_MO", context.StationInfo.Mo),
                            new ParamValue("KEY_ITEM_SN", $"{context.KeyMateriaSn}"),
                            new ParamValue("Product_SN", context.StationInfo.ProductSn),
                            new ParamValue("M_EMP_NO", context.StationInfo.Worker)
                            );

                    context.Log.LogInfo($"关键件绑定：{context.StationInfo.ProductSn} " +
                        $"<- {context.KeyMateriaSn} : {res.Message}");

                    if (!res.Success || res.Message.Contains("NG"))
                    {
                        AlarmFrom alarm = new AlarmFrom(
                            AlarmType.BindCodeError,
                            context.StationInfo.Station,
                            $"关键件:{context.KeyMateriaSn}绑定失败：{res.Message}");
                        alarm.ShowDialog();

                        MessageBoxButtons messButton1 = MessageBoxButtons.OKCancel;
                        DialogResult result1 = MessageBox.Show($"是否重新绑定该块？\n\r" +
                            $"点击确认--->继续尝试绑定\n\r" +
                            $"点击取消--->丢弃重新取板绑定\n\r" +
                            $"\n\r请注意：如果你选择取消(重新取板安装)需要手动解绑所有关键件才能作业\n\r" +
                            $"如有疑问和困难,请联系以下人员之一支持：品质、生产干部、工艺", "提示", messButton1);
                        if (result1 == DialogResult.OK)
                        {
                            //重新绑定
                            return new ProcessResult(context.CurrentProcIndex);
                        }
                        else
                        {
                            //丢弃所有板子
                            bindstat = false;
                        }
                    }
                } //使用默认方式绑定关键件

                //清理所有关键件
                IsBindKeys = true;
                UtilsTools.ClearKeymateria();

                if (bindstat) {

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                var driver = Driver(DriverName) as FanacRobotDriver;
                if (driver == null) {

                    context.Message = $"机械臂{DriverName}：未配置，未找到！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                //Step1:Set Move Cmd
                var ret = driver.SetOutputUshort(new ParamValue("Channel", 3), new ParamValue("Value", Cmd));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                //Step2:Check Cmd
                for (int i = 0; i < 20; i++) {

                    var channel = new ParamValue("Channel", (ushort)3);
                    ret = driver.ReadInputUshort(channel);
                    if (ret.Success && (ushort.Parse(channel) == Cmd)) {

                        break;
                    }

                    if (i == 19) {

                        context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                        return new ProcessResult(context.CurrentProcIndex);
                    }

                    Thread.Sleep(50);
                }

                //Step3:Start Move
                //context.Log.LogInfo($"机械臂{DriverName}：设置值：{Cmd}；开始移动！！！", logid);
                ret = driver.SetOutPutBit(
                    new ParamValue("Channel", 65),
                    new ParamValue("Value", true));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                    Thread.Sleep(10000);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                //Step4: Reset Cmd
                ret = driver.SetOutputUshort(new ParamValue("Channel", 3), new ParamValue("Value", (ushort)0));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                //Step5:Check Move Is Finished?
                DateTime start = DateTime.Now;
                do {

                    ret = driver.ReadInputBit(new ParamValue("Channel", 65));
                    if (ret.Success && (bool)ret.Obj) {
                        break;
                    }

                    if ((DateTime.Now - start).TotalSeconds > 60) {

                        context.Message = $"机械臂{DriverName}：设置移动{Cmd}超时一分钟！！！";
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                        Thread.Sleep(10000);
                    }

                    Thread.Sleep(10);
                }
                while (true);

                //Step6:Reset Move
                ret = driver.SetOutPutBit(new ParamValue("Channel", 65), new ParamValue("Value", false));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动停止失败{ret.Message}！！！";

                    return new ProcessResult(context.CurrentProcIndex);
                }

                ret = driver.SetOutPutBit(new ParamValue("Channel", 66), new ParamValue("Value", true));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：重置置移动失败{ret.Message}！！！";

                    return new ProcessResult(context.CurrentProcIndex);
                }

                Thread.Sleep(100);

                ret = driver.SetOutPutBit(new ParamValue("Channel", 66), new ParamValue("Value", false));
                if (!ret.Success) {
                    context.Message = $"机械臂{DriverName}：重置置移动失败{ret.Message}！！！";

                    return new ProcessResult(context.CurrentProcIndex);
                }


                //清理所有关键件
                UtilsTools.ClearKeymateria();

                return new ProcessResult(failProcessIndex);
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

        [ProcessHandler("EmiMbuploadself", "上传设备信息")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult EmiMbuploadself(IProcedureContext context) {
            try {

                var Input = new EMIMBIoIn();
                var evtdriver = new EvtDriver();

                EquipMentInstantInfo equipMentInstantInfo = new EquipMentInstantInfo();
                List<EquipMentInstantInfo> equipMentInstantInfos = new List<EquipMentInstantInfo>();
                EquipmentInfo equipmentInfo = new EquipmentInfo();
                UserInfo userInfo = new hzevt.Public.Model.Model.UserInfo();
                ProduceInfo produceInfo = new hzevt.Public.Model.Model.ProduceInfo();

                equipmentInfo.WorkstatioName = context.BasicConfig.Station;
                equipmentInfo.DemandStatus1 = Convert.ToInt32(!Input.UpperLayerCachePositionFrontPhotoelectric);
                equipmentInfo.DemandStatus2 = Convert.ToInt32(!Input.LowerLayerBlockFrontPhotoelectric);

                userInfo.Account = context.StationInfo.Worker;
                equipMentInstantInfo.equipmentInfo = equipmentInfo;
                equipMentInstantInfo.UpdateTime = DateTime.Now;
                equipMentInstantInfo.produceInfo = produceInfo;
                equipMentInstantInfo.userInfo = userInfo;

                equipMentInstantInfos.Add(equipMentInstantInfo);


                evtdriver.SyncEquipMeInstantInfo(new ParamValue("einfo", JsonConvert.SerializeObject(equipMentInstantInfos)));
                Thread.Sleep(100);

                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                Thread.Sleep(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }


        [ProcessHandler("KeyenceVisionQR", "基恩士读二维码")]
        [Param("KeyenceTcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult KeyenceVisionQR(IProcedureContext context)
        {

            try
            {

                var driver = Driver(context.CurrentProc.Param("KeyenceTcpClient")) as TcpClientDriver;

                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                if (failProcessIndex < 0)
                {
                    failProcessIndex = context.CurrentProcIndex;
                }

                //Step1: 清除历史消息
                driver.TcpClientCleMsg();

                //Step2: 触发读码
                driver.TcpClienSendMsg(new ParamValue("Msg", $"LON\r\n"));
                UtilsTools.Delay(1000);
                var temp = driver.TcpClientGetMsg().Message;
                if (!string.IsNullOrEmpty(temp))
                {

                    var msgs = JsonConvert.DeserializeObject<List<string>>(temp);
                    for (int j = 0; j < msgs.Count; j++)
                    {

                        if (msgs[j].Length > 30 && msgs[j].Contains("EVT"))
                        {

                            context.Log.LogInfo($"获取到关键件SN:{msgs[j]}");
                            context.KeyMateriaSn = msgs[j].Trim().Replace("\n", "").Replace(" ", "").Replace("\t", "").Replace("\r", "");
                            context.KeyMateriaSn = context.KeyMateriaSn.Substring(0, 39);
                            driver.TcpClientDelMsg(new ParamValue("Msg", msgs[j]));
                            context.Result = ProcessStatus.Found;
                            //UtilsTools.AddKeymateria(context.KeyMateriaSn);

                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }
                    }
                }

                //Step3:设置对焦
                //driver.TcpClienSendMsg(new ParamValue("Msg", $"LOFF\r\n"));
                //UtilsTools.Delay(1000);
                //driver.TcpClienSendMsg(new ParamValue("Msg", $"FTUNE\r\n"));
                //UtilsTools.Delay(15000);

                //Step4: 最后再次设置触发读码
                driver.TcpClienSendMsg(new ParamValue("Msg", $"LON\r\n"));
                UtilsTools.Delay(1000);
                temp = driver.TcpClientGetMsg().Message;
                temp = driver.TcpClientGetMsg().Message;
                if (!string.IsNullOrEmpty(temp))
                {

                    var msgs = JsonConvert.DeserializeObject<List<string>>(temp);
                    for (int j = 0; j < msgs.Count; j++)
                    {

                        if (msgs[j].Length >= 39 && msgs[j].Contains("EVT"))
                        {

                            context.Log.LogInfo($"获取到关键件SN:{msgs[j]}");
                            context.KeyMateriaSn = msgs[j].Trim().Replace("\n", "").Replace(" ", "").Replace("\t", "").Replace("\r", "");
                            context.KeyMateriaSn = context.KeyMateriaSn.Substring(0, 39);
                            driver.TcpClientDelMsg(new ParamValue("Msg", msgs[j]));
                            context.Result = ProcessStatus.Found;
                            //UtilsTools.AddKeymateria(context.KeyMateriaSn);

                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }
                    }
                }

                driver.TcpClienSendMsg(new ParamValue("Msg", $"LOFF\r\n"));

                ErrHandle.SendWarnMsg($"视觉未读到第{context.StationInfo.MatriaIndex}块二维码，" +
                    $"系统进行匹配失败流程，重新对下一块进行：读码、引导", context.BasicConfig.Station);
                context.Result = ProcessStatus.NoFound;

                return new ProcessResult(failProcessIndex);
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

        [ProcessHandler("KeyenceVisionQRV2", "基恩士读二维码")]
        [Param("KeyenceTcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult KeyenceVisionQRV2(IProcedureContext context) {

            try {

                var driver = Driver(context.CurrentProc.Param("KeyenceTcpClient")) as TcpClientDriver;

                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                if (failProcessIndex < 0) {
                    failProcessIndex = context.CurrentProcIndex;
                }

                //Step1: 清除历史消息
                driver.TcpClientCleMsg();

                //Step2: 触发读码
                driver.TcpClienSendMsg(new ParamValue("Msg", $"LON\r\n"));
                UtilsTools.Delay(1000);
                var temp = driver.TcpClientGetMsg().Message;
                if (!string.IsNullOrEmpty(temp)) {

                    var msgs = JsonConvert.DeserializeObject<List<string>>(temp);
                    for (int j = 0; j < msgs.Count; j++) {

                        if (msgs[j].Length > 30 && msgs[j].Contains("EVT")) {

                            context.Log.LogInfo($"获取到关键件SN:{msgs[j]}");
                            context.KeyMateriaSn = msgs[j].Trim().Replace("\n", "").Replace(" ", "").Replace("\t", "").Replace("\r", "");
                            context.KeyMateriaSn = context.KeyMateriaSn.Substring(0, 39);
                            driver.TcpClientDelMsg(new ParamValue("Msg", msgs[j]));
                            context.Result = ProcessStatus.Found;
                            //UtilsTools.AddKeymateria(context.KeyMateriaSn);

                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }
                    }
                }

                //Step3:设置对焦
                driver.TcpClienSendMsg(new ParamValue("Msg", $"LOFF\r\n"));
                UtilsTools.Delay(1000);
                driver.TcpClienSendMsg(new ParamValue("Msg", $"FTUNE\r\n"));
                UtilsTools.Delay(15000);

                //Step4: 最后再次设置触发读码
                driver.TcpClienSendMsg(new ParamValue("Msg", $"LON\r\n"));
                UtilsTools.Delay(1000);
                temp = driver.TcpClientGetMsg().Message;
                temp = driver.TcpClientGetMsg().Message;
                if (!string.IsNullOrEmpty(temp)) {

                    var msgs = JsonConvert.DeserializeObject<List<string>>(temp);
                    for (int j = 0; j < msgs.Count; j++) {

                        if (msgs[j].Length >= 39 && msgs[j].Contains("EVT")) {

                            context.Log.LogInfo($"获取到关键件SN:{msgs[j]}");
                            context.KeyMateriaSn = msgs[j].Trim().Replace("\n", "").Replace(" ", "").Replace("\t", "").Replace("\r", "");
                            context.KeyMateriaSn = context.KeyMateriaSn.Substring(0, 39);
                            driver.TcpClientDelMsg(new ParamValue("Msg", msgs[j]));
                            context.Result = ProcessStatus.Found;
                            //UtilsTools.AddKeymateria(context.KeyMateriaSn);

                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }
                    }
                }

                driver.TcpClienSendMsg(new ParamValue("Msg", $"LOFF\r\n"));

                ErrHandle.SendWarnMsg($"视觉未读到第{context.StationInfo.MatriaIndex}块二维码，" +
                    $"系统进行匹配失败流程，重新对下一块进行：读码、引导", context.BasicConfig.Station);
                context.Result = ProcessStatus.NoFound;

                return new ProcessResult(failProcessIndex);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("LockCheck", "门锁监控")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult LockCheck(IProcedureContext context)
        {
            try
            {

                var Input = new EMIMBIoIn();
                var Output = new EMIMBIoOut();

                //前门开启
                if (context.StationInfo.AskUnlockDoor == 1) {

                    Output.FrontDoorLockEngageAction = true;
                }

                //后门开启
                if (context.StationInfo.AskUnlockDoor == 2)
                {
                    Output.RearDoorLockEngageAction = true;
                }

                do
                {
                    if (!Input.FrontDoorLockEngageStatus)
                    {
                        //顶升异常
                        context.StationInfo.DoorUnlock = true;
                        Output.FrontDoorLockEngageAction = false;
                        AlarmFrom alarm = new AlarmFrom(
                            AlarmType.DoorIsOpen,
                            context.StationInfo.Station,
                            "前门未闭合，若调试中请勿关门解锁，所有作业任务暂停");
                        alarm.ShowDialog();
                        Output.FrontDoorLockEngageAction = true;
                        context.StationInfo.AskUnlockDoor = 0;
                    }
                    if (!Input.RearDoorLockEngageStatus)
                    {

                        //顶升异常
                        context.StationInfo.DoorUnlock = true;
                        Output.RearDoorLockEngageAction = false;
                        AlarmFrom alarm = new AlarmFrom(
                            AlarmType.DoorIsOpen,
                            context.StationInfo.Station,
                            "后门未闭合,若调试中请勿关门解锁,所有作业任务暂停");
                        alarm.ShowDialog();
                        Output.RearDoorLockEngageAction = true;
                        context.StationInfo.AskUnlockDoor = 0;
                    }
                }
                while (!Input.FrontDoorLockEngageStatus 
                || !Input.RearDoorLockEngageStatus);

                context.StationInfo.DoorUnlock = false;

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(2000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("UnBindAllKeys", "自动解绑当站绑定的所有关键件")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult UnBindAllKeys(IProcedureContext context)
        {
            try
            {

                if (IsBindKeys) {

                    var mes = new MesDriver();
                    var rest = mes.UnBindKeys(
                        new ParamValue("MoNumber",context.StationInfo.Mo),
                        new ParamValue("Sn",context.StationInfo.ProductSn),
                        new ParamValue("Station", context.StationInfo.Station)); 

                    context.Log.LogInfo($"解绑Sn({context.StationInfo.ProductSn})" +
                        $"本站({context.StationInfo.Station})关键件;结果：{rest.Success}:{rest.Message}");

                    var from = new CountdownFrom(15, $"解绑Sn({context.StationInfo.ProductSn})" +
                        $"本站({context.StationInfo.Station})全部 关键件;结果：{rest.Success}:{rest.Message}");
                    from.ShowDialog();
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(2000);

                return new ProcessResult(errorProcessIndex);
            }
        }


        [ProcessHandler("SendVisionCheckNew", "视觉检测")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("GuideMsgs", DataType.String, "1", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult SendVisionCheckNew(IProcedureContext context)
        {
            try
            {
                var failProcess = context.CurrentProc.Param("ErrorProcess");
                var failIndex = context.GetProcessIndexByName(failProcess.Value);
                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                var Msg = context.CurrentProc.Param("GuideMsgs");                
                var temp = context.CurrentProc.Param("GuideMsgs").Value.Split('&');
                int failtimes = 0;
                driver.TcpClientCleMsg();

                if (temp.Length >= 2)
                {

                    if (context.StationInfo.FeedCutIndex == 1)
                    {
                        Msg = new ParamValue("GuideMsgs", temp[0]);
                    }
                    else
                    {
                        Msg = new ParamValue("GuideMsgs", temp[1]);
                    }
                }

                do {



                    if (failtimes++ % 20 == 0)
                    {

                        var ret = driver.TcpClienSendMsg(Msg);
                        if (!ret.Success)
                        {

                            ErrHandle.SendWarnMsg($"视觉命令发送失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                            context.Result = ProcessStatus.NoFound;

                            return new ProcessResult(context.CurrentProcIndex);
                        }
                    }

                    Thread.Sleep(50);

                    var tempmsg = driver.TcpClientGetMsg();
                    if (tempmsg.Success)
                    {

                        var msgs = JsonConvert.DeserializeObject<List<string>>(tempmsg.Message);
                        for (int j = 0; j < msgs.Count; j++)
                        {

                            if (msgs[j].Contains("OK"))
                            {
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }
                           
                        }
                    }

                    if(failtimes > 100)
                    {
                        var from = new CountdownFrom(3, $"视觉引导未正确响应或返回NG,进入失败流程...");
                        from.ShowDialog();

                        return new ProcessResult(failIndex);
                    }
                }
                while (true);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(2000);
                context.Log.LogError($"{ex.StackTrace};{ex.Message}");

                return new ProcessResult(errorProcessIndex);
            }
        }


        [ProcessHandler("ChoseVisionCheck", "视觉检测")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("VisionType", DataType.String, "1", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult ChoseVisionCheck(IProcedureContext context)
        {
            try
            {
                var failProcess = context.CurrentProc.Param("ErrorProcess");
                var failIndex = context.GetProcessIndexByName(failProcess.Value);
                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                var Msg = context.CurrentProc.Param("VisionType");
                int failtimes = 0;
                driver.TcpClientCleMsg();

                if (!ChoseVision) { 
                
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                do
                {



                    if (failtimes++ % 20 == 0)
                    {

                        var ret = driver.TcpClienSendMsg(Msg);
                        if (!ret.Success)
                        {

                            ErrHandle.SendWarnMsg($"视觉命令发送失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                            context.Result = ProcessStatus.NoFound;

                            return new ProcessResult(context.CurrentProcIndex);
                        }
                    }

                    Thread.Sleep(50);

                    var tempmsg = driver.TcpClientGetMsg();
                    if (tempmsg.Success)
                    {

                        var msgs = JsonConvert.DeserializeObject<List<string>>(tempmsg.Message);
                        for (int j = 0; j < msgs.Count; j++)
                        {

                            if (msgs[j].Contains("OK"))
                            {
                                ChoseVision = true;
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }

                        }
                    }

                    if (failtimes > 100)
                    {
                        var from = new CountdownFrom(3, $"视觉配方切换未正确响应或返回NG,进入失败流程...");
                        from.ShowDialog();

                        return new ProcessResult(failIndex);
                    }
                }
                while (true);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(2000);
                context.Log.LogError($"{ex.StackTrace};{ex.Message}");

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("SendVisionCheckGuideIndex", "视觉检测")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("GuideMsgs", DataType.String, "L", Description = "next process if fail")]
        [Param("K", DataType.String, "1", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult SendVisionCheckGuideIndex(IProcedureContext context)
        {
            try
            {
                var failProcess = context.CurrentProc.Param("ErrorProcess");
                var failIndex = context.GetProcessIndexByName(failProcess.Value);
                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                var k = int.Parse(context.CurrentProc.Param("K").Value);
                var Msg = context.CurrentProc.Param("GuideMsgs").Value;
                int failtimes = 0;
                driver.TcpClientCleMsg();

                do
                {
                    if (failtimes++ % 20 == 0)
                    {

                        var ret = driver.TcpClienSendMsg(new ParamValue("Msg",$"{Msg}{context.StationInfo.MatriaIndex / k}"));
                        if (!ret.Success)
                        {

                            ErrHandle.SendWarnMsg($"视觉命令发送失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                            context.Result = ProcessStatus.NoFound;

                            return new ProcessResult(context.CurrentProcIndex);
                        }
                    }

                    Thread.Sleep(50);

                    var tempmsg = driver.TcpClientGetMsg();
                    if (tempmsg.Success)
                    {

                        var msgs = JsonConvert.DeserializeObject<List<string>>(tempmsg.Message);
                        for (int j = 0; j < msgs.Count; j++)
                        {

                            if (msgs[j].Contains("OK"))
                            {
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }

                        }
                    }

                    if (failtimes > 100)
                    {
                        var from = new CountdownFrom(3, $"视觉引导未正确响应或返回NG,进入失败流程...");
                        from.ShowDialog();

                        return new ProcessResult(failIndex);
                    }
                }
                while (true);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(2000);
                context.Log.LogError($"{ex.StackTrace};{ex.Message}");

                return new ProcessResult(errorProcessIndex);
            }
        }

    }
}
