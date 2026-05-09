using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.IOModle {

    public class AOIInput : IoManager {

        [Description("急停按钮")]
        public bool EmcStopButton {
            get => GetInputStat(nameof(EmcStopButton));
        }

        [Description("复位按钮")]
        public bool ResetButton {
            get => GetInputStat(nameof(ResetButton));
        }

        [Description("启动按钮")]
        public bool BeginButton {
            get => GetInputStat(nameof(BeginButton));
        }

        [Description("停止按钮")]
        public bool StopButton {
            get => GetInputStat(nameof(StopButton));
        }

        [Description("缓存位到位")]
        public bool CacheInPlace {
            get => GetInputStat(nameof(CacheInPlace));
        }
        [Description("工作位到位")]
        public bool WorkSensor {
            get => GetInputStat(nameof(WorkSensor));
        }
        [Description("工作位离开")]
        public bool ReleaseSensor {
            get => GetInputStat(nameof(ReleaseSensor));
        }
        [Description("下层到位")]
        public bool LowerWorkSensor {
            get => GetInputStat(nameof(LowerWorkSensor));
        }
        [Description("下层离开")]
        public bool LowerReleaseSensor {
            get => GetInputStat(nameof(LowerReleaseSensor));
        }

        [Description("工作位顶升到位")]
        public bool WorkJackUPSensor {
            get => GetInputStat(nameof(WorkJackUPSensor));
        }

        [Description("工作位下降到位")]
        public bool WorkJackLowerSensor {
            get => GetInputStat(nameof(WorkJackLowerSensor));
        }

        [Description("机器人运行中")]
        public bool RobotRun {
            get => GetInputStat(nameof(RobotRun));
        }

        [Description("机器人报警")]
        public bool RobotAlarm {
            get => GetInputStat(nameof(RobotAlarm));
        }

        [Description("门锁触点")]
        public bool DoorLock {
            get => GetInputStat(nameof(DoorLock));
        }

        [Description("安全门状态")]
        public bool DoorStat {
            get => GetInputStat(nameof(DoorStat));
        }

        [Description("下游上层允许放料")]
        public bool LowerCanIn {
            get => GetInputStat(nameof(LowerCanIn));
        }

        [Description("气压状态")]
        public bool PressureIsOk {
            get => GetInputStat(nameof(PressureIsOk));
        }

        [Description("上站上层请求进料")]
        public bool UpLastCanRelease {
            get => GetInputStat(nameof(UpLastCanRelease));
        }

        [Description("下站上层进料完成")]
        public bool UpNextReleaseFin {
            get => GetInputStat(nameof(UpNextReleaseFin));
        }

        [Description("下站下层请求进料")]
        public bool LowerNextAsk {
            get => GetInputStat(nameof(LowerNextAsk));
        }

        [Description("上站下层允许放料")]
        public bool LowerLastAsk {
            get => GetInputStat(nameof(LowerLastAsk));
        }

        [Description("上站下层进料完成")]
        public bool LowerLastReleaseFin {
            get => GetInputStat(nameof(LowerLastReleaseFin));
        }
    }
    public class AOIOutput : IoManager {


        [Description("灯塔蜂鸣器")]
        public bool TowerBuzzer {
            set => SetOutput(nameof(TowerBuzzer), value);
            get => GetOutStat(nameof(TowerBuzzer));
        }

        [Description("灯塔黄灯")]
        public bool TowerYellow {
            set => SetOutput(nameof(TowerYellow), value);
            get => GetOutStat(nameof(TowerYellow));
        }

        [Description("灯塔绿灯")]
        public bool TowerGreen {
            set => SetOutput(nameof(TowerGreen), value);
            get => GetOutStat(nameof(TowerGreen));
        }

        [Description("灯塔红灯")]
        public bool TowerRed {
            set => SetOutput(nameof(TowerRed), value);
            get => GetOutStat(nameof(TowerRed));
        }

        [Description("相机光源")]
        public bool LightEnable {
            set => SetOutput(nameof(LightEnable), value);
            get => GetOutStat(nameof(LightEnable));
        }

        [Description("上层倍速链")]
        public bool UpChainMotor {
            set => SetOutput(nameof(UpChainMotor), value);
            get => GetOutStat(nameof(UpChainMotor));
        }

        [Description("下层倍速链")]
        public bool LowerChainMotor {
            set => SetOutput(nameof(LowerChainMotor), value);
            get => GetOutStat(nameof(LowerChainMotor));
        }

        [Description("缓存阻挡")]
        public bool CatchStopUP {
            set => SetOutput(nameof(CatchStopUP), value);
            get => GetOutStat(nameof(CatchStopUP));
        }

        [Description("工作阻挡")]
        public bool WorkCatchStopUP {
            set => SetOutput(nameof(WorkCatchStopUP), value);
            get => GetOutStat(nameof(WorkCatchStopUP));
        }

        [Description("下层阻挡")]
        public bool LowerCatchStopUP
        {
            set => SetOutput(nameof(LowerCatchStopUP), value);
            get => GetOutStat(nameof(LowerCatchStopUP));
        }

        [Description("安全门屏蔽")]
        public bool ShieldDoor {
            set => SetOutput(nameof(ShieldDoor), value);
            get => GetOutStat(nameof(ShieldDoor));
        }

        [Description("上游上层允许进料")]
        public bool LastStationUpCanIn {
            set => SetOutput(nameof(LastStationUpCanIn), value);
            get => GetOutStat(nameof(LastStationUpCanIn));
        }

        [Description("工作位顶升")]
        public bool WorkUp {
            set => SetOutput(nameof(WorkUp), value);
            get => GetOutStat(nameof(WorkUp));
        }

        [Description("工作位下降")]
        public bool WorkDown {
            set => SetOutput(nameof(WorkDown), value);
            get => GetOutStat(nameof(WorkDown));
        }

        [Description("下游上层允许进料")]
        public bool NextStationUpCanIn {
            set => SetOutput(nameof(NextStationUpCanIn), value);
            get => GetOutStat(nameof(NextStationUpCanIn));
        }

        [Description("上游下层允许进料")]
        public bool LastStationLowCanIn {
            set => SetOutput(nameof(LastStationLowCanIn), value);
            get => GetOutStat(nameof(LastStationLowCanIn));
        }

        [Description("复位按钮灯")]
        public bool ResetButtonLight {
            set => SetOutput(nameof(ResetButtonLight), value);
            get => GetOutStat(nameof(ResetButtonLight));
        }

        [Description("启动按钮灯")]
        public bool StartButtonLight {
            set => SetOutput(nameof(StartButtonLight), value);
            get => GetOutStat(nameof(StartButtonLight));
        }

        [Description("停止按钮灯")]
        public bool StopButtonLight {
            set => SetOutput(nameof(StopButtonLight), value);
            get => GetOutStat(nameof(StopButtonLight));
        }

        [Description("上游上层进料完成")]
        public bool LastStationUpRelseeFin {
            set => SetOutput(nameof(LastStationUpRelseeFin), value);
            get => GetOutStat(nameof(LastStationUpRelseeFin));
        }

        [Description("下游下层进料完成")]
        public bool NextStationLowRelseeFin {
            set => SetOutput(nameof(NextStationLowRelseeFin), value);
            get => GetOutStat(nameof(NextStationLowRelseeFin));
        }

        [Description("上层请求出料")]
        public bool UpRequestRelease
        {
            set => SetOutput(nameof(UpRequestRelease), value);
            get => GetOutStat(nameof(UpRequestRelease));
        }

        [Description("下层请求出料")]
        public bool LowerRequestRelease
        {
            set => SetOutput(nameof(LowerRequestRelease), value);
            get => GetOutStat(nameof(LowerRequestRelease));
        }
    }
}
