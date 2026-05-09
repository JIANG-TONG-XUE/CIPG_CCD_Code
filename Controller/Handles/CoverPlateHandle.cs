using EvtApp.Controller.Drivers;
using EvtApp.Execption;
using EvtApp.modle.Common;
using EvtApp.modle.IOModle;
using EvtApp.Tools;
using EvtApp.Ui.Common;
using hzevt.Public.Model.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace EvtApp.Controller.Handles {

    [Bean(Type = typeof(IProcessController), Name = nameof(CoverPlateHandle))]
    [StationType(StationType.CoverPlate)]
    [ProcessController("CoverPlateHandle", "盖板安装流程")]
    public class CoverPlateHandle : BaseDriverManager, IProcessController {

        public bool CuttingBackCall(object obj) {
            try {

                var str = (string)obj;

                if (!string.IsNullOrEmpty(str)) {

                    var info = new StationInfoModle();
                    info.CuttingMaterials = true;
                }

                return true;
            } catch (Exception ex) {

                MessageBox.Show($"{ex}");
                return false;
            }
        }

        public CoverPlateHandle() {

            var maincore = new MainCore();
            maincore.Register("CuttingBackCall", CuttingBackCall);
        }

        [ProcessHandler("CoverPlateMonitorAirPressure", "监控气压")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult CoverPlateMonitorAirPressure(IProcedureContext context) {
            try {

                var Input = new CoverPlateIoIn();

                //气压检测
                if (Input.AirPressureDetection) {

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

        [ProcessHandler("CoverPlateWaitProduct", "等待产品到位")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult CoverPlateWaitProduct(IProcedureContext context) {
            try {

                var Input = new CoverPlateIoIn();
                var Output = new CoverPlateIoOut();

                //工作顶升气缸下降 & 工作阻挡顶升
                Output.UpperLayerWorkPositionLiftUpAction = false;
                Output.UpperLayerWorkPositionLiftUpDownAction = true;
                Output.UpperLayerWorkPositionBlockAction = false;

                //上下层倍速链打开
                Output.UpperLayerSpeedupChainAction = true;
                Output.LowerLayerSpeedupChainAction = true;

                //设置运行灯
                Output.TowerGreen = true;

                //缓存位-》工作位
                if (Input.UpperLayerCacheFrontPhotoelectric
                    && !Input.UpperLayerCacheRearPhotoelectric
                    && !Input.UpperLayerWorkPositionFrontPhotoelectric1) {

                    Output.UpperLayerBufferPositionBlockAction = true;
                }

                //缓存阻挡上升
                if (Input.UpperLayerCacheRearPhotoelectric
                    || Input.UpperLayerWorkPositionFrontPhotoelectric1) {

                    Output.UpperLayerBufferPositionBlockAction = false;
                    context.StationInfo.ProductExit = true;

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                context.StationInfo.ProductExit = false;

                return new ProcessResult(context.CurrentProcIndex);

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("CoverPlateProductUp", "工作顶升")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult CoverPlateProductUp(IProcedureContext context) {
            try {

                var Input = new CoverPlateIoIn();
                var Output = new CoverPlateIoOut();

                //顶升气缸
                Output.UpperLayerWorkPositionLiftUpDownAction = false;
                Output.UpperLayerWorkPositionLiftUpAction = true;

                UtilsTools.Delay(3000);

                //判断是否顶升到位
                if (!Input.WorkPositionLiftingAntiTopDeviation1 
                    || !Input.WorkPositionLiftingAntiTopDeviation2) {

                    //顶升异常
                    AlarmFrom alarm = new AlarmFrom(AlarmType.Jacking_In_Place_NG, context.StationInfo.Station);
                    alarm.ShowDialog();

                    return new ProcessResult(context.CurrentProcIndex);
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

        [ProcessHandler("CoverPlateNGMove", "NG料带移动")]
        [Param("Time", DataType.String, "3", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult CoverPlateNGMove(IProcedureContext context) {
            try {

                var Input = new CoverPlateIoIn();
                var Output = new CoverPlateIoOut();

                var time = int.Parse(context.CurrentProc.Param("Time").Value) * 1000;

                if (Input.NGLinePhotoelectric3) {

                    //报警
                    AlarmFrom alarm = new AlarmFrom(AlarmType.NgMateriasFull,context.BasicConfig.Station);
                    alarm.ShowDialog();

                    return new ProcessResult(context.CurrentProcIndex);
                }

                if (Input.NGLinePhotoelectric1) {

                    Output.NGLineMotorAction = true;
                    UtilsTools.Delay(time);
                    Output.NGLineMotorAction = false;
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

        [ProcessHandler("CoverPlateProductRealse", "产品放行")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult CoverPlateProductRealse(IProcedureContext context) {

            try {

                var Input = new CoverPlateIoIn();
                var Output = new CoverPlateIoOut();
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
                    Output.UpperLayerWorkPositionBlockAction = true;
                    Output.UpperLayerWorkPositionLiftUpAction = false;
                    Output.UpperLayerWorkPositionLiftUpDownAction = true;
                    
                    do {

                        UtilsTools.Delay(100);
                    }
                    while (!Input.UpperLayerWorkPositionRearPhotoelectric);

                    Output.UpperLayerWorkPositionBlockAction = false;

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                return new ProcessResult(context.CurrentProcIndex);
            } 
            catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(2000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("CoverPlateCuttingMaterials", "盖板安装站、盖板下料")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult CoverPlateCuttingMaterials(IProcedureContext context) {
            
            try {

                var Input = new CoverPlateIoIn();
                var Output = new CoverPlateIoOut();

                if (context.StationInfo.CuttingMaterials 
                    && !context.StationInfo.CuttingMaterialsFin) {

                    if (Input.LowerMaterialHandlingUpperPosition
                        && !Input.MaterialHandlingLowerWorkPositionMiddlePhotoelectric
                        && !Input.MaterialHandlingLowerWorkPositionInnerPhotoelectric) {


                        //载板下降
                        Output.ConveyorUpperLayerWorkPositionLiftUpDownAction = true;
                        Output.ConveyorUpperLayerWorkPositionLiftUpAction = false;

                        UtilsTools.Delay(500);

                        //Step1：载板下降
                        Output.ConveyorUpperLayerSpeedupChainAction = true;

                        Output.ConveyorUpperLayerWorkPositionBlock = true;
                        do {
                            if (Input.ConveyorUpperLayerWorkPositionRearPhotoelectric) {

                                break;
                            }
                            UtilsTools.Delay(100);
                        }
                        while (true);
                        Output.ConveyorUpperLayerWorkPositionBlock = false;

                        Output.MaterialDischargeMotorDischargeRun = false;
                        UtilsTools.Delay(1000);
                        Output.MaterialDischargeMotorFeedRun = true;
                        Output.MaterialDischargeMotorDischargeRun = false;

                        //Step2：升降机是否就位
                        do {

                            //进板
                            if (!Input.MaterialHandlingLowerWorkPositionOuterPhotoelectric
                                && Input.MaterialHandlingLowerWorkPositionMiddlePhotoelectric
                                && Input.MaterialHandlingLowerWorkPositionInnerPhotoelectric) {

                                break;
                            }

                            UtilsTools.Delay(100);
                        }
                        while (true);

                        //Step3:升降机下放
                        UtilsTools.Delay(3000);
                        Output.MaterialDischargeLiftingCylinderUpAction = false;
                        Output.MaterialDischargeLiftingCylinderDownAction = true;
                        Output.ConveyorUpperLayerSpeedupChainAction = false;

                        //盖板切料完成
                        context.StationInfo.CuttingMaterialsFin = true;
                        context.StationInfo.CuttingMaterials = false;
                    }
                } 
                else {

                    if (Input.ConveyorUpperLayerWorkPositionFrontPhotoelectric) {


                        UtilsTools.Delay(3000);

                        if (Input.ConveyorUpperLayerWorkPositionFrontPhotoelectric) {

                            UtilsTools.Delay(3000);
                            Output.ConveyorUpperLayerWorkPositionLiftUpDownAction = false;
                            Output.ConveyorUpperLayerWorkPositionLiftUpAction = true;
                        }
                    }
                }

                //下料机上有料
                if (!Input.LowerMaterialHandlingLowerPosition
                    && Input.MaterialHandlingLowerWorkPositionMiddlePhotoelectric
                    && Input.MaterialHandlingLowerWorkPositionInnerPhotoelectric) {

                    UtilsTools.Delay(2000);

                    if (!Input.LowerMaterialHandlingLowerPosition
                    && Input.MaterialHandlingLowerWorkPositionMiddlePhotoelectric
                    && Input.MaterialHandlingLowerWorkPositionInnerPhotoelectric) {

                        Output.MaterialDischargeLiftingCylinderUpAction = false;
                        Output.MaterialDischargeLiftingCylinderDownAction = true;
                    }
                }

                if (!Input.LowerMaterialHandlingUpperPosition
                    && !Input.MaterialHandlingLowerWorkPositionOuterPhotoelectric
                    && !Input.MaterialHandlingLowerWorkPositionMiddlePhotoelectric
                    && !Input.MaterialHandlingLowerWorkPositionInnerPhotoelectric) {

                    Output.MaterialDischargeLiftingCylinderUpAction = true;
                    Output.MaterialDischargeLiftingCylinderDownAction = false;
                }

                //关闭进出料电机

                return new ProcessResult(context.CurrentProcIndex + 1);
            } 
            catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("CoverPlateFeedingMaterials", "盖板安装站、盖板上料")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult CoverPlateFeedingMaterials(IProcedureContext context) {

            try {

                var Input = new CoverPlateIoIn();
                var Output = new CoverPlateIoOut();

                //缓存无料 && 升降机上（最上面）有料
                if (!Input.ConveyorUpperLayerCacheFrontPhotoelectric 
                    && !Input.ConveyorUpperLayerCacheRearPhotoelectric
                    && Input.UpperMaterialHandlingUpperPosition
                    && (Input.MaterialHandlingUpperBottomOuterPhotoelectric
                    || Input.MaterialHandlingUpperWorkPositionInnerPhotoelectric
                    || Input.MaterialHandlingUpperWorkPositionMiddlePhotoelectric)) {


                    Output.MaterialFeedingFeedConfirmButton1Light = true;
                    Output.MaterialFeedingFeedConfirmButton2Light = true;

                    //双手确认
                    if (Input.MaterialHandlingUpperFeedingConfirmationButton1 
                        && Input.MaterialHandlingUpperFeedingConfirmationButton2) {

                        Output.ConveyorUpperLayerSpeedupChainAction = true;

                        //开始出料
                        Output.MaterialFeedingMotorFeedRun = false;
                        UtilsTools.Delay(1000);
                        Output.MaterialFeedingMotorDischargeRun = true;
                        Output.MaterialFeedingMotorFeedRun = false;

                        UtilsTools.Delay(3000);

                        var start = DateTime.Now;
                        do {

                            if (!Input.MaterialHandlingUpperBottomOuterPhotoelectric
                                && !Input.MaterialHandlingUpperBottomOuterPhotoelectric
                                && !Input.MaterialHandlingUpperWorkPositionInnerPhotoelectric
                                && !Input.MaterialHandlingUpperWorkPositionMiddlePhotoelectric) {

                                break;
                            }

                            if ((DateTime.Now - start).TotalSeconds > 30) {

                                start = DateTime.Now;
                                AlarmFrom alarm = new AlarmFrom(AlarmType.CarrierBoardBlockage,context.BasicConfig.Station,"上料机出料超时");
                                alarm.ShowDialog();
                            }

                            UtilsTools.Delay(10);
                        }
                        while (true);

                        //关闭倍速链
                        Output.ConveyorUpperLayerSpeedupChainAction = false;
                        Output.MaterialFeedingMotorDischargeRun = false;
                        Output.MaterialFeedingMotorFeedRun = false;

                        //升降机下降
                        Output.MaterialFeedingLiftingCylinderUpAction = false;
                        Output.MaterialFeedingLiftingCylinderDownAction = true;

                        //按钮灯灭
                        Output.MaterialFeedingFeedConfirmButton1Light = false;
                        Output.MaterialFeedingFeedConfirmButton2Light = false;
                    }

                    UtilsTools.Delay(1000);
                }


                //缓存位==》工作位
                if (Input.ConveyorUpperLayerCacheFrontPhotoelectric
                    && !Input.ConveyorUpperLayerWorkPositionFrontPhotoelectric
                    && !Input.ConveyorUpperLayerWorkPositionRearPhotoelectric
                    && Input.ConveyorUpperLayerWorkPositionLiftingInitialPosition
                    && !Input.ConveyorUpperLayerWorkPositionLiftingWorkingPosition) {


                    Output.ConveyorUpperLayerSpeedupChainAction = true;
                    Output.ConveyorUpperLayerWorkPositionBlock = false;
                    Output.ConveyorUpperLayerBufferBlock = true;

                    do {

                        if (!Input.ConveyorUpperLayerCacheFrontPhotoelectric
                            && !Input.ConveyorUpperLayerCacheRearPhotoelectric) {

                            Output.ConveyorUpperLayerBufferBlock = false;

                            UtilsTools.Delay(3000);
                            Output.ConveyorUpperLayerWorkPositionLiftUpDownAction = false;
                            Output.ConveyorUpperLayerWorkPositionLiftUpAction = true;
                            break;
                        }
                    }
                    while (true);

                    Output.ConveyorUpperLayerSpeedupChainAction = false;
                }

                //下层有料拉上来

                return new ProcessResult(context.CurrentProcIndex + 1);
            } 
            catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("CoverPlateMaterialsBoardLoop", "盖板安装站载板、盖板循环")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult CoverPlateMaterialsBoardLoop(IProcedureContext context) {

            try {

                var Input = new CoverPlateIoIn();
                var Output = new CoverPlateIoOut();
                var start = DateTime.Now;

                //Output.ConveyorLowerLayerSpeedupChainAction = true;
                //Output.ConveyorUpperLayerSpeedupChainAction = true;

                //上料机下降
                if (!Input.UpperMaterialHandlingLowerPosition
                    && !Input.MaterialHandlingUpperWorkPositionMiddlePhotoelectric
                    && !Input.MaterialHandlingUpperWorkPositionInnerPhotoelectric) {

                    Output.MaterialFeedingLiftingCylinderUpAction = false;
                    Output.MaterialFeedingLiftingCylinderDownAction = true;
                    UtilsTools.Delay(3000);
                }

                #region 上料机是否在底层 && 上料上是否有板; 下层缓存2 ==》上料机
                if (Input.UpperMaterialHandlingLowerPosition
                    && Input.ConveyorLowerLayerBlock2FrontPhotoelectric
                    && !Input.MaterialHandlingUpperBottomOuterPhotoelectric
                    && !Input.MaterialHandlingUpperWorkPositionMiddlePhotoelectric
                    && !Input.MaterialHandlingUpperWorkPositionInnerPhotoelectric) {

                    //开启下层倍速链
                    Output.ConveyorLowerLayerSpeedupChainAction = true;

                    //s1：放板
                    Output.ConveyorLowerLayerBlock2 = true;
                    Output.ConveyorLowerLayerBlock1 = false;

                    Output.MaterialFeedingMotorDischargeRun = false;
                    UtilsTools.Delay(1000);
                    Output.MaterialFeedingMotorFeedRun = true;

                    Output.MaterialFeedingMotorDischargeRun = false;

                    //s2:完全流入
                    start = DateTime.Now;
                    do {

                        if (Input.MaterialHandlingUpperWorkPositionMiddlePhotoelectric
                            && Input.MaterialHandlingUpperWorkPositionInnerPhotoelectric
                            && !Input.MaterialHandlingUpperBottomOuterPhotoelectric) {

                            UtilsTools.Delay(5000);
                            
                            //升降机拉起来
                            Output.MaterialFeedingLiftingCylinderUpAction = true;
                            Output.MaterialFeedingLiftingCylinderDownAction = false;
                            break;
                        }

                        if ((DateTime.Now - start).TotalSeconds > 30) {

                            start = DateTime.Now;
                            AlarmFrom alarmFrom = new AlarmFrom(AlarmType.CarrierBoardBlockage,context.BasicConfig.Station, $"载板流入提升机超时");
                            alarmFrom.ShowDialog();
                        }

                    }
                    while (true);

                    Output.ConveyorLowerLayerBlock2 = false;
                    Output.MaterialFeedingLiftingCylinderUpAction = true;
                    Output.MaterialFeedingLiftingCylinderDownAction = false;
                    Output.ConveyorLowerLayerSpeedupChainAction = false;

                    //s3: 提升机到位检测
                    start = DateTime.Now;
                    do {

                        UtilsTools.Delay(100);

                        if ((DateTime.Now - start).TotalSeconds > 30) {

                            start = DateTime.Now;
                            AlarmFrom alarmFrom = new AlarmFrom(
                                AlarmType.CarrierBoardBlockage, 
                                context.BasicConfig.Station, 
                                $"提升机提起超时");
                            alarmFrom.ShowDialog();
                        }
                    }
                    while (!Input.UpperMaterialHandlingUpperPosition);

                    //关闭倍速链
                    Output.MaterialFeedingMotorFeedRun = false;
                    Output.MaterialFeedingMotorDischargeRun = false;

                    //s3: 按钮灯亮起
                    Output.MaterialFeedingFeedConfirmButton1Light = true;
                    Output.MaterialFeedingFeedConfirmButton2Light = true;
                }
                #endregion

                #region 下层缓存1 ==》 下层缓存2
                if (Input.ConveyorLowerLayerBlock1FrontPhotoelectric
                    && !Input.ConveyorLowerLayerBlock2FrontPhotoelectric) {

                    Output.ConveyorLowerLayerSpeedupChainAction = true;
                    Output.ConveyorLowerLayerBlock1 = true;

                    do {

                        if (Input.ConveyorLowerLayerBlock2FrontPhotoelectric) {
                            break;
                        }

                        UtilsTools.Delay(100);
                    }
                    while (true);
                }

                Output.ConveyorLowerLayerBlock1 = false;
                Output.ConveyorLowerLayerSpeedupChainAction = false;
                #endregion

                #region 下料机是否在底层 && 下料上是否有板; 下料机==》下层缓存1
                if (Input.LowerMaterialHandlingLowerPosition
                    && !Input.LowerMaterialHandlingUpperPosition
                    && !Input.ConveyorLowerLayerBlock1FrontPhotoelectric
                    && (Input.MaterialHandlingLowerBottomOuterPhotoelectric
                    || Input.MaterialHandlingLowerWorkPositionMiddlePhotoelectric
                    || Input.MaterialHandlingLowerWorkPositionInnerPhotoelectric)) {

                    Output.ConveyorLowerLayerSpeedupChainAction = true;
                    //s1：放板
                    Output.MaterialDischargeMotorFeedRun = false;
                    Output.MaterialDischargeMotorDischargeRun = true;
                    UtilsTools.Delay(3000);

                    //s2:完全流出
                    do {
                        
                        if (!Input.MaterialHandlingLowerBottomOuterPhotoelectric
                            && !Input.MaterialHandlingLowerWorkPositionMiddlePhotoelectric 
                            && !Input.MaterialHandlingLowerWorkPositionInnerPhotoelectric) {

                            Output.MaterialDischargeMotorDischargeRun = false;
                            UtilsTools.Delay(3000);
                            Output.MaterialDischargeMotorFeedRun = true;

                            Output.MaterialDischargeLiftingCylinderUpAction = true;
                            Output.MaterialDischargeLiftingCylinderDownAction = false;
                            break;
                        }

                    }
                    while (true);

                    Output.ConveyorLowerLayerSpeedupChainAction = false;
                }


                if (Input.LowerMaterialHandlingLowerPosition
                    && !Input.LowerMaterialHandlingUpperPosition
                    && !Input.MaterialHandlingLowerBottomOuterPhotoelectric
                    && !Input.MaterialHandlingLowerWorkPositionMiddlePhotoelectric
                    && !Input.MaterialHandlingLowerWorkPositionInnerPhotoelectric) {

                    Output.MaterialDischargeLiftingCylinderUpAction = true;
                    Output.MaterialDischargeLiftingCylinderDownAction = false;
                }
                #endregion

                return new ProcessResult(context.CurrentProcIndex + 1);
            } 
            catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("CoverPlateMaterialGet", "盖板激光策略、拾取")]
        [Param("RobotName", DataType.String, "FancRobot", Description = "The Name of Robot")]
        [Param("CommandCount", DataType.String, "28", Description = "The Command of Robot")]
        [Param("StartCommand", DataType.String, "201", Description = "The Command of Robot")]
        [Param("Command", DataType.String, "201", Description = "The Command of Robot")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult CoverPlateMaterialGet(IProcedureContext context) {
            try {

                var DriverName = context.CurrentProc.Param("RobotName");
                var StartCmd = ushort.Parse(context.CurrentProc.Param("StartCommand"));
                var CmdCount = ushort.Parse(context.CurrentProc.Param("CommandCount"));
                var Cmd = ushort.Parse(context.CurrentProc.Param("Command"));
                var Input = new CoverPlateIoIn();
                
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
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

                    UtilsTools.Delay(50);
                }

                //Step3:Start Move
                ret = driver.SetOutPutBit( new ParamValue("Channel", 65), new ParamValue("Value", true));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                    UtilsTools.Delay(10000);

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
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                        UtilsTools.Delay(10000);
                    }

                    UtilsTools.Delay(10);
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

                if ((++Cmd) <= (StartCmd + CmdCount -1)) {

                    context.CurrentProc.SetParam("Command", Cmd.ToString());
                    context.Message = $"盖板安放第{Cmd - StartCmd}块；";
                } else {

                    context.CurrentProc.SetParam("Command",StartCmd.ToString());
                }

                context.StationInfo.GetMateriaNgIndex = Cmd - StartCmd;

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

        [ProcessHandler("CoverPlateMaterialGetInstall", "拾取")]
        [Param("RobotName", DataType.String, "FancRobot", Description = "The Name of Robot")]
        [Param("CommandCount", DataType.String, "28", Description = "盖板数量")]
        [Param("StartCommand", DataType.String, "301", Description = "抓取盖板起始指令")]
        [Param("NGStartCommand", DataType.String, "501", Description = "The Command of Robot")]
        [Param("Command", DataType.String, "0", Description = "The Command of Robot")]
        [Param("DropCommand", DataType.String, "2", Description = "The Command of Robot")]
        [Param("InstallCommand", DataType.String, "4", Description = "The Command of Robot")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult CoverPlateMaterialGetInstall(IProcedureContext context) {
            try {

                var DriverName = context.CurrentProc.Param("RobotName");

                if (context.StationInfo.GetMateriaNgIndex > 0) {
                    context.CurrentProc.SetParam("Command", (context.StationInfo.GetMateriaNgIndex -1).ToString());
                }

                var StartCmd = ushort.Parse(context.CurrentProc.Param("StartCommand"));
                var NgStartCmd = ushort.Parse(context.CurrentProc.Param("NGStartCommand"));
                var CmdCount = ushort.Parse(context.CurrentProc.Param("CommandCount"));

                int Cmd1 = 0,Cmd2 = 0;
                if (context.StationInfo.GetMateriaNGType == 0) {

                    Cmd1 = ushort.Parse(context.CurrentProc.Param("Command")) + StartCmd;
                    Cmd2 = ushort.Parse(context.CurrentProc.Param("InstallCommand"));
                } 
                else if (context.StationInfo.GetMateriaNGType == 1) {

                    Cmd1 = ushort.Parse(context.CurrentProc.Param("Command")) + StartCmd;
                    Cmd2 = ushort.Parse(context.CurrentProc.Param("DropCommand"));
                } 
                else if (context.StationInfo.GetMateriaNGType == 2) {

                    Cmd1 = ushort.Parse(context.CurrentProc.Param("Command")) + NgStartCmd;
                    Cmd2 = ushort.Parse(context.CurrentProc.Param("DropCommand"));
                }

                context.StationInfo.MeasurePoint = ushort.Parse(context.CurrentProc.Param("Command"));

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
                var ret = driver.SetOutputUshort(new ParamValue("Channel", 3), new ParamValue("Value", Cmd1));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step2:Check Cmd
                for (int i = 0; i < 20; i++) {

                    var channel = new ParamValue("Channel", (ushort)3);
                    ret = driver.ReadInputUshort(channel);
                    if (ret.Success && (ushort.Parse(channel) == Cmd1)) {

                        break;
                    }

                    if (i == 19) {

                        context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                        return new ProcessResult(errorProcessIndex);
                    }

                    UtilsTools.Delay(50);
                }

                //Step3:Start Move
                ret = driver.SetOutPutBit(new ParamValue("Channel", 65), new ParamValue("Value", true));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                    UtilsTools.Delay(10000);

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

                        context.Message = $"机械臂{DriverName}：设置移动{Cmd1}超时一分钟！！！";
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                        UtilsTools.Delay(10000);
                    }

                    UtilsTools.Delay(10);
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

                if (context.StationInfo.GetMateriaNGType == 0 
                    || context.StationInfo.GetMateriaNGType == 1) {

                    if (Cmd1 < (StartCmd + CmdCount - 1)) {

                        context.CurrentProc.SetParam("Command", (++Cmd1).ToString());
                    } else {

                        context.StationInfo.CuttingMaterials = true;
                        context.CurrentProc.SetParam("Command", "0");
                    }
                }

                if (context.StationInfo.GetMateriaNGType == 2) {

                    if (Cmd1 < (NgStartCmd + CmdCount - 1)) {

                        context.CurrentProc.SetParam("Command", (++Cmd1).ToString());
                    } else {

                        context.StationInfo.CuttingMaterials = true;
                        context.CurrentProc.SetParam("Command", "0");
                    }
                }

                //Step1:Set Move Cmd
                ret = driver.SetOutputUshort(new ParamValue("Channel", 3), new ParamValue("Value", Cmd2));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step2:Check Cmd
                for (int i = 0; i < 20; i++) {

                    var channel = new ParamValue("Channel", (ushort)3);
                    ret = driver.ReadInputUshort(channel);
                    if (ret.Success && (ushort.Parse(channel) == Cmd2)) {

                        break;
                    }

                    if (i == 19) {

                        context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                        return new ProcessResult(errorProcessIndex);
                    }

                    UtilsTools.Delay(50);
                }

                //Step3:Start Move
                ret = driver.SetOutPutBit(new ParamValue("Channel", 65), new ParamValue("Value", true));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                    UtilsTools.Delay(10000);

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
                start = DateTime.Now;
                do {

                    ret = driver.ReadInputBit(new ParamValue("Channel", 65));
                    if (ret.Success && (bool)ret.Obj) {
                        break;
                    }

                    if ((DateTime.Now - start).TotalSeconds > 60) {

                        context.Message = $"机械臂{DriverName}：设置移动{Cmd2}超时一分钟！！！";
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                        UtilsTools.Delay(10000);
                    }

                    UtilsTools.Delay(10);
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

                if (context.StationInfo.GetMateriaNGType == 0) {

                    return new ProcessResult(context.CurrentProcIndex + 1);
                } 
                else {

                    context.StationInfo.GetMateriaNGType = 0;
                    return new ProcessResult(errorProcessIndex);
                }
                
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

        [ProcessHandler("GetCoverPlateMaterialCheckResult", "取料视觉检测")]
        [Param("RobotName", DataType.String, "FancRobot", Description = "The Name of Robot")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("QRMsgs", DataType.String, "G;1_1_2;1&G;1_1_3;1", Description = "引导命令")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult GetCoverPlateMaterialCheckResult(IProcedureContext context) {

            try {

                var visiondriver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                var Msgs = new ParamValue("Msg", $"{context.CurrentProc.Param("QRMsgs").Value}");
                var Msg = Msgs.Value.Split('&');

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                var ret = visiondriver.TcpClienSendMsg(new ParamValue("Nsg", Msg[0]));
                if (!ret.Success) {

                    ErrHandle.SendWarnMsg($"发送取料检测失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                    MessageBox.Show($"发送取料检测失败：{ret.Message},请检查处理");
                    return new ProcessResult(context.CurrentProcIndex);
                }

                UtilsTools.Delay(2000);

                var tempstr = visiondriver.TcpClientGetMsg().Message;
                if (!string.IsNullOrEmpty(tempstr)) {

                    var msgs = JsonConvert.DeserializeObject<List<string>>(tempstr);
                    for (int j = 0; j < msgs.Count; j++) {

                        if (msgs[j].Contains("OK")) {

                            visiondriver.TcpClientDelMsg(new ParamValue("Msg", msgs[j]));
                            context.StationInfo.GetMateriaNGType = 0;

                            return new ProcessResult(context.CurrentProcIndex + 1);
                        } else if (msgs[j].Contains("NG")) {

                            if (Msg.Length == 2) {

                                visiondriver.TcpClientDelMsg(new ParamValue("Msg", msgs[j]));
                                ret = visiondriver.TcpClienSendMsg(new ParamValue("Nsg", Msg[1]));
                                if (!ret.Success) {

                                    ErrHandle.SendWarnMsg($"发送取料检测失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                                    MessageBox.Show($"发送取料检测失败：{ret.Message},请检查处理");
                                    return new ProcessResult(context.CurrentProcIndex);
                                }

                                UtilsTools.Delay(3000);

                                msgs = JsonConvert.DeserializeObject<List<string>>(visiondriver.TcpClientGetMsg().Message);
                                for (int index = 0; index < msgs.Count; index++) {
                                    if (msgs[index].Contains("OK")) {

                                        visiondriver.TcpClientDelMsg(new ParamValue("Msg", msgs[index]));
                                        context.StationInfo.GetMateriaNGType = 1;

                                        return new ProcessResult(context.CurrentProcIndex + 1);
                                    } else if (msgs[index].Contains("NG")) {

                                        visiondriver.TcpClientDelMsg(new ParamValue("Msg", msgs[index]));
                                        context.StationInfo.GetMateriaNGType = 2;

                                        return new ProcessResult(context.CurrentProcIndex + 1);
                                    }
                                }
                            }

                            return new ProcessResult(errorProcessIndex);
                        }

                    }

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

        [ProcessHandler("GetCoverPlateMaterialCheckExit", "取料视觉检测")]
        [Param("RobotName", DataType.String, "FancRobot", Description = "The Name of Robot")]
        [Param("StartCommand", DataType.String, "101", Description = "抓取盖板起始指令")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("IsPass", DataType.String, "1", Description = "process Pass")]
        [Param("Msg", DataType.String, "G;1_1_7;1", Description = "引导命令")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult GetCoverPlateMaterialCheckExit(IProcedureContext context) {

            try {

                var visiondriver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                var pass = int.Parse(context.CurrentProc.Param("IsPass"));
                var DriverName = context.CurrentProc.Param("RobotName");

                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                if (failProcessIndex < 0) {
                    failProcessIndex = context.CurrentProcIndex;
                }

                if (pass == 0 || context.Result == ProcessStatus.Fail) {

                    var StartCmd = ushort.Parse(context.CurrentProc.Param("StartCommand"));
                    var driver = Driver(DriverName) as FanacRobotDriver;
                    if (driver == null) {

                        context.Message = $"机械臂{DriverName}：未配置，未找到！！！";
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                        return new ProcessResult(context.CurrentProcIndex);
                    }

                    var Cmd = StartCmd + context.StationInfo.GetMateriaNgIndex - 1;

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

                        UtilsTools.Delay(50);
                    }

                    //Step3:Start Move
                    ret = driver.SetOutPutBit(new ParamValue("Channel", 65), new ParamValue("Value", true));
                    if (!ret.Success) {

                        context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                        UtilsTools.Delay(10000);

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
                            UtilsTools.Delay(10000);
                        }

                        UtilsTools.Delay(10);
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

                    UtilsTools.Delay(100);

                    ret = driver.SetOutPutBit(new ParamValue("Channel", 66), new ParamValue("Value", false));
                    if (!ret.Success) {
                        context.Message = $"机械臂{DriverName}：重置置移动失败{ret.Message}！！！";

                        return new ProcessResult(context.CurrentProcIndex);
                    }

                    for (int i = 0; i< 3; i++) {

                        var tools = new UtilsTools();
                        ret = visiondriver.TcpClienSendMsg(context.CurrentProc.Param("Msg"));
                        if (!ret.Success) {

                            ErrHandle.SendWarnMsg(
                                $"发送取料检测失败：{ret.Message},请检查处理", 
                                context.BasicConfig.Station);
                            MessageBox.Show($"发送取料检测失败：{ret.Message},请检查处理");
                            return new ProcessResult(context.CurrentProcIndex);
                        }

                        UtilsTools.Delay(3000);

                        var tempstr = visiondriver.TcpClientGetMsg().Message;
                        if (!string.IsNullOrEmpty(tempstr)) {

                            var msgs = JsonConvert.DeserializeObject<List<string>>(tempstr);
                            for (int j = 0; j < msgs.Count; j++) {

                                if (msgs[j].Contains("OK")) {

                                    visiondriver.TcpClientCleMsg();
                                    context.Result = ProcessStatus.Pass;

                                    return new ProcessResult(context.CurrentProcIndex + 1);
                                } else if (msgs[j].Contains("NG")) {

                                    AlarmFrom Alarm = new AlarmFrom(AlarmType.Visual_Inspection_NG, context.StationInfo.Station, "视觉未检测到盖板，解锁执行下一块");
                                    Alarm.ShowDialog();
                                    visiondriver.TcpClientCleMsg();
                                    context.Result = ProcessStatus.Pass;

                                    return new ProcessResult(failProcessIndex);
                                }
                            }
                        }

                        tools.SetAlarm(false, false, true, true);
                        ErrHandle.SendWarnMsg($"未收到检测盖板有无的视觉检测结果,请检查处理", context.BasicConfig.Station);
                        MessageBox.Show("未收到检测盖板有无的视觉检测结果，联系设备处理一下，谢谢。");
                        tools.SetAlarm(true, false, false, false);
                    }

                    return new ProcessResult(context.CurrentProcIndex);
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

        [ProcessHandler("CoverPlateLowerReslease", "盖板站下层放行")]
        [Param("ExposureTime", DataType.String, "10000")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult CoverPlateLowerReslease(IProcedureContext context) {
            try {

             
                return new ProcessResult(context.CurrentProcIndex + 1);

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("CoverPlateUploadSelf", "盖板站上传设备及时信息")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult CoverPlateUploadSelf(IProcedureContext context) {
            try {

                var Input = new CoverPlateIoIn();
                var evtdriver = new EvtDriver();

                EquipMentInstantInfo equipMentInstantInfo = new EquipMentInstantInfo();
                List<EquipMentInstantInfo> equipMentInstantInfos = new List<EquipMentInstantInfo>();
                EquipmentInfo equipmentInfo = new EquipmentInfo();
                UserInfo userInfo = new UserInfo();
                ProduceInfo produceInfo = new ProduceInfo();

                equipmentInfo.WorkstatioName = context.BasicConfig.Station;
                equipmentInfo.DemandStatus1 = Convert.ToInt32(!Input.UpperLayerCacheFrontPhotoelectric);
                equipmentInfo.DemandStatus2 = Convert.ToInt32(!Input.LowerLayerBlockFrontPhotoelectric);

                userInfo.Account = context.StationInfo.Worker;
                equipMentInstantInfo.equipmentInfo = equipmentInfo;
                equipMentInstantInfo.UpdateTime = DateTime.Now;
                equipMentInstantInfo.produceInfo = produceInfo;
                equipMentInstantInfo.userInfo = userInfo;
                equipMentInstantInfos.Add(equipMentInstantInfo);

                evtdriver.SyncEquipMeInstantInfo(
                    new ParamValue("einfo", JsonConvert.SerializeObject(equipMentInstantInfos))
                    );
                UtilsTools.Delay(100);

                return new ProcessResult(context.CurrentProcIndex + 1);

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }
    
    }
}
