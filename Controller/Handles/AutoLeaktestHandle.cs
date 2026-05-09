using Advantech.Adam;
using EvtApp.Controller.Drivers;
using EvtApp.Execption;
using EvtApp.modle.IOModle;
using EvtApp.Tools;
using EvtApp.Ui.Common;
using hzevt.Public.Model.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Handles {

    [Bean(Type = typeof(IProcessController), Name = nameof(AutoLeaktestHandle))]
    [StationType(StationType.LeakTest)]
    [ProcessController("AutoLeaktestHandle", "气密测试")]
    public class AutoLeaktestHandle : BaseDriverManager, IProcessController {

        private List<string> ToolsCodes = new List<string>();
        private bool UseMediumCylinder = false;

        #region 通用流程
        [ProcessHandler("AutoLeaktestMonitorAirPressure", "监控气压")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult AutoLeaktestMonitorAirPressure(IProcedureContext context) {
            try {

                var Input = new AutoAirTestIoIn();

                //气压检测
                if (Input.AirPressureCheck) {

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

        [ProcessHandler("AutoLeaktestResetCheck", "复位检查")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult AutoLeaktestResetCheck(IProcedureContext context) {
            try {

                var Input = new AutoAirTestIoIn();

                //判断是否在测试工作位是否顶升

                //判断是否在测试位

                //判断是否移栽到位

                //下降

                return new ProcessResult(context.CurrentProcIndex + 1);

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("AutoLeaktestWaitProduct", "等待产品到位")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult AutoLeaktestWaitProduct(IProcedureContext context) {
            try {

                var Input = new AutoAirTestIoIn();
                var Output = new AutoAirTestIoOut();
                var start = DateTime.Now;

                //工作位 && 测试位下降 && 倍速链关闭
                Output.UpperWorkPositionLiftAction = false;
                Output.UpperWorkPositionLowerAction = true;
                Output.TestStationLiftUp = false;
                Output.TestStationLiftDown = true;

                Output.UpperLiftSpeedChainReverse = false;
                Output.TestStationSpeedChainReverse = false;
                Output.UpperLiftSpeedChainForward = false;
                Output.TestStationSpeedChainForward = false;

                //上下层倍速链打开
                Output.UpperSpeedChainAction = true;
                Output.LowerSpeedChainAction = true;
                //设置运行灯
                Output.TowerGreen = true;

                //都没料状态下要料
                if (!Input.UpperCacheFrontSensor
                    && !Input.UpperCacheRearSensor
                    && !Input.UpperWorkingPositionSensor
                    && !Input.WorkStationProximityPhoto) {

                    Output.UpstreamTopLayerAllowFeed = true;
                    return new ProcessResult(context.CurrentProcIndex);
                }

                //测试工位有产品
                if (Input.WorkStationProximityPhoto) {
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                //复掉要料
                Output.UpstreamTopLayerAllowFeed = false;
                Output.UpstreamTopLayerFeedComplete = true;

                //缓存位-》工作位
                if (Input.UpperCacheFrontSensor
                    && !Input.UpperCacheRearSensor
                    && !Input.UpperWorkingPositionSensor) {

                    //复掉要料
                    Output.UpstreamTopLayerAllowFeed = false;
                    Output.UpstreamTopLayerFeedComplete = true;

                    Output.UpperBufferPositionBlockAction = true;
                    UtilsTools.Delay(1500);

                }

                if (Input.UpperCacheRearSensor
                    || Input.UpperWorkingPositionSensor) {

                    Output.UpperBufferPositionBlockAction = false;
                }

                //工作位-》测试位
                start = DateTime.Now;
                do {

                    if (Input.UpperWorkingPositionApproachSensor) {

                        break;
                    }

                    if ((DateTime.Now - start).TotalSeconds > 5) {

                        AlarmFrom alarm = new AlarmFrom(
                              AlarmType.SingnalTimeOut,
                              context.StationInfo.Station,
                              "工作位接近感应超时");
                        alarm.ShowDialog();

                        return new ProcessResult(context.CurrentProcIndex);
                    }
                }
                while (true);

                //顶升
                start = DateTime.Now;
                do
                {

                    Output.UpperLiftSpeedChainReverse = false;
                    Output.TestStationSpeedChainReverse = false;
                    //工作位置顶升
                    Output.UpperWorkPositionLiftAction = true;
                    Output.UpperWorkPositionLowerAction = false;

                    UtilsTools.Delay(2000);
                    if ((DateTime.Now - start).TotalSeconds > 10)
                    {

                        AlarmFrom alarm = new AlarmFrom(
                              AlarmType.SingnalTimeOut,
                              context.StationInfo.Station,
                              "工作位顶升到位磁开超时");
                        alarm.ShowDialog();

                        return new ProcessResult(context.CurrentProcIndex);
                    }

                    if (Input.WorkingPositionWorkingLift)
                    {

                        break;
                    }

                    UtilsTools.Delay(300);
                }
                while (true);

                //倍速链开启
                Output.UpperLiftSpeedChainForward = true;
                Output.TestStationSpeedChainForward = true;


                start = DateTime.Now;
                do {

                    if (Input.WorkStationProximityPhoto) {

                        Output.UpperLiftSpeedChainReverse = false;
                        Output.TestStationSpeedChainReverse = false;
                        Output.UpperLiftSpeedChainForward = false;
                        Output.TestStationSpeedChainForward = false;
                        Output.UpstreamTopLayerFeedComplete = false;

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }

                    UtilsTools.Delay(500);

                    if ((DateTime.Now - start).TotalSeconds > 5) {

                        AlarmFrom alarm = new AlarmFrom(
                              AlarmType.SingnalTimeOut,
                              context.StationInfo.Station,
                              "到测试位超时，请检查载板状态");
                        alarm.ShowDialog();
                        start = DateTime.Now;
                    }
                }
                while (true);

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("AutoLeaktestProductUp", "测试工位顶升")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult AutoLeaktestProductUp(IProcedureContext context) {
            try {

                var Input = new AutoAirTestIoIn();
                var Output = new AutoAirTestIoOut();

                //判断是否顶升到位
                var start = DateTime.Now;
                do {

                    //测试工位顶升气缸
                    Output.TestStationLiftDown = false;
                    Output.TestStationLiftUp = true;

                    if ((DateTime.Now - start).TotalSeconds > 5) {

                        if (!Input.WorkStationLiftAntiTilt1
                            || !Input.WorkStationLiftAntiTilt2) {

                            //顶升下降
                            Output.TestStationLiftDown = true;
                            Output.TestStationLiftUp = false;

                            //顶升异常
                            AlarmFrom alarm = new AlarmFrom(
                                AlarmType.Jacking_In_Place_NG,
                                context.StationInfo.Station);
                            alarm.ShowDialog();

                            return new ProcessResult(context.CurrentProcIndex);
                        }

                        if (!Input.WorkStationLiftExtended) {

                            AlarmFrom alarm = new AlarmFrom(
                                   AlarmType.SingnalTimeOut,
                                   context.StationInfo.Station,
                                   "顶升到位磁开超时");
                            alarm.ShowDialog();

                            //顶升下降
                            Output.TestStationLiftDown = true;
                            Output.TestStationLiftUp = false;

                            return new ProcessResult(context.CurrentProcIndex);
                        }
                    }

                    //顶升到位
                    if (Input.WorkStationLiftAntiTilt1
                        && Input.WorkStationLiftAntiTilt2
                        && Input.WorkStationLiftExtended) {

                        break;
                    }

                    UtilsTools.Delay(300);
                }
                while (true);

                if (!UseMediumCylinder)
                {
                    start = DateTime.Now;
                    do
                    {

                        //预压机构预压
                        Output.TestBenchPreloadCylinderExtend = true;
                        Output.TestBenchPreloadCylinderRetract = false;

                        if ((DateTime.Now - start).TotalSeconds > 5)
                        {

                            //顶升下降
                            Output.TestStationLiftDown = true;
                            Output.TestStationLiftUp = false;

                            AlarmFrom alarm = new AlarmFrom(
                               AlarmType.SingnalTimeOut,
                               context.StationInfo.Station,
                               "预压到位磁开超时，顶升已经下降，请检查后解锁\n\r解锁会自动上升请注意");
                            alarm.ShowDialog();

                            return new ProcessResult(context.CurrentProcIndex);
                        }

                        //预压到位
                        if (Input.TestFramePrepressCylinderExtended)
                        {

                            break;
                        }

                        UtilsTools.Delay(300);
                    }
                    while (true);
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

        [ProcessHandler("AutoLeaktestUploadStationStat", "上传设备及时信息")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult AutoLeaktestUploadStationStat(IProcedureContext context) {
            try {

                var Input = new AutoAirTestIoIn();
                var Output = new AutoAirTestIoOut();
                var evtdriver = new EvtDriver();

                EquipMentInstantInfo equipMentInstantInfo = new EquipMentInstantInfo();
                List<EquipMentInstantInfo> equipMentInstantInfos = new List<EquipMentInstantInfo>();
                EquipmentInfo equipmentInfo = new EquipmentInfo();
                UserInfo userInfo = new UserInfo();
                ProduceInfo produceInfo = new ProduceInfo();

                equipmentInfo.WorkstatioName = context.BasicConfig.Station;
                equipmentInfo.DemandStatus1 = Convert.ToInt32(!Input.UpperCacheFrontSensor);
                equipmentInfo.DemandStatus2 = Convert.ToInt32(!Input.UpperWorkingPositionSensor);

                userInfo.Account = context.StationInfo.Worker;
                equipMentInstantInfo.equipmentInfo = equipmentInfo;
                equipMentInstantInfo.UpdateTime = DateTime.Now;
                equipMentInstantInfo.produceInfo = produceInfo;
                equipMentInstantInfo.userInfo = userInfo;
                equipMentInstantInfos.Add(equipMentInstantInfo);


                evtdriver.SyncEquipMeInstantInfo(new ParamValue("einfo", JsonConvert.SerializeObject(equipMentInstantInfos)));
                UtilsTools.Delay(100);

                return new ProcessResult(context.CurrentProcIndex + 1);

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("AutoLeaktestReleaseProduct", "产品放行")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult AutoLeaktestReleaseProduct(IProcedureContext context) {
            try {

                var evtdriver = new EvtDriver();
                var Input = new AutoAirTestIoIn();
                var Output = new AutoAirTestIoOut();
                var start = DateTime.Now;
                var NextUpRequre = false;

                //预压收回
                start = DateTime.Now;
                do {

                    //预压机构预压
                    Output.TestBenchPreloadCylinderExtend = false;
                    Output.TestBenchPreloadCylinderRetract = true;

                    if ((DateTime.Now - start).TotalSeconds > 15) {

                        AlarmFrom alarm = new AlarmFrom(
                           AlarmType.SingnalTimeOut,
                           context.StationInfo.Station,
                           "预压离开磁开超时");
                        alarm.ShowDialog();

                        return new ProcessResult(context.CurrentProcIndex);
                    }

                    //预压到位
                    if (Input.TestFramePrepressCylinderRetracted) {

                        break;
                    }

                    UtilsTools.Delay(300);
                }
                while (true);

                //测试顶升下降
                start = DateTime.Now;
                do {

                    if (UseMediumCylinder) {

                        Output.MediumCylinderTwoRetractAction = true;
                        Output.MediumCylinderOneRetractAction = false;

                        if ((DateTime.Now - start).TotalSeconds > 5)
                        {

                            var alarm = new AlarmFrom(
                               AlarmType.SingnalTimeOut,
                               context.StationInfo.Station,
                               "顶升下支撑气缸未缩回到位");
                            alarm.ShowDialog();
                        }

                        if (!Input.CylinderOneRetractStatus 
                            || !Input.CylinderTwoRetractStatus)
                        {

                            continue;
                        }
                    }

                    //测试工位顶升气缸
                    Output.TestStationLiftDown = true;
                    Output.TestStationLiftUp = false;

                    if ((DateTime.Now - start).TotalSeconds > 15) {

                        if (!Input.WorkStationLiftRetracted) {

                            AlarmFrom alarm = new AlarmFrom(
                                   AlarmType.SingnalTimeOut,
                                   context.StationInfo.Station,
                                   "顶升下降磁开超时");
                            alarm.ShowDialog();

                            //顶升下降
                            Output.TestStationLiftDown = true;
                            Output.TestStationLiftUp = false;

                            return new ProcessResult(context.CurrentProcIndex);
                        }
                    }

                    //下降到位
                    if (Input.WorkStationLiftRetracted) {

                        break;
                    }

                    UtilsTools.Delay(300);
                }
                while (true);

                //测试位-》工作位
                start = DateTime.Now;
                do {

                    if (Input.WorkStationProximityPhoto) {

                        //倍速链开启
                        Output.UpperLiftSpeedChainForward = false;
                        Output.TestStationSpeedChainForward = false;
                        UtilsTools.Delay(1000);
                        Output.UpperLiftSpeedChainReverse = true;
                        Output.TestStationSpeedChainReverse = true;

                        break;
                    }

                    if ((DateTime.Now - start).TotalSeconds > 15) {

                        AlarmFrom alarm = new AlarmFrom(
                              AlarmType.SingnalTimeOut,
                              context.StationInfo.Station,
                              "测试工作位接近感应超时");
                        alarm.ShowDialog();
                        start = DateTime.Now;
                    }
                }
                while (true);

                start = DateTime.Now;
                do {

                    if (Input.UpperWorkingPositionSensor) {

                        UtilsTools.Delay(2000);

                        //倍速链开启
                        Output.UpperLiftSpeedChainForward = false;
                        Output.TestStationSpeedChainForward = false;
                        Output.UpperLiftSpeedChainReverse = false;
                        Output.TestStationSpeedChainReverse = false;

                        break;
                    }

                    if ((DateTime.Now - start).TotalSeconds > 15) {

                        AlarmFrom alarm = new AlarmFrom(
                              AlarmType.SingnalTimeOut,
                              context.StationInfo.Station,
                              "工作位光电(接近)感应超时");
                        alarm.ShowDialog();
                        start = DateTime.Now;
                    }
                }
                while (true);

                do {

                    //判断下站是否要料
                    var ret = evtdriver.GetEquipmentInstance(new ParamValue("station", context.BasicConfig.NextStation));
                    if (ret.Success) {

                        var equipMentInstantInfo = JsonConvert.DeserializeObject<EquipMentInstantInfo>(ret.Message);
                        if (equipMentInstantInfo != null) {
                            if (equipMentInstantInfo.equipmentInfo != null) {

                                NextUpRequre = Convert.ToBoolean(equipMentInstantInfo.equipmentInfo.DemandStatus1);
                            }
                        }
                    }

                    if (NextUpRequre) {

                        //工作阻挡&工作位下降
                        Output.UpperWorkPositionLowerAction = true;
                        Output.UpperWorkPositionLiftAction = false;
                        Output.UpperWorkPositionBlockAction = true;

                        do {

                            //工作位后光电感应
                            if (Input.UpperMaterialExitSensor) {

                                Output.UpperWorkPositionBlockAction = false;
                                Output.UpperWorkPositionLowerAction = false;
                                break;
                            }

                            UtilsTools.Delay(3);
                        }
                        while (true);

                        if (!Input.UpperWorkingPositionApproachSensor && !Input.UpperWorkingPositionSensor) {

                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }
                    }

                }
                while (true);

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("AutoLeaktestLowerReleaseProduct", "下层产品放行")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult AutoLeaktestLowerReleaseProduct(IProcedureContext context) {
            try {

                var evt = new EvtDriver();
                var Input = new AutoAirTestIoIn();
                var Output = new AutoAirTestIoOut();

                Output.LowerSpeedChainAction = true;

                //下层无料
                if (!Input.LowerCatchFrontApproachSensor || !Input.UpstreamAllowMaterial) {
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                //升降机要料
                do {

                    //请求出料
                    Output.UpstreamBottomLayerRequestUnload = true;
                    UtilsTools.Delay(100);
                }
                while (Input.UpstreamAllowMaterial);

                //下层阻挡下降
                Output.LowerBlockAction = true;
                UtilsTools.Delay(1000);
                Output.LowerBlockAction = false;
                Output.UpstreamBottomLayerRequestUnload = false;

                return new ProcessResult(context.CurrentProcIndex + 1);

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("AutoLeaktestCheckStationProduct", "检查产品存在")]
        [Param("SuccessProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult AutoLeaktestCheckStationProduct(IProcedureContext context) {
            try {

                var Input = new AutoAirTestIoIn();
                var Output = new AutoAirTestIoOut();

                var successProcess = context.CurrentProc.Param("SuccessProcess");
                var sucessProcessIndex = context.GetProcessIndexByName(successProcess.Value);

                if (Input.UpperCacheFrontSensor
                    || Input.UpperCacheRearSensor
                    || Input.UpperWorkingPositionSensor) {

                    return new ProcessResult(sucessProcessIndex);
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
        #endregion


        [ProcessHandler("ToolsCodeCheck", "治具SN确认")]
        [Param("ToolsCode", DataType.String, "-", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult ToolsCodeCheck(IProcedureContext context)
        {
            try
            {
                var codes = context.CurrentProc.Param("ToolsCode");
                var temp = codes.Value.Split('&');
                
                for (int i =  0; i < temp.Length; i++) {

                    if (!ToolsCodes.Contains(temp[i]))
                    {

                        WriteCodeFrom from = new WriteCodeFrom($"请扫治具码：{temp[i]}");
                        from.ShowDialog();
                        if (!ToolsCodes.Contains(from.ProductSN))
                        {
                            ToolsCodes.Add(from.ProductSN);

                            return new ProcessResult(context.CurrentProcIndex);
                        }
                    }
                }
                

                return new ProcessResult(context.CurrentProcIndex + 1);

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


        #region ECHOAC3
        [ProcessHandler("ECHOAC3AutoLeaktest", "AC3测试动作")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult ECHOAC3AutoLeaktest(IProcedureContext context) {
            try {

                var Input = new AutoAirTestIoIn();
                var Output = new AutoAirTestIoOut();

                //电磁阀给气
                var start = DateTime.Now;
                do {

                    //顶升升起
                    var statrttime = DateTime.Now;
                    do {

                        Output.TestStationLiftUp = true;
                        Output.TestStationLiftDown = false;

                        if ((DateTime.Now - statrttime).TotalSeconds > 10) {

                            var from = new AlarmFrom(
                               AlarmType.SingnalTimeOut,
                               context.StationInfo.Station,
                               "测试顶升到位超时");
                            from.ShowDialog();
                        }

                        //顶伸到位
                        if (Input.WorkStationLiftExtended) {

                            break;
                        }

                        UtilsTools.Delay(300);
                    }
                    while (true);

                    //A区、B区供气
                    Output.TestBenchValveTerminalSupplyA = true;
                    Output.TestBenchValveTerminalExhaustA = false;
                    Output.TestBenchValveTerminalSupplyB = true;
                    Output.TestBenchValveTerminalExhaustB = false;

                    //A区、B区的接插件伸出
                    Output.TestBenchConnectorCylinderExtendA1 = true;
                    Output.TestBenchConnectorCylinderRetractA1 = false;

                    Output.TestBenchConnectorCylinderExtendA2 = true;
                    Output.TestBenchConnectorCylinderRetractA2 = false;

                    Output.TestBenchConnectorCylinderExtendA3 = true;
                    Output.TestBenchConnectorCylinderRetractA3 = false;

                    Output.TestBenchConnectorCylinderExtendA5 = true;
                    Output.TestBenchConnectorCylinderRetractA5 = false;

                    Output.TestBenchConnectorCylinderExtendA6 = true;
                    Output.TestBenchConnectorCylinderRetractA6 = false;

                    Output.TestBenchConnectorCylinderExtendB1 = true;
                    Output.TestBenchConnectorCylinderRetractB1 = false;

                    UtilsTools.Delay(300);

                    if (Input.TestStandConnectorExtendA1
                        && Input.TestStandConnectorExtendA2
                        && Input.TestStandConnectorExtendA3
                        && Input.TestStandConnectorExtendA5
                        && Input.TestStandConnectorExtendA6
                        && Input.DockingCylinderExtendB1) {

                        break;
                    }

                    //超时报警
                    var msg = "";
                    if ((DateTime.Now - start).TotalSeconds > 10) {
                        
                        if (!Input.TestStandConnectorExtendA1) {
                            msg += "测试架接插件对接气缸伸状态A-1 未到位\n\r";
                        }
                        if (!Input.TestStandConnectorExtendA2) {
                            msg += "测试架接插件对接气缸伸状态A-2 未到位\n\r";
                        }
                        if (!Input.TestStandConnectorExtendA3) {
                            msg += "测试架接插件对接气缸伸状态A-3 未到位\n\r";
                        }
                        if (!Input.TestStandConnectorExtendA5) {
                            msg += "测试架接插件对接气缸伸状态A-5 未到位\n\r";
                        }
                        if (!Input.TestStandConnectorExtendA6) {
                            msg += "测试架接插件对接气缸伸状态A-6 未到位\n\r";
                        }
                        if (!Input.DockingCylinderExtendB1) {
                            msg += "测试架接插件对接气缸伸状态B-1 未到位\n\r";
                        }

                        AlarmFrom alarm = new AlarmFrom(AlarmType.SingnalTimeOut,context.StationInfo.Station,msg);
                        alarm.ShowDialog();

                        #region 接插件缩回
                        Output.TestBenchConnectorCylinderExtendA1 = false;
                        Output.TestBenchConnectorCylinderRetractA1 = true;

                        Output.TestBenchConnectorCylinderExtendA2 = false;
                        Output.TestBenchConnectorCylinderRetractA2 = true;

                        Output.TestBenchConnectorCylinderExtendA3 = false;
                        Output.TestBenchConnectorCylinderRetractA3 = true;

                        Output.TestBenchConnectorCylinderExtendA5 = false;
                        Output.TestBenchConnectorCylinderRetractA5 = true;

                        Output.TestBenchConnectorCylinderExtendA6 = false;
                        Output.TestBenchConnectorCylinderRetractA6 = true;

                        Output.TestBenchConnectorCylinderExtendB1 = false;
                        Output.TestBenchConnectorCylinderRetractB1 = true;

                        #endregion

                        #region 顶升下降
                        var time1 = DateTime.Now;
                        var msg1 = "";
                        do {

                            if (Input.TestStandConnectorRetractA1
                                && Input.TestStandConnectorRetractA2
                                && Input.TestStandConnectorRetractA3
                                && Input.TestStandConnectorRetractA5
                                && Input.TestStandConnectorRetractA6
                                && Input.DockingCylinderRetractB1) {

                                break;
                            }

                            if ((DateTime.Now - time1).TotalSeconds > 10) {

                                if (!Input.TestStandConnectorRetractA1) {
                                    msg1 += "测试架接插件对接气缸缩状态A-1 未到位\n\r";
                                }
                                if (!Input.TestStandConnectorRetractA2) {
                                    msg1 += "测试架接插件对接气缸缩状态A-2 未到位\n\r";
                                }
                                if (!Input.TestStandConnectorRetractA3) {
                                    msg1 += "测试架接插件对接气缸缩状态A-3 未到位\n\r";
                                }
                                if (!Input.TestStandConnectorRetractA5) {
                                    msg1 += "测试架接插件对接气缸缩状态A-5 未到位\n\r";
                                }
                                if (!Input.TestStandConnectorRetractA6) {
                                    msg1 += "测试架接插件对接气缸缩状态A-6 未到位\n\r";
                                }
                                if (!Input.DockingCylinderRetractB1) {
                                    msg1 += "测试架接插件对接气缸缩状态B-1 未到位\n\r";
                                }

                                MessageBox.Show($"接插件未全部缩回到位，无法下降:\n\r{msg1}\n\r" +
                                    $"请设备检查完，调整磁开，再确认后，系统会自动下降");
                            }

                        }
                        while(true);

                        //顶升下降
                        start = DateTime.Now;
                        do {

                            Output.TestStationLiftUp = false;
                            Output.TestStationLiftDown = true;

                            if ((DateTime.Now - start).TotalSeconds > 10) {

                                alarm = new AlarmFrom(
                                   AlarmType.SingnalTimeOut,
                                   context.StationInfo.Station,
                                   "测试下降超时");
                                alarm.ShowDialog();
                            }

                            //下降到位
                            if (Input.WorkStationLiftRetracted) {

                                break;
                            }

                            UtilsTools.Delay(300);
                        }
                        while (true);
                        #endregion

                        MessageBoxButtons messButton = MessageBoxButtons.OKCancel;
                        DialogResult result = MessageBox.Show($"接插件已经缩回，可以人工调整，是否选择重新尝试？\n\r" +
                            $"确认 ---> 重新尝试启动测气密\n\r" +
                            $"取消 ---> 直接放行等待回流\n\r", "提示", messButton);
                        if (result != DialogResult.OK) {
                            var failProcess = context.CurrentProc.Param("FailProcess");
                            var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);

                            return new ProcessResult(failProcessIndex);
                        }

                        start = DateTime.Now;
                    }
                }
                while (true);

                //A区开始胀紧
                for (int i = 0; i < 3; i++) {

                    Output.TestStandSealA1 = true;
                    Output.TestStandSealA5 = true;
                    UtilsTools.Delay(100);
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

        [ProcessHandler("ECHOAC3AutoLeaktestReset", "AC3测试复位动作")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult ECHOAC3AutoLeaktestReset(IProcedureContext context) {
            try {

                var Input = new AutoAirTestIoIn();
                var Output = new AutoAirTestIoOut();

                //A区开始胀松
                for (int i = 0; i < 3; i++) {

                    //A区、B区供气
                    Output.TestBenchValveTerminalSupplyA = true;
                    Output.TestBenchValveTerminalExhaustA = false;
                    Output.TestBenchValveTerminalSupplyB = true;
                    Output.TestBenchValveTerminalExhaustB = false;

                    //开始松
                    Output.TestStandSealA1 = false;
                    Output.TestStandSealA5 = false;
                    UtilsTools.Delay(100);
                }


                //A区、B区的接插件缩回
                var start = DateTime.Now;
                do {

                    Output.TestBenchConnectorCylinderExtendA1 = false;
                    Output.TestBenchConnectorCylinderRetractA1 = true;

                    Output.TestBenchConnectorCylinderExtendA2 = false;
                    Output.TestBenchConnectorCylinderRetractA2 = true;

                    Output.TestBenchConnectorCylinderExtendA3 = false;
                    Output.TestBenchConnectorCylinderRetractA3 = true;

                    Output.TestBenchConnectorCylinderExtendA5 = false;
                    Output.TestBenchConnectorCylinderRetractA5 = true;

                    Output.TestBenchConnectorCylinderExtendA6 = false;
                    Output.TestBenchConnectorCylinderRetractA6 = true;

                    Output.TestBenchConnectorCylinderExtendB1 = false;
                    Output.TestBenchConnectorCylinderRetractB1 = true;

                    UtilsTools.Delay(300);

                    if (Input.TestStandConnectorRetractA1
                        && Input.TestStandConnectorRetractA2
                        && Input.TestStandConnectorRetractA3
                        && Input.TestStandConnectorRetractA5
                        && Input.TestStandConnectorRetractA6
                        && Input.DockingCylinderRetractB1) {

                        break;
                    }

                    //超时报警
                    var msg = "";
                    if ((DateTime.Now - start).TotalSeconds > 10) {

                        if (Input.TestStandConnectorRetractA1) {
                            msg += "测试架接插件对接气缸缩动作A-1 未到位\n\r";
                        }
                        if (Input.TestStandConnectorRetractA2) {
                            msg += "测试架接插件对接气缸缩动作A-2 未到位\n\r";
                        }
                        if (Input.TestStandConnectorRetractA3) {
                            msg += "测试架接插件对接气缸缩动作A-3 未到位\n\r";
                        }
                        if (Input.TestStandConnectorRetractA5) {
                            msg += "测试架接插件对接气缸缩动作A-5 未到位\n\r";
                        }
                        if (Input.TestStandConnectorRetractA6) {
                            msg += "测试架接插件对接气缸缩动作A-6 未到位\n\r";
                        }
                        if (Input.DockingCylinderRetractB1) {
                            msg += "测试架接插件对接气缸缩动作B-1 未到位\n\r";
                        }

                        AlarmFrom alarm = new AlarmFrom(AlarmType.SingnalTimeOut, context.StationInfo.Station, msg);
                        alarm.ShowDialog();

                        start = DateTime.Now;
                    }
                }
                while (true);

                return new ProcessResult(context.CurrentProcIndex + 1);

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }
        #endregion

        #region EDSAC
        [ProcessHandler("EDSACAutoLeaktest", "EDSAC测试动作")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult EDSACAutoLeaktest(IProcedureContext context)
        {
            try
            {

                var Input = new AutoAirTestIoIn();
                var Output = new AutoAirTestIoOut();

                UseMediumCylinder = true;

                //撤掉预压
                Output.TestBenchPreloadCylinderExtend = false;
                Output.TestBenchPreloadCylinderRetract = true;
                UtilsTools.Delay(500);

                //电磁阀给气
                var start = DateTime.Now;
                do
                {

                    //顶升升起
                    var statrttime = DateTime.Now;
                    do
                    {

                        Output.TestStationLiftUp = true;
                        Output.TestStationLiftDown = false;

                        if ((DateTime.Now - statrttime).TotalSeconds > 10)
                        {

                            var from = new AlarmFrom(
                               AlarmType.SingnalTimeOut,
                               context.StationInfo.Station,
                               "测试顶升到位超时");
                            from.ShowDialog();
                        }

                        //顶伸到位
                        if (Input.WorkStationLiftExtended)
                        {
                            start = DateTime.Now;
                            Output.MediumCylinderOneRetractAction = true;
                            Output.MediumCylinderTwoRetractAction = false;

                            if ((DateTime.Now - start).TotalSeconds > 5)
                            {
                                AlarmFrom alarm = new AlarmFrom(
                                   AlarmType.SingnalTimeOut,
                                   context.StationInfo.Station,
                                   "顶升下支撑气缸未伸出到位");
                                alarm.ShowDialog();

                            }

                            //预压到位
                            if (Input.CylinderOneClampStatus
                                && Input.CylinderTwoClampStatus)
                            {

                                break;
                            }
                        }

                        UtilsTools.Delay(300);
                    }
                    while (true);

                    //A区、B区供气
                    Output.TestBenchValveTerminalSupplyA = true;
                    Output.TestBenchValveTerminalExhaustA = false;

                    //A区、B区的接插件伸出
                    Output.TestBenchConnectorCylinderExtendA1 = true;
                    Output.TestBenchConnectorCylinderRetractA1 = false;

                    UtilsTools.Delay(300);

                    if (Input.TestStandConnectorExtendA1)
                    {

                        break;
                    }

                    //超时报警
                    var msg = "";
                    if ((DateTime.Now - start).TotalSeconds > 10)
                    {

                        if (!Input.TestStandConnectorExtendA1)
                        {
                            msg += "测试架接插件对接气缸伸状态A-1 未到位\n\r";
                        }
                     
                        AlarmFrom alarm = new AlarmFrom(AlarmType.SingnalTimeOut, context.StationInfo.Station, msg);
                        alarm.ShowDialog();

                        #region 接插件缩回
                        Output.TestBenchConnectorCylinderExtendA1 = false;
                        Output.TestBenchConnectorCylinderRetractA1 = true;
                        #endregion

                        #region 顶升下降
                        var time1 = DateTime.Now;
                        var msg1 = "";
                        do
                        {

                            if (Input.TestStandConnectorRetractA1)
                            {
                                break;
                            }

                            if ((DateTime.Now - time1).TotalSeconds > 10)
                            {

                                if (!Input.TestStandConnectorRetractA1)
                                {
                                    msg1 += "测试架接插件对接气缸缩状态A-1 未到位\n\r";
                                }
                                
                                MessageBox.Show($"接插件未全部缩回到位，无法下降:\n\r{msg1}\n\r" +
                                    $"请设备检查完，调整磁开，再确认后，系统会自动下降");
                            }

                        }
                        while (true);

                        start = DateTime.Now;
                        do
                        {

                            //预压机构预压
                            Output.MediumCylinderTwoRetractAction = true;
                            Output.MediumCylinderOneRetractAction = false;

                            if ((DateTime.Now - start).TotalSeconds > 5)
                            {

                                alarm = new AlarmFrom(
                                   AlarmType.SingnalTimeOut,
                                   context.StationInfo.Station,
                                   "顶升下支撑气缸未缩回到位");
                                alarm.ShowDialog();
                            }

                            if (Input.CylinderOneClampStatus 
                                && Input.CylinderTwoClampStatus)
                            {

                                break;
                            }


                            Output.TestStationLiftUp = false;
                            Output.TestStationLiftDown = true;

                            if ((DateTime.Now - start).TotalSeconds > 10)
                            {

                                alarm = new AlarmFrom(
                                   AlarmType.SingnalTimeOut,
                                   context.StationInfo.Station,
                                   "测试下降超时");
                                alarm.ShowDialog();
                            }

                            //下降到位
                            if (Input.WorkStationLiftRetracted)
                            {

                                break;
                            }

                            UtilsTools.Delay(300);
                        }
                        while (true);
                        #endregion

                        MessageBoxButtons messButton = MessageBoxButtons.OKCancel;
                        DialogResult result = MessageBox.Show($"接插件已经缩回，可以人工调整，是否选择重新尝试？\n\r" +
                            $"确认 ---> 重新尝试启动测气密\n\r" +
                            $"取消 ---> 直接放行等待回流\n\r", "提示", messButton);
                        if (result != DialogResult.OK)
                        {
                            var failProcess = context.CurrentProc.Param("FailProcess");
                            var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);

                            return new ProcessResult(failProcessIndex);
                        }

                        start = DateTime.Now;
                    }
                }
                while (true);

                //预压机构预压
                start = DateTime.Now;
                Output.TestBenchPreloadCylinderExtend = true;
                Output.TestBenchPreloadCylinderRetract = false;
                if ((DateTime.Now - start).TotalSeconds > 5)
                {

                    //顶升下降
                    Output.TestStationLiftDown = true;
                    Output.TestStationLiftUp = false;

                    AlarmFrom alarm = new AlarmFrom(
                       AlarmType.SingnalTimeOut,
                       context.StationInfo.Station,
                       "预压到位磁开超时，请检查后解锁\n\r解锁会自动上升请注意");
                    alarm.ShowDialog();

                    return new ProcessResult(context.CurrentProcIndex);
                }

                return new ProcessResult(context.CurrentProcIndex + 1);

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

        [ProcessHandler("EDSACAutoLeaktestReset", "EDSAC 测试复位动作")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult EDSACAutoLeaktestReset(IProcedureContext context)
        {
            try
            {

                var Input = new AutoAirTestIoIn();
                var Output = new AutoAirTestIoOut();

                //A区开始胀松
                for (int i = 0; i < 3; i++)
                {

                    //A区、B区供气
                    Output.TestBenchValveTerminalSupplyA = true;
                    Output.TestBenchValveTerminalExhaustA = false;
                    UtilsTools.Delay(100);
                }


                //A区、B区的接插件缩回
                var start = DateTime.Now;
                do
                {

                    Output.TestBenchConnectorCylinderExtendA1 = false;
                    Output.TestBenchConnectorCylinderRetractA1 = true;

                    UtilsTools.Delay(300);

                    if (Input.TestStandConnectorRetractA1)
                    {

                        break;
                    }

                    //超时报警
                    var msg = "";
                    if ((DateTime.Now - start).TotalSeconds > 10)
                    {

                        if (Input.TestStandConnectorRetractA1)
                        {
                            msg += "测试架接插件对接气缸缩动作A-1 未到位\n\r";
                        }
                       
                        AlarmFrom alarm = new AlarmFrom(AlarmType.SingnalTimeOut, context.StationInfo.Station, msg);
                        alarm.ShowDialog();

                        start = DateTime.Now;
                    }
                }
                while (true);

                return new ProcessResult(context.CurrentProcIndex + 1);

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
        #endregion
    }
}
