using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.IOModle {
    
    public class LabellerIn:IoManager {

        [Description("急停")]
        public bool EMG
        {

            get => GetInputStat(nameof(EMG));
        }
        
        [Description("前门锁紧")]
        public bool FrontDoor
        {

            get => GetInputStat(nameof(FrontDoor));
        }
        
        [Description("后门锁紧")]
        public bool BehindDoor
        {

            get => GetInputStat(nameof(BehindDoor));
        }
        
        [Description("下层接近光电")]
        public bool LowLight
        {

            get => GetInputStat(nameof(LowLight));
        }
        
        [Description("缓存位光电")]
        public bool CatchLight
        {

            get => GetInputStat(nameof(CatchLight));
        }
        
        [Description("缓存位接近")]
        public bool CatchSensor
        {

            get => GetInputStat(nameof(CatchSensor));
        }
        
        [Description("工作位光电")]
        public bool WorkLight
        {

            get => GetInputStat(nameof(WorkLight));
        }
        
        [Description("工作位接近")]
        public bool WorkSensor
        {

            get => GetInputStat(nameof(WorkSensor));
        }
        
        [Description("上层离开光电")]
        public bool ReleaseLight
        {

            get => GetInputStat(nameof(ReleaseLight));
        }
        
        [Description("上层离开接近")]
        public bool ReleaseSensor
        {

            get => GetInputStat(nameof(ReleaseSensor));
        }

        [Description("顶升到位")]
        public bool WorkJackUPSensor
        {

            get => GetInputStat(nameof(WorkJackUPSensor));
        }

        [Description("下降到位")]
        public bool WorkJackLowerSensor
        {

            get => GetInputStat(nameof(WorkJackLowerSensor));
        }

        [Description("顶升正确1")]
        public bool WorkJackUPCorrect1
        {

            get => GetInputStat(nameof(WorkJackUPCorrect1));
        }

        [Description("顶升正确2")]
        public bool WorkJackUPCorrect2
        {

            get => GetInputStat(nameof(WorkJackUPCorrect2));
        }

        [Description("上层请求来料")]
        public bool UpRequestCome
        {

            get => GetInputStat(nameof(UpRequestCome));
        }
        [Description("上层允许出料")]
        public bool UpAllowRelease
        {

            get => GetInputStat(nameof(UpAllowRelease));
        }
        [Description("下层请求来料")]
        public bool LowRequestCome
        {

            get => GetInputStat(nameof(LowRequestCome));
        }
        [Description("下层允许出料")]
        public bool LowAllowRelease
        {

            get => GetInputStat(nameof(LowAllowRelease));
        }
        [Description("剥标气缸伸出")]
        public bool PeelExtend
        {

            get => GetInputStat(nameof(PeelExtend));
        }
        [Description("剥标气缸缩回")]
        public bool PellRetraction
        {

            get => GetInputStat(nameof(PellRetraction));
        }
        [Description("剥标机到位")]
        public bool PellOk
        {

            get => GetInputStat(nameof(PellOk));
        }
        [Description("剥标机有标签")]
        public bool PeelHave
        {

            get => GetInputStat(nameof(PeelHave));
        }
        [Description("打印机气缸伸出")]
        public bool PrintExtend
        {

            get => GetInputStat(nameof(PrintExtend));
        }
        [Description("打印机气缸缩回")]
        public bool PrintRetraction
        {

            get => GetInputStat(nameof(PrintRetraction));
        }
        
        [Description("打印机到位")]
        public bool PringtOk
        {

            get => GetInputStat(nameof(PringtOk));
        }

        [Description("振动盘推料伸出")]
        public bool VibrationPlatePushWorkStat {

            get => GetInputStat(nameof(VibrationPlatePushWorkStat));
        }

        [Description("振动盘推料缩回")]
        public bool VibrationPlateRetractWorkStat {

            get => GetInputStat(nameof(VibrationPlateRetractWorkStat));
        }

        [Description("震动盘-对射光电1")]
        public bool VibrationPlateCorrelation1 {

            get => GetInputStat(nameof(VibrationPlateCorrelation1));
        }

        [Description("震动盘-对射光电2")]
        public bool VibrationPlateCorrelation2 {

            get => GetInputStat(nameof(VibrationPlateCorrelation2));
        }
    }

    public class LabellerOut : IoManager {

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

        [Description("下层阻挡")]
        public bool CatchStopLow
        {
            set => SetOutput(nameof(CatchStopLow), value);
            get => GetOutStat(nameof(CatchStopLow));
        }
        
        [Description("缓存阻挡")]
        public bool CatchStopUP
        {
            set => SetOutput(nameof(CatchStopUP), value);
            get => GetOutStat(nameof(CatchStopUP));
        }

        [Description("工作阻挡")]
        public bool WorkCatchStopUP
        {
            set => SetOutput(nameof(WorkCatchStopUP), value);
            get => GetOutStat(nameof(WorkCatchStopUP));
        }
        [Description("工作位顶升")]
        public bool WorkUp
        {
            set => SetOutput(nameof(WorkUp), value);
            get => GetOutStat(nameof(WorkUp));
        }
        [Description("工作位下降")]
        public bool WorkLow
        {
            set => SetOutput(nameof(WorkLow), value);
            get => GetOutStat(nameof(WorkLow));
        }

        [Description("上层倍速链")]
        public bool UpChainMotor
        {
            set => SetOutput(nameof(UpChainMotor), value);
            get => GetOutStat(nameof(UpChainMotor));
        }

        [Description("拍照触发")]
        public bool PhotoTrigger {
            set => SetOutput(nameof(PhotoTrigger), value);
            get => GetOutStat(nameof(PhotoTrigger));
        }

        [Description("下层倍速链")]
        public bool LowerChainMotor
        {
            set => SetOutput(nameof(LowerChainMotor), value);
            get => GetOutStat(nameof(LowerChainMotor));
        }

        [Description("剥标机气缸")]
        public bool PeelDo
        {
            set => SetOutput(nameof(PeelDo), value);
            get => GetOutStat(nameof(PeelDo));
        }

        [Description("打印机气缸")]
        public bool PrintDo
        {
            set => SetOutput(nameof(PrintDo), value);
            get => GetOutStat(nameof(PrintDo));
        }

        [Description("锁紧前门")]
        public bool ClouseFrontDoor
        {
            set => SetOutput(nameof(ClouseFrontDoor), value);
            get => GetOutStat(nameof(ClouseFrontDoor));
        }

        [Description("锁紧后门")]
        public bool ClouseBehindDoor
        {
            set => SetOutput(nameof(ClouseBehindDoor), value);
            get => GetOutStat(nameof(ClouseBehindDoor));
        }

        [Description("门锁解除")]
        public bool RelieveDoor
        {
            set => SetOutput(nameof(RelieveDoor), value);
            get => GetOutStat(nameof(RelieveDoor));
        }

        [Description("门锁屏蔽")]
        public bool ShieldDoor
        {
            set => SetOutput(nameof(ShieldDoor), value);
            get => GetOutStat(nameof(ShieldDoor));
        }

        [Description("上层允许来料")]
        public bool UpAllowCome
        {
            set => SetOutput(nameof(UpAllowCome), value);
            get => GetOutStat(nameof(UpAllowCome));
        }

        [Description("上层请求出料")]
        public bool UpRequestRelease
        {
            set => SetOutput(nameof(UpRequestRelease), value);
            get => GetOutStat(nameof(UpRequestRelease));
        }

        [Description("下层允许来料")]
        public bool LowAllowCome
        {
            set => SetOutput(nameof(LowAllowCome), value);
            get => GetOutStat(nameof(LowAllowCome));
        }

        [Description("下层请求出料")]
        public bool LowRequestRelease
        {
            set => SetOutput(nameof(LowRequestRelease), value);
            get => GetOutStat(nameof(LowRequestRelease));
        }

        [Description("振动盘开启")]
        public bool VibrationPlateON {
            set => SetOutput(nameof(VibrationPlateON), value);
            get => GetOutStat(nameof(VibrationPlateON));
        }

        [Description("振动盘推料")]
        public bool VibrationPlatePushWork {
            set => SetOutput(nameof(VibrationPlatePushWork), value);
            get => GetOutStat(nameof(VibrationPlatePushWork));
        }

        [Description("振动盘缩回")]
        public bool VibrationPlateRetractWork {
            set => SetOutput(nameof(VibrationPlateRetractWork), value);
            get => GetOutStat(nameof(VibrationPlateRetractWork));
        }
    }
}
