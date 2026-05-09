using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.IOModle {

    public class AixsScrewIoIn : IoManager {

        [Description("急停")]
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
        public bool FrontDoorLockEngaged {
            get => GetInputStat(nameof(FrontDoorLockEngaged));
        }
        [Description("后门锁吸合状态")]
        public bool RearDoorLockEngaged {
            get => GetInputStat(nameof(RearDoorLockEngaged));
        }
        [Description("上游上层请求进料")]
        public bool UpperLayerUpstreamRequestMaterial {
            get => GetInputStat(nameof(UpperLayerUpstreamRequestMaterial));
        }
        [Description("下游上层允许出料")]
        public bool DownstreamUpperLayerAllowDischarge {
            get => GetInputStat(nameof(DownstreamUpperLayerAllowDischarge));
        }
        [Description("下游上层出料完成")]
        public bool DownstreamUpperLayerDischargeComplete {
            get => GetInputStat(nameof(DownstreamUpperLayerDischargeComplete));
        }
        [Description("下游下层请求进料")]
        public bool DownstreamLowerLayerRequestMaterial {
            get => GetInputStat(nameof(DownstreamLowerLayerRequestMaterial));
        }
        [Description("上游下层允许出料")]
        public bool UpstreamLowerLayerAllowDischarge {
            get => GetInputStat(nameof(UpstreamLowerLayerAllowDischarge));
        }
        [Description("上游下层出料完成")]
        public bool UpstreamLowerLayerDischargeComplete {
            get => GetInputStat(nameof(UpstreamLowerLayerDischargeComplete));
        }
        [Description("上层缓存位前光电")]
        public bool UpperLayerBufferPositionFrontPhotoelectric {
            get => GetInputStat(nameof(UpperLayerBufferPositionFrontPhotoelectric));
        }
        [Description("上层缓存位后光电")]
        public bool UpperLayerBufferPositionRearPhotoelectric {
            get => GetInputStat(nameof(UpperLayerBufferPositionRearPhotoelectric));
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
        public bool WorkPositionLiftingWorkPosition {
            get => GetInputStat(nameof(WorkPositionLiftingWorkPosition));
        }
        [Description("工作位顶升防顶偏1")]
        public bool WorkPositionLiftingPreventTopOffset1 {
            get => GetInputStat(nameof(WorkPositionLiftingPreventTopOffset1));
        }
        [Description("工作位顶升防顶偏2")]
        public bool WorkPositionLiftingPreventTopOffset2 {
            get => GetInputStat(nameof(WorkPositionLiftingPreventTopOffset2));
        }
        [Description("下层阻挡前光电")]
        public bool LowerLayerBlockingFrontPhotoelectric {
            get => GetInputStat(nameof(LowerLayerBlockingFrontPhotoelectric));
        }
        [Description("下层阻挡后光电")]
        public bool LowerLayerBlockingRearPhotoelectric {
            get => GetInputStat(nameof(LowerLayerBlockingRearPhotoelectric));
        }
        [Description("螺丝枪吸钉气缸原位")]
        public bool ScrewGunSuctionNailCylinderInitialPosition {
            get => GetInputStat(nameof(ScrewGunSuctionNailCylinderInitialPosition));
        }
        [Description("螺丝枪吸钉气缸工位")]
        public bool ScrewGunSuctionNailCylinderWorkPosition {
            get => GetInputStat(nameof(ScrewGunSuctionNailCylinderWorkPosition));
        }
        [Description("螺丝枪拧紧气缸原位")]
        public bool ScrewGunTighteningCylinderInitialPosition {
            get => GetInputStat(nameof(ScrewGunTighteningCylinderInitialPosition));
        }
        [Description("螺丝枪拧紧气缸工位")]
        public bool ScrewGunTighteningCylinderWorkPosition {
            get => GetInputStat(nameof(ScrewGunTighteningCylinderWorkPosition));
        }
        [Description("螺丝枪摆臂气缸原位")]
        public bool ScrewGunSwingArmCylinderInitialPosition {
            get => GetInputStat(nameof(ScrewGunSwingArmCylinderInitialPosition));
        }
        [Description("螺丝枪摆臂气缸工位")]
        public bool ScrewGunSwingArmCylinderWorkPosition {
            get => GetInputStat(nameof(ScrewGunSwingArmCylinderWorkPosition));
        }
        [Description("螺丝枪夹持块气缸原位")]
        public bool ScrewGunClampingBlockCylinderInitialPosition {
            get => GetInputStat(nameof(ScrewGunClampingBlockCylinderInitialPosition));
        }
        [Description("螺丝枪夹持块气缸工位")]
        public bool ScrewGunClampingBlockCylinderWorkPosition {
            get => GetInputStat(nameof(ScrewGunClampingBlockCylinderWorkPosition));
        }
        [Description("螺丝枪落料检测")]
        public bool ScrewGunMaterialFallingDetection {
            get => GetInputStat(nameof(ScrewGunMaterialFallingDetection));
        }
        [Description("螺丝枪压力检测")]
        public bool ScrewGunPressureDetection {
            get => GetInputStat(nameof(ScrewGunPressureDetection));
        }
        [Description("供钉机备料完成A")]
        public bool NailingMachineMaterialPreparationCompleteA {
            get => GetInputStat(nameof(NailingMachineMaterialPreparationCompleteA));
        }
        [Description("供钉机故障信号")]
        public bool NailingMachineFaultSignal {
            get => GetInputStat(nameof(NailingMachineFaultSignal));
        }
        [Description("供钉机运行信号")]
        public bool NailingMachineRunningSignal {
            get => GetInputStat(nameof(NailingMachineRunningSignal));
        }
        [Description("清洁模块落料检测A")]
        public bool CleaningModuleMaterialFallingDetectionA {
            get => GetInputStat(nameof(CleaningModuleMaterialFallingDetectionA));
        }
        [Description("清洁模块落料检测B")]
        public bool CleaningModuleMaterialFallingDetectionB {
            get => GetInputStat(nameof(CleaningModuleMaterialFallingDetectionB));
        }
        [Description("清洁模块清洁气缸原位传感器")]
        public bool CleaningModuleCleaningCylinderInitialPositionSensor {
            get => GetInputStat(nameof(CleaningModuleCleaningCylinderInitialPositionSensor));
        }
        [Description("清洁模块清洁气缸工位传感器")]
        public bool CleaningModuleCleaningCylinderWorkPositionSensor {
            get => GetInputStat(nameof(CleaningModuleCleaningCylinderWorkPositionSensor));
        }
        [Description("供钉机长短钉落料检测A")]
        public bool NailingMachineLongShortNailMaterialFallingDetectionA {
            get => GetInputStat(nameof(NailingMachineLongShortNailMaterialFallingDetectionA));
        }
        [Description("供钉机长短钉检测A")]
        public bool NailingMachineLongShortNailDetectionA {
            get => GetInputStat(nameof(NailingMachineLongShortNailDetectionA));
        }
        [Description("供钉机长短钉检测B")]
        public bool NailingMachineLongShortNailDetectionB {
            get => GetInputStat(nameof(NailingMachineLongShortNailDetectionB));
        }
        [Description("供钉机长短钉落料检测B")]
        public bool NailingMachineLongShortNailMaterialFallingDetectionB {
            get => GetInputStat(nameof(NailingMachineLongShortNailMaterialFallingDetectionB));
        }
        [Description("供钉机长短钉落料检测C")]
        public bool NailingMachineLongShortNailMaterialFallingDetectionC {
            get => GetInputStat(nameof(NailingMachineLongShortNailMaterialFallingDetectionC));
        }
        [Description("长短钉夹持气缸原位传感器")]
        public bool LongShortNailClampingCylinderInitialPositionSensor {
            get => GetInputStat(nameof(LongShortNailClampingCylinderInitialPositionSensor));
        }
        [Description("长短钉夹持气缸工位传感器")]
        public bool LongShortNailClampingCylinderWorkPositionSensor {
            get => GetInputStat(nameof(LongShortNailClampingCylinderWorkPositionSensor));
        }
        [Description("长短钉分料气缸A原位传感器")]
        public bool LongShortNailFeedingCylinderAInitialPositionSensor {
            get => GetInputStat(nameof(LongShortNailFeedingCylinderAInitialPositionSensor));
        }
        [Description("长短钉分料气缸A工位传感器")]
        public bool LongShortNailFeedingCylinderAWorkPositionSensor {
            get => GetInputStat(nameof(LongShortNailFeedingCylinderAWorkPositionSensor));
        }
        [Description("供钉机缺钉信号")]
        public bool NailingMachineShortage {
            get => GetInputStat(nameof(NailingMachineShortage));
        }
        [Description("上层工作位前光电2")]
        public bool UpperLayerWorkPositionFrontPhotoelectric2 {
            get => GetInputStat(nameof(UpperLayerWorkPositionFrontPhotoelectric2));
        }
        [Description("上层返工工位光电3")]
        public bool UpperLayerReworkPositionPhotoelectric3 {
            get => GetInputStat(nameof(UpperLayerReworkPositionPhotoelectric3));
        }
        [Description("上层返工工位光电4")]
        public bool UpperLayerReworkPositionPhotoelectric4 {
            get => GetInputStat(nameof(UpperLayerReworkPositionPhotoelectric4));
        }
        [Description("顶升移栽气缸初始位")]
        public bool LiftingTransplantCylinderInitialPosition {
            get => GetInputStat(nameof(LiftingTransplantCylinderInitialPosition));
        }
        [Description("顶升移栽气缸工作位")]
        public bool LiftingTransplantCylinderWorkPosition {
            get => GetInputStat(nameof(LiftingTransplantCylinderWorkPosition));
        }
        [Description("NG产品确认按钮")]
        public bool NGProductConfirmationButton {
            get => GetInputStat(nameof(NGProductConfirmationButton));
        }
        [Description("NG物料盒子1")]
        public bool NGMaterialBox1 {
            get => GetInputStat(nameof(NGMaterialBox1));
        }
        [Description("NG物料盒子2")]
        public bool NGMaterialBox2 {
            get => GetInputStat(nameof(NGMaterialBox2));
        }
        [Description("工装确认信号1")]
        public bool FixtureConfirmationSignal1 {
            get => GetInputStat(nameof(FixtureConfirmationSignal1));
        }
        [Description("工装确认信号2")]
        public bool FixtureConfirmationSignal2 {
            get => GetInputStat(nameof(FixtureConfirmationSignal2));
        }
        [Description("工装确认信号3")]
        public bool FixtureConfirmationSignal3 {
            get => GetInputStat(nameof(FixtureConfirmationSignal3));
        }
        [Description("工装确认信号4")]
        public bool FixtureConfirmationSignal4 {
            get => GetInputStat(nameof(FixtureConfirmationSignal4));
        }
    }
    public class AixsScrewIoOut : IoManager {

        public AixsScrewIoOut() {

            #region 夹持工位 & 原位
            if (!IoManager.IOMuex.ContainsKey(nameof(ScrewGunGripperCylHomePos))) {
                IoManager.IOMuex.Add(
                    nameof(ScrewGunGripperCylHomePos),
                    nameof(ScrewGunGripperCylWorkingPos));
            }

            if (!IoManager.IOMuex.ContainsKey(nameof(ScrewGunGripperCylWorkingPos))) {
                IoManager.IOMuex.Add(
                    nameof(ScrewGunGripperCylWorkingPos),
                    nameof(ScrewGunGripperCylHomePos));
            }
            #endregion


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
        public bool PowerIndicatorLight {
            set => SetOutput(nameof(PowerIndicatorLight), value);
            get => GetOutStat(nameof(PowerIndicatorLight));
        }

        [Description("前门锁吸合动作")]
        public bool FrontDoorLockAction {
            set => SetOutput(nameof(FrontDoorLockAction), value);
            get => GetOutStat(nameof(FrontDoorLockAction));
        }

        [Description("后门锁吸合动作")]
        public bool BackDoorLockAction {
            set => SetOutput(nameof(BackDoorLockAction), value);
            get => GetOutStat(nameof(BackDoorLockAction));
        }

        [Description("上游上层允许进料")]
        public bool UpstreamUpperLayerAllowFeed {
            set => SetOutput(nameof(UpstreamUpperLayerAllowFeed), value);
            get => GetOutStat(nameof(UpstreamUpperLayerAllowFeed));
        }

        [Description("上游上层进料完成")]
        public bool UpstreamUpperLayerFeedComplete {
            set => SetOutput(nameof(UpstreamUpperLayerFeedComplete), value);
            get => GetOutStat(nameof(UpstreamUpperLayerFeedComplete));
        }

        [Description("下游上层请求放料")]
        public bool DownstreamUpperLayerRequestDischarge {
            set => SetOutput(nameof(DownstreamUpperLayerRequestDischarge), value);
            get => GetOutStat(nameof(DownstreamUpperLayerRequestDischarge));
        }

        [Description("下游下层允许进料")]
        public bool DownstreamLowerLayerAllowFeed {
            set => SetOutput(nameof(DownstreamLowerLayerAllowFeed), value);
            get => GetOutStat(nameof(DownstreamLowerLayerAllowFeed));
        }

        [Description("下游下层进料完成")]
        public bool DownstreamLowerLayerFeedComplete {
            set => SetOutput(nameof(DownstreamLowerLayerFeedComplete), value);
            get => GetOutStat(nameof(DownstreamLowerLayerFeedComplete));
        }

        [Description("上游下层请求出料")]
        public bool UpstreamLowerLayerRequestDischarge {
            set => SetOutput(nameof(UpstreamLowerLayerRequestDischarge), value);
            get => GetOutStat(nameof(UpstreamLowerLayerRequestDischarge));
        }

        [Description("上层工作位阻挡动作")]
        public bool UpperWorkstationBlockAction {
            set => SetOutput(nameof(UpperWorkstationBlockAction), value);
            get => GetOutStat(nameof(UpperWorkstationBlockAction));
        }

        [Description("上层缓存位阻挡动作")]
        public bool UpperBufferBlockAction {
            set => SetOutput(nameof(UpperBufferBlockAction), value);
            get => GetOutStat(nameof(UpperBufferBlockAction));
        }

        [Description("上层工作位顶升动作")]
        public bool UpperWorkstationLiftAction {
            set => SetOutput(nameof(UpperWorkstationLiftAction), value);
            get => GetOutStat(nameof(UpperWorkstationLiftAction));
        }

        [Description("上层工作位下降动作")]
        public bool UpperWorkstationLowerAction {
            set => SetOutput(nameof(UpperWorkstationLowerAction), value);
            get => GetOutStat(nameof(UpperWorkstationLowerAction));
        }

        [Description("上层倍速链动作")]
        public bool UpperSpeedChainAction {
            set => SetOutput(nameof(UpperSpeedChainAction), value);
            get => GetOutStat(nameof(UpperSpeedChainAction));
        }

        [Description("下层阻挡动作")]
        public bool LowerBlockAction {
            set => SetOutput(nameof(LowerBlockAction), value);
            get => GetOutStat(nameof(LowerBlockAction));
        }

        [Description("下层倍速链动作")]
        public bool LowerSpeedChainAction {
            set => SetOutput(nameof(LowerSpeedChainAction), value);
            get => GetOutStat(nameof(LowerSpeedChainAction));
        }

        [Description("螺丝枪吸钉气缸工作位")]
        public bool ScrewGunNailCylWorkingPos {
            set => SetOutput(nameof(ScrewGunNailCylWorkingPos), value);
            get => GetOutStat(nameof(ScrewGunNailCylWorkingPos));
        }

        [Description("螺丝枪吸钉气缸原点位")]
        public bool ScrewGunNailCylHomePos {
            set => SetOutput(nameof(ScrewGunNailCylHomePos), value);
            get => GetOutStat(nameof(ScrewGunNailCylHomePos));
        }

        [Description("螺丝枪拧紧气缸工作位")]
        public bool ScrewGunTightenCylWorkingPos {
            set => SetOutput(nameof(ScrewGunTightenCylWorkingPos), value);
            get => GetOutStat(nameof(ScrewGunTightenCylWorkingPos));
        }

        [Description("螺丝枪拧紧气缸原点位")]
        public bool ScrewGunTightenCylHomePos {
            set => SetOutput(nameof(ScrewGunTightenCylHomePos), value);
            get => GetOutStat(nameof(ScrewGunTightenCylHomePos));
        }

        [Description("螺丝枪摆臂气缸原位")]
        public bool ScrewGunSwingArmCylHomePos {
            set => SetOutput(nameof(ScrewGunSwingArmCylHomePos), value);
            get => GetOutStat(nameof(ScrewGunSwingArmCylHomePos));
        }

        [Description("螺丝枪摆臂气缸工位")]
        public bool ScrewGunSwingArmCylWorkingPos {
            set => SetOutput(nameof(ScrewGunSwingArmCylWorkingPos), value);
            get => GetOutStat(nameof(ScrewGunSwingArmCylWorkingPos));
        }

        [Description("螺丝枪夹持块气缸原位")]
        public bool ScrewGunGripperCylHomePos {
            set => SetOutput(nameof(ScrewGunGripperCylHomePos), value);
            get => GetOutStat(nameof(ScrewGunGripperCylHomePos));
        }

        [Description("螺丝枪夹持块气缸工位")]
        public bool ScrewGunGripperCylWorkingPos {
            set => SetOutput(nameof(ScrewGunGripperCylWorkingPos), value);
            get => GetOutStat(nameof(ScrewGunGripperCylWorkingPos));
        }

        [Description("螺丝枪真空阀开启")]
        public bool ScrewGunVacuumValveOn {
            set => SetOutput(nameof(ScrewGunVacuumValveOn), value);
            get => GetOutStat(nameof(ScrewGunVacuumValveOn));
        }

        [Description("电批空载速度信号")]
        public bool ControllerUnloaded {
            set => SetOutput(nameof(ControllerUnloaded), value);
            get => GetOutStat(nameof(ControllerUnloaded));
        }
        
        [Description("电批正转信号")]
        public bool ControllerForwardRotation {
            set => SetOutput(nameof(ControllerForwardRotation), value);
            get => GetOutStat(nameof(ControllerForwardRotation));
        }

        [Description("电批反转信号")]
        public bool ControllerReversal {
            set => SetOutput(nameof(ControllerReversal), value);
            get => GetOutStat(nameof(ControllerReversal));
        }

        [Description("供钉机吹料信号A")]
        public bool SupplyNailerBlowSignalA {
            set => SetOutput(nameof(SupplyNailerBlowSignalA), value);
            get => GetOutStat(nameof(SupplyNailerBlowSignalA));
        }

        [Description("供钉机远程复位")]
        public bool SupplyNailerRemoteReset {
            set => SetOutput(nameof(SupplyNailerRemoteReset), value);
            get => GetOutStat(nameof(SupplyNailerRemoteReset));
        }

        [Description("清洁模块落料吹气A")]
        public bool CleanModuleBlowAirADropMaterial {
            set => SetOutput(nameof(CleanModuleBlowAirADropMaterial), value);
            get => GetOutStat(nameof(CleanModuleBlowAirADropMaterial));
        }

        [Description("清洁模块清洁气缸原位")]
        public bool CleanModuleCleanCylinderHomePos {
            set => SetOutput(nameof(CleanModuleCleanCylinderHomePos), value);
            get => GetOutStat(nameof(CleanModuleCleanCylinderHomePos));
        }

        [Description("清洁模块清洁气缸工作位")]
        public bool CleanModuleCleanCylinderWorkingPos {
            set => SetOutput(nameof(CleanModuleCleanCylinderWorkingPos), value);
            get => GetOutStat(nameof(CleanModuleCleanCylinderWorkingPos));
        }

        [Description("清洁模块真空吸附")]
        public bool CleanModuleVacuumAdsorption {
            set => SetOutput(nameof(CleanModuleVacuumAdsorption), value);
            get => GetOutStat(nameof(CleanModuleVacuumAdsorption));
        }

        [Description("供钉机长短钉落料吹气A")]
        public bool SupplyNailerBlowAirADropNails {
            set => SetOutput(nameof(SupplyNailerBlowAirADropNails), value);
            get => GetOutStat(nameof(SupplyNailerBlowAirADropNails));
        }

        [Description("供钉机长短钉夹持气缸原位")]
        public bool SupplyNailerClampCylinderHomePos {
            set => SetOutput(nameof(SupplyNailerClampCylinderHomePos), value);
            get => GetOutStat(nameof(SupplyNailerClampCylinderHomePos));
        }

        [Description("供钉机长短钉夹持气缸工位")]
        public bool SupplyNailerClampCylinderWorkingPos {
            set => SetOutput(nameof(SupplyNailerClampCylinderWorkingPos), value);
            get => GetOutStat(nameof(SupplyNailerClampCylinderWorkingPos));
        }

        [Description("长短钉分料气缸A原位")]
        public bool NailFeedingCylinderAHomePos {
            set => SetOutput(nameof(NailFeedingCylinderAHomePos), value);
            get => GetOutStat(nameof(NailFeedingCylinderAHomePos));
        }

        [Description("长短钉分料气缸A工位")]
        public bool NailFeedingCylinderAWorkingPos {
            set => SetOutput(nameof(NailFeedingCylinderAWorkingPos), value);
            get => GetOutStat(nameof(NailFeedingCylinderAWorkingPos));
        }

        [Description("上层顶升移栽气缸升动作")]
        public bool UpperLayerLiftTransferCylinderUpAction {
            set => SetOutput(nameof(UpperLayerLiftTransferCylinderUpAction), value);
            get => GetOutStat(nameof(UpperLayerLiftTransferCylinderUpAction));
        }

        [Description("上层顶升移栽气缸缩动作")]
        public bool UpperLayerLiftTransferCylinderDownAction {
            set => SetOutput(nameof(UpperLayerLiftTransferCylinderDownAction), value);
            get => GetOutStat(nameof(UpperLayerLiftTransferCylinderDownAction));
        }

        [Description("上层移栽电动滚筒进料")]
        public bool UpperLayerTransferMotorRollerFeeding {
            set => SetOutput(nameof(UpperLayerTransferMotorRollerFeeding), value);
            get => GetOutStat(nameof(UpperLayerTransferMotorRollerFeeding));
        }

        [Description("上层移栽电动滚筒出料")]
        public bool UpperLayerTransferMotorRollerDischarge {
            set => SetOutput(nameof(UpperLayerTransferMotorRollerDischarge), value);
            get => GetOutStat(nameof(UpperLayerTransferMotorRollerDischarge));
        }

        [Description("上层返工位倍速链进料")]
        public bool UpperLayerReturnStationHighSpeedChainFeeding {
            set => SetOutput(nameof(UpperLayerReturnStationHighSpeedChainFeeding), value);
            get => GetOutStat(nameof(UpperLayerReturnStationHighSpeedChainFeeding));
        }

        [Description("上层返工位倍速链出料")]
        public bool UpperLayerReturnStationHighSpeedChainDischarge {
            set => SetOutput(nameof(UpperLayerReturnStationHighSpeedChainDischarge), value);
            get => GetOutStat(nameof(UpperLayerReturnStationHighSpeedChainDischarge));
        }
    }

}
