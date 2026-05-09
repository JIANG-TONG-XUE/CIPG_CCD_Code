using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.IOModle
{
    #region DI
    public class PumpingIoIn : IoManager
    {

        [Description("急停按钮")]
        public bool DIEMC
        {
            get => GetInputStat(nameof(DIEMC));
        }

        [Description("系统上电")]
        public bool DIEDIPower_onMC
        {
            get => GetInputStat(nameof(DIEDIPower_onMC));
        }

        [Description("启动")]
        public bool DIStart_up
        {
            get => GetInputStat(nameof(DIStart_up));
        }

        [Description("停止")]
        public bool DIStop
        {
            get => GetInputStat(nameof(DIStop));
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
        
        [Description("真空罩上升到位")]
        public bool WorkJackUPSensor
        {
            get => GetInputStat(nameof(WorkJackUPSensor));
        }

        [Description("真空罩下降到位")]
        public bool WorkJackLowerSensor
        {
            get => GetInputStat(nameof(WorkJackLowerSensor));
        }

        [Description("变频器故障信号")]
        public bool Inverter_fault
        {
            get => GetInputStat(nameof(Inverter_fault));
        }

        [Description("气压OK")]
        public bool PressureSensor
        {
            get => GetInputStat(nameof(PressureSensor));
        }

        [Description("下站要料信号")]
        public bool NextRequreMaterial
        {
            get => GetInputStat(nameof(NextRequreMaterial));
        }

        [Description("入口安全光栅")]
        public bool ImportSafetyGrating
        {
            get => GetInputStat(nameof(ImportSafetyGrating));
        }

        [Description("出口安全光栅")]
        public bool ExportSafetyGrating
        {
            get => GetInputStat(nameof(ExportSafetyGrating));
        }

        [Description("缓存到位光电")]
        public bool CacheArrive
        {
            get => GetInputStat(nameof(CacheArrive));
        }

        [Description("缓存离开光电")]
        public bool CacheLeave
        {
            get => GetInputStat(nameof(CacheLeave));
        }

        [Description("缓存离开光电")]
        public bool NextRaleasing
        {
            get => GetInputStat(nameof(NextRaleasing));
        }
    } 
    #endregion


    #region DO
    public class PumpingIoOut : IoManager
    {

        [Description("灯塔蜂鸣器")]
        public bool Buzzer
        {
            set => SetOutput(nameof(Buzzer), value);
            get => GetOutStat(nameof(Buzzer));
        }

        [Description("红灯")]
        public bool RedLamp
        {
            set => SetOutput(nameof(RedLamp), value);
            get => GetOutStat(nameof(RedLamp));
        }

        [Description("绿灯")]
        public bool GreenLamp
        {
            set => SetOutput(nameof(GreenLamp), value);
            get => GetOutStat(nameof(GreenLamp));
        }

        [Description("黄灯")]
        public bool YellowLamp
        {
            set => SetOutput(nameof(YellowLamp), value);
            get => GetOutStat(nameof(YellowLamp));
        }

        [Description("真空罩下降(备用)")]
        public bool WorkJackDown1
        {
            set => SetOutput(nameof(WorkJackDown1), value);
            get => GetOutStat(nameof(WorkJackDown1));
        }

        [Description("向上层要料信号")]
        public bool UpRequreMaterial
        {
            set => SetOutput(nameof(UpRequreMaterial), value);
            get => GetOutStat(nameof(UpRequreMaterial));
        }

        [Description("气压OK")]
        public bool PressureOk
        {
            set => SetOutput(nameof(PressureOk), value);
            get => GetOutStat(nameof(PressureOk));
        }

        [Description("上层滚轮")]
        public bool UpChainMotor
        {
            set => SetOutput(nameof(UpChainMotor), value);
            get => GetOutStat(nameof(UpChainMotor));
        }

        [Description("下层滚轮")]
        public bool LowerChainMotor
        {
            set => SetOutput(nameof(LowerChainMotor), value);
            get => GetOutStat(nameof(LowerChainMotor));
        }

        [Description("工作位阻挡下降")]
        public bool WorkStopDown
        {
            set => SetOutput(nameof(WorkStopDown), value);
            get => GetOutStat(nameof(WorkStopDown));
        }

        [Description("真空泵启动")]
        public bool Pumping
        {
            set => SetOutput(nameof(Pumping), value);
            get => GetOutStat(nameof(Pumping));
        }

        [Description("真空罩下降")]
        public bool WorkJackDown
        {
            set => SetOutput(nameof(WorkJackDown), value);
            get => GetOutStat(nameof(WorkJackDown));
        }

        [Description("真空罩上升")]
        public bool WorkJackUP
        {
            set => SetOutput(nameof(WorkJackUP), value);
            get => GetOutStat(nameof(WorkJackUP));
        }

        [Description("放气")]
        public bool Deflate
        {
            set => SetOutput(nameof(Deflate), value);
            get => GetOutStat(nameof(Deflate));
        }

        [Description("放气(备用)")]
        public bool Deflate1
        {
            set => SetOutput(nameof(Deflate1), value);
            get => GetOutStat(nameof(Deflate1));
        }

        [Description("上电按钮指示灯")]
        public bool Power_On
        {
            set => SetOutput(nameof(Power_On), value);
            get => GetOutStat(nameof(Power_On));
        }

        [Description("启动按钮灯")]
        public bool Start_Up
        {
            set => SetOutput(nameof(Start_Up), value);
            get => GetOutStat(nameof(Start_Up));
        }

        [Description("停止按钮指示灯")]
        public bool Stop
        {
            set => SetOutput(nameof(Stop), value);
            get => GetOutStat(nameof(Stop));
        }

        [Description("请求放料")]
        public bool SleeveLamp1
        {
            set => SetOutput(nameof(SleeveLamp1), value);
            get => GetOutStat(nameof(SleeveLamp1));
        }

        [Description("缓存阻挡")]
        public bool CacheStop
        {
            set => SetOutput(nameof(CacheStop), value);
            get => GetOutStat(nameof(CacheStop));
        }

        [Description("缓存上层链条")]
        public bool CacheUp
        {
            set => SetOutput(nameof(CacheUp), value);
            get => GetOutStat(nameof(CacheUp));
        }

        [Description("缓存下层链条")]
        public bool CacheLow
        {
            set => SetOutput(nameof(CacheLow), value);
            get => GetOutStat(nameof(CacheLow));
        }
        [Description("产品放行中")]
        public bool Releasing
        {
            set => SetOutput(nameof(Releasing), value);
            get => GetOutStat(nameof(Releasing));
        }
    } 
    #endregion
}
