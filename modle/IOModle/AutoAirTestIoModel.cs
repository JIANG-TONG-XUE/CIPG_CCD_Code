using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.IOModle {
    
    public class AutoAirTestIoIn : IoManager {

        #region 输入定义1
        [Description("急停")]
        public bool EmcStopButton {
            get => GetInputStat(nameof(EmcStopButton));
        }

        [Description("总气压表检测")]
        public bool AirPressureCheck {
            get => GetInputStat(nameof(AirPressureCheck));
        }

        [Description("气密仪气压表检测")]
        public bool LeakTesterPressureCheck {
            get => GetInputStat(nameof(LeakTesterPressureCheck));
        }

        [Description("开始按钮1")]
        public bool StartButton1 {
            get => GetInputStat(nameof(StartButton1));
        }

        [Description("开始按钮2")]
        public bool StartButton2 {
            get => GetInputStat(nameof(StartButton2));
        }

        [Description("复位按钮")]
        public bool ResetButton {
            get => GetInputStat(nameof(ResetButton));
        }

        [Description("门锁1吸合状态")]
        public bool DoorLock1 {
            get => GetInputStat(nameof(DoorLock1));
        }

        [Description("门锁2吸合状态")]
        public bool DoorLock2 {
            get => GetInputStat(nameof(DoorLock2));
        }

        [Description("门锁3吸合状态")]
        public bool DoorLock3 {
            get => GetInputStat(nameof(DoorLock3));
        }

        [Description("门锁4吸合状态")]
        public bool DoorLock4 {
            get => GetInputStat(nameof(DoorLock4));
        }

        [Description("上游上层请求进料")]
        public bool UpstreamRequestMaterial {
            get => GetInputStat(nameof(UpstreamRequestMaterial));
        }

        [Description("下游上层允许出料")]
        public bool DownstreamAllowMaterial {
            get => GetInputStat(nameof(DownstreamAllowMaterial));
        }

        [Description("下游上层出料完成")]
        public bool DownstreamMaterialComplete {
            get => GetInputStat(nameof(DownstreamMaterialComplete));
        }

        [Description("下游下层请求进料")]
        public bool DownstreamRequestMaterial {
            get => GetInputStat(nameof(DownstreamRequestMaterial));
        }

        [Description("上游下层允许出料")]
        public bool UpstreamAllowMaterial {
            get => GetInputStat(nameof(UpstreamAllowMaterial));
        }

        [Description("上游下层出料完成")]
        public bool UpstreamMaterialComplete {
            get => GetInputStat(nameof(UpstreamMaterialComplete));
        }
        #endregion

        #region 输入定义2
        [Description("上层缓存位前到位光电")]
        public bool UpperCacheFrontSensor {
            get => GetInputStat(nameof(UpperCacheFrontSensor));
        }

        [Description("上层缓存位后到位光电")]
        public bool UpperCacheRearSensor {
            get => GetInputStat(nameof(UpperCacheRearSensor));
        }

        [Description("上层工作位接近光电")]
        public bool UpperWorkingPositionApproachSensor {
            get => GetInputStat(nameof(UpperWorkingPositionApproachSensor));
        }

        [Description("上层工作位到位光电")]
        public bool UpperWorkingPositionSensor {
            get => GetInputStat(nameof(UpperWorkingPositionSensor));
        }

        [Description("上层缓存位对射光电")]
        public bool UpperCacheBeamSensor {
            get => GetInputStat(nameof(UpperCacheBeamSensor));
        }

        [Description("上层工作位对射光电")]
        public bool UpperWorkingPositionBeamSensor {
            get => GetInputStat(nameof(UpperWorkingPositionBeamSensor));
        }

        [Description("上层流出位到位光电")]
        public bool UpperMaterialExitSensor {
            get => GetInputStat(nameof(UpperMaterialExitSensor));
        }

        [Description("上层流出位对射光电")]
        public bool UpperMaterialExitBeamSensor {
            get => GetInputStat(nameof(UpperMaterialExitBeamSensor));
        }

        [Description("工作位顶升初始位")]
        public bool WorkingPositionInitialLift {
            get => GetInputStat(nameof(WorkingPositionInitialLift));
        }

        [Description("工作位顶升工作位")]
        public bool WorkingPositionWorkingLift {
            get => GetInputStat(nameof(WorkingPositionWorkingLift));
        }

        [Description("工作位顶升防顶偏1")]
        public bool WorkingPositionAntiTopple1 {
            get => GetInputStat(nameof(WorkingPositionAntiTopple1));
        }

        [Description("工作位顶升防顶偏2")]
        public bool WorkingPositionAntiTopple2 {
            get => GetInputStat(nameof(WorkingPositionAntiTopple2));
        }

        [Description("下层阻挡前接近光电")]
        public bool LowerCatchFrontApproachSensor {
            get => GetInputStat(nameof(LowerCatchFrontApproachSensor));
        }

        [Description("下层阻挡后接近光电")]
        public bool LowerCatchBehindApproachSensor {
            get => GetInputStat(nameof(LowerCatchBehindApproachSensor));
        }
        #endregion

        #region 输入定义3
        [Description("测试站工作位阻挡后光电1")]
        public bool WorkStationBlockPhoto1 {
            get => GetInputStat(nameof(WorkStationBlockPhoto1));
        }

        [Description("测试站工作位后接近光电")]
        public bool WorkStationProximityPhoto {
            get => GetInputStat(nameof(WorkStationProximityPhoto));
        }

        [Description("测试站工作位顶升伸状态")]
        public bool WorkStationLiftExtended {
            get => GetInputStat(nameof(WorkStationLiftExtended));
        }

        [Description("测试站工作位顶升缩状态")]
        public bool WorkStationLiftRetracted {
            get => GetInputStat(nameof(WorkStationLiftRetracted));
        }

        [Description("测试站工作位顶升防顶偏1")]
        public bool WorkStationLiftAntiTilt1 {
            get => GetInputStat(nameof(WorkStationLiftAntiTilt1));
        }

        [Description("测试站工作位顶升防顶偏2")]
        public bool WorkStationLiftAntiTilt2 {
            get => GetInputStat(nameof(WorkStationLiftAntiTilt2));
        }

        [Description("测试架预压气缸伸状态")]
        public bool TestFramePrepressCylinderExtended {
            get => GetInputStat(nameof(TestFramePrepressCylinderExtended));
        }

        [Description("测试架预压气缸缩状态")]
        public bool TestFramePrepressCylinderRetracted {
            get => GetInputStat(nameof(TestFramePrepressCylinderRetracted));
        }

        [Description("测试架接插件对插在位检测A")]
        public bool TestFrameConnectorPositionCheckA {
            get => GetInputStat(nameof(TestFrameConnectorPositionCheckA));
        }

        [Description("测试架接插件对插在位检测B")]
        public bool TestFrameConnectorPositionCheckB {
            get => GetInputStat(nameof(TestFrameConnectorPositionCheckB));
        }

        [Description("测试架接插件对插在位检测C")]
        public bool TestFrameConnectorPositionCheckC {
            get => GetInputStat(nameof(TestFrameConnectorPositionCheckC));
        }

        [Description("测试架接插件对插在位检测D")]
        public bool TestFrameConnectorPositionCheckD {
            get => GetInputStat(nameof(TestFrameConnectorPositionCheckD));
        }
        #endregion

        #region 输入定义4
        [Description("测试架接插件对接气缸伸状态A-1")]
        public bool TestStandConnectorExtendA1 {
            get => GetInputStat(nameof(TestStandConnectorExtendA1));
        }

        [Description("测试架接插件对接气缸缩动作A-1")]
        public bool TestStandConnectorRetractA1 {
            get => GetInputStat(nameof(TestStandConnectorRetractA1));
        }

        [Description("测试架接插件对接气缸伸状态A-2")]
        public bool TestStandConnectorExtendA2 {
            get => GetInputStat(nameof(TestStandConnectorExtendA2));
        }

        [Description("测试架接插件对接气缸缩动作A-2")]
        public bool TestStandConnectorRetractA2 {
            get => GetInputStat(nameof(TestStandConnectorRetractA2));
        }

        [Description("测试架接插件对接气缸伸状态A-3")]
        public bool TestStandConnectorExtendA3 {
            get => GetInputStat(nameof(TestStandConnectorExtendA3));
        }

        [Description("测试架接插件对接气缸缩动作A-3")]
        public bool TestStandConnectorRetractA3 {
            get => GetInputStat(nameof(TestStandConnectorRetractA3));
        }

        [Description("测试架接插件对接气缸伸状态A-4")]
        public bool TestStandConnectorExtendA4 {
            get => GetInputStat(nameof(TestStandConnectorExtendA4));
        }

        [Description("测试架接插件对接气缸缩动作A-4")]
        public bool TestStandConnectorRetractA4 {
            get => GetInputStat(nameof(TestStandConnectorRetractA4));
        }

        [Description("测试架接插件对接气缸伸状态A-5")]
        public bool TestStandConnectorExtendA5 {
            get => GetInputStat(nameof(TestStandConnectorExtendA5));
        }

        [Description("测试架接插件对接气缸缩动作A-5")]
        public bool TestStandConnectorRetractA5 {
            get => GetInputStat(nameof(TestStandConnectorRetractA5));
        }

        [Description("测试架接插件对接气缸伸状态A-6")]
        public bool TestStandConnectorExtendA6 {
            get => GetInputStat(nameof(TestStandConnectorExtendA6));
        }

        [Description("测试架接插件对接气缸缩动作A-6")]
        public bool TestStandConnectorRetractA6 {
            get => GetInputStat(nameof(TestStandConnectorRetractA6));
        }
        [Description("测试架接插件对接气缸伸状态A-7")]
        public bool TestStandConnectorExtendA7 {
            get => GetInputStat(nameof(TestStandConnectorExtendA7));
        }

        [Description("测试架接插件对接气缸缩动作A-7")]
        public bool TestStandConnectorRetractA7 {
            get => GetInputStat(nameof(TestStandConnectorRetractA7));
        }

        [Description("测试架接插件对接气缸伸状态A-8")]
        public bool TestStandConnectorExtendA8 {
            get => GetInputStat(nameof(TestStandConnectorExtendA8));
        }

        [Description("测试架接插件对接气缸缩动作A-8")]
        public bool TestStandConnectorRetractA8 {
            get => GetInputStat(nameof(TestStandConnectorRetractA8));
        }
        #endregion

        #region 输入定义5
        [Description("测试架接插件对接气缸伸状态B-1")]
        public bool DockingCylinderExtendB1 {
            get => GetInputStat(nameof(DockingCylinderExtendB1));
        }

        [Description("测试架接插件对接气缸缩动作B-1")]
        public bool DockingCylinderRetractB1 {
            get => GetInputStat(nameof(DockingCylinderRetractB1));
        }

        [Description("测试架接插件对接气缸伸状态B-2")]
        public bool DockingCylinderExtendB2 {
            get => GetInputStat(nameof(DockingCylinderExtendB2));
        }

        [Description("测试架接插件对接气缸缩动作B-2")]
        public bool DockingCylinderRetractB2 {
            get => GetInputStat(nameof(DockingCylinderRetractB2));
        }

        [Description("测试架接插件对接气缸伸状态B-3")]
        public bool DockingCylinderExtendB3 {
            get => GetInputStat(nameof(DockingCylinderExtendB3));
        }

        [Description("测试架接插件对接气缸缩动作B-3")]
        public bool DockingCylinderRetractB3 {
            get => GetInputStat(nameof(DockingCylinderRetractB3));
        }

        [Description("测试架接插件对接气缸伸状态B-4")]
        public bool DockingCylinderExtendB4 {
            get => GetInputStat(nameof(DockingCylinderExtendB4));
        }

        [Description("测试架接插件对接气缸缩动作B-4")]
        public bool DockingCylinderRetractB4 {
            get => GetInputStat(nameof(DockingCylinderRetractB4));
        }

        [Description("测试架接插件对接气缸伸状态B-5")]
        public bool DockingCylinderExtendB5 {
            get => GetInputStat(nameof(DockingCylinderExtendB5));
        }

        [Description("测试架接插件对接气缸缩动作B-5")]
        public bool DockingCylinderRetractB5 {
            get => GetInputStat(nameof(DockingCylinderRetractB5));
        }

        [Description("测试架接插件对接气缸伸状态B-6")]
        public bool DockingCylinderExtendB6 {
            get => GetInputStat(nameof(DockingCylinderExtendB6));
        }

        [Description("测试架接插件对接气缸缩动作B-6")]
        public bool DockingCylinderRetractB6 {
            get => GetInputStat(nameof(DockingCylinderRetractB6));
        }


        [Description("测试架接插件对接气缸伸状态B-7")]
        public bool DockingCylinderExtendB7 {
            get => GetInputStat(nameof(DockingCylinderExtendB7));
        }

        [Description("测试架接插件对接气缸缩动作B-7")]
        public bool DockingCylinderRetractB7 {
            get => GetInputStat(nameof(DockingCylinderRetractB7));
        }

        [Description("测试架接插件对接气缸伸状态B-8")]
        public bool DockingCylinderExtendB8 {
            get => GetInputStat(nameof(DockingCylinderExtendB8));
        }

        [Description("测试架接插件对接气缸缩动作B-6")]
        public bool DockingCylinderRetractB8 {
            get => GetInputStat(nameof(DockingCylinderRetractB8));
        }
        #endregion

        #region 输入定义6
        [Description("测试架接插件对接气缸伸状态C-1")]
        public bool ConnectorCylinderExtendC1 {
            get => GetInputStat(nameof(ConnectorCylinderExtendC1));
        }

        [Description("测试架接插件对接气缸缩动作C-1")]
        public bool ConnectorCylinderRetractC1 {
            get => GetInputStat(nameof(ConnectorCylinderRetractC1));
        }

        [Description("测试架接插件对接气缸伸状态C-2")]
        public bool ConnectorCylinderExtendC2 {
            get => GetInputStat(nameof(ConnectorCylinderExtendC2));
        }

        [Description("测试架接插件对接气缸缩动作C-2")]
        public bool ConnectorCylinderRetractC2 {
            get => GetInputStat(nameof(ConnectorCylinderRetractC2));
        }

        [Description("测试架接插件对接气缸伸状态C-3")]
        public bool ConnectorCylinderExtendC3 {
            get => GetInputStat(nameof(ConnectorCylinderExtendC3));
        }

        [Description("测试架接插件对接气缸缩动作C-3")]
        public bool ConnectorCylinderRetractC3 {
            get => GetInputStat(nameof(ConnectorCylinderRetractC3));
        }

        [Description("测试架接插件对接气缸伸状态C-4")]
        public bool ConnectorCylinderExtendC4 {
            get => GetInputStat(nameof(ConnectorCylinderExtendC4));
        }

        [Description("测试架接插件对接气缸缩动作C-4")]
        public bool ConnectorCylinderRetractC4 {
            get => GetInputStat(nameof(ConnectorCylinderRetractC4));
        }

        [Description("测试架接插件对接气缸缩动作C-5")]
        public bool ConnectorCylinderRetractC5 {
            get => GetInputStat(nameof(ConnectorCylinderRetractC5));
        }

        [Description("测试架接插件对接气缸伸状态C-6")]
        public bool ConnectorCylinderExtendC6 {
            get => GetInputStat(nameof(ConnectorCylinderExtendC6));
        }

        [Description("测试架接插件对接气缸缩动作C-6")]
        public bool ConnectorCylinderRetractC6 {
            get => GetInputStat(nameof(ConnectorCylinderRetractC6));
        }

        [Description("测试架接插件对接气缸伸状态C-7")]
        public bool ConnectorCylinderExtendC7 {
            get => GetInputStat(nameof(ConnectorCylinderExtendC7));
        }

        [Description("测试架接插件对接气缸缩动作C-7")]
        public bool ConnectorCylinderRetractC7 {
            get => GetInputStat(nameof(ConnectorCylinderRetractC7));
        }

        [Description("测试架接插件对接气缸伸状态C-8")]
        public bool ConnectorCylinderExtendC8 {
            get => GetInputStat(nameof(ConnectorCylinderExtendC8));
        }

        [Description("测试架接插件对接气缸缩动作C-8")]
        public bool ConnectorCylinderRetractC8 {
            get => GetInputStat(nameof(ConnectorCylinderRetractC8));
        }
        #endregion

        #region 输入定义7
        [Description("测试架接插件对接气缸伸状态D-1")]
        public bool ConnectorCylinderExtendD1 {
            get => GetInputStat(nameof(ConnectorCylinderExtendD1));
        }

        [Description("测试架接插件对接气缸缩动作D-1")]
        public bool ConnectorCylinderRetractD1 {
            get => GetInputStat(nameof(ConnectorCylinderRetractD1));
        }

        [Description("测试架接插件对接气缸伸状态D-2")]
        public bool ConnectorCylinderExtendD2 {
            get => GetInputStat(nameof(ConnectorCylinderExtendD2));
        }

        [Description("测试架接插件对接气缸缩动作D-2")]
        public bool ConnectorCylinderRetractD2 {
            get => GetInputStat(nameof(ConnectorCylinderRetractD2));
        }

        [Description("测试架接插件对接气缸伸状态D-3")]
        public bool ConnectorCylinderExtendD3 {
            get => GetInputStat(nameof(ConnectorCylinderExtendD3));
        }

        [Description("测试架接插件对接气缸缩动作D-3")]
        public bool ConnectorCylinderRetractD3 {
            get => GetInputStat(nameof(ConnectorCylinderRetractD3));
        }

        [Description("测试架接插件对接气缸伸状态D-4")]
        public bool ConnectorCylinderExtendD4 {
            get => GetInputStat(nameof(ConnectorCylinderExtendD4));
        }

        [Description("测试架接插件对接气缸缩动作D-4")]
        public bool ConnectorCylinderRetractD4 {
            get => GetInputStat(nameof(ConnectorCylinderRetractD4));
        }

        [Description("测试架接插件对接气缸伸状态D-5")]
        public bool ConnectorCylinderExtendD5 {
            get => GetInputStat(nameof(ConnectorCylinderExtendD5));
        }

        [Description("测试架接插件对接气缸缩动作D-5")]
        public bool ConnectorCylinderRetractD5 {
            get => GetInputStat(nameof(ConnectorCylinderRetractD5));
        }

        [Description("测试架接插件对接气缸伸状态D-6")]
        public bool ConnectorCylinderExtendD6 {
            get => GetInputStat(nameof(ConnectorCylinderExtendD6));
        }

        [Description("测试架接插件对接气缸缩动作D-6")]
        public bool ConnectorCylinderRetractD6 {
            get => GetInputStat(nameof(ConnectorCylinderRetractD6));
        }

        [Description("测试架接插件对接气缸伸状态D-7")]
        public bool ConnectorCylinderExtendD7 {
            get => GetInputStat(nameof(ConnectorCylinderExtendD7));
        }

        [Description("测试架接插件对接气缸缩动作D-7")]
        public bool ConnectorCylinderRetractD7 {
            get => GetInputStat(nameof(ConnectorCylinderRetractD7));
        }

        [Description("测试架接插件对接气缸伸状态D-8")]
        public bool ConnectorCylinderExtendD8 {
            get => GetInputStat(nameof(ConnectorCylinderExtendD8));
        }

        [Description("测试架接插件对接气缸缩动作D-8")]
        public bool ConnectorCylinderRetractD8 {
            get => GetInputStat(nameof(ConnectorCylinderRetractD8));
        }
        #endregion

        #region 新增输入
        [Description("气缸一夹紧状态")]
        public bool CylinderOneClampStatus
        {
            get => GetInputStat(nameof(CylinderOneClampStatus));
        }

        [Description("气缸二夹紧状态")]
        public bool CylinderTwoClampStatus
        {
            get => GetInputStat(nameof(CylinderTwoClampStatus));
        }

        [Description("气缸一缩回状态")]
        public bool CylinderOneRetractStatus
        {
            get => GetInputStat(nameof(CylinderOneRetractStatus));
        }

        [Description("气缸二缩回状态")]
        public bool CylinderTwoRetractStatus
        {
            get => GetInputStat(nameof(CylinderTwoRetractStatus));
        }

        [Description("顶升气缸过渡到位状态")]
        public bool LiftCylinderTransitionPositionStatus
        {
            get => GetInputStat(nameof(LiftCylinderTransitionPositionStatus));
        }
        #endregion
    }

    public class AutoAirTestIoOut : IoManager {

        #region 输出定义1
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

        [Description("开始按钮灯-1")]
        public bool StartButtonLight1 {
            set => SetOutput(nameof(StartButtonLight1), value);
            get => GetOutStat(nameof(StartButtonLight1));
        }

        [Description("开始按钮灯-2")]
        public bool StartButtonLight2 {
            set => SetOutput(nameof(StartButtonLight2), value);
            get => GetOutStat(nameof(StartButtonLight2));
        }

        [Description("门锁吸合动作-1")]
        public bool DoorLockAction1 {
            set => SetOutput(nameof(DoorLockAction1), value);
            get => GetOutStat(nameof(DoorLockAction1));
        }

        [Description("门锁吸合动作-2")]
        public bool DoorLockAction2 {
            set => SetOutput(nameof(DoorLockAction2), value);
            get => GetOutStat(nameof(DoorLockAction2));
        }

        [Description("门锁吸合动作-3")]
        public bool DoorLockAction3 {
            set => SetOutput(nameof(DoorLockAction3), value);
            get => GetOutStat(nameof(DoorLockAction3));
        }

        [Description("门锁吸合动作-4")]
        public bool DoorLockAction4 {
            set => SetOutput(nameof(DoorLockAction4), value);
            get => GetOutStat(nameof(DoorLockAction4));
        }

        [Description("上游上层允许进料")]
        public bool UpstreamTopLayerAllowFeed {
            set => SetOutput(nameof(UpstreamTopLayerAllowFeed), value);
            get => GetOutStat(nameof(UpstreamTopLayerAllowFeed));
        }

        [Description("上游上层进料完成")]
        public bool UpstreamTopLayerFeedComplete {
            set => SetOutput(nameof(UpstreamTopLayerFeedComplete), value);
            get => GetOutStat(nameof(UpstreamTopLayerFeedComplete));
        }

        [Description("下游上层请求放料")]
        public bool DownstreamTopLayerRequestUnload {
            set => SetOutput(nameof(DownstreamTopLayerRequestUnload), value);
            get => GetOutStat(nameof(DownstreamTopLayerRequestUnload));
        }

        [Description("下游下层允许进料")]
        public bool DownstreamBottomLayerAllowFeed {
            set => SetOutput(nameof(DownstreamBottomLayerAllowFeed), value);
            get => GetOutStat(nameof(DownstreamBottomLayerAllowFeed));
        }

        [Description("下游下层进料完成")]
        public bool DownstreamBottomLayerFeedComplete {
            set => SetOutput(nameof(DownstreamBottomLayerFeedComplete), value);
            get => GetOutStat(nameof(DownstreamBottomLayerFeedComplete));
        }

        [Description("上游下层请求出料")]
        public bool UpstreamBottomLayerRequestUnload {
            set => SetOutput(nameof(UpstreamBottomLayerRequestUnload), value);
            get => GetOutStat(nameof(UpstreamBottomLayerRequestUnload));
        }
        #endregion

        #region 输出定义2
        [Description("上层工作位阻挡动作")]
        public bool UpperWorkPositionBlockAction {
            set => SetOutput(nameof(UpperWorkPositionBlockAction), value);
            get => GetOutStat(nameof(UpperWorkPositionBlockAction));
        }

        [Description("上层缓存位阻挡动作")]
        public bool UpperBufferPositionBlockAction {
            set => SetOutput(nameof(UpperBufferPositionBlockAction), value);
            get => GetOutStat(nameof(UpperBufferPositionBlockAction));
        }

        [Description("上层工作位顶升动作")]
        public bool UpperWorkPositionLiftAction {
            set => SetOutput(nameof(UpperWorkPositionLiftAction), value);
            get => GetOutStat(nameof(UpperWorkPositionLiftAction));
        }

        [Description("上层工作位下降动作")]
        public bool UpperWorkPositionLowerAction {
            set => SetOutput(nameof(UpperWorkPositionLowerAction), value);
            get => GetOutStat(nameof(UpperWorkPositionLowerAction));
        }

        [Description("上层倍速链动作")]
        public bool UpperSpeedChainAction {
            set => SetOutput(nameof(UpperSpeedChainAction), value);
            get => GetOutStat(nameof(UpperSpeedChainAction));
        }

        [Description("上层工作位缓冲阻挡伸动作")]
        public bool UpperWorkPositionBufferBlockExtendAction {
            set => SetOutput(nameof(UpperWorkPositionBufferBlockExtendAction), value);
            get => GetOutStat(nameof(UpperWorkPositionBufferBlockExtendAction));
        }

        [Description("上层工作位缓冲阻挡缩动作")]
        public bool UpperWorkPositionBufferBlockRetractAction {
            set => SetOutput(nameof(UpperWorkPositionBufferBlockRetractAction), value);
            get => GetOutStat(nameof(UpperWorkPositionBufferBlockRetractAction));
        }

        [Description("上层顶升位倍速链正转")]
        public bool UpperLiftSpeedChainForward {
            set => SetOutput(nameof(UpperLiftSpeedChainForward), value);
            get => GetOutStat(nameof(UpperLiftSpeedChainForward));
        }

        [Description("上层顶升位倍速链反转")]
        public bool UpperLiftSpeedChainReverse {
            set => SetOutput(nameof(UpperLiftSpeedChainReverse), value);
            get => GetOutStat(nameof(UpperLiftSpeedChainReverse));
        }

        [Description("抽真空启动")]
        public bool VacuumPumping
        {
            set => SetOutput(nameof(VacuumPumping), value);
            get => GetOutStat(nameof(VacuumPumping));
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
        #endregion

        #region 输出定义3
        [Description("测试站工作位倍速链正转")]
        public bool TestStationSpeedChainForward {
            set => SetOutput(nameof(TestStationSpeedChainForward), value);
            get => GetOutStat(nameof(TestStationSpeedChainForward));
        }

        [Description("测试站工作位倍速链反转")]
        public bool TestStationSpeedChainReverse {
            set => SetOutput(nameof(TestStationSpeedChainReverse), value);
            get => GetOutStat(nameof(TestStationSpeedChainReverse));
        }

        [Description("测试站工作位顶升升动作")]
        public bool TestStationLiftUp {
            set => SetOutput(nameof(TestStationLiftUp), value);
            get => GetOutStat(nameof(TestStationLiftUp));
        }

        [Description("测试站工作位顶升缩动作")]
        public bool TestStationLiftDown {
            set => SetOutput(nameof(TestStationLiftDown), value);
            get => GetOutStat(nameof(TestStationLiftDown));
        }

        [Description("测试架预压气缸升动作")]
        public bool TestBenchPreloadCylinderExtend {
            set => SetOutput(nameof(TestBenchPreloadCylinderExtend), value);
            get => GetOutStat(nameof(TestBenchPreloadCylinderExtend));
        }

        [Description("测试架预压气缸缩动作")]
        public bool TestBenchPreloadCylinderRetract {
            set => SetOutput(nameof(TestBenchPreloadCylinderRetract), value);
            get => GetOutStat(nameof(TestBenchPreloadCylinderRetract));
        }

        [Description("测试架电磁阀终端给气—区域A")]
        public bool TestBenchValveTerminalSupplyA {
            set => SetOutput(nameof(TestBenchValveTerminalSupplyA), value);
            get => GetOutStat(nameof(TestBenchValveTerminalSupplyA));
        }

        [Description("测试架电磁阀终端封气—区域A")]
        public bool TestBenchValveTerminalExhaustA {
            set => SetOutput(nameof(TestBenchValveTerminalExhaustA), value);
            get => GetOutStat(nameof(TestBenchValveTerminalExhaustA));
        }

        [Description("测试架电磁阀终端给气—区域B")]
        public bool TestBenchValveTerminalSupplyB {
            set => SetOutput(nameof(TestBenchValveTerminalSupplyB), value);
            get => GetOutStat(nameof(TestBenchValveTerminalSupplyB));
        }

        [Description("测试架电磁阀终端封气—区域B")]
        public bool TestBenchValveTerminalExhaustB {
            set => SetOutput(nameof(TestBenchValveTerminalExhaustB), value);
            get => GetOutStat(nameof(TestBenchValveTerminalExhaustB));
        }

        [Description("测试架电磁阀终端给气—区域C")]
        public bool TestBenchValveTerminalSupplyC {
            set => SetOutput(nameof(TestBenchValveTerminalSupplyC), value);
            get => GetOutStat(nameof(TestBenchValveTerminalSupplyC));
        }

        [Description("测试架电磁阀终端封气—区域C")]
        public bool TestBenchValveTerminalExhaustC {
            set => SetOutput(nameof(TestBenchValveTerminalExhaustC), value);
            get => GetOutStat(nameof(TestBenchValveTerminalExhaustC));
        }

        [Description("测试架电磁阀终端给气—区域D")]
        public bool TestBenchValveTerminalSupplyD {
            set => SetOutput(nameof(TestBenchValveTerminalSupplyD), value);
            get => GetOutStat(nameof(TestBenchValveTerminalSupplyD));
        }

        [Description("测试架电磁阀终端封气—区域D")]
        public bool TestBenchValveTerminalExhaustD {
            set => SetOutput(nameof(TestBenchValveTerminalExhaustD), value);
            get => GetOutStat(nameof(TestBenchValveTerminalExhaustD));
        }

        #endregion

        #region 输出定义4
        [Description("测试架接插件对接气缸伸动作A-1")]
        public bool TestBenchConnectorCylinderExtendA1 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendA1), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendA1));
        }

        [Description("测试架接插件对接气缸缩动作A-1")]
        public bool TestBenchConnectorCylinderRetractA1 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractA1), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractA1));
        }

        [Description("测试架接插件对接气缸伸动作A-2")]
        public bool TestBenchConnectorCylinderExtendA2 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendA2), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendA2));
        }

        [Description("测试架接插件对接气缸缩动作A-2")]
        public bool TestBenchConnectorCylinderRetractA2 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractA2), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractA2));
        }

        [Description("测试架接插件对接气缸伸动作A-3")]
        public bool TestBenchConnectorCylinderExtendA3 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendA3), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendA3));
        }

        [Description("测试架接插件对接气缸缩动作A-3")]
        public bool TestBenchConnectorCylinderRetractA3 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractA3), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractA3));
        }

        [Description("测试架接插件对接气缸伸动作A-4")]
        public bool TestBenchConnectorCylinderExtendA4 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendA4), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendA4));
        }

        [Description("测试架接插件对接气缸缩动作A-4")]
        public bool TestBenchConnectorCylinderRetractA4 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractA4), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractA4));
        }

        [Description("测试架接插件对接气缸伸动作A-5")]
        public bool TestBenchConnectorCylinderExtendA5 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendA5), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendA5));
        }

        [Description("测试架接插件对接气缸缩动作A-5")]
        public bool TestBenchConnectorCylinderRetractA5 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractA5), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractA5));
        }

        [Description("测试架接插件对接气缸伸动作A-6")]
        public bool TestBenchConnectorCylinderExtendA6 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendA6), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendA6));
        }

        [Description("测试架接插件对接气缸缩动作A-6")]
        public bool TestBenchConnectorCylinderRetractA6 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractA6), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractA6));
        }

        [Description("测试架接插件对接气缸伸动作A-7")]
        public bool TestBenchConnectorCylinderExtendA7 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendA7), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendA7));
        }

        [Description("测试架接插件对接气缸缩动作A-7")]
        public bool TestBenchConnectorCylinderRetractA7 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractA7), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractA7));
        }

        [Description("测试架接插件对接气缸伸动作A-8")]
        public bool TestBenchConnectorCylinderExtendA8 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendA8), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendA8));
        }

        [Description("测试架接插件对接气缸缩动作A-8")]
        public bool TestBenchConnectorCylinderRetractA8 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractA8), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractA8));
        }
        #endregion

        #region 输出定义5
        [Description("测试架接插件对接气缸伸动作B-1")]
        public bool TestBenchConnectorCylinderExtendB1 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendB1), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendB1));
        }

        [Description("测试架接插件对接气缸缩动作B-1")]
        public bool TestBenchConnectorCylinderRetractB1 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractB1), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractB1));
        }

        [Description("测试架接插件对接气缸伸动作B-2")]
        public bool TestBenchConnectorCylinderExtendB2 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendB2), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendB2));
        }

        [Description("测试架接插件对接气缸缩动作B-2")]
        public bool TestBenchConnectorCylinderRetractB2 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractB2), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractB2));
        }

        [Description("测试架接插件对接气缸伸动作B-3")]
        public bool TestBenchConnectorCylinderExtendB3 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendB3), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendB3));
        }

        [Description("测试架接插件对接气缸缩动作B-3")]
        public bool TestBenchConnectorCylinderRetractB3 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractB3), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractB3));
        }

        [Description("测试架接插件对接气缸伸动作B-4")]
        public bool TestBenchConnectorCylinderExtendB4 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendB4), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendB4));
        }

        [Description("测试架接插件对接气缸缩动作B-4")]
        public bool TestBenchConnectorCylinderRetractB4 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractB4), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractB4));
        }

        [Description("测试架接插件对接气缸伸动作B-5")]
        public bool TestBenchConnectorCylinderExtendB5 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendB5), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendB5));
        }

        [Description("测试架接插件对接气缸缩动作B-5")]
        public bool TestBenchConnectorCylinderRetractB5 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractB5), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractB5));
        }

        [Description("测试架接插件对接气缸伸动作B-6")]
        public bool TestBenchConnectorCylinderExtendB6 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendB6), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendB6));
        }

        [Description("测试架接插件对接气缸缩动作B-6")]
        public bool TestBenchConnectorCylinderRetractB6 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractB6), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractB6));
        }

        [Description("测试架接插件对接气缸伸动作B-7")]
        public bool TestBenchConnectorCylinderExtendB7 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendB7), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendB7));
        }

        [Description("测试架接插件对接气缸缩动作B-7")]
        public bool TestBenchConnectorCylinderRetractB7 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractB7), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractB7));
        }

        [Description("测试架接插件对接气缸伸动作B-8")]
        public bool TestBenchConnectorCylinderExtendB8 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendB8), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendB8));
        }

        [Description("测试架接插件对接气缸缩动作B-8")]
        public bool TestBenchConnectorCylinderRetractB8 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractB8), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractB8));
        }
        #endregion

        #region 输出定义6
        [Description("测试架接插件对接气缸伸动作C-1")]
        public bool TestBenchConnectorCylinderExtendC1 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendC1), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendC1));
        }

        [Description("测试架接插件对接气缸缩动作C-1")]
        public bool TestBenchConnectorCylinderRetractC1 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractC1), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractC1));
        }

        [Description("测试架接插件对接气缸伸动作C-2")]
        public bool TestBenchConnectorCylinderExtendC2 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendC2), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendC2));
        }

        [Description("测试架接插件对接气缸缩动作C-2")]
        public bool TestBenchConnectorCylinderRetractC2 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractC2), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractC2));
        }

        [Description("测试架接插件对接气缸伸动作C-3")]
        public bool TestBenchConnectorCylinderExtendC3 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendC3), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendC3));
        }

        [Description("测试架接插件对接气缸缩动作C-3")]
        public bool TestBenchConnectorCylinderRetractC3 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractC3), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractC3));
        }

        [Description("测试架接插件对接气缸伸动作C-4")]
        public bool TestBenchConnectorCylinderExtendC4 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendC4), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendC4));
        }

        [Description("测试架接插件对接气缸缩动作C-4")]
        public bool TestBenchConnectorCylinderRetractC4 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractC4), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractC4));
        }

        [Description("测试架接插件对接气缸伸动作C-5")]
        public bool TestBenchConnectorCylinderExtendC5 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendC5), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendC5));
        }

        [Description("测试架接插件对接气缸缩动作C-5")]
        public bool TestBenchConnectorCylinderRetractC5 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractC5), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractC5));
        }

        [Description("测试架接插件对接气缸伸动作C-6")]
        public bool TestBenchConnectorCylinderExtendC6 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendC6), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendC6));
        }

        [Description("测试架接插件对接气缸缩动作C-6")]
        public bool TestBenchConnectorCylinderRetractC6 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractC6), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractC6));
        }

        [Description("测试架接插件对接气缸伸动作C-7")]
        public bool TestBenchConnectorCylinderExtendC7 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendC7), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendC7));
        }

        [Description("测试架接插件对接气缸缩动作C-7")]
        public bool TestBenchConnectorCylinderRetractC7 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractC7), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractC7));
        }

        [Description("测试架接插件对接气缸伸动作C-8")]
        public bool TestBenchConnectorCylinderExtendC8 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendC8), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendC8));
        }

        [Description("测试架接插件对接气缸缩动作C-8")]
        public bool TestBenchConnectorCylinderRetractC8 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractC8), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractC8));
        }

        #endregion

        #region 输出定义7
        [Description("测试架接插件对接气缸伸动作D-1")]
        public bool TestBenchConnectorCylinderExtendD1 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendD1), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendD1));
        }

        [Description("测试架接插件对接气缸缩动作D-1")]
        public bool TestBenchConnectorCylinderRetractD1 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractD1), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractD1));
        }

        [Description("测试架接插件对接气缸伸动作D-2")]
        public bool TestBenchConnectorCylinderExtendD2 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendD2), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendD2));
        }

        [Description("测试架接插件对接气缸缩动作D-2")]
        public bool TestBenchConnectorCylinderRetractD2 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractD2), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractD2));
        }

        [Description("测试架接插件对接气缸伸动作D-3")]
        public bool TestBenchConnectorCylinderExtendD3 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendD3), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendD3));
        }

        [Description("测试架接插件对接气缸缩动作D-3")]
        public bool TestBenchConnectorCylinderRetractD3 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractD3), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractD3));
        }

        [Description("测试架接插件对接气缸伸动作D-4")]
        public bool TestBenchConnectorCylinderExtendD4 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendD4), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendD4));
        }

        [Description("测试架接插件对接气缸缩动作D-4")]
        public bool TestBenchConnectorCylinderRetractD4 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractD4), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractD4));
        }

        [Description("测试架接插件对接气缸伸动作D-5")]
        public bool TestBenchConnectorCylinderExtendD5 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendD5), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendD5));
        }

        [Description("测试架接插件对接气缸缩动作D-5")]
        public bool TestBenchConnectorCylinderRetractD5 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractD5), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractD5));
        }

        [Description("测试架接插件对接气缸伸动作D-6")]
        public bool TestBenchConnectorCylinderExtendD6 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendD6), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendD6));
        }

        [Description("测试架接插件对接气缸缩动作D-6")]
        public bool TestBenchConnectorCylinderRetractD6 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractD6), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractD6));
        }

        [Description("测试架接插件对接气缸伸动作D-7")]
        public bool TestBenchConnectorCylinderExtendD7 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendD7), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendD7));
        }

        [Description("测试架接插件对接气缸缩动作D-7")]
        public bool TestBenchConnectorCylinderRetractD7 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractD7), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractD7));
        }

        [Description("测试架接插件对接气缸伸动作D-8")]
        public bool TestBenchConnectorCylinderExtendD8 {
            set => SetOutput(nameof(TestBenchConnectorCylinderExtendD8), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderExtendD8));
        }

        [Description("测试架接插件对接气缸缩动作D-8")]
        public bool TestBenchConnectorCylinderRetractD8 {
            set => SetOutput(nameof(TestBenchConnectorCylinderRetractD8), value);
            get => GetOutStat(nameof(TestBenchConnectorCylinderRetractD8));
        }

        #endregion

        #region 输出定义8
        [Description("测试架气密堵头A-1")]
        public bool TestStandSealA1 {
            set => SetOutput(nameof(TestStandSealA1), value);
            get => GetOutStat(nameof(TestStandSealA1));
        }

        [Description("测试架气密堵头A-2")]
        public bool TestStandSealA2 {
            set => SetOutput(nameof(TestStandSealA2), value);
            get => GetOutStat(nameof(TestStandSealA2));
        }

        [Description("测试架气密堵头A-3")]
        public bool TestStandSealA3 {
            set => SetOutput(nameof(TestStandSealA3), value);
            get => GetOutStat(nameof(TestStandSealA3));
        }

        [Description("测试架气密堵头A-4")]
        public bool TestStandSealA4 {
            set => SetOutput(nameof(TestStandSealA4), value);
            get => GetOutStat(nameof(TestStandSealA4));
        }

        [Description("测试架气密堵头A-5")]
        public bool TestStandSealA5 {
            set => SetOutput(nameof(TestStandSealA5), value);
            get => GetOutStat(nameof(TestStandSealA5));
        }

        [Description("测试架气密堵头A-6")]
        public bool TestStandSealA6 {
            set => SetOutput(nameof(TestStandSealA6), value);
            get => GetOutStat(nameof(TestStandSealA6));
        }

        [Description("测试架气密堵头A-7")]
        public bool TestStandSealA7 {
            set => SetOutput(nameof(TestStandSealA7), value);
            get => GetOutStat(nameof(TestStandSealA7));
        }

        [Description("测试架气密堵头A-8")]
        public bool TestStandSealA8 {
            set => SetOutput(nameof(TestStandSealA8), value);
            get => GetOutStat(nameof(TestStandSealA8));
        }

        [Description("测试架气密堵头B-1")]
        public bool TestStandSealB1 {
            set => SetOutput(nameof(TestStandSealB1), value);
            get => GetOutStat(nameof(TestStandSealB1));
        }

        [Description("测试架气密堵头B-2")]
        public bool TestStandSealB2 {
            set => SetOutput(nameof(TestStandSealB2), value);
            get => GetOutStat(nameof(TestStandSealB2));
        }

        [Description("测试架气密堵头B-3")]
        public bool TestStandSealB3 {
            set => SetOutput(nameof(TestStandSealB3), value);
            get => GetOutStat(nameof(TestStandSealB3));
        }

        [Description("测试架气密堵头B-4")]
        public bool TestStandSealB4 {
            set => SetOutput(nameof(TestStandSealB4), value);
            get => GetOutStat(nameof(TestStandSealB4));
        }

        [Description("测试架气密堵头B-5")]
        public bool TestStandSealB5 {
            set => SetOutput(nameof(TestStandSealB5), value);
            get => GetOutStat(nameof(TestStandSealB5));
        }

        [Description("测试架气密堵头B-6")]
        public bool TestStandSealB6 {
            set => SetOutput(nameof(TestStandSealB6), value);
            get => GetOutStat(nameof(TestStandSealB6));
        }

        [Description("测试架气密堵头B-7")]
        public bool TestStandSealB7 {
            set => SetOutput(nameof(TestStandSealB7), value);
            get => GetOutStat(nameof(TestStandSealB7));
        }

        [Description("测试架气密堵头B-8")]
        public bool TestStandSealB8 {
            set => SetOutput(nameof(TestStandSealB8), value);
            get => GetOutStat(nameof(TestStandSealB8));
        }

        #endregion

        #region 输出定义9
        [Description("测试架气密堵头C-1")]
        public bool TestStandSealC1 {
            set => SetOutput(nameof(TestStandSealC1), value);
            get => GetOutStat(nameof(TestStandSealC1));
        }

        [Description("测试架气密堵头C-2")]
        public bool TestStandSealC2 {
            set => SetOutput(nameof(TestStandSealC2), value);
            get => GetOutStat(nameof(TestStandSealC2));
        }

        [Description("测试架气密堵头C-3")]
        public bool TestStandSealC3 {
            set => SetOutput(nameof(TestStandSealC3), value);
            get => GetOutStat(nameof(TestStandSealC3));
        }

        [Description("测试架气密堵头C-4")]
        public bool TestStandSealC4 {
            set => SetOutput(nameof(TestStandSealC4), value);
            get => GetOutStat(nameof(TestStandSealC4));
        }

        [Description("测试架气密堵头C-5")]
        public bool TestStandSealC5 {
            set => SetOutput(nameof(TestStandSealC5), value);
            get => GetOutStat(nameof(TestStandSealC5));
        }

        [Description("测试架气密堵头C-6")]
        public bool TestStandSealC6 {
            set => SetOutput(nameof(TestStandSealC6), value);
            get => GetOutStat(nameof(TestStandSealC6));
        }

        [Description("测试架气密堵头C-7")]
        public bool TestStandSealC7 {
            set => SetOutput(nameof(TestStandSealC7), value);
            get => GetOutStat(nameof(TestStandSealC7));
        }

        [Description("测试架气密堵头C-8")]
        public bool TestStandSealC8 {
            set => SetOutput(nameof(TestStandSealC8), value);
            get => GetOutStat(nameof(TestStandSealC8));
        }

        [Description("测试架气密堵头D-1")]
        public bool TestStandSealD1 {
            set => SetOutput(nameof(TestStandSealD1), value);
            get => GetOutStat(nameof(TestStandSealD1));
        }

        [Description("测试架气密堵头D-2")]
        public bool TestStandSealD2 {
            set => SetOutput(nameof(TestStandSealD2), value);
            get => GetOutStat(nameof(TestStandSealD2));
        }

        [Description("测试架气密堵头D-3")]
        public bool TestStandSealD3 {
            set => SetOutput(nameof(TestStandSealD3), value);
            get => GetOutStat(nameof(TestStandSealD3));
        }

        [Description("测试架气密堵头D-4")]
        public bool TestStandSealD4 {
            set => SetOutput(nameof(TestStandSealD4), value);
            get => GetOutStat(nameof(TestStandSealD4));
        }

        [Description("测试架气密堵头D-5")]
        public bool TestStandSealD5 {
            set => SetOutput(nameof(TestStandSealD5), value);
            get => GetOutStat(nameof(TestStandSealD5));
        }

        [Description("测试架气密堵头D-6")]
        public bool TestStandSealD6 {
            set => SetOutput(nameof(TestStandSealD6), value);
            get => GetOutStat(nameof(TestStandSealD6));
        }

        [Description("测试架气密堵头D-7")]
        public bool TestStandSealD7 {
            set => SetOutput(nameof(TestStandSealD7), value);
            get => GetOutStat(nameof(TestStandSealD7));
        }

        [Description("测试架气密堵头D-8")]
        public bool TestStandSealD8 {
            set => SetOutput(nameof(TestStandSealD8), value);
            get => GetOutStat(nameof(TestStandSealD8));
        }

        #endregion

        #region 新增输出
        [Description("中档气缸一缩动作")]
        public bool MediumCylinderOneRetractAction
        {
            set => SetOutput(nameof(MediumCylinderOneRetractAction), value);
            get => GetOutStat(nameof(MediumCylinderOneRetractAction));
        }

        [Description("中档气缸二伸动作")]
        public bool MediumCylinderTwoRetractAction
        {
            set => SetOutput(nameof(MediumCylinderTwoRetractAction), value);
            get => GetOutStat(nameof(MediumCylinderTwoRetractAction));
        }
        #endregion
    }
}
