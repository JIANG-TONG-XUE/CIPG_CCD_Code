using EvtApp.modle.IOModle;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle
{
    /// <summary>
    /// IO 映射模型
    /// </summary>
    public class IoModle {
        public string Name;
        public string IoBoard;
        public short Mod;
        public int Index;
        public bool IsOutput;
        public string Desc;
        public bool Stat;
    }

    #region 机器人锁附工站
    public class IOInput : IoManager {
        [Description("设备急停")]
        public bool EMC 
        {
            get => GetInputStat(nameof(EMC));
        }

        [Description("前门及面板急停")]
        public bool EMC1
        {
            get => GetInputStat(nameof(EMC1));
        }

        [Description("后门及NG料带急停")]
        public bool EMC2
        {
            get => GetInputStat(nameof(EMC2));
        }

        [Description("设备手动模式")]
        public bool Manual
        {
            get => GetInputStat(nameof(Manual));
        }

        [Description("设备自动模式")]
        public bool Automatic
        {
            get => GetInputStat(nameof(Automatic));
        }

        [Description("启动按钮")]
        public bool BeginButton
        {
            get => GetInputStat(nameof(BeginButton));
        }

        [Description("停止按钮")]
        public bool StopButton
        {
            get => GetInputStat(nameof(StopButton));
        }

        [Description("复位按钮")]
        public bool ResetButton
        {
            get => GetInputStat(nameof(ResetButton));
        }

        [Description("前门门锁关闭")]
        public bool Door1_lockClose
        {
            get => GetInputStat(nameof(Door1_lockClose));
        }

        [Description("后门门锁关闭")]
        public bool Door2_lockClose
        {
            get => GetInputStat(nameof(Door2_lockClose));
        }

        [Description("供料机1自动")]
        public bool Feeding1_Automatic
        {
            get => GetInputStat(nameof(Feeding1_Automatic));
        }

        [Description("供料机2自动")]
        public bool Feeding2_Automatic
        {
            get => GetInputStat(nameof(Feeding2_Automatic));
        }

        [Description("供料机1允许取料")]
        public bool Feeding1_AllowTake
        {
            get => GetInputStat(nameof(Feeding1_AllowTake));
        }

        [Description("供料机2允许取料")]
        public bool Feeding2_AllowTake
        {
            get => GetInputStat(nameof(Feeding2_AllowTake));
        }

        [Description("线体正压力报警")]
        public bool PressureAlarm_Just
        {
            get => GetInputStat(nameof(PressureAlarm_Just));
        }

        [Description("线体真空压力报警")]
        public bool PressureAlar_Negative
        {
            get => GetInputStat(nameof(PressureAlar_Negative));
        }

        [Description("NG料带入口光电")]
        public bool NGSensor_entrance
        {
            get => GetInputStat(nameof(NGSensor_entrance));
        }

        [Description("NG料带位置2光电")]
        public bool NGSensor_position2
        {
            get => GetInputStat(nameof(NGSensor_position2));
        }

        [Description("NG料带出口光电")]
        public bool NGSensor_export
        {
            get => GetInputStat(nameof(NGSensor_export));
        }

        [Description("NG料带出料按钮")]
        public bool NGSensor_button
        {
            get => GetInputStat(nameof(NGSensor_button));
        }

        [Description("缓存位1到位")]
        public bool CatchSensor_1
        {
            get => GetInputStat(nameof(CatchSensor_1));
        }

        [Description("缓存位2到位")]
        public bool CatchSensor_2
        {
            get => GetInputStat(nameof(CatchSensor_2));
        }

        [Description("缓存位3到位")]
        public bool CatchSensor_3
        {
            get => GetInputStat(nameof(CatchSensor_3));
        }

        [Description("工作位1到位")]
        public bool WorkSensor1
        {
            get => GetInputStat(nameof(WorkSensor1));
        }
        [Description("工作位2到位")]
        public bool WorkSensor2
        {
            get => GetInputStat(nameof(WorkSensor2));
        }

        [Description("工作位1上升到位")]
        public bool WorkJackSensor1_UP
        {
            get => GetInputStat(nameof(WorkJackSensor1_UP));
        }

        [Description("工作位1下降到位")]
        public bool WorkJackSensor1_Lower
        {
            get => GetInputStat(nameof(WorkJackSensor1_Lower));
        }

        [Description("工作位1防顶偏1")]
        public bool WorkDeviationSensor1_1
        {
            get => GetInputStat(nameof(WorkDeviationSensor1_1));
        }

        [Description("工作位1防顶偏2")]
        public bool WorkDeviationSensor1_2
        {
            get => GetInputStat(nameof(WorkDeviationSensor1_2));
        }

        [Description("工作位1产品有无检测")]
        public bool WorkTestingSensor1_3
        {
            get => GetInputStat(nameof(WorkTestingSensor1_3));
        }

        [Description("下站上层允许进料")]
        public bool NextUpRequestMaterial
        {
            get => GetInputStat(nameof(NextUpRequestMaterial));
        }

        [Description("预压模组左移到位")]
        public bool MoveInPlace_left
        {
            get => GetInputStat(nameof(MoveInPlace_left));
        }

        [Description("预压模组右移到位")]
        public bool MoveInPlace_right
        {
            get => GetInputStat(nameof(MoveInPlace_right));
        }

        [Description("预压模组左顶升到位")]
        public bool MoveJackUp_left
        {
            get => GetInputStat(nameof(MoveJackUp_left));
        }

        [Description("预压模组右顶升到位")]
        public bool MoveJackUp_right
        {
            get => GetInputStat(nameof(MoveJackUp_right));
        }

        [Description("预压模组左下降到位")]
        public bool MoveJackDown_left
        {
            get => GetInputStat(nameof(MoveJackDown_left));
        }

        [Description("预压模组右下降到位")]
        public bool MoveJackDown_right
        {          
            get => GetInputStat(nameof(MoveJackDown_right));
        }

        [Description("下层到位")]
        public bool LowerWorkSensor
        {
            get => GetInputStat(nameof(LowerWorkSensor));
        }

        [Description("下层离开")]
        public bool LowerWorkLeave
        {
            get => GetInputStat(nameof(LowerWorkLeave));
        }

        [Description("振动盘准备位置有料")]
        public bool Vibrate_Ready
        {
            get => GetInputStat(nameof(Vibrate_Ready));
        }

        [Description("振动盘切料气缸原点有料")]
        public bool Vibrate_ORG
        {
            get => GetInputStat(nameof(Vibrate_ORG));
        }

        [Description("振动盘切料气缸到位有料")]
        public bool Vibrate_INP
        {
            get => GetInputStat(nameof(Vibrate_INP));
        }

        [Description("振动盘切料气缸原点")]
        public bool VibrateCylinder_ORG
        {
            get => GetInputStat(nameof(VibrateCylinder_ORG));
        }

        [Description("振动盘切料气缸到位")]
        public bool VibrateCylinder_INP
        {
            get => GetInputStat(nameof(VibrateCylinder_INP));
        }

        [Description("振动盘缺料")]
        public bool VibrateMaterialShortage
        {
            get => GetInputStat(nameof(VibrateMaterialShortage));
        }

        [Description("预压夹具标签1")]
        public bool Fixture_Lable1
        {
            get => GetInputStat(nameof(Fixture_Lable1));
        }

        [Description("预压夹具标签2")]
        public bool Fixture_Lable2
        {
            get => GetInputStat(nameof(Fixture_Lable2));
        }

        [Description("预压夹具标签3")]
        public bool Fixture_Lable3
        {
            get => GetInputStat(nameof(Fixture_Lable3));
        }

        [Description("预压夹具标签4")]
        public bool Fixture_Lable4
        {
            get => GetInputStat(nameof(Fixture_Lable4));
        }

        [Description("清洁模块入钉检测")]
        public bool NailFeeder_EnterClearPosition
        {
            get => GetInputStat(nameof(NailFeeder_EnterClearPosition));
        }

        [Description("清洁模块出钉检测")]
        public bool NailFeeder_OutClearPosition
        {
            get => GetInputStat(nameof(NailFeeder_OutClearPosition));
        }

        [Description("送钉机缺料")]
        public bool NailFeeder_Lack
        {
            get => GetInputStat(nameof(NailFeeder_Lack));
        }

        [Description("送钉机有料")]
        public bool NailFeeder_Full
        {
            get => GetInputStat(nameof(NailFeeder_Full));
        }

        [Description("锁附模组拾取初始位检测")]
        public bool TightenPick_IniTesting
        {
            get => GetInputStat(nameof(TightenPick_IniTesting));
        }

        [Description("锁附模组拾取工作位检测")]
        public bool TightenPick_WorkTesting
        {
            get => GetInputStat(nameof(TightenPick_WorkTesting));
        }

        [Description("锁附模组螺钉枪初始位检测")]
        public bool TightenScrewdriver_IniTesting
        {
            get => GetInputStat(nameof(TightenScrewdriver_IniTesting));
        }

        [Description("锁附模组螺钉枪工作位检测")]
        public bool TightenScrewdriver_WorkTesting
        {
            get => GetInputStat(nameof(TightenScrewdriver_WorkTesting));
        }

        [Description("锁附模组夹持气缸初始位检测")]
        public bool TightenMuzzle_IniTesting
        {
            get => GetInputStat(nameof(TightenMuzzle_IniTesting));
        }

        [Description("锁附模组夹持气缸工作位检测")]
        public bool TightenMuzzle_WorkTesting
        {
            get => GetInputStat(nameof(TightenMuzzle_WorkTesting));
        }

        [Description("锁附模组枪嘴气缸初始位检测")]
        public bool TightenNIP_IniTesting
        {
            get => GetInputStat(nameof(TightenNIP_IniTesting));
        }

        [Description("锁附模组枪嘴气缸工作位检测")]
        public bool TightenNIP_WorkTesting
        {
            get => GetInputStat(nameof(TightenNIP_WorkTesting));
        }

        [Description("夹嘴螺钉到位环形检测")]
        public bool TightenNIP_DropTesting
        {
            get => GetInputStat(nameof(TightenNIP_DropTesting));
        }

        [Description("锁附模组负压检测")]
        public bool TightenNIP_NpTesting
        {
            get => GetInputStat(nameof(TightenNIP_NpTesting));
        }

        [Description("清洁气缸原点")]
        public bool ClearCylinder_ORG
        {
            get => GetInputStat(nameof(ClearCylinder_ORG));
        }

        [Description("清洁气缸到位")]
        public bool ClearCylinder_INP
        {
            get => GetInputStat(nameof(ClearCylinder_INP));
        }

        [Description("锁付结果OK")]
        public bool LockingScrewResult_OK
        {
            get => GetInputStat(nameof(LockingScrewResult_OK));
        }

        [Description("锁付结果NG")]
        public bool LockingScrewResult_NG
        {
            get => GetInputStat(nameof(LockingScrewResult_NG));
        }

        [Description("分料气缸原点(主)")]
        public bool MasterStation
        {
            get => GetInputStat(nameof(MasterStation));
        }

        [Description("分料气缸到位(从)")]
        public bool SlaveStation
        {
            get => GetInputStat(nameof(SlaveStation));
        }

        [Description("从站请求要钉")]
        public bool SlaveRequestScrew
        {
            get => GetInputStat(nameof(SlaveRequestScrew));
        }

        [Description("料管1落钉检测(主)")]
        public bool MasterOutClearPosition
        {
            get => GetInputStat(nameof(MasterOutClearPosition));
        }

        [Description("料管2落钉检测(从)")]
        public bool SlaveOutClearPosition
        {
            get => GetInputStat(nameof(SlaveOutClearPosition));
        }

        [Description("NG转运工位1入口光电")]
        public bool NgWorkSensor1_entrance
        {
            get => GetInputStat(nameof(NgWorkSensor1_entrance));
        }

        [Description("NG转运工位1到位光电")]
        public bool NgWorkSensor1
        {
            get => GetInputStat(nameof(NgWorkSensor1));
        }

        [Description("NG转运工位2到位光电")]
        public bool NgWorkSensor2
        {
            get => GetInputStat(nameof(NgWorkSensor2));
        }

        [Description("NG转运工位3到位光电")]
        public bool NgWorkSensor3
        {
            get => GetInputStat(nameof(NgWorkSensor3));
        }

        [Description("NG转运工位3离开光电")]
        public bool NgWorkSensor3_export
        {
            get => GetInputStat(nameof(NgWorkSensor3_export));
        }

        [Description("NG转运工位4到位光电")]
        public bool NgWorkSensor4
        {
            get => GetInputStat(nameof(NgWorkSensor4));
        }

        [Description("NG转运主线体顶升到位")]
        public bool NgUp1
        {
            get => GetInputStat(nameof(NgUp1));
        }

        [Description("NG转运主线体下降到位")]
        public bool NgDown1
        {
            get => GetInputStat(nameof(NgDown1));
        }

        [Description("NG转运工位3顶升到位")]
        public bool NgUp3
        {
            get => GetInputStat(nameof(NgUp3));
        }

        [Description("NG转运工位3顶升到位")]
        public bool NgDown3
        {
            get => GetInputStat(nameof(NgDown3));
        }

        [Description("NG转运工位4放行按钮")]
        public bool NgReleaseBtn
        {
            get => GetInputStat(nameof(NgReleaseBtn));
        }

        #region 料仓
        [Description("A区1号料位伸出")]
        public bool MaterialReach_A1
        {
            get => GetInputStat(nameof(MaterialReach_A1));
        }

        [Description("A区1号料位缩回")]
        public bool MaterialRetract_A1
        {
            get => GetInputStat(nameof(MaterialRetract_A1));
        }

        [Description("A区2号料位伸出")]
        public bool MaterialReach_A2
        {
            get => GetInputStat(nameof(MaterialReach_A2));
        }

        [Description("A区2号料位缩回")]
        public bool MaterialRetract_A2
        {
            get => GetInputStat(nameof(MaterialRetract_A2));
        }

        [Description("A区3号料位伸出")]
        public bool MaterialReach_A3
        {
            get => GetInputStat(nameof(MaterialReach_A3));
        }

        [Description("A区3号料位缩回")]
        public bool MaterialRetract_A3
        {
            get => GetInputStat(nameof(MaterialRetract_A3));
        }

        [Description("A区4号料位伸出")]
        public bool MaterialReach_A4
        {
            get => GetInputStat(nameof(MaterialReach_A4));
        }

        [Description("A区4号料位缩回")]
        public bool MaterialRetract_A4
        {
            get => GetInputStat(nameof(MaterialRetract_A4));
        }

        [Description("A区5号料位伸出")]
        public bool MaterialReach_A5
        {
            get => GetInputStat(nameof(MaterialReach_A5));
        }

        [Description("A区5号料位缩回")]
        public bool MaterialRetract_A5
        {
            get => GetInputStat(nameof(MaterialRetract_A5));
        }

        [Description("A区6号料位伸出")]
        public bool MaterialReach_A6
        {
            get => GetInputStat(nameof(MaterialReach_A6));
        }

        [Description("A区6号料位缩回")]
        public bool MaterialRetract_A6
        {
            get => GetInputStat(nameof(MaterialRetract_A6));
        }

        [Description("A区7号料位伸出")]
        public bool MaterialReach_A7
        {
            get => GetInputStat(nameof(MaterialReach_A7));
        }

        [Description("A区7号料位缩回")]
        public bool MaterialRetract_A7
        {
            get => GetInputStat(nameof(MaterialRetract_A7));
        }

        [Description("A区8号料位伸出")]
        public bool MaterialReach_A8
        {
            get => GetInputStat(nameof(MaterialReach_A8));
        }

        [Description("A区8号料位缩回")]
        public bool MaterialRetract_A8
        {
            get => GetInputStat(nameof(MaterialRetract_A8));
        }

        [Description("A区9号料位伸出")]
        public bool MaterialReach_A9
        {
            get => GetInputStat(nameof(MaterialReach_A9));
        }

        [Description("A区9号料位缩回")]
        public bool MaterialRetract_A9
        {
            get => GetInputStat(nameof(MaterialRetract_A9));
        }

        [Description("A区10号料位伸出")]
        public bool MaterialReach_A10
        {
            get => GetInputStat(nameof(MaterialReach_A10));
        }

        [Description("A区10号料位缩回")]
        public bool MaterialRetract_A10
        {
            get => GetInputStat(nameof(MaterialRetract_A10));
        }

        [Description("A区11号料位伸出")]
        public bool MaterialReach_A11
        {
            get => GetInputStat(nameof(MaterialReach_A11));
        }

        [Description("A区11号料位缩回")]
        public bool MaterialRetract_A11
        {
            get => GetInputStat(nameof(MaterialRetract_A11));
        }

        [Description("A区12号料位伸出")]
        public bool MaterialReach_A12
        {
            get => GetInputStat(nameof(MaterialReach_A12));
        }

        [Description("A区12号料位缩回")]
        public bool MaterialRetract_A12
        {
            get => GetInputStat(nameof(MaterialRetract_A12));
        }

        [Description("B区1号料位伸出")]
        public bool MaterialReach_B1
        {
            get => GetInputStat(nameof(MaterialReach_B1));
        }

        [Description("B区1号料位缩回")]
        public bool MaterialRetract_B1
        {
            get => GetInputStat(nameof(MaterialRetract_B1));
        }

        [Description("B区2号料位伸出")]
        public bool MaterialReach_B2
        {
            get => GetInputStat(nameof(MaterialReach_B2));
        }

        [Description("B区2号料位缩回")]
        public bool MaterialRetract_B2
        {
            get => GetInputStat(nameof(MaterialRetract_B2));
        }

        [Description("B区3号料位伸出")]
        public bool MaterialReach_B3
        {
            get => GetInputStat(nameof(MaterialReach_B3));
        }

        [Description("B区3号料位缩回")]
        public bool MaterialRetract_B3
        {
            get => GetInputStat(nameof(MaterialRetract_B3));
        }

        [Description("B区4号料位伸出")]
        public bool MaterialReach_B4
        {
            get => GetInputStat(nameof(MaterialReach_B4));
        }

        [Description("B区4号料位缩回")]
        public bool MaterialRetract_B4
        {
            get => GetInputStat(nameof(MaterialRetract_B4));
        }

        [Description("B区5号料位伸出")]
        public bool MaterialReach_B5
        {
            get => GetInputStat(nameof(MaterialReach_B5));
        }

        [Description("B区5号料位缩回")]
        public bool MaterialRetract_B5
        {
            get => GetInputStat(nameof(MaterialRetract_B5));
        }

        [Description("B区6号料位伸出")]
        public bool MaterialReach_B6
        {
            get => GetInputStat(nameof(MaterialReach_B6));
        }

        [Description("B区6号料位缩回")]
        public bool MaterialRetract_B6
        {
            get => GetInputStat(nameof(MaterialRetract_B6));
        }

        [Description("B区7号料位伸出")]
        public bool MaterialReach_B7
        {
            get => GetInputStat(nameof(MaterialReach_B7));
        }

        [Description("B区7号料位缩回")]
        public bool MaterialRetract_B7
        {
            get => GetInputStat(nameof(MaterialRetract_B7));
        }

        [Description("B区8号料位伸出")]
        public bool MaterialReach_B8
        {
            get => GetInputStat(nameof(MaterialReach_B8));
        }

        [Description("B区8号料位缩回")]
        public bool MaterialRetract_B8
        {
            get => GetInputStat(nameof(MaterialRetract_B8));
        }

        [Description("B区9号料位伸出")]
        public bool MaterialReach_B9
        {
            get => GetInputStat(nameof(MaterialReach_B9));
        }

        [Description("B区9号料位缩回")]
        public bool MaterialRetract_B9
        {
            get => GetInputStat(nameof(MaterialRetract_B9));
        }

        [Description("B区10号料位伸出")]
        public bool MaterialReach_B10
        {
            get => GetInputStat(nameof(MaterialReach_B10));
        }

        [Description("B区10号料位缩回")]
        public bool MaterialRetract_B10
        {
            get => GetInputStat(nameof(MaterialRetract_B10));
        }

        [Description("B区11号料位伸出")]
        public bool MaterialReach_B11
        {
            get => GetInputStat(nameof(MaterialReach_B11));
        }

        [Description("B区11号料位缩回")]
        public bool MaterialRetract_B11
        {
            get => GetInputStat(nameof(MaterialRetract_B11));
        }

        [Description("B区12号料位伸出")]
        public bool MaterialReach_B12
        {
            get => GetInputStat(nameof(MaterialReach_B12));
        }

        [Description("B区12号料位缩回")]
        public bool MaterialRetract_B12
        {
            get => GetInputStat(nameof(MaterialRetract_B12));
        }

        [Description("左侧A区料仓上料中")]
        public bool LeftSoilFeeding_A
        {
            get => GetInputStat(nameof(LeftSoilFeeding_A));
        }

        [Description("左侧A区料仓上料完成")]
        public bool LeftSoilFeedOver_A
        {
            get => GetInputStat(nameof(LeftSoilFeedOver_A));
        }

        [Description("左侧A区料仓上光栅")]
        public bool LeftSoilGrating_AUp
        {
            get => GetInputStat(nameof(LeftSoilGrating_AUp));
        }

        [Description("左侧A区料仓下光栅")]
        public bool LeftSoilGrating_ALower
        {
            get => GetInputStat(nameof(LeftSoilGrating_ALower));
        }

        [Description("右侧B区料仓上料中")]
        public bool RightSoilFeeding_B
        {
            get => GetInputStat(nameof(RightSoilFeeding_B));
        }

        [Description("右侧B区料仓上料完成")]
        public bool RightSoilFeedOver_B
        {
            get => GetInputStat(nameof(RightSoilFeedOver_B));
        }

        [Description("右侧B区料仓上光栅")]
        public bool RightSoilGrating_BUp
        {
            get => GetInputStat(nameof(RightSoilGrating_BUp));
        }

        [Description("左侧A区料仓下光栅")]
        public bool RightSoilGrating_BLower
        {
            get => GetInputStat(nameof(RightSoilGrating_BLower));
        }
        #endregion

        [Description("盖板供料顶升到位")]
        public bool CoverFeederJackUp_OK
        {
            get => GetInputStat(nameof(CoverFeederJackUp_OK));
        }

        [Description("盖板供料下降到位")]
        public bool CoverFeederJackDown_OK
        {
            get => GetInputStat(nameof(CoverFeederJackDown_OK));
        }

        [Description("盖板供料到位信号1")]
        public bool CoverFeederTesting_1
        {
            get => GetInputStat(nameof(CoverFeederTesting_1));
        }

        [Description("盖板供料到位信号2")]
        public bool CoverFeederTesting_2
        {
            get => GetInputStat(nameof(CoverFeederTesting_2));
        }

        [Description("盖板供料机自动状态")]
        public bool CoverFeederAutomatic
        {
            get => GetInputStat(nameof(CoverFeederAutomatic));
        }

        [Description("盖板供料机允许取料")]
        public bool CoverFeederAllowTake
        {
            get => GetInputStat(nameof(CoverFeederAllowTake));
        }
    }   
    public class IOOutput : IoManager {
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

        [Description("灯塔黄灯")]
        public bool TowerYellow {
            set => SetOutput(nameof(TowerYellow), value);
            get => GetOutStat(nameof(TowerYellow));
        }

        [Description("灯塔蜂鸣器")]
        public bool TowerBuzzer
        {
            set => SetOutput(nameof(TowerBuzzer), value);
            get => GetOutStat(nameof(TowerBuzzer));
        }

        [Description("启动按钮")]
        public bool BeginButton
        {
            set => SetOutput(nameof(BeginButton), value);
            get => GetOutStat(nameof(BeginButton));
        }

        [Description("停止按钮")]
        public bool StopButton
        {
            set => SetOutput(nameof(StopButton), value);
            get => GetOutStat(nameof(StopButton));
        }

        [Description("复位按钮")]
        public bool ResetButton
        {
            set => SetOutput(nameof(ResetButton), value);
            get => GetOutStat(nameof(ResetButton));
        }

        [Description("前门锁电磁")]
        public bool DoorLockSoVa_front
        {
            set => SetOutput(nameof(DoorLockSoVa_front), value);
            get => GetOutStat(nameof(DoorLockSoVa_front));
        }

        [Description("后门锁电磁")]
        public bool DoorLockSoVa_after
        {
            set => SetOutput(nameof(DoorLockSoVa_after), value);
            get => GetOutStat(nameof(DoorLockSoVa_after));
        }

        [Description("供料机1取料完成")]
        public bool Feeding1_TakeOver
        {
            set => SetOutput(nameof(Feeding1_TakeOver), value);
            get => GetOutStat(nameof(Feeding1_TakeOver));
        }

        [Description("供料机2取料完成")]
        public bool Feeding2_TakeOver
        {
            set => SetOutput(nameof(Feeding2_TakeOver), value);
            get => GetOutStat(nameof(Feeding2_TakeOver));
        }

        [Description("屏蔽安全门")]
        public bool ShieldSafeDoor
        {
            set => SetOutput(nameof(ShieldSafeDoor), value);
            get => GetOutStat(nameof(ShieldSafeDoor));
        }

        [Description("NG料带启动")]
        public bool NgMove
        {
            set => SetOutput(nameof(NgMove), value);
            get => GetOutStat(nameof(NgMove));
        }

        [Description("NG物料堆积报警灯")]
        public bool TowerNG
        {
            set => SetOutput(nameof(TowerNG), value);
            get => GetOutStat(nameof(TowerNG));
        }

        [Description("缓存位1阻挡")]
        public bool CatchStop1
        {
            set => SetOutput(nameof(CatchStop1), value);
            get => GetOutStat(nameof(CatchStop1));
        }

        [Description("缓存位2阻挡")]
        public bool CatchStop2
        {
            set => SetOutput(nameof(CatchStop2), value);
            get => GetOutStat(nameof(CatchStop2));
        }

        [Description("缓存位3阻挡")]
        public bool CatchStop3
        {
            set => SetOutput(nameof(CatchStop3), value);
            get => GetOutStat(nameof(CatchStop3));
        }

        [Description("工作位1阻挡")]
        public bool WorkStop1
        {
            set => SetOutput(nameof(WorkStop1), value);
            get => GetOutStat(nameof(WorkStop1));
        }

        [Description("工作位2阻挡")]
        public bool WorkStop2
        {
            set => SetOutput(nameof(WorkStop2), value);
            get => GetOutStat(nameof(WorkStop2));
        }

        [Description("工作位1上升")]
        public bool WorkJackUp1
        {
            set => SetOutput(nameof(WorkJackUp1), value);
            get => GetOutStat(nameof(WorkJackUp1));
        }

        [Description("工作位1下降")]
        public bool WorkJackDown1
        {
            set => SetOutput(nameof(WorkJackDown1), value);
            get => GetOutStat(nameof(WorkJackDown1));
        }

        [Description("上层倍速链")]
        public bool UpMove
        {
            set => SetOutput(nameof(UpMove), value);
            get => GetOutStat(nameof(UpMove));
        }

        [Description("下层倍速链")]
        public bool LowerMove
        {
            set => SetOutput(nameof(LowerMove), value);
            get => GetOutStat(nameof(LowerMove));
        }

        [Description("上层允许进料")]
        public bool UpRequreMaterialAllow
        {
            set => SetOutput(nameof(UpRequreMaterialAllow), value);
            get => GetOutStat(nameof(UpRequreMaterialAllow));
        }

        [Description("预压模组左移")]
        public bool PreloadMove_left
        {
            set => SetOutput(nameof(PreloadMove_left), value);
            get => GetOutStat(nameof(PreloadMove_left));
        }

        [Description("预压模组右移")]
        public bool PreloadMove_right
        {
            set => SetOutput(nameof(PreloadMove_right), value);
            get => GetOutStat(nameof(PreloadMove_right));
        }

        [Description("预压模组顶升")]
        public bool PreloadMove_Up
        {
            set => SetOutput(nameof(PreloadMove_Up), value);
            get => GetOutStat(nameof(PreloadMove_Up));
        }

        [Description("预压模组左下降")]
        public bool PreloadMove_Down
        {
            set => SetOutput(nameof(PreloadMove_Down), value);
            get => GetOutStat(nameof(PreloadMove_Down));
        }

        [Description("下层阻挡")]
        public bool LowerStop
        {
            set => SetOutput(nameof(LowerStop), value);
            get => GetOutStat(nameof(LowerStop));
        }

        [Description("振动盘切料气缸原点")]
        public bool Vibrate_ToORG
        {
            set => SetOutput(nameof(Vibrate_ToORG), value);
            get => GetOutStat(nameof(Vibrate_ToORG));
        }

        [Description("振动盘切料气缸到位")]
        public bool Vibrate_ToINP
        {
            set => SetOutput(nameof(Vibrate_ToINP), value);
            get => GetOutStat(nameof(Vibrate_ToINP));
        }

        [Description("振动盘送料到准备位置")]
        public bool Vibrate_ToReady
        {
            set => SetOutput(nameof(Vibrate_ToReady), value);
            get => GetOutStat(nameof(Vibrate_ToReady));
        }

        [Description("振动盘切料气缸到位")]
        public bool VibrateCylinder_INP
        {
            set => SetOutput(nameof(VibrateCylinder_INP), value);
            get => GetOutStat(nameof(VibrateCylinder_INP));
        }

        [Description("螺钉清洁")]
        public bool ScrewClearing
        {
            set => SetOutput(nameof(ScrewClearing), value);
            get => GetOutStat(nameof(ScrewClearing));
        }

        [Description("清洁模块吹")]
        public bool ClearnModule_Blow
        {
            set => SetOutput(nameof(ClearnModule_Blow), value);
            get => GetOutStat(nameof(ClearnModule_Blow));
        }

        [Description("清洁气缸推钉")]
        public bool SendScrewToReady
        {
            set => SetOutput(nameof(SendScrewToReady), value);
            get => GetOutStat(nameof(SendScrewToReady));
        }

        [Description("分料气缸主站切换至从站")]
        public bool SwitchMasterOrSlave
        {
            set => SetOutput(nameof(SwitchMasterOrSlave), value);
            get => GetOutStat(nameof(SwitchMasterOrSlave));
        }
        /// <summary>
        /// 送钉机启动
        /// </summary>
        [Description("送钉机启动")]
        public bool AskScrew
        {
            set => SetOutput(nameof(AskScrew), value);
            get => GetOutStat(nameof(AskScrew));
        }

        [Description("料仓锁打开")]
        public bool BinLockOpen
        {
            set => SetOutput(nameof(BinLockOpen), value);
            get => GetOutStat(nameof(BinLockOpen));
        }

        [Description("料仓放料")]
        public bool BinDischarging
        {
            set => SetOutput(nameof(BinDischarging), value);
            get => GetOutStat(nameof(BinDischarging));
        }

        [Description("锁附模组拾取初始位")]
        public bool TightenPick_Ini
        {
            set => SetOutput(nameof(TightenPick_Ini), value);
            get => GetOutStat(nameof(TightenPick_Ini));
        }

        [Description("锁附模组拾取工作位")]
        public bool TightenPick_Work
        {
            set => SetOutput(nameof(TightenPick_Work), value);
            get => GetOutStat(nameof(TightenPick_Work));
        }

        [Description("锁附模组螺钉枪初始位")]
        public bool TightenScrewdriver_Ini
        {
            set => SetOutput(nameof(TightenScrewdriver_Ini), value);
            get => GetOutStat(nameof(TightenScrewdriver_Ini));
        }

        [Description("锁附模组螺钉枪工作位")]
        public bool TightenScrewdriver_Work
        {
            set => SetOutput(nameof(TightenScrewdriver_Work), value);
            get => GetOutStat(nameof(TightenScrewdriver_Work));
        }

        [Description("锁附模组夹持气缸初始位")]
        public bool TightenMuzzle_Ini
        {
            set => SetOutput(nameof(TightenMuzzle_Ini), value);
            get => GetOutStat(nameof(TightenMuzzle_Ini));
        }

        [Description("锁附模组夹持气缸工作位")]
        public bool TightenMuzzle_Work
        {
            set => SetOutput(nameof(TightenMuzzle_Work), value);
            get => GetOutStat(nameof(TightenMuzzle_Work));
        }

        [Description("锁附模组枪嘴气缸初始位")]
        public bool TightenNIP_Ini
        {
            set => SetOutput(nameof(TightenNIP_Ini), value);
            get => GetOutStat(nameof(TightenNIP_Ini));
        }

        [Description("锁附模组枪嘴气缸工作位")]
        public bool TightenNIP_Work
        {
            set => SetOutput(nameof(TightenNIP_Work), value);
            get => GetOutStat(nameof(TightenNIP_Work));
        }

        [Description("锁附模组吸钉")]
        public bool TightenVacuum_absorb
        {
            set => SetOutput(nameof(TightenVacuum_absorb), value);
            get => GetOutStat(nameof(TightenVacuum_absorb));
        }

        [Description("螺丝枪启动")]
        public bool BeginTighten
        {
            set => SetOutput(nameof(BeginTighten), value);
            get => GetOutStat(nameof(BeginTighten));
        }

        #region 料仓
        [Description("A区1号料位伸出")]
        public bool MaterialReach_A1
        {
            set => SetOutput(nameof(MaterialReach_A1), value);
            get => GetOutStat(nameof(MaterialReach_A1));
        }

        [Description("A区1号料位缩回")]
        public bool MaterialRetract_A1
        {
            set => SetOutput(nameof(MaterialRetract_A1), value);
            get => GetOutStat(nameof(MaterialRetract_A1));
        }

        [Description("A区2号料位伸出")]
        public bool MaterialReach_A2
        {
            set => SetOutput(nameof(MaterialReach_A2), value);
            get => GetOutStat(nameof(MaterialReach_A2));
        }

        [Description("A区2号料位缩回")]
        public bool MaterialRetract_A2
        {
            set => SetOutput(nameof(MaterialRetract_A2), value);
            get => GetOutStat(nameof(MaterialRetract_A2));
        }

        [Description("A区3号料位伸出")]
        public bool MaterialReach_A3
        {
            set => SetOutput(nameof(MaterialReach_A3), value);
            get => GetOutStat(nameof(MaterialReach_A3));
        }

        [Description("A区3号料位缩回")]
        public bool MaterialRetract_A3
        {
            set => SetOutput(nameof(MaterialRetract_A3), value);
            get => GetOutStat(nameof(MaterialRetract_A3));
        }

        [Description("A区4号料位伸出")]
        public bool MaterialReach_A4
        {
            set => SetOutput(nameof(MaterialReach_A4), value);
            get => GetOutStat(nameof(MaterialReach_A4));
        }

        [Description("A区4号料位缩回")]
        public bool MaterialRetract_A4
        {
            set => SetOutput(nameof(MaterialRetract_A4), value);
            get => GetOutStat(nameof(MaterialRetract_A4));
        }

        [Description("A区5号料位伸出")]
        public bool MaterialReach_A5
        {
            set => SetOutput(nameof(MaterialReach_A5), value);
            get => GetOutStat(nameof(MaterialReach_A5));
        }

        [Description("A区5号料位缩回")]
        public bool MaterialRetract_A5
        {
            set => SetOutput(nameof(MaterialRetract_A5), value);
            get => GetOutStat(nameof(MaterialRetract_A5));
        }

        [Description("A区6号料位伸出")]
        public bool MaterialReach_A6
        {
            set => SetOutput(nameof(MaterialReach_A6), value);
            get => GetOutStat(nameof(MaterialReach_A6));
        }

        [Description("A区6号料位缩回")]
        public bool MaterialRetract_A6
        {
            set => SetOutput(nameof(MaterialRetract_A6), value);
            get => GetOutStat(nameof(MaterialRetract_A6));
        }

        [Description("A区7号料位伸出")]
        public bool MaterialReach_A7
        {
            set => SetOutput(nameof(MaterialReach_A7), value);
            get => GetOutStat(nameof(MaterialReach_A7));
        }

        [Description("A区7号料位缩回")]
        public bool MaterialRetract_A7
        {
            set => SetOutput(nameof(MaterialRetract_A7), value);
            get => GetOutStat(nameof(MaterialRetract_A7));
        }

        [Description("A区8号料位伸出")]
        public bool MaterialReach_A8
        {
            set => SetOutput(nameof(MaterialReach_A8), value);
            get => GetOutStat(nameof(MaterialReach_A8));
        }

        [Description("A区8号料位缩回")]
        public bool MaterialRetract_A8
        {
            set => SetOutput(nameof(MaterialRetract_A8), value);
            get => GetOutStat(nameof(MaterialRetract_A8));
        }

        [Description("A区9号料位伸出")]
        public bool MaterialReach_A9
        {
            set => SetOutput(nameof(MaterialReach_A9), value);
            get => GetOutStat(nameof(MaterialReach_A9));
        }

        [Description("A区9号料位缩回")]
        public bool MaterialRetract_A9
        {
            set => SetOutput(nameof(MaterialRetract_A9), value);
            get => GetOutStat(nameof(MaterialRetract_A9));
        }

        [Description("A区10号料位伸出")]
        public bool MaterialReach_A10
        {
            set => SetOutput(nameof(MaterialReach_A10), value);
            get => GetOutStat(nameof(MaterialReach_A10));
        }

        [Description("A区10号料位缩回")]
        public bool MaterialRetract_A10
        {
            set => SetOutput(nameof(MaterialRetract_A10), value);
            get => GetOutStat(nameof(MaterialRetract_A10));
        }

        [Description("A区11号料位伸出")]
        public bool MaterialReach_A11
        {
            set => SetOutput(nameof(MaterialReach_A11), value);
            get => GetOutStat(nameof(MaterialReach_A11));
        }

        [Description("A区11号料位缩回")]
        public bool MaterialRetract_A11
        {
            set => SetOutput(nameof(MaterialRetract_A11), value);
            get => GetOutStat(nameof(MaterialRetract_A11));
        }

        [Description("A区12号料位伸出")]
        public bool MaterialReach_A12
        {
            set => SetOutput(nameof(MaterialReach_A12), value);
            get => GetOutStat(nameof(MaterialReach_A12));
        }

        [Description("A区12号料位缩回")]
        public bool MaterialRetract_A12
        {
            set => SetOutput(nameof(MaterialRetract_A12), value);
            get => GetOutStat(nameof(MaterialRetract_A12));
        }

        [Description("B区1号料位伸出")]
        public bool MaterialReach_B1
        {
            set => SetOutput(nameof(MaterialReach_B1), value);
            get => GetOutStat(nameof(MaterialReach_B1));
        }

        [Description("B区1号料位缩回")]
        public bool MaterialRetract_B1
        {
            set => SetOutput(nameof(MaterialRetract_B1), value);
            get => GetOutStat(nameof(MaterialRetract_B1));
        }

        [Description("B区2号料位伸出")]
        public bool MaterialReach_B2
        {
            set => SetOutput(nameof(MaterialReach_B2), value);
            get => GetOutStat(nameof(MaterialReach_B2));
        }

        [Description("B区2号料位缩回")]
        public bool MaterialRetract_B2
        {
            set => SetOutput(nameof(MaterialRetract_B2), value);
            get => GetOutStat(nameof(MaterialRetract_B2));
        }

        [Description("B区3号料位伸出")]
        public bool MaterialReach_B3
        {
            set => SetOutput(nameof(MaterialReach_B3), value);
            get => GetOutStat(nameof(MaterialReach_B3));
        }

        [Description("B区3号料位缩回")]
        public bool MaterialRetract_B3
        {
            set => SetOutput(nameof(MaterialRetract_B3), value);
            get => GetOutStat(nameof(MaterialRetract_B3));
        }

        [Description("B区4号料位伸出")]
        public bool MaterialReach_B4
        {
            set => SetOutput(nameof(MaterialReach_B4), value);
            get => GetOutStat(nameof(MaterialReach_B4));
        }

        [Description("B区4号料位缩回")]
        public bool MaterialRetract_B4
        {
            set => SetOutput(nameof(MaterialRetract_B4), value);
            get => GetOutStat(nameof(MaterialRetract_B4));
        }

        [Description("B区5号料位伸出")]
        public bool MaterialReach_B5
        {
            set => SetOutput(nameof(MaterialReach_B5), value);
            get => GetOutStat(nameof(MaterialReach_B5));
        }

        [Description("B区5号料位缩回")]
        public bool MaterialRetract_B5
        {
            set => SetOutput(nameof(MaterialRetract_B5), value);
            get => GetOutStat(nameof(MaterialRetract_B5));
        }

        [Description("B区6号料位伸出")]
        public bool MaterialReach_B6
        {
            set => SetOutput(nameof(MaterialReach_B6), value);
            get => GetOutStat(nameof(MaterialReach_B6));
        }

        [Description("B区6号料位缩回")]
        public bool MaterialRetract_B6
        {
            set => SetOutput(nameof(MaterialRetract_B6), value);
            get => GetOutStat(nameof(MaterialRetract_B6));
        }

        [Description("B区7号料位伸出")]
        public bool MaterialReach_B7
        {
            set => SetOutput(nameof(MaterialReach_B7), value);
            get => GetOutStat(nameof(MaterialReach_B7));
        }

        [Description("B区7号料位缩回")]
        public bool MaterialRetract_B7
        {
            set => SetOutput(nameof(MaterialRetract_B7), value);
            get => GetOutStat(nameof(MaterialRetract_B7));
        }

        [Description("B区8号料位伸出")]
        public bool MaterialReach_B8
        {
            set => SetOutput(nameof(MaterialReach_B8), value);
            get => GetOutStat(nameof(MaterialReach_B8));
        }

        [Description("B区8号料位缩回")]
        public bool MaterialRetract_B8
        {
            set => SetOutput(nameof(MaterialRetract_B8), value);
            get => GetOutStat(nameof(MaterialRetract_B8));
        }

        [Description("B区9号料位伸出")]
        public bool MaterialReach_B9
        {
            set => SetOutput(nameof(MaterialReach_B9), value);
            get => GetOutStat(nameof(MaterialReach_B9));
        }

        [Description("B区9号料位缩回")]
        public bool MaterialRetract_B9
        {
            set => SetOutput(nameof(MaterialRetract_B9), value);
            get => GetOutStat(nameof(MaterialRetract_B9));
        }

        [Description("B区10号料位伸出")]
        public bool MaterialReach_B10
        {
            set => SetOutput(nameof(MaterialReach_B10), value);
            get => GetOutStat(nameof(MaterialReach_B10));
        }

        [Description("B区10号料位缩回")]
        public bool MaterialRetract_B10
        {
            set => SetOutput(nameof(MaterialRetract_B10), value);
            get => GetOutStat(nameof(MaterialRetract_B10));
        }

        [Description("B区11号料位伸出")]
        public bool MaterialReach_B11
        {
            set => SetOutput(nameof(MaterialReach_B11), value);
            get => GetOutStat(nameof(MaterialReach_B11));
        }

        [Description("B区11号料位缩回")]
        public bool MaterialRetract_B11
        {
            set => SetOutput(nameof(MaterialRetract_B11), value);
            get => GetOutStat(nameof(MaterialRetract_B11));
        }

        [Description("B区12号料位伸出")]
        public bool MaterialReach_B12
        {
            set => SetOutput(nameof(MaterialReach_B12), value);
            get => GetOutStat(nameof(MaterialReach_B12));
        }

        [Description("B区12号料位缩回")]
        public bool MaterialRetract_B12
        {
            set => SetOutput(nameof(MaterialRetract_B12), value);
            get => GetOutStat(nameof(MaterialRetract_B12));
        }

        [Description("左侧A区料仓缺料(红灯)")]
        public bool LeftSoilA_Red
        {
            set => SetOutput(nameof(LeftSoilA_Red), value);
            get => GetOutStat(nameof(LeftSoilA_Red));
        }

        [Description("左侧A区料仓有料(绿灯)")]
        public bool LeftSoilA_Green
        {
            set => SetOutput(nameof(LeftSoilA_Green), value);
            get => GetOutStat(nameof(LeftSoilA_Green));
        }

        [Description("右侧B区料仓缺料(红灯)")]
        public bool RightSoilB_Red
        {
            set => SetOutput(nameof(RightSoilB_Red), value);
            get => GetOutStat(nameof(RightSoilB_Red));
        }

        [Description("右侧B区料仓有料(绿灯)")]
        public bool RightSoilB_Green
        {
            set => SetOutput(nameof(RightSoilB_Green), value);
            get => GetOutStat(nameof(RightSoilB_Green));
        }
        #endregion

        [Description("向盖板供料机要料")]
        public bool ReqCoverFeeder
        {
            set => SetOutput(nameof(ReqCoverFeeder), value);
            get => GetOutStat(nameof(ReqCoverFeeder));
        }

        [Description("盖板供料机气缸顶升")]
        public bool CoverFeederJackUp
        {
            set => SetOutput(nameof(CoverFeederJackUp), value);
            get => GetOutStat(nameof(CoverFeederJackUp));
        }

        [Description("盖板供料机气缸下降")]
        public bool CoverFeederJackdown
        {
            set => SetOutput(nameof(CoverFeederJackdown), value);
            get => GetOutStat(nameof(CoverFeederJackdown));
        }
    }
    #endregion

    #region 模组锁附工站

    public class MultiaxisScrewInput : IoManager
    {
        [Description("急停信号")]
        public bool EmcSensor {
            get => GetInputStat(nameof(EmcSensor));
        }

        [Description("安全门信号")]
        public bool OpenDoorSensor {
            get => GetInputStat(nameof(OpenDoorSensor));
        }

        [Description("开始信号")]
        public bool StartSensor {
            get => GetInputStat(nameof(StartSensor));
        }

        [Description("停止信号")]
        public bool StopSensor {
            get => GetInputStat(nameof(StopSensor));
        }

        [Description("气压信号")]
        public bool AirPressureSensor {
            get => GetInputStat(nameof(AirPressureSensor));
        }

        [Description("前门锁状态")]
        public bool FrontDoorLock {
            get => GetInputStat(nameof(FrontDoorLock));
        }

        [Description("后门锁状态")]
        public bool BackDoorLock {
            get => GetInputStat(nameof(BackDoorLock));
        }

        [Description("上层缓存位1")]
        public bool Catch1Sensor {
            get => GetInputStat(nameof(Catch1Sensor));
        }

        [Description("上层缓存位2")]
        public bool Catch2Sensor {
            get => GetInputStat(nameof(Catch2Sensor));
        }

        [Description("上层工作到位")]
        public bool WorkSensor {
            get => GetInputStat(nameof(WorkSensor));
        }

        [Description("上层工作离开光电")]
        public bool WorkLeaveSensor {
            get => GetInputStat(nameof(WorkLeaveSensor));
        }

        [Description("顶升初始化位")]
        public bool UpStartPosion {
            get => GetInputStat(nameof(UpStartPosion));
        }

        [Description("顶升工作位")]
        public bool UpWorkPosion {
            get => GetInputStat(nameof(UpWorkPosion));
        }

        [Description("顶升偏位1")]
        public bool RisingDeviation1 {
            get => GetInputStat(nameof(RisingDeviation1));
        }

        [Description("顶升偏位2")]
        public bool RisingDeviation2 {
            get => GetInputStat(nameof(RisingDeviation2));
        }

        [Description("下层到位")]
        public bool LowWorkSensor {
            get => GetInputStat(nameof(LowWorkSensor));
        }

        [Description("下层离开")]
        public bool LowWorkLeaveSensor {
            get => GetInputStat(nameof(LowWorkLeaveSensor));
        }



        #region 供钉机
        [Description("供钉机备料完成A")]
        public bool MaterialPreparaA {
            get => GetInputStat(nameof(MaterialPreparaA));
        }

        [Description("供钉机报警")]
        public bool SupplyNailAlarm {
            get => GetInputStat(nameof(SupplyNailAlarm));
        }

        [Description("供钉机运行")]
        public bool SupplyNailRun {
            get => GetInputStat(nameof(SupplyNailRun));
        }

        [Description("落料检测A")]
        public bool BlankA {
            get => GetInputStat(nameof(BlankA));
        }

        [Description("落料检测B")]
        public bool BlankB {
            get => GetInputStat(nameof(BlankB));
        }

        [Description("清洁气缸原点位")]
        public bool ClearCylinderOrigin {
            get => GetInputStat(nameof(ClearCylinderOrigin));
        }

        [Description("清洁气缸工作位")]
        public bool ClearCylinderWork {
            get => GetInputStat(nameof(ClearCylinderWork));
        }
        #endregion
    }
    public class FourOutput : IoManager
    {
        /// <summary>
        /// 上层倍速链
        /// </summary>
        [Description("上层倍速链")]
        public bool UpChainMotor
        {
            set => SetOutput(nameof(UpChainMotor), value);
            get => GetOutStat(nameof(UpChainMotor));
        }
        /// <summary>
        /// 下层倍速链
        /// </summary>
        [Description("下层倍速链")]
        public bool LowerChainMotor
        {
            set => SetOutput(nameof(LowerChainMotor), value);
            get => GetOutStat(nameof(LowerChainMotor));
        }
        /// <summary>
        /// 缓存阻挡
        /// </summary>
        [Description("缓存阻挡")]
        public bool CatchStopUP
        {
            set => SetOutput(nameof(CatchStopUP), value);
            get => GetOutStat(nameof(CatchStopUP));
        }
        /// <summary>
        /// 工作阻挡
        /// </summary>
        [Description("工作阻挡")]
        public bool WorkCatchStopUP
        {
            set => SetOutput(nameof(WorkCatchStopUP), value);
            get => GetOutStat(nameof(WorkCatchStopUP));
        }
        /// <summary>
        /// 下层阻挡
        /// </summary>
        [Description("下层阻挡")]
        public bool LowCatchStopUP
        {
            set => SetOutput(nameof(LowCatchStopUP), value);
            get => GetOutStat(nameof(LowCatchStopUP));
        }


    }

    #endregion



}
