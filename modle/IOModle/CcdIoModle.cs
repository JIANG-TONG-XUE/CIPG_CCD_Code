using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.IOModle
{
    public class CcdIoIn : IoManager
    {
        [Description("急停")]
        public bool EmcStopButton
        {
            get => GetInputStat(nameof(EmcStopButton));
        }

        [Description("系统上电")]
        public bool DiPowerOn
        {
            get => GetInputStat(nameof(DiPowerOn));
        }

        [Description("启动")]
        public bool StartButton
        {
            get => GetInputStat(nameof(StartButton));
        }

        [Description("停止")]
        public bool StopButton
        {
            get => GetInputStat(nameof(StopButton));
        }

        [Description("缓存到位")]
        public bool CacheArrive
        {
            get => GetInputStat(nameof(CacheArrive));
        }

        [Description("工作位到位")]
        public bool WorkArrive
        {
            get => GetInputStat(nameof(WorkArrive));
        }

        [Description("工作位离开")]
        public bool WorkLeave
        {
            get => GetInputStat(nameof(WorkLeave));
        }

        [Description("下层到位")]
        public bool LowerArrive
        {
            get => GetInputStat(nameof(LowerArrive));
        }

        [Description("下层离开")]
        public bool LowerLeave
        {
            get => GetInputStat(nameof(LowerLeave));
        }

        [Description("工作位顶升上升到位")]
        public bool WorkJackUpSensor
        {
            get => GetInputStat(nameof(WorkJackUpSensor));
        }

        [Description("工作位顶升下降到位")]
        public bool WorkJackLowerSensor
        {
            get => GetInputStat(nameof(WorkJackLowerSensor));
        }

        [Description("机器人运行中")]
        public bool RobotOnline
        {
            get => GetInputStat(nameof(RobotOnline));
        }

        [Description("机器人报警")]
        public bool RobotAlarm
        {
            get => GetInputStat(nameof(RobotAlarm));
        }

        [Description("上层请求进料")]
        public bool NextRequreMaterial
        {
            get => GetInputStat(nameof(NextRequreMaterial));
        }

        [Description("安全门状态")]
        public bool SafetyDoor
        {
            get => GetInputStat(nameof(SafetyDoor));
        }

        [Description("气压OK")]
        public bool PressureOk
        {
            get => GetInputStat(nameof(PressureOk));
        }

        [Description("上层下游允许进料")]
        public bool UpRequreMaterialAllow
        {
            get => GetInputStat(nameof(UpRequreMaterialAllow));
        }

        [Description("下游上层进料完成")]
        public bool NextRequreMaterialOver
        {
            get => GetInputStat(nameof(NextRequreMaterialOver));
        }

        [Description("下层请求进料")]
        public bool LowerNextRequreMaterial
        {
            get => GetInputStat(nameof(LowerNextRequreMaterial));
        }

        [Description("下游下层允许放料")]
        public bool LowerNextRequreMaterialAllow
        {
            get => GetInputStat(nameof(LowerNextRequreMaterialAllow));
        }

        [Description("下层进料完成")]
        public bool LowerNextRequreMaterialOver
        {
            get => GetInputStat(nameof(LowerNextRequreMaterialOver));
        }

        [Description("产品到位")]
        public bool ProductArrive
        {
            get => GetInputStat(nameof(ProductArrive));
        }

        [Description("接近开关1")]
        public bool ProximitySwitch_1
        {
            get => GetInputStat(nameof(ProximitySwitch_1));
        }

        [Description("接近开关2")]
        public bool ProximitySwitch_2
        {
            get => GetInputStat(nameof(ProximitySwitch_2));
        }

        [Description("新增光电")]
        public bool NewOptoele
        {
            get => GetInputStat(nameof(NewOptoele));
        }
    }
    public class CcdIoOut : IoManager
    {
        [Description("蜂鸣器")]
        public bool Buzzer
        {
            set => SetOutput(nameof(Buzzer), value);
            get => GetOutStat(nameof(Buzzer));
        }

        [Description("黄灯")]
        public bool YellowLamp
        {
            set => SetOutput(nameof(YellowLamp), value);
            get => GetOutStat(nameof(YellowLamp));
        }

        [Description("绿灯")]
        public bool GreenLamp
        {
            set => SetOutput(nameof(GreenLamp), value);
            get => GetOutStat(nameof(GreenLamp));
        }

        [Description("红灯")]
        public bool RedLamp
        {
            set => SetOutput(nameof(RedLamp), value);
            get => GetOutStat(nameof(RedLamp));
        }

        [Description("相机光源")]
        public bool Cameralight
        {
            set => SetOutput(nameof(Cameralight), value);
            get => GetOutStat(nameof(Cameralight));
        }

        [Description("上层输送电机")]
        public bool UpChainMotor
        {
            set => SetOutput(nameof(UpChainMotor), value);
            get => GetOutStat(nameof(UpChainMotor));
        }

        [Description("下层输送电机")]
        public bool LowerChainMotor
        {
            set => SetOutput(nameof(LowerChainMotor), value);
            get => GetOutStat(nameof(LowerChainMotor));
        }

        [Description("上层输送电机反转")]
        public bool CcdReverse
        {
            set => SetOutput(nameof(CcdReverse), value);
            get => GetOutStat(nameof(CcdReverse));
        }

        [Description("CCD位反转")]
        public bool CcdPositionReverse
        {
            set => SetOutput(nameof(CcdPositionReverse), value);
            get => GetOutStat(nameof(CcdPositionReverse));
        }

        [Description("人工位正转")]
        public bool ManualForward
        {
            set => SetOutput(nameof(ManualForward), value);
            get => GetOutStat(nameof(ManualForward));
        }

        [Description("人工位反转")]
        public bool ManualReverse
        {
            set => SetOutput(nameof(ManualReverse), value);
            get => GetOutStat(nameof(ManualReverse));
        }

        [Description("缓存阻挡下降")]
        public bool CacheStopDown
        {
            set => SetOutput(nameof(CacheStopDown), value);
            get => GetOutStat(nameof(CacheStopDown));
        }

        [Description("工作位阻挡下降")]
        public bool WorkStopDown
        {
            set => SetOutput(nameof(WorkStopDown), value);
            get => GetOutStat(nameof(WorkStopDown));
        }

        [Description("安全门屏蔽")]
        public bool SafetyDoorShield
        {
            set => SetOutput(nameof(SafetyDoorShield), value);
            get => GetOutStat(nameof(SafetyDoorShield));
        }

        [Description("上层允许进料")]
        public bool UpstreamAllowFeeding
        {
            set => SetOutput(nameof(UpstreamAllowFeeding), value);
            get => GetOutStat(nameof(UpstreamAllowFeeding));
        }

        [Description("工作位顶升上升")]
        public bool WorkJackUp
        {
            set => SetOutput(nameof(WorkJackUp), value);
            get => GetOutStat(nameof(WorkJackUp));
        }

        [Description("工作位顶升下降")]
        public bool WorkJackDown
        {
            set => SetOutput(nameof(WorkJackDown), value);
            get => GetOutStat(nameof(WorkJackDown));
        }

        [Description("下层阻挡下降")]
        public bool LowerBlockDown
        {
            set => SetOutput(nameof(LowerBlockDown), value);
            get => GetOutStat(nameof(LowerBlockDown));
        }

        [Description("工作定位顶升")]
        public bool WorkPositionUp
        {
            set => SetOutput(nameof(WorkPositionUp), value);
            get => GetOutStat(nameof(WorkPositionUp));
        }

        [Description("工作定位下降")]
        public bool WorkPositionDown
        {
            set => SetOutput(nameof(WorkPositionDown), value);
            get => GetOutStat(nameof(WorkPositionDown));
        }

        [Description("上层请求放料")]
        public bool UpstreamRequestUnload
        {
            set => SetOutput(nameof(UpstreamRequestUnload), value);
            get => GetOutStat(nameof(UpstreamRequestUnload));
        }

        [Description("下层请求出料")]
        public bool DownstreamRequestUnload
        {
            set => SetOutput(nameof(DownstreamRequestUnload), value);
            get => GetOutStat(nameof(DownstreamRequestUnload));
        }

        [Description("下层允许进料")]
        public bool DownstreamAllowFeeding
        {
            set => SetOutput(nameof(DownstreamAllowFeeding), value);
            get => GetOutStat(nameof(DownstreamAllowFeeding));
        }

        [Description("系统上电按钮灯")]
        public bool PowerOnIndicator
        {
            set => SetOutput(nameof(PowerOnIndicator), value);
            get => GetOutStat(nameof(PowerOnIndicator));
        }

        [Description("启动按钮灯")]
        public bool StartButtonLight
        {
            set => SetOutput(nameof(StartButtonLight), value);
            get => GetOutStat(nameof(StartButtonLight));
        }

        [Description("停止按钮灯")]
        public bool StopButtonLight
        {
            set => SetOutput(nameof(StopButtonLight), value);
            get => GetOutStat(nameof(StopButtonLight));
        }

        [Description("上层进料完成")]
        public bool UpstreamFeedingComplete
        {
            set => SetOutput(nameof(UpstreamFeedingComplete), value);
            get => GetOutStat(nameof(UpstreamFeedingComplete));
        }

        [Description("下层进料完成")]
        public bool DownstreamFeedingComplete
        {
            set => SetOutput(nameof(DownstreamFeedingComplete), value);
            get => GetOutStat(nameof(DownstreamFeedingComplete));
        }

        [Description("放料缓存阻挡")]
        public bool ReleaseCacheStopDown
        {
            set => SetOutput(nameof(ReleaseCacheStopDown), value);
            get => GetOutStat(nameof(ReleaseCacheStopDown));
        }
    }
}
