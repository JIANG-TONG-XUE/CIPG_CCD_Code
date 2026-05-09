using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.IOModle {
    
    public class CoverPlateIoIn : IoManager {

        [Description("急停按钮")]
        public bool EmcStopButton {
            get => GetInputStat(nameof(EmcStopButton));
        }

        [Description("安全门")]
        public bool SercureDoor {
            get => GetInputStat(nameof(SercureDoor));
        }

        [Description("开始按钮")]
        public bool StartButton {
            get => GetInputStat(nameof(StartButton));
        }

        [Description("停止按钮")]
        public bool StopButton {
            get => GetInputStat(nameof(StopButton));
        }

        [Description("复位按钮")]
        public bool ResetButton {
            get => GetInputStat(nameof(ResetButton));
        }

        [Description("手动按钮")]
        public bool ManualButton {
            get => GetInputStat(nameof(ManualButton));
        }

        [Description("自动按钮")]
        public bool AutoButton {
            get => GetInputStat(nameof(AutoButton));
        }

        [Description("气压表检测")]
        public bool AirPressureDetection {
            get => GetInputStat(nameof(AirPressureDetection));
        }

        [Description("前门锁吸合状态")]
        public bool FrontDoorLockEngaged {
            get => GetInputStat(nameof(FrontDoorLockEngaged));
        }

        [Description("后门锁吸合状态")]
        public bool RearDoorLockEngaged {
            get => GetInputStat(nameof(RearDoorLockEngaged));
        }

        [Description("上游上层请求进料")]
        public bool UpperLayerFeedingRequested {
            get => GetInputStat(nameof(UpperLayerFeedingRequested));
        }

        [Description("下游上层允许出料")]
        public bool UpperLayerDischargeAllowed {
            get => GetInputStat(nameof(UpperLayerDischargeAllowed));
        }

        [Description("下游上层出料完成")]
        public bool UpperLayerDischargeCompleted {
            get => GetInputStat(nameof(UpperLayerDischargeCompleted));
        }

        [Description("下游下层请求进料")]
        public bool LowerLayerFeedingRequested {
            get => GetInputStat(nameof(LowerLayerFeedingRequested));
        }

        [Description("上游下层允许出料")]
        public bool LowerLayerDischargeAllowed {
            get => GetInputStat(nameof(LowerLayerDischargeAllowed));
        }

        [Description("上游下层出料完成")]
        public bool LowerLayerDischargeCompleted {
            get => GetInputStat(nameof(LowerLayerDischargeCompleted));
        }

        [Description("上层缓存位前光电")]
        public bool UpperLayerCacheFrontPhotoelectric {
            get => GetInputStat(nameof(UpperLayerCacheFrontPhotoelectric));
        }

        [Description("上层缓存位后光电")]
        public bool UpperLayerCacheRearPhotoelectric {
            get => GetInputStat(nameof(UpperLayerCacheRearPhotoelectric));
        }

        [Description("上层工作位前光电1")]
        public bool UpperLayerWorkPositionFrontPhotoelectric1 {
            get => GetInputStat(nameof(UpperLayerWorkPositionFrontPhotoelectric1));
        }

        [Description("上层工作位后光电")]
        public bool UpperLayerWorkPositionRearPhotoelectric {
            get => GetInputStat(nameof(UpperLayerWorkPositionRearPhotoelectric));
        }

        [Description("上层工作位对射光电1")]
        public bool UpperLayerWorkPositionOppositePhotoelectric1 {
            get => GetInputStat(nameof(UpperLayerWorkPositionOppositePhotoelectric1));
        }

        [Description("工作位顶升初始位")]
        public bool WorkPositionLiftingInitialPosition {
            get => GetInputStat(nameof(WorkPositionLiftingInitialPosition));
        }

        [Description("工作位顶升工作位")]
        public bool WorkPositionLiftingWorkingPosition {
            get => GetInputStat(nameof(WorkPositionLiftingWorkingPosition));
        }

        [Description("工作位顶升防顶偏1")]
        public bool WorkPositionLiftingAntiTopDeviation1 {
            get => GetInputStat(nameof(WorkPositionLiftingAntiTopDeviation1));
        }

        [Description("工作位顶升防顶偏2")]
        public bool WorkPositionLiftingAntiTopDeviation2 {
            get => GetInputStat(nameof(WorkPositionLiftingAntiTopDeviation2));
        }

        [Description("下层阻挡前光电")]
        public bool LowerLayerBlockFrontPhotoelectric {
            get => GetInputStat(nameof(LowerLayerBlockFrontPhotoelectric));
        }

        [Description("下层阻挡后光电")]
        public bool LowerLayerBlockRearPhotoelectric {
            get => GetInputStat(nameof(LowerLayerBlockRearPhotoelectric));
        }

        [Description("线体上层缓存位前光电")]
        public bool ConveyorUpperLayerCacheFrontPhotoelectric {
            get => GetInputStat(nameof(ConveyorUpperLayerCacheFrontPhotoelectric));
        }

        [Description("线体上层缓存位后光电")]
        public bool ConveyorUpperLayerCacheRearPhotoelectric {
            get => GetInputStat(nameof(ConveyorUpperLayerCacheRearPhotoelectric));
        }

        [Description("线体上层工作位前光电")]
        public bool ConveyorUpperLayerWorkPositionFrontPhotoelectric {
            get => GetInputStat(nameof(ConveyorUpperLayerWorkPositionFrontPhotoelectric));
        }

        [Description("线体上层工作位后光电")]
        public bool ConveyorUpperLayerWorkPositionRearPhotoelectric {
            get => GetInputStat(nameof(ConveyorUpperLayerWorkPositionRearPhotoelectric));
        }

        [Description("线体上层缓存位对射光电")]
        public bool ConveyorUpperLayerCacheOppositePhotoelectric {
            get => GetInputStat(nameof(ConveyorUpperLayerCacheOppositePhotoelectric));
        }

        [Description("线体上层工作位载板检测接近")]
        public bool ConveyorUpperLayerWorkPositionBoardDetectionApproach {
            get => GetInputStat(nameof(ConveyorUpperLayerWorkPositionBoardDetectionApproach));
        }

        [Description("线体上层工作位顶升初始位")]
        public bool ConveyorUpperLayerWorkPositionLiftingInitialPosition {
            get => GetInputStat(nameof(ConveyorUpperLayerWorkPositionLiftingInitialPosition));
        }

        [Description("线体上层工作位顶升工作位")]
        public bool ConveyorUpperLayerWorkPositionLiftingWorkingPosition {
            get => GetInputStat(nameof(ConveyorUpperLayerWorkPositionLiftingWorkingPosition));
        }

        [Description("线体上层工作位顶升防顶偏1")]
        public bool ConveyorUpperLayerWorkPositionLiftingAntiTopDeviation1 {
            get => GetInputStat(nameof(ConveyorUpperLayerWorkPositionLiftingAntiTopDeviation1));
        }

        [Description("线体上层工作位顶升防顶偏2")]
        public bool ConveyorUpperLayerWorkPositionLiftingAntiTopDeviation2 {
            get => GetInputStat(nameof(ConveyorUpperLayerWorkPositionLiftingAntiTopDeviation2));
        }

        [Description("线体下层阻挡1前光电")]
        public bool ConveyorLowerLayerBlock1FrontPhotoelectric {
            get => GetInputStat(nameof(ConveyorLowerLayerBlock1FrontPhotoelectric));
        }

        [Description("线体下层阻挡1后光电")]
        public bool ConveyorLowerLayerBlock1RearPhotoelectric {
            get => GetInputStat(nameof(ConveyorLowerLayerBlock1RearPhotoelectric));
        }

        [Description("线体下层阻挡2前光电")]
        public bool ConveyorLowerLayerBlock2FrontPhotoelectric {
            get => GetInputStat(nameof(ConveyorLowerLayerBlock2FrontPhotoelectric));
        }

        [Description("线体下层阻挡2后光电")]
        public bool ConveyorLowerLayerBlock2RearPhotoelectric {
            get => GetInputStat(nameof(ConveyorLowerLayerBlock2RearPhotoelectric));
        }

        [Description("上料升降机工作位外侧光电")]
        public bool MaterialHandlingUpperWorkPositionOuterPhotoelectric {
            get => GetInputStat(nameof(MaterialHandlingUpperWorkPositionOuterPhotoelectric));
        }

        [Description("上料升降机工作位中部光电")]
        public bool MaterialHandlingUpperWorkPositionMiddlePhotoelectric {
            get => GetInputStat(nameof(MaterialHandlingUpperWorkPositionMiddlePhotoelectric));
        }

        [Description("上料升降机工作位内侧光电")]
        public bool MaterialHandlingUpperWorkPositionInnerPhotoelectric {
            get => GetInputStat(nameof(MaterialHandlingUpperWorkPositionInnerPhotoelectric));
        }

        [Description("上料升降机底部外侧光电")]
        public bool MaterialHandlingUpperBottomOuterPhotoelectric {
            get => GetInputStat(nameof(MaterialHandlingUpperBottomOuterPhotoelectric));
        }

        [Description("上料升降机进料确定按钮1")]
        public bool MaterialHandlingUpperFeedingConfirmationButton1 {
            get => GetInputStat(nameof(MaterialHandlingUpperFeedingConfirmationButton1));
        }

        [Description("上料升降机进料确定按钮2")]
        public bool MaterialHandlingUpperFeedingConfirmationButton2 {
            get => GetInputStat(nameof(MaterialHandlingUpperFeedingConfirmationButton2));
        }

        [Description("下料升降机工作位外侧光电")]
        public bool MaterialHandlingLowerWorkPositionOuterPhotoelectric {
            get => GetInputStat(nameof(MaterialHandlingLowerWorkPositionOuterPhotoelectric));
        }

        [Description("下料升降机工作位中部光电")]
        public bool MaterialHandlingLowerWorkPositionMiddlePhotoelectric {
            get => GetInputStat(nameof(MaterialHandlingLowerWorkPositionMiddlePhotoelectric));
        }

        [Description("下料升降机工作位内侧光电")]
        public bool MaterialHandlingLowerWorkPositionInnerPhotoelectric {
            get => GetInputStat(nameof(MaterialHandlingLowerWorkPositionInnerPhotoelectric));
        }

        [Description("下料升降机底部外侧光电")]
        public bool MaterialHandlingLowerBottomOuterPhotoelectric {
            get => GetInputStat(nameof(MaterialHandlingLowerBottomOuterPhotoelectric));
        }


        [Description("下料升降机下降到位")]
        public bool LowerMaterialHandlingLowerPosition {
            get => GetInputStat(nameof(LowerMaterialHandlingLowerPosition));
        }

        [Description("下料升降机上升到位")]
        public bool LowerMaterialHandlingUpperPosition {
            get => GetInputStat(nameof(LowerMaterialHandlingUpperPosition));
        }

        [Description("上料升降机下降到位")]
        public bool UpperMaterialHandlingLowerPosition {
            get => GetInputStat(nameof(UpperMaterialHandlingLowerPosition));
        }

        [Description("上料升降机上升到位")]
        public bool UpperMaterialHandlingUpperPosition {
            get => GetInputStat(nameof(UpperMaterialHandlingUpperPosition));
        }

        [Description("NG线对射光电1")]
        public bool NGLinePhotoelectric1 {
            get => GetInputStat(nameof(NGLinePhotoelectric1));
        }

        [Description("NG线对射光电2")]
        public bool NGLinePhotoelectric2 {
            get => GetInputStat(nameof(NGLinePhotoelectric2));
        }

        [Description("NG线对射光电3")]
        public bool NGLinePhotoelectric3 {
            get => GetInputStat(nameof(NGLinePhotoelectric3));
        }

        [Description("快换台快换支架1接近1")]
        public bool QuickChangeBracket1ProximitySensor1 {
            get => GetInputStat(nameof(QuickChangeBracket1ProximitySensor1));
        }

        [Description("快换台快换支架1接近2")]
        public bool QuickChangeBracket1ProximitySensor2 {
            get => GetInputStat(nameof(QuickChangeBracket1ProximitySensor2));
        }

        [Description("快换台快换支架2接近1")]
        public bool QuickChangeBracket2ProximitySensor1 {
            get => GetInputStat(nameof(QuickChangeBracket2ProximitySensor1));
        }

        [Description("快换台快换支架2接近2")]
        public bool QuickChangeBracket2ProximitySensor2 {
            get => GetInputStat(nameof(QuickChangeBracket2ProximitySensor2));
        }

        [Description("防护栏手动按钮")]
        public bool SafetyBarrierManualButton {
            get => GetInputStat(nameof(SafetyBarrierManualButton));
        }

        [Description("防护栏自动按钮")]
        public bool SafetyBarrierAutoButton {
            get => GetInputStat(nameof(SafetyBarrierAutoButton));
        }

        [Description("防护栏门锁吸合状态")]
        public bool SafetyBarrierDoorLockEngaged {
            get => GetInputStat(nameof(SafetyBarrierDoorLockEngaged));
        }
    }
    public class CoverPlateIoOut : IoManager {

        public CoverPlateIoOut() {

            //添加互锁
            if ( !IoManager.IOMuex.ContainsKey(nameof(MaterialFeedingMotorFeedRun))) {
                IoManager.IOMuex.Add(
                    nameof(MaterialFeedingMotorFeedRun),
                    nameof(MaterialFeedingMotorDischargeRun));
            }

            if (!IoManager.IOMuex.ContainsKey(nameof(MaterialFeedingMotorDischargeRun))) {
                IoManager.IOMuex.Add(
                    nameof(MaterialFeedingMotorDischargeRun),
                    nameof(MaterialFeedingMotorFeedRun));
            }

            if (!IoManager.IOMuex.ContainsKey(nameof(MaterialDischargeMotorFeedRun))) {
                IoManager.IOMuex.Add(
                    nameof(MaterialDischargeMotorFeedRun),
                    nameof(MaterialDischargeMotorDischargeRun));
            }

            if (!IoManager.IOMuex.ContainsKey(nameof(MaterialDischargeMotorDischargeRun))) {
                IoManager.IOMuex.Add(
                    nameof(MaterialDischargeMotorDischargeRun),
                    nameof(MaterialDischargeMotorFeedRun));
            }
        }

        [Description("灯塔蜂鸣器")]
        public bool TowerBuzzer {
            set => SetOutput(nameof(TowerBuzzer), value);
            get => GetOutStat(nameof(TowerBuzzer));
        }

        [Description("灯塔灯红")]
        public bool TowerRed {
            set => SetOutput(nameof(TowerRed), value);
            get => GetOutStat(nameof(TowerRed));
        }

        [Description("灯塔灯黄")]
        public bool TowerYellow {
            set => SetOutput(nameof(TowerYellow), value);
            get => GetOutStat(nameof(TowerYellow));
        }

        [Description("灯塔灯绿")]
        public bool TowerGreen {
            set => SetOutput(nameof(TowerGreen), value);
            get => GetOutStat(nameof(TowerGreen));
        }

        [Description("开始按钮灯")]
        public bool StartButtonLight {
            set => SetOutput(nameof(StartButtonLight), value);
            get => GetOutStat(nameof(StartButtonLight));
        }

        [Description("停止按钮灯")]
        public bool StopButtonLight {
            set => SetOutput(nameof(StopButtonLight), value);
            get => GetOutStat(nameof(StopButtonLight));
        }

        [Description("复位按钮灯")]
        public bool ResetButtonLight {
            set => SetOutput(nameof(ResetButtonLight), value);
            get => GetOutStat(nameof(ResetButtonLight));
        }

        [Description("上电指示灯")]
        public bool PowerOnIndicatorLight {
            set => SetOutput(nameof(PowerOnIndicatorLight), value);
            get => GetOutStat(nameof(PowerOnIndicatorLight));
        }

        [Description("前门锁吸合动作")]
        public bool FrontDoorLockEngagementAction {
            set => SetOutput(nameof(FrontDoorLockEngagementAction), value);
            get => GetOutStat(nameof(FrontDoorLockEngagementAction));
        }

        [Description("后门锁吸合动作")]
        public bool RearDoorLockEngagementAction {
            set => SetOutput(nameof(RearDoorLockEngagementAction), value);
            get => GetOutStat(nameof(RearDoorLockEngagementAction));
        }

        [Description("上游上层允许进料")]
        public bool UpstreamUpperLayerAllowFeeding {
            set => SetOutput(nameof(UpstreamUpperLayerAllowFeeding), value);
            get => GetOutStat(nameof(UpstreamUpperLayerAllowFeeding));
        }

        [Description("上游上层进料完成")]
        public bool UpstreamUpperLayerFeedingComplete {
            set => SetOutput(nameof(UpstreamUpperLayerFeedingComplete), value);
            get => GetOutStat(nameof(UpstreamUpperLayerFeedingComplete));
        }

        [Description("下游上层请求放料")]
        public bool DownstreamUpperLayerRequestDischarging {
            set => SetOutput(nameof(DownstreamUpperLayerRequestDischarging), value);
            get => GetOutStat(nameof(DownstreamUpperLayerRequestDischarging));
        }

        [Description("下游下层允许进料")]
        public bool DownstreamLowerLayerAllowFeeding {
            set => SetOutput(nameof(DownstreamLowerLayerAllowFeeding), value);
            get => GetOutStat(nameof(DownstreamLowerLayerAllowFeeding));
        }

        [Description("下游下层进料完成")]
        public bool DownstreamLowerLayerFeedingComplete {
            set => SetOutput(nameof(DownstreamLowerLayerFeedingComplete), value);
            get => GetOutStat(nameof(DownstreamLowerLayerFeedingComplete));
        }

        [Description("上游下层请求出料")]
        public bool UpstreamLowerLayerRequestDischarging {
            set => SetOutput(nameof(UpstreamLowerLayerRequestDischarging), value);
            get => GetOutStat(nameof(UpstreamLowerLayerRequestDischarging));
        }

        [Description("上层工作位阻挡动作")]
        public bool UpperLayerWorkPositionBlockAction {
            set => SetOutput(nameof(UpperLayerWorkPositionBlockAction), value);
            get => GetOutStat(nameof(UpperLayerWorkPositionBlockAction));
        }

        [Description("上层缓存位阻挡动作")]
        public bool UpperLayerBufferPositionBlockAction {
            set => SetOutput(nameof(UpperLayerBufferPositionBlockAction), value);
            get => GetOutStat(nameof(UpperLayerBufferPositionBlockAction));
        }

        [Description("上层工作位顶升升动作")]
        public bool UpperLayerWorkPositionLiftUpAction {
            set => SetOutput(nameof(UpperLayerWorkPositionLiftUpAction), value);
            get => GetOutStat(nameof(UpperLayerWorkPositionLiftUpAction));
        }

        [Description("上层工作位顶升降动作")]
        public bool UpperLayerWorkPositionLiftUpDownAction {
            set => SetOutput(nameof(UpperLayerWorkPositionLiftUpDownAction), value);
            get => GetOutStat(nameof(UpperLayerWorkPositionLiftUpDownAction));
        }

        [Description("上层倍速链动作")]
        public bool UpperLayerSpeedupChainAction {
            set => SetOutput(nameof(UpperLayerSpeedupChainAction), value);
            get => GetOutStat(nameof(UpperLayerSpeedupChainAction));
        }

        [Description("下层阻挡动作")]
        public bool LowerLayerBlockAction {
            set => SetOutput(nameof(LowerLayerBlockAction), value);
            get => GetOutStat(nameof(LowerLayerBlockAction));
        }

        [Description("下层倍速链动作")]
        public bool LowerLayerSpeedupChainAction {
            set => SetOutput(nameof(LowerLayerSpeedupChainAction), value);
            get => GetOutStat(nameof(LowerLayerSpeedupChainAction));
        }

        [Description("线体上层缓存位阻挡")]
        public bool ConveyorUpperLayerBufferBlock {
            set => SetOutput(nameof(ConveyorUpperLayerBufferBlock), value);
            get => GetOutStat(nameof(ConveyorUpperLayerBufferBlock));
        }

        [Description("线体上层工作位阻挡")]
        public bool ConveyorUpperLayerWorkPositionBlock {
            set => SetOutput(nameof(ConveyorUpperLayerWorkPositionBlock), value);
            get => GetOutStat(nameof(ConveyorUpperLayerWorkPositionBlock));
        }

        [Description("线体上层工作位顶升升动作")]
        public bool ConveyorUpperLayerWorkPositionLiftUpAction {
            set => SetOutput(nameof(ConveyorUpperLayerWorkPositionLiftUpAction), value);
            get => GetOutStat(nameof(ConveyorUpperLayerWorkPositionLiftUpAction));
        }

        [Description("线体上层工作位顶升降动作")]
        public bool ConveyorUpperLayerWorkPositionLiftUpDownAction {
            set => SetOutput(nameof(ConveyorUpperLayerWorkPositionLiftUpDownAction), value);
            get => GetOutStat(nameof(ConveyorUpperLayerWorkPositionLiftUpDownAction));
        }

        [Description("线体上层倍速链动作")]
        public bool ConveyorUpperLayerSpeedupChainAction {
            set => SetOutput(nameof(ConveyorUpperLayerSpeedupChainAction), value);
            get => GetOutStat(nameof(ConveyorUpperLayerSpeedupChainAction));
        }

        [Description("线体下层阻挡1")]
        public bool ConveyorLowerLayerBlock1 {
            set => SetOutput(nameof(ConveyorLowerLayerBlock1), value);
            get => GetOutStat(nameof(ConveyorLowerLayerBlock1));
        }

        [Description("线体下层阻挡2")]
        public bool ConveyorLowerLayerBlock2 {
            set => SetOutput(nameof(ConveyorLowerLayerBlock2), value);
            get => GetOutStat(nameof(ConveyorLowerLayerBlock2));
        }

        [Description("线体下层倍速链动作")]
        public bool ConveyorLowerLayerSpeedupChainAction {
            set => SetOutput(nameof(ConveyorLowerLayerSpeedupChainAction), value);
            get => GetOutStat(nameof(ConveyorLowerLayerSpeedupChainAction));
        }

        [Description("上料升降机顶升气缸升动作")]
        public bool MaterialFeedingLiftingCylinderUpAction {
            set => SetOutput(nameof(MaterialFeedingLiftingCylinderUpAction), value);
            get => GetOutStat(nameof(MaterialFeedingLiftingCylinderUpAction));
        }

        [Description("上料升降机顶升气缸降动作")]
        public bool MaterialFeedingLiftingCylinderDownAction {
            set => SetOutput(nameof(MaterialFeedingLiftingCylinderDownAction), value);
            get => GetOutStat(nameof(MaterialFeedingLiftingCylinderDownAction));
        }

        [Description("上料升降机电机进料运行")]
        public bool MaterialFeedingMotorFeedRun {

            set {

                if (value) {
                    MaterialFeedingMotorDischargeRun = false;
                }

                if (value)
                {
                    //后台延时20s后置True
                    Task.Run(()=> {

                        Task.Delay(10000).Wait();
                        SetOutput(nameof(MaterialFeedingMotorFeedRun), value);
                    });
                }
                else {

                    SetOutput(nameof(MaterialFeedingMotorFeedRun), value);
                }
            }
            get => GetOutStat(nameof(MaterialFeedingMotorFeedRun));
        }

        [Description("上料升降机电机出料运行")]
        public bool MaterialFeedingMotorDischargeRun {
            
            set {

                if (value) {
                    MaterialFeedingMotorFeedRun = false;
                }

                if (value)
                {
                    //后台延时20s后置True
                    Task.Run(() =>
                    {

                        Task.Delay(10000).Wait();
                        SetOutput(nameof(MaterialFeedingMotorDischargeRun), value);
                    });
                }
                else {
                    SetOutput(nameof(MaterialFeedingMotorDischargeRun), value);
                }
               
            }

            get => GetOutStat(nameof(MaterialFeedingMotorDischargeRun));
        }

        [Description("上料升降机进料确定按钮1灯")]
        public bool MaterialFeedingFeedConfirmButton1Light {
            set => SetOutput(nameof(MaterialFeedingFeedConfirmButton1Light), value);
            get => GetOutStat(nameof(MaterialFeedingFeedConfirmButton1Light));
        }

        [Description("上料升降机进料确定按钮2灯")]
        public bool MaterialFeedingFeedConfirmButton2Light {
            set => SetOutput(nameof(MaterialFeedingFeedConfirmButton2Light), value);
            get => GetOutStat(nameof(MaterialFeedingFeedConfirmButton2Light));
        }

        [Description("下料升降机顶升气缸升动作")]
        public bool MaterialDischargeLiftingCylinderUpAction {
            set => SetOutput(nameof(MaterialDischargeLiftingCylinderUpAction), value);
            get => GetOutStat(nameof(MaterialDischargeLiftingCylinderUpAction));
        }

        [Description("下料升降机顶升气缸降动作")]
        public bool MaterialDischargeLiftingCylinderDownAction {
            set => SetOutput(nameof(MaterialDischargeLiftingCylinderDownAction), value);
            get => GetOutStat(nameof(MaterialDischargeLiftingCylinderDownAction));
        }

        [Description("下料升降机电机进料运行")]
        public bool MaterialDischargeMotorFeedRun {
            set {

                if (value) {
                    //出料关闭
                    MaterialDischargeMotorDischargeRun = false;
                }
                
                if (value)
                {
                    //后台延时20s后置True
                    Task.Run(() =>
                    {

                        Task.Delay(10000).Wait();
                        SetOutput(nameof(MaterialDischargeMotorFeedRun), value);
                    });
                }
                else {
                    SetOutput(nameof(MaterialDischargeMotorFeedRun), value);
                }
            }
            get => GetOutStat(nameof(MaterialDischargeMotorFeedRun));
        }

        [Description("下料升降机电机出料运行")]
        public bool MaterialDischargeMotorDischargeRun {
            set {

                
                if (value) {
                    //进料关闭
                    MaterialDischargeMotorFeedRun = false;
                }

                if (value)
                {
                    //后台延时20s后置True
                    Task.Run(() =>
                    {

                        Task.Delay(10000).Wait();
                        SetOutput(nameof(MaterialDischargeMotorDischargeRun), value);
                    });
                }
                else {
                    SetOutput(nameof(MaterialDischargeMotorDischargeRun), value);
                }
            }

            get => GetOutStat(nameof(MaterialDischargeMotorDischargeRun));
        }

        [Description("NG线电机动作")]
        public bool NGLineMotorAction {
            set => SetOutput(nameof(NGLineMotorAction), value);
            get => GetOutStat(nameof(NGLineMotorAction));
        }

        [Description("防护栏信号灯红")]
        public bool SafetyBarrierSignalRed {
            set => SetOutput(nameof(SafetyBarrierSignalRed), value);
            get => GetOutStat(nameof(SafetyBarrierSignalRed));
        }

        [Description("防护栏信号灯黄")]
        public bool SafetyBarrierSignalYellow {
            set => SetOutput(nameof(SafetyBarrierSignalYellow), value);
            get => GetOutStat(nameof(SafetyBarrierSignalYellow));
        }

        [Description("防护栏信号灯绿")]
        public bool SafetyBarrierSignalGreen {
            set => SetOutput(nameof(SafetyBarrierSignalGreen), value);
            get => GetOutStat(nameof(SafetyBarrierSignalGreen));
        }

        [Description("防护栏门锁吸合动作")]
        public bool SafetyBarrierDoorLockEngageAction {
            set => SetOutput(nameof(SafetyBarrierDoorLockEngageAction), value);
            get => GetOutStat(nameof(SafetyBarrierDoorLockEngageAction));
        }
    }
}
