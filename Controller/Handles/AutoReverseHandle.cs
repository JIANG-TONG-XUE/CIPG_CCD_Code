using EvtApp.Controller.Drivers;
using EvtApp.Execption;
using EvtApp.modle.IOModle;
using EvtApp.Tools;
using EvtApp.Ui.Common;
using EvtApp.UI.Process;
using hzevt.Public.Model.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EvtApp.Controller.Handles {

    [Bean(Type = typeof(IProcessController), Name = nameof(AutoReverseHandle))]
    [StationType(StationType.AutoReverseStation)]
    [ProcessController("AutoReverseHandle", "自动翻转设备")]
    public class AutoReverseHandle : BaseDriverManager, IProcessController {

        [ProcessHandler("AutoReverseMonitorAirPressure", "监控气压")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult AutoReverseMonitorAirPressure(IProcedureContext context) {
            try {

                var Input = new AutoReverseIoIn();

                //缓存阻挡上升
                if (Input.PressureGaugeCheck) {

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                //气压报警
                AlarmFrom alarm = new AlarmFrom(
                    AlarmType.Air_Pressure_Alarm,
                    context.StationInfo.Station);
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

        [ProcessHandler("AutoReverseLowerProductRelease", "下层流板")]
        [Param("ExposureTime", DataType.String, "30000")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult AutoReverseLowerProductRelease(IProcedureContext context) {
            try {

                var Input = new AutoReverseIoIn();
                var Output = new AutoReverseIoOut();

                var evtdriver = new EvtDriver();
                var FlagNextUpRequre = false;
                var exposuretime = int.Parse(context.CurrentProc.Param("ExposureTime"));

                //下层无载板
                if (!Input.LowerLevelBlockFrontPhotoelectric) {

                    Output.LowerLevelBlock = false;
                    //上游下层允许进料
                    Output.DownstreamLowerLevelAllowDischarge = true;
                    //下游下层进料完成
                    Output.DownstreamLowerLevelFeedComplete = false;
                }

                //下层到位
                if (Input.LowerLevelBlockFrontPhotoelectric) {

                    //上游下层允许进料
                    Output.UpstreamUpperLevelAllowFeed = false;
                    //下游下层进料完成
                    Output.UpstreamUpperLevelFeedComplete = true;
                    //下层请求出料
                    Output.DownstreamUpperLevelRequestDischarge = true;

                    //判断上站下层是否要料
                    var ret = evtdriver.GetEquipmentInstance(
                        new ParamValue("station", context.BasicConfig.LastStion)
                        );
                    if (ret.Success) {

                        var equipMentInstantInfo = JsonConvert.DeserializeObject
                            <EquipMentInstantInfo>(ret.Message);
                        if (equipMentInstantInfo != null) {
                            if (equipMentInstantInfo.produceInfo != null) {

                                FlagNextUpRequre = Convert.ToBoolean(
                                    equipMentInstantInfo.equipmentInfo.DemandStatus2);
                            }
                        }

                    }

                    if (FlagNextUpRequre) {

                        Output.LowerLevelBlock = true;
                        DateTime begintime = DateTime.Now;
                        do {
                            
                            if ((DateTime.Now - begintime).TotalMilliseconds > exposuretime) {
                                
                                //提示拍照异常和处理手段
                                Output.LowerLevelBlock = false;
                                //跳转异常
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            } else {
                                Thread.Sleep(100);
                            }
                        } while (!Input.LowerLevelBlockFrontPhotoelectric);

                        Output.LowerLevelBlock = false;

                        do {
                            if ((DateTime.Now - begintime).TotalMilliseconds > exposuretime) {
                                //跳转异常
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            } else {
                                Thread.Sleep(100);
                            }
                        } while (!Input.LowerLevelBlockRearPhotoelectric);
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

        [ProcessHandler("AutoReverseWaitProduct", "等待产品到位")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult AutoReverseWaitProduct(IProcedureContext context) {
            try {

                var Input = new AutoReverseIoIn();
                var Output = new AutoReverseIoOut();

                //工作顶升气缸下降 & 工作阻挡顶升
                Output.UpperLevelWorkPositionCylinderLift = false;
                Output.UpperLevelWorkPositionCylinderLower = true;
                Output.UpperLevelWorkPositionBlock = false;

                //上下层倍速链打开
                Output.UpperLevelDoubleSpeedChain = true;
                Output.LowerLevelDoubleSpeedChain = true;

                //设置运行灯
                Output.TowerGreen = true;

                //工作位有料
                if (Input.UpperWorkPositionPhotoelectric)
                {
                    if (Input.UpperWorkPositionRearPhotoelectric) {

                        var from = new CountdownFrom(15,"放行工位有产品停滞，顶升作业存在风险");
                        from.ShowDialog();

                        return new ProcessResult(context.CurrentProcIndex);
                    }

                    do
                    {
                        Output.UpperLevelWorkPositionCylinderLift = false;
                        Output.UpperLevelWorkPositionCylinderLower = true;
                        UtilsTools.Delay(300);
                    }
                    while (!Input.WorkPositionLiftCylinderRetracted);

                    Output.UpperLevelBufferPositionBlock = false;

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                //缓存位-》工作位
                if (Input.UpperBufferFrontPhotoelectric
                    && !Input.UpperWorkPositionPhotoelectric
                    && !Input.UpperBufferRearPhotoelectric)
                {

                    do
                    {
                        Output.UpperLevelWorkPositionCylinderLift = false;
                        Output.UpperLevelWorkPositionCylinderLower = true;
                        UtilsTools.Delay(300);
                    }
                    while (!Input.WorkPositionLiftCylinderRetracted);

                    Output.UpperLevelBufferPositionBlock = true;
                }

                //缓存阻挡上升
                if (Input.UpperBufferRearPhotoelectric)
                {
                    Output.UpperLevelBufferPositionBlock = false;
                }

                return new ProcessResult(context.CurrentProcIndex);

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("AutoReverseProductUp", "工作顶升")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult AutoReverseProductUp(IProcedureContext context) {
            try {

                var Input = new AutoReverseIoIn();
                var Output = new AutoReverseIoOut();


                UtilsTools.Delay(2000);

                //顶升气缸
                var failtems = 0;
                do {

                    Output.UpperLevelWorkPositionCylinderLower = false;
                    Output.UpperLevelWorkPositionCylinderLift = true;
                    UtilsTools.Delay(300);

                    //判断是否顶升到位
                    if (failtems++ > 20 && !Input.WorkPositionLiftCylinderExtended) {

                        //顶升异常
                        AlarmFrom alarm = new AlarmFrom(
                            AlarmType.Jacking_In_Place_NG,
                            context.StationInfo.Station);
                        alarm.ShowDialog();

                        return new ProcessResult(context.CurrentProcIndex);
                    }
                } 
                while (!Input.WorkPositionLiftCylinderExtended);
                
                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(2000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("AutoReverseProductRealse", "产品放行")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult AutoReverseProductRealse(IProcedureContext context) {

            try {

                var Input = new AutoReverseIoIn();
                var Output = new AutoReverseIoOut();
                var evtdriver = new EvtDriver();
                bool NextUpRequre = false;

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
                    Output.UpperLevelWorkPositionCylinderLower = true;
                    Output.UpperLevelWorkPositionCylinderLift = false;
                    Output.UpperLevelWorkPositionBlock = true;
                }

                //工作位后光电感应
                if (Input.UpperWorkPositionRearPhotoelectric) {

                    do {
                       
                        Output.UpperLevelWorkPositionBlock = false;
                        UtilsTools.Delay(100);
                    }
                    while (Input.UpperWorkPositionRearPhotoelectric);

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

        [ProcessHandler("AutoReverseUploadself", "上传设备信息")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult AutoReverseUploadself(IProcedureContext context) {
            try {

                var Input = new AutoReverseIoIn();
                var evtdriver = new EvtDriver();

                EquipMentInstantInfo equipMentInstantInfo = new EquipMentInstantInfo();
                List<EquipMentInstantInfo> equipMentInstantInfos = new List<EquipMentInstantInfo>();
                EquipmentInfo equipmentInfo = new EquipmentInfo();
                UserInfo userInfo = new hzevt.Public.Model.Model.UserInfo();
                ProduceInfo produceInfo = new hzevt.Public.Model.Model.ProduceInfo();

                equipmentInfo.WorkstatioName = context.BasicConfig.Station;
                equipmentInfo.DemandStatus1 = Convert.ToInt32(!Input.UpperBufferFrontPhotoelectric);
                equipmentInfo.DemandStatus2 = Convert.ToInt32(!Input.LowerLevelBlockFrontPhotoelectric);

                userInfo.Account = context.StationInfo.Worker;
                equipMentInstantInfo.equipmentInfo = equipmentInfo;
                equipMentInstantInfo.UpdateTime = DateTime.Now;
                equipMentInstantInfo.produceInfo = produceInfo;
                equipMentInstantInfo.userInfo = userInfo;

                equipMentInstantInfos.Add(equipMentInstantInfo);


                evtdriver.SyncEquipMeInstantInfo(new ParamValue(
                    "einfo", JsonConvert.SerializeObject(equipMentInstantInfos)));
                Thread.Sleep(100);

                return new ProcessResult(context.CurrentProcIndex + 1);
            } 
            catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                Thread.Sleep(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("AutoReversePress", "机构预压")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult AutoReversePress(IProcedureContext context) {
            
            try {

                var Input = new AutoReverseIoIn();
                var Output = new AutoReverseIoOut();
                var start_time = DateTime.Now;

                
                if (Input.FixatingForwardWorkPosition
                    && Input.FixatingPressWorkPosition) {

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                //先抬起来
                do {

                    Output.FixatingPressWork = false;
                    UtilsTools.Delay(100);
                    if ((DateTime.Now - start_time).TotalSeconds >= 6) {

                        var from = new AlarmFrom(
                            AlarmType.SingnalTimeOut,
                            context.StationInfo.Station,
                            "预压工装抬升到位超时，请检查磁开");
                        from.ShowDialog();
                        start_time = DateTime.Now;
                    }
                }
                while (!Input.FixatingPressHomePosition);

                //推到前面去
                do {

                    Output.FixatingForwardWork = true;
                    UtilsTools.Delay(100);
                    if ((DateTime.Now - start_time).TotalSeconds >= 5) {

                        var from = new AlarmFrom(
                            AlarmType.SingnalTimeOut,
                            context.StationInfo.Station,
                            "预压工装前移到位超时，请检查磁开");
                        from.ShowDialog();
                        start_time = DateTime.Now;
                    }
                }
                while (!Input.FixatingForwardWorkPosition);
                
                //压下去
                //do {

                //    Output.FixatingPressWork = true;
                //    UtilsTools.Delay(100);
                //    if ((DateTime.Now - start_time).TotalSeconds >= 6) {

                //        var from = new AlarmFrom(
                //            AlarmType.SingnalTimeOut,
                //            context.StationInfo.Station,
                //            "预压工装下压到位超时，请检查磁开");
                //        from.ShowDialog();
                //        start_time = DateTime.Now;
                //    }
                //}
                //while (!Input.FixatingPressWorkPosition);

                return new ProcessResult(context.CurrentProcIndex + 1);
            } 
            catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);

                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("AutoReverseResetPress", "机构取消预压")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult AutoReverseResetPress(IProcedureContext context) {

            try {

                var Input = new AutoReverseIoIn();
                var Output = new AutoReverseIoOut();
                var start_time = DateTime.Now;

                //先抬起来
                do {

                    Output.FixatingPressWork = false;
                    UtilsTools.Delay(100);
                    if ((DateTime.Now - start_time).TotalSeconds >= 6) {

                        var from = new AlarmFrom(
                            AlarmType.SingnalTimeOut,
                            context.StationInfo.Station,
                            "预压工装下压抬升到位超时，请检查磁开");
                        from.ShowDialog();
                        start_time = DateTime.Now;
                    }
                }
                while (!Input.FixatingPressHomePosition);

                //退回去
                do {

                    Output.FixatingForwardWork = false;
                    UtilsTools.Delay(100);
                    if ((DateTime.Now - start_time).TotalSeconds >= 5) {

                        var from = new AlarmFrom(
                            AlarmType.SingnalTimeOut,
                            context.StationInfo.Station,
                            "预压工装后退到位超时，请检查磁开");
                        from.ShowDialog();
                        start_time = DateTime.Now;
                    }
                }
                while (!Input.FixatingRetreatHomePosition);

                //压下去
                do {

                    Output.FixatingPressWork = true;
                    UtilsTools.Delay(100);
                    if ((DateTime.Now - start_time).TotalSeconds >= 6) {

                        var from = new AlarmFrom(
                            AlarmType.SingnalTimeOut,
                            context.StationInfo.Station,
                            "预压工装下压到位超时，请检查磁开");
                        from.ShowDialog();
                        start_time = DateTime.Now;
                    }
                }
                while (!Input.FixatingPressWorkPosition);

                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);

                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("AutoReverseLockCheck", "门锁检查")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult AutoReverseLockCheck(IProcedureContext context)
        {

            try
            {

                var Input = new AutoReverseIoIn();
                var Output = new AutoReverseIoOut();

                Output.FrontDoorLock = true;
                if (!Input.FrontDoorLockStatus) {

                    Output.FrontDoorLock = false;
                    var from = new AlarmFrom(AlarmType.DoorIsOpen,context.BasicConfig.Station,
                        $"前门未关闭,请关闭再试；" +
                        $"如果关闭请检查门锁IO信号");
                    from.ShowDialog();

                    return new ProcessResult(context.CurrentProcIndex);
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);

                if (errorProcessIndex < 0)
                {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("AutoReverseRotaryWork", "旋转到工作位")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult AutoReverseRotaryWork(IProcedureContext context)
        {

            try
            {

                var Input = new AutoReverseIoIn();
                var Output = new AutoReverseIoOut();

                Output.RotaryTableWork = true;
                Output.RotaryTableHome = false;

                if (Input.RotaryTableWorkPosition) {

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                return new ProcessResult(context.CurrentProcIndex);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);

                if (errorProcessIndex < 0)
                {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("AutoReverseRotaryHome", "旋转到原位")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult AutoReverseRotaryHome(IProcedureContext context)
        {

            try
            {

                var Input = new AutoReverseIoIn();
                var Output = new AutoReverseIoOut();

                Output.RotaryTableWork = false;
                Output.RotaryTableHome = true;

                if (Input.RotaryTableInitialPosition)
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

                if (errorProcessIndex < 0)
                {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                return new ProcessResult(errorProcessIndex);
            }
        }
    }
}
