using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.IOModle {
    
    public class AutoReverseIoIn : IoManager {

        [Description("急停")]
        public bool EmcStopButton {
            get => GetInputStat(nameof(EmcStopButton));
        }

        [Description("安全门")]
        public bool SecureDoor {
            get => GetInputStat(nameof(SecureDoor));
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
        public bool PressureGaugeCheck {
            get => GetInputStat(nameof(PressureGaugeCheck));
        }

        [Description("前门门锁吸合状态")]
        public bool FrontDoorLockStatus {
            get => GetInputStat(nameof(FrontDoorLockStatus));
        }

        [Description("后门门锁吸合状态")]
        public bool RearDoorLockStatus {
            get => GetInputStat(nameof(RearDoorLockStatus));
        }

        [Description("上游上层请求进料")]
        public bool UpstreamUpperRequestFeed {
            get => GetInputStat(nameof(UpstreamUpperRequestFeed));
        }

        [Description("下游上层允许出料")]
        public bool DownstreamUpperAllowFeedOut {
            get => GetInputStat(nameof(DownstreamUpperAllowFeedOut));
        }

        [Description("下游上层出料完成")]
        public bool DownstreamUpperFeedOutComplete {
            get => GetInputStat(nameof(DownstreamUpperFeedOutComplete));
        }

        [Description("下游下层请求进料")]
        public bool DownstreamLowerRequestFeed {
            get => GetInputStat(nameof(DownstreamLowerRequestFeed));
        }

        [Description("上游下层允许出料")]
        public bool UpstreamLowerAllowFeedOut {
            get => GetInputStat(nameof(UpstreamLowerAllowFeedOut));
        }

        [Description("上游下层出料完成")]
        public bool UpstreamLowerFeedOutComplete {
            get => GetInputStat(nameof(UpstreamLowerFeedOutComplete));
        }

        [Description("上层缓存位前光电")]
        public bool UpperBufferFrontPhotoelectric {
            get => GetInputStat(nameof(UpperBufferFrontPhotoelectric));
        }

        [Description("上层缓存位后光电")]
        public bool UpperBufferRearPhotoelectric {
            get => GetInputStat(nameof(UpperBufferRearPhotoelectric));
        }

        [Description("上层工作位光电")]
        public bool UpperWorkPositionPhotoelectric {
            get => GetInputStat(nameof(UpperWorkPositionPhotoelectric));
        }

        [Description("上层工作位后光电")]
        public bool UpperWorkPositionRearPhotoelectric {
            get => GetInputStat(nameof(UpperWorkPositionRearPhotoelectric));
        }

        [Description("上层工作位对射光电")]
        public bool UpperWorkPositionThroughPhotoelectric {
            get => GetInputStat(nameof(UpperWorkPositionThroughPhotoelectric));
        }

        [Description("工作位顶升气缸缩到位")]
        public bool WorkPositionLiftCylinderRetracted {
            get => GetInputStat(nameof(WorkPositionLiftCylinderRetracted));
        }

        [Description("工作位顶升气缸升到位")]
        public bool WorkPositionLiftCylinderExtended {
            get => GetInputStat(nameof(WorkPositionLiftCylinderExtended));
        }

        [Description("工作位防顶偏1")]
        public bool WorkPositionAntiTopple1 {
            get => GetInputStat(nameof(WorkPositionAntiTopple1));
        }

        [Description("工作位防顶偏2")]
        public bool WorkPositionAntiTopple2 {
            get => GetInputStat(nameof(WorkPositionAntiTopple2));
        }

        [Description("下层阻挡前光电")]
        public bool LowerLevelBlockFrontPhotoelectric {
            get => GetInputStat(nameof(LowerLevelBlockFrontPhotoelectric));
        }

        [Description("下层阻挡后光电")]
        public bool LowerLevelBlockRearPhotoelectric {
            get => GetInputStat(nameof(LowerLevelBlockRearPhotoelectric));
        }

        [Description("预压工装下压到位")]
        public bool FixatingPressWorkPosition {
            get => GetInputStat(nameof(FixatingPressWorkPosition));
        }

        [Description("预压工装初始位")]
        public bool FixatingPressHomePosition {
            get => GetInputStat(nameof(FixatingPressHomePosition));
        }

        [Description("预压工装前进到位")]
        public bool FixatingForwardWorkPosition {
            get => GetInputStat(nameof(FixatingForwardWorkPosition));
        }

        [Description("预压工装后退到位")]
        public bool FixatingRetreatHomePosition {
            get => GetInputStat(nameof(FixatingRetreatHomePosition));
        }

        [Description("旋转台初始位")]
        public bool RotaryTableInitialPosition
        {
            get => GetInputStat(nameof(RotaryTableInitialPosition));
        }

        [Description("旋转台工作位")]
        public bool RotaryTableWorkPosition
        {
            get => GetInputStat(nameof(RotaryTableWorkPosition));
        }
    }
    public class AutoReverseIoOut : IoManager {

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

        [Description("上电按钮灯")]
        public bool PowerButtonLight {
            set => SetOutput(nameof(PowerButtonLight), value);
            get => GetOutStat(nameof(PowerButtonLight));
        }

        [Description("前门门锁吸合")]
        public bool FrontDoorLock {
            set => SetOutput(nameof(FrontDoorLock), value);
            get => GetOutStat(nameof(FrontDoorLock));
        }

        [Description("后门门锁吸合")]
        public bool RearDoorLock {
            set => SetOutput(nameof(RearDoorLock), value);
            get => GetOutStat(nameof(RearDoorLock));
        }

        [Description("上游上层允许进料")]
        public bool UpstreamUpperLevelAllowFeed {
            set => SetOutput(nameof(UpstreamUpperLevelAllowFeed), value);
            get => GetOutStat(nameof(UpstreamUpperLevelAllowFeed));
        }

        [Description("上游上层进料完成")]
        public bool UpstreamUpperLevelFeedComplete {
            set => SetOutput(nameof(UpstreamUpperLevelFeedComplete), value);
            get => GetOutStat(nameof(UpstreamUpperLevelFeedComplete));
        }

        [Description("下游上层请求出料")]
        public bool DownstreamUpperLevelRequestDischarge {
            set => SetOutput(nameof(DownstreamUpperLevelRequestDischarge), value);
            get => GetOutStat(nameof(DownstreamUpperLevelRequestDischarge));
        }

        [Description("下游下层允许出料")]
        public bool DownstreamLowerLevelAllowDischarge {
            set => SetOutput(nameof(DownstreamLowerLevelAllowDischarge), value);
            get => GetOutStat(nameof(DownstreamLowerLevelAllowDischarge));
        }

        [Description("下游下层进料完成")]
        public bool DownstreamLowerLevelFeedComplete {
            set => SetOutput(nameof(DownstreamLowerLevelFeedComplete), value);
            get => GetOutStat(nameof(DownstreamLowerLevelFeedComplete));
        }

        [Description("上游下层请求出料")]
        public bool UpstreamLowerLevelRequestDischarge {
            set => SetOutput(nameof(UpstreamLowerLevelRequestDischarge), value);
            get => GetOutStat(nameof(UpstreamLowerLevelRequestDischarge));
        }

        [Description("上层工作位阻挡")]
        public bool UpperLevelWorkPositionBlock {
            set => SetOutput(nameof(UpperLevelWorkPositionBlock), value);
            get => GetOutStat(nameof(UpperLevelWorkPositionBlock));
        }

        [Description("上层缓存位阻挡")]
        public bool UpperLevelBufferPositionBlock {
            set => SetOutput(nameof(UpperLevelBufferPositionBlock), value);
            get => GetOutStat(nameof(UpperLevelBufferPositionBlock));
        }

        [Description("上层工作位气缸顶升")]
        public bool UpperLevelWorkPositionCylinderLift {
            set => SetOutput(nameof(UpperLevelWorkPositionCylinderLift), value);
            get => GetOutStat(nameof(UpperLevelWorkPositionCylinderLift));
        }

        [Description("上层工作位气缸下降")]
        public bool UpperLevelWorkPositionCylinderLower {
            set => SetOutput(nameof(UpperLevelWorkPositionCylinderLower), value);
            get => GetOutStat(nameof(UpperLevelWorkPositionCylinderLower));
        }

        [Description("上层倍速链")]
        public bool UpperLevelDoubleSpeedChain {
            set => SetOutput(nameof(UpperLevelDoubleSpeedChain), value);
            get => GetOutStat(nameof(UpperLevelDoubleSpeedChain));
        }

        [Description("下层阻挡")]
        public bool LowerLevelBlock {
            set => SetOutput(nameof(LowerLevelBlock), value);
            get => GetOutStat(nameof(LowerLevelBlock));
        }

        [Description("下层倍速链")]
        public bool LowerLevelDoubleSpeedChain {
            set => SetOutput(nameof(LowerLevelDoubleSpeedChain), value);
            get => GetOutStat(nameof(LowerLevelDoubleSpeedChain));
        }


        [Description("预压工装下压")]
        public bool FixatingPressWork {
            set => SetOutput(nameof(FixatingPressWork), value);
            get => GetOutStat(nameof(FixatingPressWork));
        }

        [Description("预压工装前进")]
        public bool FixatingForwardWork {
            set => SetOutput(nameof(FixatingForwardWork), value);
            get => GetOutStat(nameof(FixatingForwardWork));
        }

        [Description("旋转台工作位")]
        public bool RotaryTableWork
        {
            set => SetOutput(nameof(RotaryTableWork), value);
            get => GetOutStat(nameof(RotaryTableWork));
        }

        [Description("旋转台回原")]
        public bool RotaryTableHome
        {
            set => SetOutput(nameof(RotaryTableHome), value);
            get => GetOutStat(nameof(RotaryTableHome));
        }
    }
}
