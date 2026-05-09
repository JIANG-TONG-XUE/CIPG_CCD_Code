using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.IOModle {
    public class EMIMBIoIn : IoManager {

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
        public bool PressureGaugeDetection {
            get => GetInputStat(nameof(PressureGaugeDetection));
        }

        [Description("前门锁吸合状态")]
        public bool FrontDoorLockEngageStatus {
            get => GetInputStat(nameof(FrontDoorLockEngageStatus));
        }

        [Description("后门锁吸合状态")]
        public bool RearDoorLockEngageStatus {
            get => GetInputStat(nameof(RearDoorLockEngageStatus));
        }

        [Description("上游上层请求进料")]
        public bool UpperLayerRequestFeedInUpstream {
            get => GetInputStat(nameof(UpperLayerRequestFeedInUpstream));
        }

        [Description("下游上层允许出料")]
        public bool UpperLayerAllowUnloadInDownstream {
            get => GetInputStat(nameof(UpperLayerAllowUnloadInDownstream));
        }

        [Description("下游上层出料完成")]
        public bool UpperLayerUnloadCompleteInDownstream {
            get => GetInputStat(nameof(UpperLayerUnloadCompleteInDownstream));
        }

        [Description("下游下层请求进料")]
        public bool LowerLayerRequestFeedInDownstream {
            get => GetInputStat(nameof(LowerLayerRequestFeedInDownstream));
        }

        [Description("上游下层允许出料")]
        public bool LowerLayerAllowUnloadInUpstream {
            get => GetInputStat(nameof(LowerLayerAllowUnloadInUpstream));
        }

        [Description("上游下层出料完成")]
        public bool LowerLayerUnloadCompleteInUpstream {
            get => GetInputStat(nameof(LowerLayerUnloadCompleteInUpstream));
        }

        [Description("上层缓存位前光电")]
        public bool UpperLayerCachePositionFrontPhotoelectric {
            get => GetInputStat(nameof(UpperLayerCachePositionFrontPhotoelectric));
        }

        [Description("上层缓存位后光电")]
        public bool UpperLayerCachePositionRearPhotoelectric {
            get => GetInputStat(nameof(UpperLayerCachePositionRearPhotoelectric));
        }

        [Description("上层工作位前光电")]
        public bool UpperLayerWorkPositionFrontPhotoelectric {
            get => GetInputStat(nameof(UpperLayerWorkPositionFrontPhotoelectric));
        }

        [Description("上层工作位后光电")]
        public bool UpperLayerWorkPositionRearPhotoelectric {
            get => GetInputStat(nameof(UpperLayerWorkPositionRearPhotoelectric));
        }

        [Description("上层工作位对射光电1")]
        public bool UpperLayerWorkPositionInterlockPhotoelectric1 {
            get => GetInputStat(nameof(UpperLayerWorkPositionInterlockPhotoelectric1));
        }

        [Description("工作位顶升初始位")]
        public bool WorkPositionLiftInitialPosition {
            get => GetInputStat(nameof(WorkPositionLiftInitialPosition));
        }

        [Description("工作位顶升工作位")]
        public bool WorkPositionLiftWorkPosition {
            get => GetInputStat(nameof(WorkPositionLiftWorkPosition));
        }

        [Description("工作位顶升防顶偏1")]
        public bool WorkPositionLiftAntiTopOffset1 {
            get => GetInputStat(nameof(WorkPositionLiftAntiTopOffset1));
        }

        [Description("工作位顶升防顶偏2")]
        public bool WorkPositionLiftAntiTopOffset2 {
            get => GetInputStat(nameof(WorkPositionLiftAntiTopOffset2));
        }

        [Description("下层阻挡前光电")]
        public bool LowerLayerBlockFrontPhotoelectric {
            get => GetInputStat(nameof(LowerLayerBlockFrontPhotoelectric));
        }

        [Description("下层阻挡后光电")]
        public bool LowerLayerBlockRearPhotoelectric {
            get => GetInputStat(nameof(LowerLayerBlockRearPhotoelectric));
        }

        [Description("NG皮带线对射光电1")]
        public bool NGConveyorLineInterlockPhotoelectric1 {
            get => GetInputStat(nameof(NGConveyorLineInterlockPhotoelectric1));
        }

        [Description("NG皮带线对射光电2")]
        public bool NGConveyorLineInterlockPhotoelectric2 {
            get => GetInputStat(nameof(NGConveyorLineInterlockPhotoelectric2));
        }

        [Description("NG皮带线对射光电3")]
        public bool NGConveyorLineInterlockPhotoelectric3 {
            get => GetInputStat(nameof(NGConveyorLineInterlockPhotoelectric3));
        }

        [Description("左侧上层出处请求机器人取料")]
        public bool LeftUpperExitRequestRobotPick {
            get => GetInputStat(nameof(LeftUpperExitRequestRobotPick));
        }

        [Description("左侧工料机运行正常")]
        public bool LeftMaterialMachineRunningNormal {
            get => GetInputStat(nameof(LeftMaterialMachineRunningNormal));
        }

        [Description("右侧上层出处请求机器人取料")]
        public bool RightUpperExitRequestRobotPick {
            get => GetInputStat(nameof(RightUpperExitRequestRobotPick));
        }

        [Description("右侧工料机运行正常")]
        public bool RightMaterialMachineRunningNormal {
            get => GetInputStat(nameof(RightMaterialMachineRunningNormal));
        }

        [Description("离开缓存光电")]
        public bool LeaveCatchSenior
        {
            get => GetInputStat(nameof(LeaveCatchSenior));
        }
    }
    public class EMIMBIoOut : IoManager {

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
        public bool FrontDoorLockEngageAction {
            set => SetOutput(nameof(FrontDoorLockEngageAction), value);
            get => GetOutStat(nameof(FrontDoorLockEngageAction));
        }

        [Description("后门锁吸合动作")]
        public bool RearDoorLockEngageAction {
            set => SetOutput(nameof(RearDoorLockEngageAction), value);
            get => GetOutStat(nameof(RearDoorLockEngageAction));
        }

        [Description("上游上层允许进料")]
        public bool UpperLayerAllowFeedInUpstream {
            set => SetOutput(nameof(UpperLayerAllowFeedInUpstream), value);
            get => GetOutStat(nameof(UpperLayerAllowFeedInUpstream));
        }

        [Description("上游上层进料完成")]
        public bool UpperLayerFeedCompleteInUpstream {
            set => SetOutput(nameof(UpperLayerFeedCompleteInUpstream), value);
            get => GetOutStat(nameof(UpperLayerFeedCompleteInUpstream));
        }

        [Description("下游上层请求放料")]
        public bool LowerLayerRequestUnloadInDownstream {
            set => SetOutput(nameof(LowerLayerRequestUnloadInDownstream), value);
            get => GetOutStat(nameof(LowerLayerRequestUnloadInDownstream));
        }

        [Description("下游下层允许进料")]
        public bool LowerLayerAllowFeedInDownstream {
            set => SetOutput(nameof(LowerLayerAllowFeedInDownstream), value);
            get => GetOutStat(nameof(LowerLayerAllowFeedInDownstream));
        }

        [Description("下游下层进料完成")]
        public bool LowerLayerFeedCompleteInDownstream {
            set => SetOutput(nameof(LowerLayerFeedCompleteInDownstream), value);
            get => GetOutStat(nameof(LowerLayerFeedCompleteInDownstream));
        }

        [Description("上游下层请求出料")]
        public bool UpperLayerRequestUnloadInDownstream {
            set => SetOutput(nameof(UpperLayerRequestUnloadInDownstream), value);
            get => GetOutStat(nameof(UpperLayerRequestUnloadInDownstream));
        }

        [Description("上层工作位阻挡动作")]
        public bool UpperLayerWorkPositionBlockAction {
            set => SetOutput(nameof(UpperLayerWorkPositionBlockAction), value);
            get => GetOutStat(nameof(UpperLayerWorkPositionBlockAction));
        }

        [Description("上层缓存位阻挡动作")]
        public bool UpperLayerCachePositionBlockAction {
            set => SetOutput(nameof(UpperLayerCachePositionBlockAction), value);
            get => GetOutStat(nameof(UpperLayerCachePositionBlockAction));
        }

        [Description("上层工作位顶升动作")]
        public bool UpperLayerWorkPositionLiftAction {
            set => SetOutput(nameof(UpperLayerWorkPositionLiftAction), value);
            get => GetOutStat(nameof(UpperLayerWorkPositionLiftAction));
        }

        [Description("上层工作位下降动作")]
        public bool UpperLayerWorkPositionLowerAction {
            set => SetOutput(nameof(UpperLayerWorkPositionLowerAction), value);
            get => GetOutStat(nameof(UpperLayerWorkPositionLowerAction));
        }

        [Description("上层倍速链动作")]
        public bool UpperLayerSpeedMultiplierChainAction {
            set => SetOutput(nameof(UpperLayerSpeedMultiplierChainAction), value);
            get => GetOutStat(nameof(UpperLayerSpeedMultiplierChainAction));
        }

        [Description("下层阻挡动作")]
        public bool LowerLayerBlockAction {
            set => SetOutput(nameof(LowerLayerBlockAction), value);
            get => GetOutStat(nameof(LowerLayerBlockAction));
        }

        [Description("下层倍速链动作")]
        public bool LowerLayerSpeedMultiplierChainAction {
            set => SetOutput(nameof(LowerLayerSpeedMultiplierChainAction), value);
            get => GetOutStat(nameof(LowerLayerSpeedMultiplierChainAction));
        }

        [Description("NG皮带输送电机")]
        public bool NGConveyorBeltMotor {
            set => SetOutput(nameof(NGConveyorBeltMotor), value);
            get => GetOutStat(nameof(NGConveyorBeltMotor));
        }

        [Description("左侧上层出口处出料完成")]
        public bool LeftUpperExitComplete {
            set => SetOutput(nameof(LeftUpperExitComplete), value);
            get => GetOutStat(nameof(LeftUpperExitComplete));
        }

        [Description("右侧上层出口处出料完成")]
        public bool RightUpperExitComplete {
            set => SetOutput(nameof(RightUpperExitComplete), value);
            get => GetOutStat(nameof(RightUpperExitComplete));
        }

        [Description("离开缓存阻挡")]
        public bool LeaveCatch
        {
            set => SetOutput(nameof(LeaveCatch), value);
            get => GetOutStat(nameof(LeaveCatch));
        }
    }
}
