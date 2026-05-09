using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.IOModle {

    public class HumanStationIoIn : IoManager {

        #region 模块1
        [Description("急停")]
        public bool EMC
        {
            get => GetInputStat(nameof(EMC));
        }

        [Description("刹车")]
        public bool Brake
        {
            get => GetInputStat(nameof(Brake));
        }

        [Description("放行1")]
        public bool ReleaseButton1
        {
            get => GetInputStat(nameof(ReleaseButton1));
        }

        [Description("放行2")]
        public bool ReleaseButton2
        {
            get => GetInputStat(nameof(ReleaseButton2));
        }
        /// <summary>
        /// 缓存到位光电
        /// </summary>
        [Description("缓存到位光电")]
        public bool CachePositionSensor
        {
            get => GetInputStat(nameof(CachePositionSensor));
        }
        /// <summary>
        /// 工作位到位光电
        /// </summary>
        [Description("工作位到位光电")]
        public bool WorkPositionSensor
        {
            get => GetInputStat(nameof(WorkPositionSensor));
        }
        /// <summary>
        /// 放行工位到位光电
        /// </summary>
        [Description("放行工位到位光电")]
        public bool ReleaseWorkPositionSensor
        {
            get => GetInputStat(nameof(ReleaseWorkPositionSensor));
        }

        [Description("离开光电")]
        public bool DepartureSensor
        {
            get => GetInputStat(nameof(DepartureSensor));
        }

        [Description("下层到位光电")]
        public bool LowerPositionSensor
        {
            get => GetInputStat(nameof(LowerPositionSensor));
        }

        [Description("下层离开光电")]
        public bool LowerDepartureSensor
        {
            get => GetInputStat(nameof(LowerDepartureSensor));
        }

        [Description("工作位下降到位")]
        public bool WorkPositionDownSensor
        {
            get => GetInputStat(nameof(WorkPositionDownSensor));
        }

        [Description("工作位顶升到位")]
        public bool WorkPositionUpSensor
        {
            get => GetInputStat(nameof(WorkPositionUpSensor));
        }

        [Description("工作位防顶偏1")]
        public bool WorkPositionAntiTiltSensor1
        {
            get => GetInputStat(nameof(WorkPositionAntiTiltSensor1));
        }

        [Description("工作位防顶偏2")]
        public bool WorkPositionAntiTiltSensor2
        {
            get => GetInputStat(nameof(WorkPositionAntiTiltSensor2));
        }
        #endregion

        #region 模块2
        [Description("旋转到位")]
        public bool RotateInPlace
        {
            get => GetInputStat(nameof(RotateInPlace));
        }

        [Description("气压OK")]
        public bool AirPressureOK
        {
            get => GetInputStat(nameof(AirPressureOK));
        }

        [Description("下站上层要料")]
        public bool LowerStationUpperLayerNeedsMaterial
        {
            get => GetInputStat(nameof(LowerStationUpperLayerNeedsMaterial));
        }

        [Description("上站下层要料")]
        public bool UpperStationLowerLayerNeedsMaterial
        {
            get => GetInputStat(nameof(UpperStationLowerLayerNeedsMaterial));
        }

        [Description("不良螺丝")]
        public bool DefectiveScrews
        {
            get => GetInputStat(nameof(DefectiveScrews));
        }

        [Description("套筒选择器1")]
        public bool SocketSelector1
        {
            get => GetInputStat(nameof(SocketSelector1));
        }

        [Description("套筒选择器2")]
        public bool SocketSelector2
        {
            get => GetInputStat(nameof(SocketSelector2));
        }

        [Description("套筒选择器3")]
        public bool SocketSelector3
        {
            get => GetInputStat(nameof(SocketSelector3));
        }

        [Description("预压顶升到位")]
        public bool PreloadLiftInPlace
        {
            get => GetInputStat(nameof(PreloadLiftInPlace));
        }

        [Description("预压下降到位")]
        public bool PreloadDropInPlace
        {
            get => GetInputStat(nameof(PreloadDropInPlace));
        }

        [Description("预压限位左气缸顶升到位")]
        public bool PreloadLimitLeftCylinderLiftInPlace
        {
            get => GetInputStat(nameof(PreloadLimitLeftCylinderLiftInPlace));
        }

        [Description("预压限位左气缸下降到位")]
        public bool PreloadLimitLeftCylinderDropInPlace
        {
            get => GetInputStat(nameof(PreloadLimitLeftCylinderDropInPlace));
        }

        [Description("预压限位右气缸顶升到位")]
        public bool PreloadLimitRightCylinderLiftInPlace
        {
            get => GetInputStat(nameof(PreloadLimitRightCylinderLiftInPlace));
        }
        #endregion

        #region 模块3
        [Description("预压限位右气缸下降到位")]
        public bool PreloadLimitRightCylinderDropInPlace
        {
            get => GetInputStat(nameof(PreloadLimitRightCylinderDropInPlace));
        }

        [Description("预压工位滑台气缸伸出到位")]
        public bool PreloadPositionSliderCylinderExtendInPlace
        {
            get => GetInputStat(nameof(PreloadPositionSliderCylinderExtendInPlace));
        }

        [Description("预压工位滑台气缸缩回到位")]
        public bool PreloadPositionSliderCylinderRetractInPlace
        {
            get => GetInputStat(nameof(PreloadPositionSliderCylinderRetractInPlace));
        }

        [Description("预压工位左伸出接近到位")]
        public bool PreloadPositionLeftExtendCloseInPlace
        {
            get => GetInputStat(nameof(PreloadPositionLeftExtendCloseInPlace));
        }

        [Description("预压工位左缩回接近到位")]
        public bool PreloadPositionLeftRetractCloseInPlace
        {
            get => GetInputStat(nameof(PreloadPositionLeftRetractCloseInPlace));
        }

        [Description("预压工位右伸出接近到位")]
        public bool PreloadPositionRightExtendCloseInPlace
        {
            get => GetInputStat(nameof(PreloadPositionRightExtendCloseInPlace));
        }

        [Description("预压工位右缩回接近到位")]
        public bool PreloadPositionRightRetractCloseInPlace
        {
            get => GetInputStat(nameof(PreloadPositionRightRetractCloseInPlace));
        }

        [Description("真空发生器压力到位1")]
        public bool VacuumGeneratorPressureInPlace1
        {
            get => GetInputStat(nameof(VacuumGeneratorPressureInPlace1));
        }

        [Description("真空发生器压力到位2")]
        public bool VacuumGeneratorPressureInPlace2
        {
            get => GetInputStat(nameof(VacuumGeneratorPressureInPlace2));
        }

        [Description("真空发生器压力到位3")]
        public bool VacuumGeneratorPressureInPlace3
        {
            get => GetInputStat(nameof(VacuumGeneratorPressureInPlace3));
        }

        [Description("真空发生器压力到位4")]
        public bool VacuumGeneratorPressureInPlace4
        {
            get => GetInputStat(nameof(VacuumGeneratorPressureInPlace4));
        }

        [Description("取料工位上升按钮")]
        public bool PickupPositionRiseButton
        {
            get => GetInputStat(nameof(PickupPositionRiseButton));
        }

        [Description("取料工位下降按钮")]
        public bool PickupPositionDescendButton
        {
            get => GetInputStat(nameof(PickupPositionDescendButton));
        }

        [Description("取料工位吸盘产品有无光电")]
        public bool PickupPositionSuctionCupProductPresence
        {
            get => GetInputStat(nameof(PickupPositionSuctionCupProductPresence));
        }

        #endregion

        #region 模块4
        [Description("人工站上料机下入口对射")]
        public bool ManualStationFeedingMachineLowerEntrancePhotoelectric
        {
            get => GetInputStat(nameof(ManualStationFeedingMachineLowerEntrancePhotoelectric));
        }

        [Description("人工站上料机下出口对射")]
        public bool ManualStationFeedingMachineLowerExitPhotoelectric
        {
            get => GetInputStat(nameof(ManualStationFeedingMachineLowerExitPhotoelectric));
        }

        [Description("人工站上料机上入口对射")]
        public bool ManualStationFeedingMachineUpperEntrancePhotoelectric
        {
            get => GetInputStat(nameof(ManualStationFeedingMachineUpperEntrancePhotoelectric));
        }

        [Description("人工站上料机上出口对射")]
        public bool ManualStationFeedingMachineUpperExitPhotoelectric
        {
            get => GetInputStat(nameof(ManualStationFeedingMachineUpperExitPhotoelectric));
        }

        [Description("人工站上料机取料按钮")]
        public bool ManualStationFeedingMachinePickupButton
        {
            get => GetInputStat(nameof(ManualStationFeedingMachinePickupButton));
        }
        #endregion
    }
    public class HumanStationIoOut : IoManager {

        #region 模块1
        [Description("蜂鸣器")]
        public bool Buzzer
        {
            set => SetOutput(nameof(Buzzer), value);
            get => GetOutStat(nameof(Buzzer));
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

        [Description("红灯")]
        public bool RedLamp
        {
            set => SetOutput(nameof(RedLamp), value);
            get => GetOutStat(nameof(RedLamp));
        }

        [Description("照明灯")]
        public bool LightingLamp
        {
            set => SetOutput(nameof(LightingLamp), value);
            get => GetOutStat(nameof(LightingLamp));
        }

        [Description("线体上层倍速链")]
        public bool UpperSpeedChain
        {
            set => SetOutput(nameof(UpperSpeedChain), value);
            get => GetOutStat(nameof(UpperSpeedChain));
        }

        [Description("线体下层倍速链")]
        public bool LowerSpeedChain
        {
            set => SetOutput(nameof(LowerSpeedChain), value);
            get => GetOutStat(nameof(LowerSpeedChain));
        }

        [Description("上层要料")]
        public bool UpperMaterialRequest
        {
            set => SetOutput(nameof(UpperMaterialRequest), value);
            get => GetOutStat(nameof(UpperMaterialRequest));
        }

        [Description("下层要料")]
        public bool LowerMaterialRequest
        {
            set => SetOutput(nameof(LowerMaterialRequest), value);
            get => GetOutStat(nameof(LowerMaterialRequest));
        }

        [Description("工位旋转")]
        public bool WorkPositionRotation
        {
            set => SetOutput(nameof(WorkPositionRotation), value);
            get => GetOutStat(nameof(WorkPositionRotation));
        }
        /// <summary>
        /// 缓存位阻挡
        /// </summary>
        [Description("缓存位阻挡")]
        public bool CachePositionBlock
        {
            set => SetOutput(nameof(CachePositionBlock), value);
            get => GetOutStat(nameof(CachePositionBlock));
        }
        /// <summary>
        /// 工作位阻挡
        /// </summary>
        [Description("工作位阻挡")]
        public bool WorkPositionBlock
        {
            set => SetOutput(nameof(WorkPositionBlock), value);
            get => GetOutStat(nameof(WorkPositionBlock));
        }

        [Description("放行工位阻挡")]
        public bool ReleasePositionBlock
        {
            set => SetOutput(nameof(ReleasePositionBlock), value);
            get => GetOutStat(nameof(ReleasePositionBlock));
        }
        /// <summary>
        /// 工作位顶升
        /// </summary>
        [Description("工作位顶升")]
        public bool WorkPositionLifter
        {
            set => SetOutput(nameof(WorkPositionLifter), value);
            get => GetOutStat(nameof(WorkPositionLifter));
        }

        #endregion
        /// <summary>
        /// 工作位下降
        /// </summary>
        #region 模块2
        [Description("工作位下降")]
        public bool WorkPositionLower
        {
            set => SetOutput(nameof(WorkPositionLower), value);
            get => GetOutStat(nameof(WorkPositionLower));
        }

        [Description("下层阻挡")]
        public bool LowerPositionBlock
        {
            set => SetOutput(nameof(LowerPositionBlock), value);
            get => GetOutStat(nameof(LowerPositionBlock));
        }

        [Description("放行按钮灯1")]
        public bool ReleaseButtonLight1
        {
            set => SetOutput(nameof(ReleaseButtonLight1), value);
            get => GetOutStat(nameof(ReleaseButtonLight1));
        }

        [Description("放行按钮灯2")]
        public bool ReleaseButtonLight2
        {
            set => SetOutput(nameof(ReleaseButtonLight2), value);
            get => GetOutStat(nameof(ReleaseButtonLight2));
        }

        [Description("预压工位顶升")]
        public bool PrePressurePositionLifter
        {
            set => SetOutput(nameof(PrePressurePositionLifter), value);
            get => GetOutStat(nameof(PrePressurePositionLifter));
        }

        [Description("预压工位下降")]
        public bool PrePressurePositionLower
        {
            set => SetOutput(nameof(PrePressurePositionLower), value);
            get => GetOutStat(nameof(PrePressurePositionLower));
        }

        [Description("预压限位左气缸顶升")]
        public bool PrePressureLeftCylinderLifter
        {
            set => SetOutput(nameof(PrePressureLeftCylinderLifter), value);
            get => GetOutStat(nameof(PrePressureLeftCylinderLifter));
        }

        [Description("预压限位左气缸下降")]
        public bool PrePressureLeftCylinderLower
        {
            set => SetOutput(nameof(PrePressureLeftCylinderLower), value);
            get => GetOutStat(nameof(PrePressureLeftCylinderLower));
        }

        [Description("预压限位右气缸顶升")]
        public bool PrePressureRightCylinderLifter
        {
            set => SetOutput(nameof(PrePressureRightCylinderLifter), value);
            get => GetOutStat(nameof(PrePressureRightCylinderLifter));
        }

        [Description("预压限位右气缸下降")]
        public bool PrePressureRightCylinderLower
        {
            set => SetOutput(nameof(PrePressureRightCylinderLower), value);
            get => GetOutStat(nameof(PrePressureRightCylinderLower));
        }

        [Description("预压工位滑台气缸伸出")]
        public bool PrePressureSlideCylinderExtend
        {
            set => SetOutput(nameof(PrePressureSlideCylinderExtend), value);
            get => GetOutStat(nameof(PrePressureSlideCylinderExtend));
        }

        [Description("预压工位滑台气缸缩回")]
        public bool PrePressureSlideCylinderRetract
        {
            set => SetOutput(nameof(PrePressureSlideCylinderRetract), value);
            get => GetOutStat(nameof(PrePressureSlideCylinderRetract));
        }

        #endregion

        #region 模块3
        [Description("真空发生器1吸")]
        public bool VacuumGenerator1Suck
        {
            set => SetOutput(nameof(VacuumGenerator1Suck), value);
            get => GetOutStat(nameof(VacuumGenerator1Suck));
        }

        [Description("真空发生器1破")]
        public bool VacuumGenerator1Break
        {
            set => SetOutput(nameof(VacuumGenerator1Break), value);
            get => GetOutStat(nameof(VacuumGenerator1Break));
        }

        [Description("真空发生器2吸")]
        public bool VacuumGenerator2Suck
        {
            set => SetOutput(nameof(VacuumGenerator2Suck), value);
            get => GetOutStat(nameof(VacuumGenerator2Suck));
        }

        [Description("真空发生器2破")]
        public bool VacuumGenerator2Break
        {
            set => SetOutput(nameof(VacuumGenerator2Break), value);
            get => GetOutStat(nameof(VacuumGenerator2Break));
        }

        [Description("真空发生器3吸")]
        public bool VacuumGenerator3Suck
        {
            set => SetOutput(nameof(VacuumGenerator3Suck), value);
            get => GetOutStat(nameof(VacuumGenerator3Suck));
        }

        [Description("真空发生器3破")]
        public bool VacuumGenerator3Break
        {
            set => SetOutput(nameof(VacuumGenerator3Break), value);
            get => GetOutStat(nameof(VacuumGenerator3Break));
        }

        [Description("真空发生器4吸")]
        public bool VacuumGenerator4Suck
        {
            set => SetOutput(nameof(VacuumGenerator4Suck), value);
            get => GetOutStat(nameof(VacuumGenerator4Suck));
        }

        [Description("真空发生器4破")]
        public bool VacuumGenerator4Break
        {
            set => SetOutput(nameof(VacuumGenerator4Break), value);
            get => GetOutStat(nameof(VacuumGenerator4Break));
        }

        [Description("人工站上料机红灯")]
        public bool ManualStationFeedingMachineRedLamp
        {
            set => SetOutput(nameof(ManualStationFeedingMachineRedLamp), value);
            get => GetOutStat(nameof(ManualStationFeedingMachineRedLamp));
        }

        [Description("人工站上料机黄灯")]
        public bool ManualStationFeedingMachineYellowLamp
        {
            set => SetOutput(nameof(ManualStationFeedingMachineYellowLamp), value);
            get => GetOutStat(nameof(ManualStationFeedingMachineYellowLamp));
        }

        [Description("人工站上料机绿灯")]
        public bool ManualStationFeedingMachineGreenLamp
        {
            set => SetOutput(nameof(ManualStationFeedingMachineGreenLamp), value);
            get => GetOutStat(nameof(ManualStationFeedingMachineGreenLamp));
        }

        [Description("人工站上料机上层倍速链")]
        public bool ManualStationFeedingMachineUpperSpeedChain
        {
            set => SetOutput(nameof(ManualStationFeedingMachineUpperSpeedChain), value);
            get => GetOutStat(nameof(ManualStationFeedingMachineUpperSpeedChain));
        }

        [Description("人工站上料机下层倍速链")]
        public bool ManualStationFeedingMachineLowerSpeedChain
        {
            set => SetOutput(nameof(ManualStationFeedingMachineLowerSpeedChain), value);
            get => GetOutStat(nameof(ManualStationFeedingMachineLowerSpeedChain));
        }

        // 空白部分保留不用处理

        #endregion

        public HumanStationIoOut() {

            //添加互锁
            if (!IoManager.IOMuex.ContainsKey(nameof(PrePressurePositionLifter)))
            {
                IoManager.IOMuex.Add(
                    nameof(PrePressurePositionLifter),
                    nameof(PrePressurePositionLower));
            }

            if (!IoManager.IOMuex.ContainsKey(nameof(PrePressurePositionLower)))
            {
                IoManager.IOMuex.Add(
                    nameof(PrePressurePositionLower),
                    nameof(PrePressurePositionLifter));
            }

            if (!IoManager.IOMuex.ContainsKey(nameof(PrePressureSlideCylinderExtend)))
            {
                IoManager.IOMuex.Add(
                    nameof(PrePressureSlideCylinderExtend),
                    nameof(PrePressureSlideCylinderRetract));
            }

            if (!IoManager.IOMuex.ContainsKey(nameof(PrePressureSlideCylinderRetract)))
            {
                IoManager.IOMuex.Add(
                    nameof(PrePressureSlideCylinderRetract),
                    nameof(PrePressureSlideCylinderExtend));
            }
        }
    }
}
