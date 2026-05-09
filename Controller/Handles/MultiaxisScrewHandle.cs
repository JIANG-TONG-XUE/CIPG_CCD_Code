using EvtApp.Common.Config;
using EvtApp.Config;
using EvtApp.Controller.Drivers;
using EvtApp.Execption;
using EvtApp.modle.Common;
using EvtApp.modle.IOModle;
using EvtApp.modle.ScrewData;
using EvtApp.Tools;
using EvtApp.Ui.Common;
using hzevt.Public.Model.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Handles
{

    [Bean(Type = typeof(IProcessController), Name = nameof(MultiaxisScrewHandle))]
    [StationType(StationType.MultiAxesScrew)]
    [ProcessController("MultiaxisScrewHandle", "四线三轴模组锁附")]
    public class MultiaxisScrewHandle : BaseDriverManager, IProcessController
    {

        private static bool NailLock = false;
        private static bool clearstat = false;
        private static bool sendnailstat = false;
        private Thread nailthread = null;
        private static int clearfailtimes = 0;
        Dictionary<int, string> position = new Dictionary<int, string>();

        private void MultiaxisScrewNgHandle(GtnDriver gtn, int x, int y)
        {

            try
            {

                var Output = new AixsScrewIoOut();
                var Input = new AixsScrewIoIn();

                //Z轴拉升
                var ret = gtn.GetMove(
                        new ParamValue("XPosition", x),
                        new ParamValue("YPosition", y),
                        new ParamValue("ZPosition", 0));
                if (ret.Success)
                {

                    do
                    {

                        ret = gtn.GetMoveDone();
                        if (ret.Success && (bool)ret.Obj)
                        {
                            break;
                        }

                        Thread.Sleep(100);
                    }
                    while (true);

                    //载板移栽
                    Output.UpperSpeedChainAction = false;

                    Output.UpperLayerLiftTransferCylinderUpAction = true;
                    Output.UpperLayerLiftTransferCylinderDownAction = false;
                    UtilsTools.Delay(1000);

                    Output.UpperWorkstationLowerAction = true;
                    Output.UpperWorkstationLiftAction = false;

                    do
                    {

                        if (Input.WorkPositionLiftingInitialPosition)
                        {
                            break;
                        }
                        UtilsTools.Delay(10);
                    }
                    while (true);

                    Output.UpperLayerTransferMotorRollerFeeding = false;
                    Output.UpperLayerReturnStationHighSpeedChainDischarge = false;
                    Output.UpperLayerTransferMotorRollerDischarge = true;
                    Output.UpperLayerReturnStationHighSpeedChainFeeding = true;

                    //NG螺丝盒检测
                    var Ngdrop = false;
                    Task.Run(() => {

                        do
                        {

                            UtilsTools.Delay(10);
                            Ngdrop = Input.NGMaterialBox2;
                        }
                        while (!Ngdrop);
                    });

                    //设备报警
                    AlarmFrom alarm = new AlarmFrom(AlarmType.ScrewNG);
                    alarm.ShowDialog();

                    //do {

                    //    UtilsTools.Delay(1000);
                    //    MessageBox.Show("未检测到NG螺丝丢入，是否丢入？");
                    //}
                    //while (!Ngdrop);

                    //确认移回
                    do
                    {
                        if (Input.NGProductConfirmationButton)
                        {
                            break;
                        }
                        UtilsTools.Delay(100);
                    }
                    while (true);

                    Output.UpperLayerTransferMotorRollerFeeding = true;
                    Output.UpperLayerReturnStationHighSpeedChainDischarge = true;
                    Output.UpperLayerTransferMotorRollerDischarge = false;
                    Output.UpperLayerReturnStationHighSpeedChainFeeding = false;

                    UtilsTools.Delay(5000);

                    do
                    {

                        if (Input.UpperLayerWorkPositionFrontPhotoelectric1)
                        {
                            break;
                        }
                        UtilsTools.Delay(100);
                    }
                    while (true);

                    Output.UpperLayerTransferMotorRollerFeeding = false;
                    Output.UpperLayerReturnStationHighSpeedChainDischarge = false;

                    Output.UpperWorkstationLowerAction = false;
                    Output.UpperWorkstationLiftAction = true;

                    var times = 0;

                    do
                    {

                        if (Input.WorkPositionLiftingPreventTopOffset1 && Input.WorkPositionLiftingPreventTopOffset2)
                        {

                            Output.UpperLayerLiftTransferCylinderUpAction = false;
                            Output.UpperLayerLiftTransferCylinderDownAction = true;
                            break;
                        }

                        UtilsTools.Delay(100);

                        //顶升偏位报警,10s 顶升不到位自动报警并下降
                        if (times++ > 100)
                        {

                            Output.UpperWorkstationLowerAction = true;
                            UtilsTools.Delay(10);
                            Output.UpperWorkstationLiftAction = false;
                            UtilsTools.Delay(10);

                            AlarmFrom alarm1 = new AlarmFrom(AlarmType.Jacking_In_Place_NG);
                            alarm1.ShowDialog();

                            Output.UpperWorkstationLowerAction = false;
                            Output.UpperWorkstationLiftAction = true;
                        }
                    }
                    while (true);

                    Output.UpperSpeedChainAction = true;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void NailThread()
        {

            var timeout = 8000;
            var start = DateTime.Now;
            var config = new NailsConfig();
            var Input = new AixsScrewIoIn();
            var Output = new AixsScrewIoOut();
            var failtimes = 0;

            var pipenum = string.IsNullOrEmpty(config.PipeAreaNums) ? 0 : int.Parse(config.PipeAreaNums);
            var clearnum = string.IsNullOrEmpty(config.CleanAreaNums) ? 0 : int.Parse(config.CleanAreaNums);
            var checknum = string.IsNullOrEmpty(config.CheckAreaNums) ? 0 : int.Parse(config.CheckAreaNums);


            if (NailLock)
            {
                return;
            }

            try
            {

                NailLock = true;
                var warnmsg = "";

                #region 复位气缸
                Output.SupplyNailerClampCylinderHomePos = true;
                Output.SupplyNailerClampCylinderWorkingPos = false;
                Output.NailFeedingCylinderAWorkingPos = false;
                Output.NailFeedingCylinderAHomePos = true;
                #endregion

                #region 缓存区==》检测区
                do
                {

                    failtimes++;

                    if (Input.NailingMachineMaterialPreparationCompleteA)
                    {

                        //吹钉
                        Output.SupplyNailerBlowSignalA = true;
                        do
                        {

                            if (config.ExitCheckArea)
                            {

                                if ((DateTime.Now - start).TotalMilliseconds > timeout)
                                {

                                    warnmsg += $"钉子未到长短钉检测模块，请检测是否卡钉\n\r";
                                    break;
                                }
                                if (Input.NailingMachineLongShortNailMaterialFallingDetectionA)
                                {

                                    config.CheckAreaNums = (++checknum).ToString();
                                    break;
                                }
                            }
                            else
                            {

                                Output.CleanModuleCleanCylinderHomePos = true;
                                Output.CleanModuleCleanCylinderWorkingPos = false;

                                if ((DateTime.Now - start).TotalMilliseconds > timeout)
                                {

                                    warnmsg += $"钉子未到清洁模块，请检测是否卡钉\n\r";
                                    break;
                                }
                                if (Input.CleaningModuleMaterialFallingDetectionA)
                                {

                                    config.CheckAreaNums = (++clearnum).ToString();
                                    break;
                                }
                            }

                            UtilsTools.Delay(3);
                        }
                        while (true);

                        Output.SupplyNailerBlowSignalA = false;
                        break;
                    }

                    UtilsTools.Delay(1000);

                    if (failtimes > 5)
                    {

                        warnmsg += "供钉机备钉未完成，请检查供钉机\n\r";
                        break;
                    }
                }
                while (true);
                #endregion

                #region 检测区==》清洁区
                if (config.ExitCheckArea)
                {

                    Output.SupplyNailerClampCylinderHomePos = false;
                    Output.SupplyNailerClampCylinderWorkingPos = true;
                    //UtilsTools.Delay(1000);

                    start = DateTime.Now;
                    do
                    {
                        if (Input.NailingMachineLongShortNailMaterialFallingDetectionB
                            || Input.NailingMachineLongShortNailMaterialFallingDetectionC
                            || (DateTime.Now - start).TotalSeconds > 3)
                        {
                            break;
                        }
                        UtilsTools.Delay(2);
                    }
                    while (Input.NailingMachineLongShortNailDetectionA);

                    Output.NailFeedingCylinderAWorkingPos = true;
                    Output.NailFeedingCylinderAHomePos = false;
                    Output.SupplyNailerBlowAirADropNails = true;

                    start = DateTime.Now;
                    do
                    {

                        if ((DateTime.Now - start).TotalSeconds > 5)
                        {
                            warnmsg += "钉子未到清洁模块,检测区域到清洁区域超时\n\r";
                            break;
                        }

                        UtilsTools.Delay(3);

                        if (Input.CleaningModuleMaterialFallingDetectionA)
                        {

                            config.CleanAreaNums = (++clearnum).ToString();
                            config.CheckAreaNums = (--checknum).ToString();
                            warnmsg = "";
                            break;
                        }
                    }
                    while (true);
                    Output.SupplyNailerBlowAirADropNails = false;
                }
                #endregion

                #region 清洁区==》管道
                start = DateTime.Now;
                Output.CleanModuleCleanCylinderHomePos = false;
                Output.CleanModuleCleanCylinderWorkingPos = true;
                do
                {

                    if (Input.CleaningModuleMaterialFallingDetectionB)
                    {

                        config.CleanAreaNums = (--clearnum).ToString();
                        config.PipeAreaNums = (++pipenum).ToString();
                        warnmsg = "";
                        break;
                    }

                    if ((DateTime.Now - start).TotalMilliseconds > timeout)
                    {

                        warnmsg += "钉子未从清洁模块掉落到管道，请检测是否卡钉\n\r";
                        Output.CleanModuleCleanCylinderHomePos = true;
                        Output.CleanModuleCleanCylinderWorkingPos = false;
                        break;
                    }
                    UtilsTools.Delay(3);
                }
                while (true);

                CfgHandle.write(config);

                Output.CleanModuleCleanCylinderHomePos = true;
                Output.CleanModuleCleanCylinderWorkingPos = false;
                #endregion

                #region 卡钉报警
                if (!string.IsNullOrEmpty(warnmsg))
                {

                    AlarmFrom alarm = new AlarmFrom(AlarmType.SendNailsFail, "", warnmsg);
                    alarm.ShowDialog();
                }
                #endregion

            }
            catch (Exception ex)
            {

                MessageBox.Show($"供钉逻辑出现了异常，异常原因：{ex.StackTrace};{ex.Message}");
            }

            //Set NailThread Stat
            NailLock = false;
            CfgHandle.write(config);
            var mainCore = new MainCore();
            var hook = mainCore.CallBack("UpdateNailsInfo");
            if (hook != null)
            {
                hook.call(null);
            }

            nailthread = null;
        }

        [ProcessHandler("DannyColeSendNail", "丹尼科尔吹钉")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult DannyColeSendNail(IProcedureContext context)
        {

            try
            {

                var FailProcess = context.CurrentProc.Param("FailProcess");
                var FailProcessIndex = context.GetProcessIndexByName(FailProcess.Value);
                if (FailProcessIndex < 0)
                {
                    FailProcessIndex = context.CurrentProcIndex;
                }

                sendnailstat = false;
                var failtimes = 0;
                DateTime start;
                var timeout = 5 * 1000;
                var Input = new AixsScrewIoIn();
                var Output = new AixsScrewIoOut();

                for (int i = 0; i < 5; i++)
                {

                    var config = new NailsConfig();
                    var headknum = string.IsNullOrEmpty(config.HeadAreaNums) ? 0 : int.Parse(config.HeadAreaNums);
                    var nailcounts = string.IsNullOrEmpty(config.SendNailsCount) ? 0 : int.Parse(config.SendNailsCount);
                    var pipenum = int.Parse(config.PipeAreaNums);

                    //多次清钉失败需要注意
                    if (clearfailtimes > 0)
                    {

                        var from = new AlarmFrom(
                            AlarmType.NailingCheck,
                            context.StationInfo.Station,
                            $"该设备出现自动排钉异常，重复{clearfailtimes}次清钉,请品质解锁完成后，观察首次锁附；" +
                            $"特别多次手动排钉后，设备无法确认是否每次都能正常清理出钉子，有掉钉风险！！！");
                        from.ShowDialog();

                        clearfailtimes = 0;
                    }

                    if (pipenum == 1 && nailthread == null)
                    {

                        #region Step1:模组复位

                        //检测批头是否收回
                        failtimes = 0;
                        Output.ScrewGunTightenCylHomePos = true;
                        Output.ScrewGunTightenCylWorkingPos = false;
                        do
                        {
                            if (Input.ScrewGunTighteningCylinderInitialPosition
                                && !Input.ScrewGunTighteningCylinderWorkPosition)
                            {
                                break;
                            }

                            UtilsTools.Delay(5);

                            if (failtimes++ > 1000)
                            {

                                AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"批头磁开到位感应超时");
                                alarmFrom.ShowDialog();
                            }
                        }
                        while (true);

                        //检测吸钉管是否收回
                        failtimes = 0;
                        Output.ScrewGunNailCylHomePos = true;
                        Output.ScrewGunNailCylWorkingPos = false;
                        do
                        {

                            if (!Input.ScrewGunSuctionNailCylinderWorkPosition
                                && Input.ScrewGunSuctionNailCylinderInitialPosition)
                            {
                                break;
                            }

                            UtilsTools.Delay(5);

                            if (failtimes++ > 1000)
                            {

                                AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"吸钉磁开到位感应超时");
                                alarmFrom.ShowDialog();
                            }
                        }
                        while (true);

                        //检测鸟嘴是否收回
                        failtimes = 0;
                        Output.ScrewGunGripperCylHomePos = true;
                        Output.ScrewGunGripperCylWorkingPos = false;
                        do
                        {

                            if (!Input.ScrewGunClampingBlockCylinderWorkPosition
                                && Input.ScrewGunClampingBlockCylinderInitialPosition)
                            {
                                break;
                            }

                            UtilsTools.Delay(5);

                            if (failtimes++ > 1000)
                            {

                                AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"夹持磁开到位感应超时");
                                alarmFrom.ShowDialog();
                            }
                        }
                        while (true);

                        //检测摇臂是否工作位
                        failtimes = 0;
                        Output.ScrewGunSwingArmCylWorkingPos = true;
                        Output.ScrewGunSwingArmCylHomePos = false;
                        do
                        {

                            if (!Input.ScrewGunSwingArmCylinderInitialPosition
                                && Input.ScrewGunSwingArmCylinderWorkPosition)
                            {
                                break;
                            }

                            UtilsTools.Delay(5);

                            if (failtimes++ > 1000)
                            {

                                AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"摇臂磁开到位感应超时");
                                alarmFrom.ShowDialog();
                            }
                        }
                        while (true);
                        #endregion

                        #region Step2:管内存钉 ==》 推钉到枪头
                        start = DateTime.Now;
                        Output.CleanModuleBlowAirADropMaterial = true;
                        do
                        {

                            if ((DateTime.Now - start).TotalMilliseconds > timeout)
                            {

                                //超时报警 卡钉处理
                                ErrHandle.SendWarnMsg($"头部环形光电感应超时", context.BasicConfig.Station);
                                AlarmFrom alarm = new AlarmFrom(
                                    AlarmType.SendNailsFail,
                                    context.BasicConfig.Station,
                                    $"头部环形光电感应超时");
                                alarm.ShowDialog();

                                MessageBox.Show($"系统发生卡钉，自动尝试排钉后重新作业，请确认设备安全");
                                clearstat = false;
                                context.RecordProcIndex = context.CurrentProcIndex;
                                Output.CleanModuleBlowAirADropMaterial = false;

                                return new ProcessResult(FailProcessIndex);
                            }

                            if (Input.ScrewGunMaterialFallingDetection)
                            {

                                config.SendNailsCount = (++nailcounts).ToString();
                                config.HeadAreaNums = (++headknum).ToString();
                                config.PipeAreaNums = "0";
                                CfgHandle.write(config);

                                var mainCore = new MainCore();
                                var hook = mainCore.CallBack("UpdateNailsInfo");
                                if (hook != null)
                                {
                                    hook.call(null);
                                }
                                break;
                            }

                            UtilsTools.Delay(2);
                        }
                        while (true);
                        Output.CleanModuleBlowAirADropMaterial = false;
                        #endregion

                        #region Step3:开启反向补钉
                        nailthread = new Thread(NailThread);
                        nailthread.IsBackground = true;
                        nailthread.Start();
                        #endregion

                        #region Step4:延时等待到位完成
                        UtilsTools.Delay(500);
                        sendnailstat = true;
                        #endregion

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }

                    UtilsTools.Delay(1000);
                }

                MessageBox.Show($"系统发生卡钉，自动尝试排钉后重新作业，请确认设备安全");
                clearstat = false;
                context.RecordProcIndex = context.CurrentProcIndex;

                return new ProcessResult(FailProcessIndex);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("DannyColeClearNail", "丹尼科尔复位清钉")]
        [Param("ProductName", DataType.String, "A02")]
        [Param("MoveID", DataType.String, "0")]
        [Param("DriverName", DataType.String, "mozu")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult DannyColeClearNail(IProcedureContext context)
        {

            try
            {

                var Input = new AixsScrewIoIn();
                var Output = new AixsScrewIoOut();
                var config = new NailsConfig();
                var start = DateTime.Now;
                var failtimes = 0;
                var failsendnails = 1;

                var GtnDriverName = context.CurrentProc.Param("DriverName");
                var gtndriver = Driver(GtnDriverName) as GtnDriver;

                var prepnum = string.IsNullOrEmpty(config.PrepAreaNums) ? 0 : int.Parse(config.PrepAreaNums);
                var checknum = string.IsNullOrEmpty(config.CheckAreaNums) ? 0 : int.Parse(config.CheckAreaNums);
                var clearnum = string.IsNullOrEmpty(config.CleanAreaNums) ? 0 : int.Parse(config.CleanAreaNums);
                var piepnum = string.IsNullOrEmpty(config.PipeAreaNums) ? 0 : int.Parse(config.PipeAreaNums);
                var nailcounts = string.IsNullOrEmpty(config.SendNailsCount) ? 0 : int.Parse(config.SendNailsCount);

                //更新配置
                CfgHandle.write(config);

                if (clearstat)
                {

                    if (context.RecordProcIndex > 0)
                    {

                        var index = context.RecordProcIndex;
                        context.RecordProcIndex = 0;

                        return new ProcessResult(index);
                    }

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                #region Step0:模组复位

                //检测批头是否收回
                failtimes = 0;
                Output.ScrewGunTightenCylHomePos = true;
                Output.ScrewGunTightenCylWorkingPos = false;
                do
                {
                    if (Input.ScrewGunTighteningCylinderInitialPosition
                        && !Input.ScrewGunTighteningCylinderWorkPosition)
                    {
                        break;
                    }

                    UtilsTools.Delay(5);

                    if (failtimes++ > 1000)
                    {

                        AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"批头磁开到位感应超时");
                        alarmFrom.ShowDialog();
                    }
                }
                while (true);

                //检测吸钉管是否收回
                failtimes = 0;
                Output.ScrewGunNailCylHomePos = true;
                Output.ScrewGunNailCylWorkingPos = false;
                do
                {

                    if (!Input.ScrewGunSuctionNailCylinderWorkPosition
                        && Input.ScrewGunSuctionNailCylinderInitialPosition)
                    {
                        break;
                    }

                    UtilsTools.Delay(5);

                    if (failtimes++ > 1000)
                    {

                        AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"吸钉磁开到位感应超时");
                        alarmFrom.ShowDialog();
                    }
                }
                while (true);

                //检测鸟嘴是否收回
                failtimes = 0;
                Output.ScrewGunGripperCylHomePos = true;
                Output.ScrewGunGripperCylWorkingPos = false;
                do
                {

                    if (!Input.ScrewGunClampingBlockCylinderWorkPosition
                        && Input.ScrewGunClampingBlockCylinderInitialPosition)
                    {
                        break;
                    }

                    UtilsTools.Delay(5);

                    if (failtimes++ > 1000)
                    {

                        AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"夹持磁开到位感应超时");
                        alarmFrom.ShowDialog();
                    }
                }
                while (true);

                //检测摇臂是否工作位
                failtimes = 0;
                Output.ScrewGunSwingArmCylWorkingPos = true;
                Output.ScrewGunSwingArmCylHomePos = false;
                do
                {

                    if (!Input.ScrewGunSwingArmCylinderInitialPosition
                        && Input.ScrewGunSwingArmCylinderWorkPosition)
                    {
                        break;
                    }

                    UtilsTools.Delay(5);

                    if (failtimes++ > 1000)
                    {

                        AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"摇臂磁开到位感应超时");
                        alarmFrom.ShowDialog();
                    }
                }
                while (true);
                #endregion

                #region Step1 模组移动
                int x, y, z;
                var tools = new UtilsTools();
                var database = tools.GetDatabaseDriver();
                var ret = database.GetAixsPointsINFO(context.CurrentProc.Param("ProductName"),
                    new ParamValue("PointsID", context.CurrentProc.Param("MoveID").Value));
                if (ret.Success)
                {

                    var temp = ret.Message.Split(':');
                    var msg = temp[1].Split(';');
                    x = int.Parse(msg[0]);
                    y = int.Parse(msg[1]);
                    z = int.Parse(msg[2]);

                    ret = gtndriver.GetSafeMove(
                        new ParamValue("XPosition", x),
                        new ParamValue("YPosition", y),
                        new ParamValue("ZPosition", z));
                    if (!ret.Success)
                    {

                        ErrHandle.SendWarnMsg($"模组移动失败：{ret.Message}", context.BasicConfig.Station);
                        return new ProcessResult(context.CurrentProcIndex);
                    }

                }
                else
                {

                    ErrHandle.SendWarnMsg($"{context.CurrentProc.Param("ProductName")}：" +
                        $"{context.CurrentProc.Param("MoveID").Value}，" +
                        $"未找到xyz的配置信息", context.BasicConfig.Station);
                    UtilsTools.Delay(10000);

                    return new ProcessResult(context.CurrentProcIndex);
                }
                #endregion

                if (context.RecordProcIndex > 0)
                {

                    failsendnails = 2;
                }
                for (var index = 0; index < failsendnails; index++)
                {


                    #region Step2:排除系统钉子

                    //分料切到工位
                    Output.NailFeedingCylinderAWorkingPos = true;
                    Output.NailFeedingCylinderAHomePos = false;

                    //夹持打开
                    Output.SupplyNailerClampCylinderWorkingPos = true;
                    Output.SupplyNailerClampCylinderHomePos = false;

                    //清洁气缸打开
                    Output.CleanModuleCleanCylinderHomePos = false;
                    Output.CleanModuleCleanCylinderWorkingPos = true;

                    //分料检测&&清洁下料吹气
                    //Output.SupplyNailerBlowAirADropNails = true;
                    Output.CleanModuleBlowAirADropMaterial = true;
                    UtilsTools.Delay(5000);
                    Output.SupplyNailerBlowAirADropNails = false;
                    Output.CleanModuleBlowAirADropMaterial = false;
                    #endregion


                    //存钉前清洁气缸原位
                    start = DateTime.Now;
                    do
                    {

                        Output.CleanModuleCleanCylinderHomePos = true;
                        Output.CleanModuleCleanCylinderWorkingPos = false;

                        if ((DateTime.Now - start).TotalMilliseconds > 5000)
                        {

                            //顶升异常
                            AlarmFrom alarm = new AlarmFrom(AlarmType.SingnalTimeOut, context.StationInfo.Station, "清洁气缸未到原位");
                            alarm.ShowDialog();
                            start = DateTime.Now;
                        }

                        if (Input.CleaningModuleCleaningCylinderInitialPositionSensor)
                        {

                            break;
                        }

                        UtilsTools.Delay(100);
                    }
                    while (true);

                    //吐钉子之前再吹一吹
                    Output.CleanModuleBlowAirADropMaterial = true;
                    UtilsTools.Delay(3000);
                    Output.CleanModuleBlowAirADropMaterial = false;

                    #region Step3:张开鸟嘴吐钉
                    Output.ScrewGunGripperCylHomePos = false;
                    Output.ScrewGunGripperCylWorkingPos = true;

                    if (index == 1)
                    {

                        start = DateTime.Now;
                        do
                        {

                            UtilsTools.Delay(5);
                            if (Input.NGMaterialBox1)
                            {

                                break;
                            }

                            //第二次未出钉，也允许重新执行排钉流程
                            if ((DateTime.Now - start).TotalSeconds > 5)
                            {

                                MessageBox.Show("系统卡钉，自动排钉第二次未监控到钉子排出，" +
                                    "请手动处理完卡钉故障后，确认重新自动排钉");
                                clearfailtimes++;

                                return new ProcessResult(context.CurrentProcIndex);
                            }

                        }
                        while (true);
                    }

                    UtilsTools.Delay(3000);

                    //关闭鸟嘴
                    Output.ScrewGunGripperCylHomePos = true;
                    Output.ScrewGunGripperCylWorkingPos = false;
                    #endregion

                    #region Step5:进行系统存钉
                    Output.SupplyNailerClampCylinderHomePos = true;
                    Output.SupplyNailerClampCylinderWorkingPos = false;
                    Output.NailFeedingCylinderAWorkingPos = false;
                    Output.NailFeedingCylinderAHomePos = true;

                    //缓存区==》检测区
                    do
                    {

                        failtimes++;

                        if (Input.NailingMachineMaterialPreparationCompleteA)
                        {

                            start = DateTime.Now;
                            //吹钉
                            Output.SupplyNailerBlowSignalA = true;
                            do
                            {

                                if (config.ExitCheckArea)
                                {

                                    if ((DateTime.Now - start).TotalSeconds > 10)
                                    {

                                        start = DateTime.Now;
                                        ErrHandle.SendWarnMsg("钉子未到长短钉检测模块，请检测是否卡钉",
                                            context.BasicConfig.Station);

                                        //自动排钉出现卡钉，确认后运行继续重复执行自动排钉流程
                                        Output.SupplyNailerBlowSignalA = false;
                                        MessageBox.Show("自动清钉失败，请手动处理完卡钉故障后，确认重新自动排钉");
                                        clearstat = false;

                                        return new ProcessResult(context.CurrentProcIndex);
                                    }

                                    if (Input.NailingMachineLongShortNailMaterialFallingDetectionA)
                                    {
                                        break;
                                    }
                                }
                                else
                                {

                                    if ((DateTime.Now - start).TotalSeconds > 10)
                                    {

                                        start = DateTime.Now;
                                        ErrHandle.SendWarnMsg("钉子未到清洁模块，请检测是否卡钉", context.BasicConfig.Station);

                                        Output.SupplyNailerBlowSignalA = false;
                                        MessageBox.Show("自动清钉失败，请手动处理完卡钉故障后，确认重新自动排钉");
                                        clearstat = false;

                                        return new ProcessResult(context.CurrentProcIndex);
                                    }

                                    //到清洁模块
                                    if (Input.CleaningModuleMaterialFallingDetectionA)
                                    {
                                        break;
                                    }
                                }

                                UtilsTools.Delay(5);
                            }
                            while (true);


                            Output.SupplyNailerBlowSignalA = false;
                            break;
                        }
                        else
                        {

                            UtilsTools.Delay(100);

                            if (failtimes > 100)
                            {

                                ErrHandle.SendWarnMsg("供钉机备钉未完成，请检查供钉机", context.BasicConfig.Station);
                                failtimes = 0;
                                MessageBox.Show("供钉机备钉未完成，请检查供钉机，处理完成后再次确认，确认后会重新自动排钉");
                                clearstat = false;

                                return new ProcessResult(context.CurrentProcIndex);
                            }
                        }
                    }
                    while (true);

                    //检测区==》清洁区
                    if (config.ExitCheckArea)
                    {

                        Output.SupplyNailerClampCylinderHomePos = false;
                        Output.SupplyNailerClampCylinderWorkingPos = true;

                        start = DateTime.Now;
                        do
                        {

                            if (Input.NailingMachineLongShortNailMaterialFallingDetectionB
                                || Input.NailingMachineLongShortNailMaterialFallingDetectionC
                                || (DateTime.Now - start).TotalSeconds > 2)
                            {

                                break;
                            }

                            UtilsTools.Delay(3);

                            if ((DateTime.Now - start).TotalSeconds > 5)
                            {
                                start = DateTime.Now;
                                ErrHandle.SendWarnMsg("卡在长短钉结构中", context.BasicConfig.Station);

                                MessageBox.Show("自动清钉失败，请手动处理完卡钉故障后，确认重新自动排钉");
                                clearstat = false;

                                return new ProcessResult(context.CurrentProcIndex);
                            }
                        }
                        while (Input.NailingMachineLongShortNailDetectionA);

                        Output.NailFeedingCylinderAWorkingPos = true;
                        Output.NailFeedingCylinderAHomePos = false;
                        Output.SupplyNailerBlowAirADropNails = true;

                        start = DateTime.Now;
                        do
                        {

                            if ((DateTime.Now - start).TotalSeconds > 5)
                            {
                                start = DateTime.Now;
                                ErrHandle.SendWarnMsg("钉子未到清洁模块", context.BasicConfig.Station);

                                MessageBox.Show("自动清钉失败，请手动处理完卡钉故障后，确认重新自动排钉");
                                clearstat = false;

                                return new ProcessResult(context.CurrentProcIndex);
                            }

                            UtilsTools.Delay(3);

                            if (Input.CleaningModuleMaterialFallingDetectionA)
                            {
                                break;
                            }
                        }
                        while (true);
                    }

                    //清洁区==》管道
                    start = DateTime.Now;
                    Output.CleanModuleCleanCylinderHomePos = false;
                    Output.CleanModuleCleanCylinderWorkingPos = true;
                    do
                    {

                        if (Input.CleaningModuleMaterialFallingDetectionB)
                        {

                            break;
                        }

                        if ((DateTime.Now - start).TotalSeconds > 5)
                        {
                            start = DateTime.Now;
                            ErrHandle.SendWarnMsg("钉子未从清洁模块掉落到管道，请检测是否卡钉", context.BasicConfig.Station);

                            MessageBox.Show("自动清钉失败，请手动处理完卡钉故障后，确认重新自动排钉");
                            clearstat = false;

                            return new ProcessResult(context.CurrentProcIndex);
                        }

                        UtilsTools.Delay(3);
                    }
                    while (true);

                    Output.CleanModuleCleanCylinderHomePos = true;
                    Output.CleanModuleCleanCylinderWorkingPos = false;
                    #endregion

                    #region Step6:更新配置系统数量
                    prepnum = piepnum = 1;
                    checknum = clearnum = 0;
                    config.PipeAreaNums = piepnum.ToString();
                    config.CheckAreaNums = checknum.ToString();
                    config.CleanAreaNums = clearnum.ToString();
                    config.PrepAreaNums = prepnum.ToString();
                    config.SendNailsCount = (++nailcounts).ToString();
                    config.HeadAreaNums = "0";
                    CfgHandle.write(config);

                    var mainCore = new MainCore();
                    var hook = mainCore.CallBack("UpdateNailsInfo");
                    if (hook != null)
                    {
                        hook.call(null);
                    }

                    clearstat = true;
                    #endregion
                }

                if (context.RecordProcIndex > 0)
                {

                    var index = context.RecordProcIndex;
                    context.RecordProcIndex = 0;

                    return new ProcessResult(index);
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("MultiaxisScrewWaitProduct", "模组锁附等待产品到位")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult MultiaxisScrewWaitProduct(IProcedureContext context)
        {
            try
            {

                var Input = new AixsScrewIoIn();
                var Output = new AixsScrewIoOut();

                //工作顶升气缸下降 & 工作阻挡顶升
                Output.UpperWorkstationLowerAction = true;
                Output.UpperWorkstationBlockAction = false;
                Output.UpperWorkstationLiftAction = false;

                //上下层倍速链打开
                Output.UpperSpeedChainAction = true;
                Output.LowerSpeedChainAction = true;

                //缓存位-》工作位(缓存阻挡下降)
                if ((Input.UpperLayerBufferPositionFrontPhotoelectric
                    || Input.UpperLayerBufferPositionRearPhotoelectric)
                    && !Input.UpperLayerWorkPositionFrontPhotoelectric1)
                {

                    Output.UpperBufferBlockAction = true;
                }

                //缓存阻挡上升
                if (Input.UpperLayerBufferPositionRearPhotoelectric
                    || Input.UpperLayerWorkPositionFrontPhotoelectric1)
                {

                    Output.UpperBufferBlockAction = false;

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                return new ProcessResult(context.CurrentProcIndex);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("MultiaxisScrewWorkUp", "模组锁附工作位顶升")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult MultiaxisScrewWorkUp(IProcedureContext context)
        {
            try
            {

                var Input = new AixsScrewIoIn();
                var Output = new AixsScrewIoOut();

                Output.UpperWorkstationLowerAction = false;
                Output.UpperWorkstationLiftAction = true;
                UtilsTools.Delay(3000);

                //判断是否顶升到位
                if (!Input.WorkPositionLiftingPreventTopOffset1
                    || !Input.WorkPositionLiftingPreventTopOffset2)
                {

                    //顶升异常
                    AlarmFrom alarm = new AlarmFrom(AlarmType.Jacking_In_Place_NG, context.StationInfo.Station);
                    alarm.ShowDialog();

                    return new ProcessResult(context.CurrentProcIndex);
                }

                return new ProcessResult(context.CurrentProcIndex + 1);

            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("MultiaxisScrewuploadself", "模组锁附上传设备信息")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult MultiaxisScrewuploadself(IProcedureContext context)
        {
            try
            {

                var Input = new AixsScrewIoIn();
                var evtdriver = new EvtDriver();

                EquipMentInstantInfo equipMentInstantInfo = new EquipMentInstantInfo();
                List<EquipMentInstantInfo> equipMentInstantInfos = new List<EquipMentInstantInfo>();
                EquipmentInfo equipmentInfo = new EquipmentInfo();
                UserInfo userInfo = new hzevt.Public.Model.Model.UserInfo();
                ProduceInfo produceInfo = new hzevt.Public.Model.Model.ProduceInfo();

                equipmentInfo.WorkstatioName = context.BasicConfig.Station;
                equipmentInfo.DemandStatus1 = Convert.ToInt32(!Input.UpperLayerBufferPositionFrontPhotoelectric);
                equipmentInfo.DemandStatus2 = Convert.ToInt32(!Input.LowerLayerBlockingFrontPhotoelectric);

                userInfo.Account = context.StationInfo.Worker;
                equipMentInstantInfo.equipmentInfo = equipmentInfo;
                equipMentInstantInfo.UpdateTime = DateTime.Now;
                equipMentInstantInfo.produceInfo = produceInfo;
                equipMentInstantInfo.userInfo = userInfo;

                equipMentInstantInfos.Add(equipMentInstantInfo);


                evtdriver.SyncEquipMeInstantInfo(new ParamValue("einfo", JsonConvert.SerializeObject(equipMentInstantInfos)));
                Thread.Sleep(100);

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                Thread.Sleep(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("MultiaxisScrewResleaseProduct", "模组锁附产品放行")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult MultiaxisScrewResleaseProduct(IProcedureContext context)
        {
            try
            {

                var Input = new AixsScrewIoIn();
                var Output = new AixsScrewIoOut();
                var evtdriver = new EvtDriver();
                bool NextUpRequre = false;

                //判断上站下层是否要料
                var ret = evtdriver.GetEquipmentInstance(new ParamValue("station", context.BasicConfig.NextStation));
                if (ret.Success)
                {

                    var equipMentInstantInfo = JsonConvert.DeserializeObject<EquipMentInstantInfo>(ret.Message);
                    if (equipMentInstantInfo != null)
                    {
                        if (equipMentInstantInfo.equipmentInfo != null)
                        {
                            NextUpRequre = Convert.ToBoolean(equipMentInstantInfo.equipmentInfo.DemandStatus1);
                        }
                    }

                }


                if (NextUpRequre || Input.DownstreamUpperLayerAllowDischarge)
                {

                    Output.UpperWorkstationLiftAction = false;
                    Output.UpperWorkstationLowerAction = true;
                    Output.UpperWorkstationBlockAction = true;

                    do
                    {
                        Thread.Sleep(100);
                    }
                    while (!Input.UpperLayerWorkPositionRearPhotoelectric);

                    Output.UpperWorkstationBlockAction = false;

                    return new ProcessResult(context.CurrentProcIndex + 1);

                }

                return new ProcessResult(context.CurrentProcIndex);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("MultiaxisScrewLowerReslease", "模组锁附下层放行")]
        [Param("ExposureTime", DataType.String, "10000")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult MultiaxisScrewLowerReslease(IProcedureContext context)
        {
            try
            {

                var Input = new AixsScrewIoIn();
                var Output = new AixsScrewIoOut();

                var evtdriver = new EvtDriver();
                var FlagNextUpRequre = false;
                var exposuretime = int.Parse(context.CurrentProc.Param("ExposureTime"));

                //下层无载板
                if (!Input.LowerLayerBlockingFrontPhotoelectric)
                {

                    Output.LowerBlockAction = false;
                    //上游下层允许进料
                    Output.DownstreamLowerLayerAllowFeed = true;
                    //下游下层进料完成
                    Output.DownstreamLowerLayerFeedComplete = false;
                }

                //下层到位
                if (Input.LowerLayerBlockingFrontPhotoelectric)
                {

                    //上游下层允许进料
                    Output.DownstreamLowerLayerAllowFeed = false;
                    //下游下层进料完成
                    Output.DownstreamLowerLayerFeedComplete = true;
                    //下层请求出料
                    Output.UpstreamLowerLayerRequestDischarge = true;

                    //判断上站下层是否要料
                    var ret = evtdriver.GetEquipmentInstance(new ParamValue("station", context.BasicConfig.LastStion));
                    if (ret.Success)
                    {

                        var equipMentInstantInfo = JsonConvert.DeserializeObject<EquipMentInstantInfo>(ret.Message);
                        if (equipMentInstantInfo != null)
                        {
                            if (equipMentInstantInfo.produceInfo != null)
                            {

                                FlagNextUpRequre = Convert.ToBoolean(equipMentInstantInfo.equipmentInfo.DemandStatus2);
                            }
                        }

                    }

                    if (FlagNextUpRequre)
                    {

                        Output.LowerBlockAction = true;
                        DateTime begintime = DateTime.Now;
                        do
                        {
                            if ((DateTime.Now - begintime).TotalMilliseconds > exposuretime)
                            {
                                //提示拍照异常和处理手段
                                //ErrHandle.SendWarnMsg($"下层放板：下层离开位光电感应超时", context.BasicConfig.Station);
                                Output.LowerBlockAction = false;
                                //跳转异常
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }
                            else
                            {
                                Thread.Sleep(100);
                            }
                        } while (!Input.LowerLayerBlockingRearPhotoelectric);

                        Output.LowerBlockAction = false;

                        do
                        {
                            if ((DateTime.Now - begintime).TotalMilliseconds > exposuretime)
                            {
                                //提示拍照异常和处理手段
                                //ErrHandle.SendWarnMsg($"下层放板：上站下层进料完成信号超时", context.BasicConfig.Station);
                                //跳转异常
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }
                            else
                            {
                                Thread.Sleep(100);
                            }
                        } while (!Input.LowerLayerBlockingRearPhotoelectric);
                    }
                }

                return new ProcessResult(context.CurrentProcIndex + 1);

            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("MultiAxesMove", "模组移动")]
        [Param("DriverName", DataType.String, "Mozu")]
        [Param("ProductName", DataType.String, "A02")]
        [Param("MoveID", DataType.String, "1")]
        [Param("TimeOut", DataType.String, "60")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult MultiAxesMove(IProcedureContext context)
        {
            try
            {

                var Id = int.Parse(context.CurrentProc.Param("MoveID"));
                var timeout = int.Parse(context.CurrentProc.Param("TimeOut"));
                var DriverName = context.CurrentProc.Param("DriverName");
                var driver = Driver(DriverName) as GtnDriver;
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                int x = 0, y = 0, z = 0;
                var Input = new AixsScrewIoIn();
                var Output = new AixsScrewIoOut();

                //数据库查找对应ID的空间坐标
                var tools = new UtilsTools();
                var database = tools.GetDatabaseDriver();
                var ret = database.GetAixsPointsINFO(
                    context.CurrentProc.Param("ProductName"),
                    new ParamValue("PointsID", context.CurrentProc.Param("MoveID").Value));
                if (ret.Success)
                {

                    var temp = ret.Message.Split(':');
                    var msg = temp[1].Split(';');
                    x = int.Parse(msg[0]);
                    y = int.Parse(msg[1]);
                    z = int.Parse(msg[2]);
                }
                else
                {

                    ErrHandle.SendWarnMsg($"{context.CurrentProc.Param("ProductName")}：{Id}，" +
                        $"未找到xyz的配置信息", context.BasicConfig.Station);
                    UtilsTools.Delay(10000);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                //Step3: 控制模组移动到该点位
                if (driver != null)
                {

                    ret = driver.GetSafeMove(
                        new ParamValue("XPosition", x),
                        new ParamValue("YPosition", y),
                        new ParamValue("ZPosition", z));
                    if (!ret.Success)
                    {
                        return new ProcessResult(errorProcessIndex);
                    }

                    var start = DateTime.Now;
                    do
                    {

                        ret = driver.GetMoveDone();
                        if (ret.Success && (bool)ret.Obj)
                        {
                            break;
                        }

                        Thread.Sleep(100);

                        if ((DateTime.Now - start).TotalSeconds > timeout)
                        {
                            //ErrHandle.SendWarnMsg();
                        }
                    }
                    while (true);

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }
                else
                {

                    ErrHandle.SetErrStat(ErrorCode.GlinkGtnNoMatch);

                    return new ProcessResult(errorProcessIndex);
                }

            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("MultiAxesScrew", "模组锁附")]
        [Param("GuideID", DataType.String, "1", Description = "锁附序号指引")]
        [Param("PFDriverName", DataType.String, "PF4000")]
        [Param("DriverName", DataType.String, "Adam6217")]
        [Param("Channel", DataType.String, "0")]
        [Param("MaxHigh", DataType.String, "200")]
        [Param("MinHigh", DataType.String, "-200")]
        [Param("M", DataType.String, "68.0")]
        [Param("B", DataType.String, "-200.05")]
        [Param("Program", DataType.String, "1")]
        [Param("MultiAxesName", DataType.String, "Mozu")]
        [Param("ProductName", DataType.String, "A02")]
        [Param("MoveID", DataType.String, "1")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult MultiAxesScrew(IProcedureContext context)
        {
            try
            {

                var Pest = int.Parse(context.CurrentProc.Param("Program"));
                var PFDriverName = context.CurrentProc.Param("PFDriverName");
                var GtnDriverName = context.CurrentProc.Param("MultiAxesName");
                var GuideID = int.Parse(context.CurrentProc.Param("GuideID"));
                var driver = Driver(PFDriverName) as OpenProtocolDriver;
                var gtndriver = Driver(GtnDriverName) as GtnDriver;
                var Input = new AixsScrewIoIn();
                var Output = new AixsScrewIoOut();
                var evtdriver = new EvtDriver();
                List<OpReturnData> data = null;
                var failtimes = 0;
                var ready = false;
                var mainCore = new MainCore();

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0)
                {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                var DriverName = context.CurrentProc.Param("DriverName");
                var Channel = int.Parse(context.CurrentProc.Param("Channel"));
                var MaxHigh = double.Parse(context.CurrentProc.Param("MaxHigh"));
                var MinHigh = double.Parse(context.CurrentProc.Param("MinHigh"));
                var M = double.Parse(context.CurrentProc.Param("M"));
                var B = double.Parse(context.CurrentProc.Param("B"));

                var driver6217 = Driver(DriverName) as Adam6217Driver;
                if (driver6217 == null)
                {

                    context.Message = $"Adam6217 {DriverName}：未配置，未找到！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                if (driver != null && gtndriver != null)
                {

                    var modle = new ScrewsInfoModle();
                    var temps = position[GuideID].Split(';');

                    #region 刷新锁附
                    modle.GuideX = int.Parse(temps[0]);
                    modle.GuideY = int.Parse(temps[1]);
                    modle.Num = GuideID;
                    modle.SelectColor = Color.Blue;
                    modle.Refresh = true;

                    var hook = mainCore.CallBack("UpdateScrewGuideImage");
                    if (hook != null)
                    {
                        hook.call(JsonConvert.SerializeObject(modle));
                    }
                    #endregion

                    #region Step0 状态检测
                    if (Input.ScrewGunTighteningCylinderWorkPosition
                            || !Input.ScrewGunTighteningCylinderInitialPosition)
                    {
                        MessageBox.Show("流程状态不对，，请复位后重新启动");

                        return new ProcessResult(context.CurrentProcIndex);
                    }

                    Task.Run(() => {

                        //等待送钉子到位
                        do
                        {

                            UtilsTools.Delay(5);
                        }
                        while (!sendnailstat);

                        //摇臂缩回
                        do
                        {

                            Output.ScrewGunSwingArmCylWorkingPos = false;
                            Output.ScrewGunSwingArmCylHomePos = true;

                            if (Input.ScrewGunSwingArmCylinderInitialPosition
                                && !Input.ScrewGunSwingArmCylinderWorkPosition)
                            {
                                failtimes = 0;
                                break;
                            }

                            UtilsTools.Delay(5);

                            if (failtimes++ > 1000)
                            {

                                AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"摇臂磁开到位感应超时");
                                alarmFrom.ShowDialog();
                            }
                        }
                        while (true);

                        //伸出吸钉管
                        do
                        {
                            Output.ScrewGunNailCylHomePos = false;
                            Output.ScrewGunNailCylWorkingPos = true;

                            if (Input.ScrewGunSuctionNailCylinderWorkPosition
                                && !Input.ScrewGunSuctionNailCylinderInitialPosition)
                            {
                                failtimes = 0;
                                break;
                            }

                            UtilsTools.Delay(5);

                            if (failtimes++ > 1000)
                            {

                                AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"吸钉磁开到位感应超时");
                                alarmFrom.ShowDialog();
                            }
                        }
                        while (true);

                        //开真空吸&&负压检测
                        do
                        {
                            Output.ScrewGunVacuumValveOn = true;

                            if (Input.ScrewGunPressureDetection)
                            {
                                failtimes = 0;
                                break;
                            }

                            UtilsTools.Delay(5);

                            if (failtimes++ > 1000)
                            {

                                AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"负压未达到");
                                alarmFrom.ShowDialog();
                            }
                        }
                        while (true);

                        ready = true;
                    });

                    #endregion

                    #region Step1 模组移动
                    int x, y, z;
                    var tools = new UtilsTools();
                    var database = tools.GetDatabaseDriver();
                    var ret = database.GetAixsPointsINFO(context.CurrentProc.Param("ProductName"),
                        new ParamValue("PointsID", context.CurrentProc.Param("MoveID").Value));
                    if (ret.Success)
                    {

                        var temp = ret.Message.Split(':');
                        var msg = temp[1].Split(';');
                        x = int.Parse(msg[0]);
                        y = int.Parse(msg[1]);
                        z = int.Parse(msg[2]);
                    }
                    else
                    {

                        ErrHandle.SendWarnMsg($"{context.CurrentProc.Param("ProductName")}：" +
                            $"{context.CurrentProc.Param("MoveID").Value}，" +
                            $"未找到xyz的配置信息", context.BasicConfig.Station);
                        UtilsTools.Delay(10000);

                        return new ProcessResult(context.CurrentProcIndex);
                    }

                    ret = gtndriver.GetMove(
                        new ParamValue("XPosition", x),
                        new ParamValue("YPosition", y),
                        new ParamValue("ZPosition", z));
                    if (!ret.Success)
                    {
                        return new ProcessResult(errorProcessIndex);
                    }

                    do
                    {

                        ret = gtndriver.GetMoveDone();
                        if (ret.Success && (bool)ret.Obj)
                        {
                            break;
                        }

                        UtilsTools.Delay(5);
                    }
                    while (true);
                    #endregion

                    #region Step2 电批锁附

                    driver.ClearData();
                    if (driver.SelectPest != Pest)
                    {

                        //Step1:切换程序
                        var res = driver.ChangeOpPest(new ParamValue("Pest", Pest));
                        if (!res.Success)
                        {

                            AlarmFrom from = new AlarmFrom(AlarmType.ScrewGunErr, context.BasicConfig.Station, "切换程序错误");
                            from.ShowDialog();
                            return new ProcessResult(context.CurrentProcIndex);
                        }

                        //Step2:螺丝枪使能
                        res = driver.ControlGun(new ParamValue("GunEnable", true));
                        if (!res.Success)
                        {

                            AlarmFrom from = new AlarmFrom(AlarmType.ScrewGunErr, context.BasicConfig.Station, "使能异常");
                            from.ShowDialog();
                            return new ProcessResult(context.CurrentProcIndex);
                        }

                    }

                    //等待吸钉完成
                    do
                    {

                        UtilsTools.Delay(10);
                    }
                    while (!ready);

                    //打开鸟嘴
                    Output.ScrewGunGripperCylHomePos = false;
                    Output.ScrewGunGripperCylWorkingPos = true;
                    do
                    {

                        if (Input.ScrewGunClampingBlockCylinderWorkPosition
                            && !Input.ScrewGunClampingBlockCylinderInitialPosition)
                        {
                            failtimes = 0;
                            break;
                        }

                        UtilsTools.Delay(5);

                        if (failtimes++ > 1000)
                        {

                            AlarmFrom alarmFrom = new AlarmFrom(
                                AlarmType.SingnalTimeOut, "", $"夹持磁开到位感应超时");
                            alarmFrom.ShowDialog();
                        }
                    }
                    while (true);

                    //全程负压监控
                    if (!Input.ScrewGunPressureDetection)
                    {

                        AlarmFrom from = new AlarmFrom(
                            AlarmType.SingnalTimeOut,
                            context.BasicConfig.Station,
                            "吸钉中途负压异常，钉子可能掉落到产品内部，请检查");
                        from.ShowDialog();
                    }

                    //Step3:开始IO锁附
                    Output.ScrewGunTightenCylHomePos = false;
                    Output.ControllerUnloaded = false;
                    Output.ScrewGunTightenCylWorkingPos = true;
                    Output.ControllerForwardRotation = true;
                    Thread.Sleep(500);
                    Output.ControllerUnloaded = true;

                    //Step4:获取锁附结果判断螺丝枪是否锁附完成
                    var start = DateTime.Now;
                    do
                    {

                        var res = driver.GetScrewResult();
                        if (res.Success)
                        {

                            UtilsTools.Delay(300);

                            res = driver.GetScrewResult();
                            if (res.Success)
                            {

                                //获取数据
                                data = (List<OpReturnData>)res.Obj;
                                if (data.Count >= 2) {
                       
                                    Output.ControllerUnloaded = false;
                                    break;
                                }
                            }


                        }

                        //超时报警
                        if ((DateTime.Now - start).TotalSeconds > 10)
                        {

                            //driver.ClearData();
                            break;
                        }

                        UtilsTools.Delay(10);
                    }
                    while (true);

                    Output.ScrewGunVacuumValveOn = false;
                    #endregion

                    #region Step3 清理头部钉子数量
                    //var config = new NailsConfig();
                    //var headknum = string.IsNullOrEmpty(config.HeadAreaNums) ? 0 : int.Parse(config.HeadAreaNums);
                    //config.HeadAreaNums = "0";
                    //CfgHandle.write(config);

                    //hook = mainCore.CallBack("UpdateNailsInfo");
                    //if (hook != null) {
                    //    hook.call(null);
                    //}
                    #endregion

                    #region Step4 收批头
                    //检测吸钉管位置
                    do
                    {

                        //收吸钉管
                        Output.ScrewGunNailCylHomePos = true;
                        Output.ScrewGunNailCylWorkingPos = false;

                        if (!Input.ScrewGunSuctionNailCylinderWorkPosition
                            && Input.ScrewGunSuctionNailCylinderInitialPosition)
                        {

                            failtimes = 0;
                            break;
                        }

                        UtilsTools.Delay(5);

                        if (failtimes++ > 1000)
                        {

                            AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"吸钉磁开到位感应超时");
                            alarmFrom.ShowDialog();
                        }
                    }
                    while (true);

                    //检测批头位置
                    do
                    {

                        //收批头
                        Output.ScrewGunTightenCylHomePos = true;
                        Output.ScrewGunTightenCylWorkingPos = false;

                        if (Input.ScrewGunTighteningCylinderInitialPosition
                            && !Input.ScrewGunTighteningCylinderWorkPosition)
                        {

                            failtimes = 0;
                            break;
                        }

                        UtilsTools.Delay(5);

                        if (failtimes++ > 1000)
                        {

                            AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"批头到位磁开到位感应超时");
                            alarmFrom.ShowDialog();
                        }
                    }
                    while (true);

                    //检测鸟嘴位置
                    do
                    {

                        //收鸟嘴
                        Output.ScrewGunGripperCylHomePos = true;
                        Output.ScrewGunGripperCylWorkingPos = false;

                        if (!Input.ScrewGunClampingBlockCylinderWorkPosition
                            && Input.ScrewGunClampingBlockCylinderInitialPosition)
                        {
                            failtimes = 0;
                            break;
                        }

                        UtilsTools.Delay(5);

                        if (failtimes++ > 1000)
                        {

                            AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"夹持磁开到位感应超时");
                            alarmFrom.ShowDialog();
                        }
                    }
                    while (true);
                    #endregion

                    #region Step5 NG处理与数据处理
                    if (data != null && data.Count > 0)
                    {

                        var highresult = false;
                        double highdata = 0;
                        var value = new ParamValue("Value", 80);
                        var highret = driver6217.GetData(new ParamValue("Channel", Channel), value);
                        if (highret.Success)
                        {

                            var temp = double.Parse(value);
                            highdata = M * temp + B;
                            if (highdata >= MinHigh && highdata <= MaxHigh)
                            {

                                highresult = true;
                            }
                        }
                        else
                        {

                            ErrHandle.SendWarnMsg($"点激光6217测量报错：{ret.Message}", context.BasicConfig.Station);
                        }

                        var rres = driver.GetScrewResult();
                        if (rres.Success)
                        {
                            //获取数据
                            data = (List<OpReturnData>)rres.Obj;
                        }


                        foreach (var temp in data)
                        {

                            temp.Num = GuideID.ToString();
                            temp.ProductSn = context.StationInfo.ProductSn;
                            temp.Mo = context.StationInfo.Mo;
                            temp.High = highdata.ToString();

                            database.InsertIngersollRandScrewData(new ParamValue("ScrewData", JsonConvert.SerializeObject(temp)));
                            context.Log.LogInfo($"{JsonConvert.SerializeObject(temp)}");
                            if (temp.Result == "NOK" || !highresult || data.Count <2)
                            {

                                #region 刷新锁附
                                modle.GuideX = int.Parse(temps[0]);
                                modle.GuideY = int.Parse(temps[1]);
                                modle.Num = GuideID;
                                modle.SelectColor = Color.Red;
                                modle.Refresh = true;

                                hook = mainCore.CallBack("UpdateScrewGuideImage");
                                if (hook != null)
                                {
                                    hook.call(JsonConvert.SerializeObject(modle));
                                }
                                #endregion

                                MultiaxisScrewNgHandle(gtndriver, x, y);

                                return new ProcessResult(context.CurrentProcIndex - 1);
                            }
                        }

                        #region 刷新锁附
                        modle.GuideX = int.Parse(temps[0]);
                        modle.GuideY = int.Parse(temps[1]);
                        modle.Num = GuideID;
                        modle.SelectColor = Color.Green;
                        modle.Refresh = true;

                        hook = mainCore.CallBack("UpdateScrewGuideImage");
                        if (hook != null)
                        {
                            hook.call(JsonConvert.SerializeObject(modle));
                        }
                        #endregion

                        var config = new NailsConfig();
                        var headknum = string.IsNullOrEmpty(config.HeadAreaNums) ? 0 : int.Parse(config.HeadAreaNums);
                        config.HeadAreaNums = "0";
                        CfgHandle.write(config);

                        hook = mainCore.CallBack("UpdateNailsInfo");
                        if (hook != null)
                        {
                            hook.call(null);
                        }

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                    #endregion

                    #region Step6 控制器数据异常处理
                    if (data == null || data.Count < 2)
                    {

                        AlarmFrom from = new AlarmFrom(AlarmType.ScrewNG, context.BasicConfig.Station,
                            "未收到控制器锁附数据,检查2段扭矩");
                        from.ShowDialog();
                        MultiaxisScrewNgHandle(gtndriver, x, y);
                    }
                    #endregion

                    driver.ClearData();

                    return new ProcessResult(context.CurrentProcIndex - 1);
                }
                else
                {

                    ErrHandle.SetErrStat(ErrorCode.GlinkGtnNoMatch);

                    return new ProcessResult(errorProcessIndex);
                }

            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("MultiAxesSafeScrew", "模组安全锁附，领导临时安排，不想重新配置，新增一个冗余函数")]
        [Param("GuideID", DataType.String, "1", Description = "锁附序号指引")]
        [Param("PFDriverName", DataType.String, "PF4000")]
        [Param("DriverName", DataType.String, "Adam6217")]
        [Param("Channel", DataType.String, "0")]
        [Param("MaxHigh", DataType.String, "200")]
        [Param("MinHigh", DataType.String, "-200")]
        [Param("M", DataType.String, "68.0")]
        [Param("B", DataType.String, "-200.05")]
        [Param("Program", DataType.String, "1")]
        [Param("MultiAxesName", DataType.String, "Mozu")]
        [Param("ProductName", DataType.String, "A02")]
        [Param("MoveID", DataType.String, "1")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult MultiAxesSafeScrew(IProcedureContext context)
        {
            try
            {

                var Pest = int.Parse(context.CurrentProc.Param("Program"));
                var PFDriverName = context.CurrentProc.Param("PFDriverName");
                var GtnDriverName = context.CurrentProc.Param("MultiAxesName");
                var GuideID = int.Parse(context.CurrentProc.Param("GuideID"));
                var driver = Driver(PFDriverName) as OpenProtocolDriver;
                var gtndriver = Driver(GtnDriverName) as GtnDriver;
                var Input = new AixsScrewIoIn();
                var Output = new AixsScrewIoOut();
                var evtdriver = new EvtDriver();
                List<OpReturnData> data = null;
                var failtimes = 0;
                var ready = false;
                var mainCore = new MainCore();

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0)
                {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                var DriverName = context.CurrentProc.Param("DriverName");
                var Channel = int.Parse(context.CurrentProc.Param("Channel"));
                var MaxHigh = double.Parse(context.CurrentProc.Param("MaxHigh"));
                var MinHigh = double.Parse(context.CurrentProc.Param("MinHigh"));
                var M = double.Parse(context.CurrentProc.Param("M"));
                var B = double.Parse(context.CurrentProc.Param("B"));

                var driver6217 = Driver(DriverName) as Adam6217Driver;
                if (driver6217 == null)
                {

                    context.Message = $"Adam6217 {DriverName}：未配置，未找到！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                if (driver != null && gtndriver != null)
                {

                    var modle = new ScrewsInfoModle();
                    var temps = position[GuideID].Split(';');

                    #region 刷新锁附
                    modle.GuideX = int.Parse(temps[0]);
                    modle.GuideY = int.Parse(temps[1]);
                    modle.Num = GuideID;
                    modle.SelectColor = Color.Blue;
                    modle.Refresh = true;

                    var hook = mainCore.CallBack("UpdateScrewGuideImage");
                    if (hook != null)
                    {
                        hook.call(JsonConvert.SerializeObject(modle));
                    }
                    #endregion

                    #region Step0 状态检测
                    if (Input.ScrewGunTighteningCylinderWorkPosition
                            || !Input.ScrewGunTighteningCylinderInitialPosition)
                    {
                        MessageBox.Show("流程状态不对，，请复位后重新启动");

                        return new ProcessResult(context.CurrentProcIndex);
                    }

                    Task.Run(() => {

                        //等待送钉子到位
                        do
                        {

                            UtilsTools.Delay(5);
                        }
                        while (!sendnailstat);

                        //MessageBox.Show("缩回摇臂");

                        //摇臂缩回
                        Output.ScrewGunSwingArmCylWorkingPos = false;
                        Output.ScrewGunSwingArmCylHomePos = true;
                        do
                        {

                            if (Input.ScrewGunSwingArmCylinderInitialPosition
                                && !Input.ScrewGunSwingArmCylinderWorkPosition)
                            {
                                failtimes = 0;
                                break;
                            }

                            UtilsTools.Delay(5);

                            if (failtimes++ > 1000)
                            {

                                AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"摇臂磁开到位感应超时");
                                alarmFrom.ShowDialog();
                            }
                        }
                        while (true);

                        //伸出吸钉管
                        //MessageBox.Show("伸出吸钉管");
                        Output.ScrewGunNailCylHomePos = false;
                        Output.ScrewGunNailCylWorkingPos = true;
                        do
                        {

                            if (Input.ScrewGunSuctionNailCylinderWorkPosition
                                && !Input.ScrewGunSuctionNailCylinderInitialPosition)
                            {
                                failtimes = 0;
                                break;
                            }

                            UtilsTools.Delay(5);

                            if (failtimes++ > 1000)
                            {

                                AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"吸钉磁开到位感应超时");
                                alarmFrom.ShowDialog();
                            }
                        }
                        while (true);

                        //开真空吸&&负压检测
                        //MessageBox.Show("开真空吸&&负压检测");
                        Output.ScrewGunVacuumValveOn = true;
                        do
                        {

                            if (Input.ScrewGunPressureDetection)
                            {
                                failtimes = 0;
                                break;
                            }

                            UtilsTools.Delay(5);

                            if (failtimes++ > 1000)
                            {

                                AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"负压未达到");
                                alarmFrom.ShowDialog();
                            }
                        }
                        while (true);

                        ready = true;
                    });

                    #endregion

                    #region Step1 模组移动
                    int x, y, z;
                    var tools = new UtilsTools();
                    var database = tools.GetDatabaseDriver();
                    var ret = database.GetAixsPointsINFO(context.CurrentProc.Param("ProductName"),
                        new ParamValue("PointsID", context.CurrentProc.Param("MoveID").Value));
                    if (ret.Success)
                    {

                        var temp = ret.Message.Split(':');
                        var msg = temp[1].Split(';');
                        x = int.Parse(msg[0]);
                        y = int.Parse(msg[1]);
                        z = int.Parse(msg[2]);
                    }
                    else
                    {

                        ErrHandle.SendWarnMsg($"{context.CurrentProc.Param("ProductName")}：" +
                            $"{context.CurrentProc.Param("MoveID").Value}，" +
                            $"未找到xyz的配置信息", context.BasicConfig.Station);
                        UtilsTools.Delay(10000);

                        return new ProcessResult(context.CurrentProcIndex);
                    }

                    ret = gtndriver.GetSafeMove(
                        new ParamValue("XPosition", x),
                        new ParamValue("YPosition", y),
                        new ParamValue("ZPosition", z));
                    if (!ret.Success)
                    {
                        return new ProcessResult(errorProcessIndex);
                    }

                    do
                    {

                        ret = gtndriver.GetMoveDone();
                        if (ret.Success && (bool)ret.Obj)
                        {
                            break;
                        }

                        UtilsTools.Delay(5);
                    }
                    while (true);
                    #endregion

                    #region Step2 电批锁附

                    driver.ClearData();
                    if (driver.SelectPest != Pest)
                    {

                        //Step1:切换程序
                        var res = driver.ChangeOpPest(new ParamValue("Pest", Pest));
                        if (!res.Success)
                        {

                            AlarmFrom from = new AlarmFrom(AlarmType.ScrewGunErr, context.BasicConfig.Station, "切换程序错误");
                            from.ShowDialog();
                            return new ProcessResult(context.CurrentProcIndex);
                        }

                        //Step2:螺丝枪使能
                        res = driver.ControlGun(new ParamValue("GunEnable", true));
                        if (!res.Success)
                        {

                            AlarmFrom from = new AlarmFrom(AlarmType.ScrewGunErr, context.BasicConfig.Station, "使能异常");
                            from.ShowDialog();
                            return new ProcessResult(context.CurrentProcIndex);
                        }

                    }

                    //等待吸钉完成
                    do
                    {

                        UtilsTools.Delay(10);
                    }
                    while (!ready);

                    //打开鸟嘴
                    do
                    {

                        Output.ScrewGunGripperCylHomePos = false;
                        Output.ScrewGunGripperCylWorkingPos = true;

                        if (Input.ScrewGunClampingBlockCylinderWorkPosition
                            && !Input.ScrewGunClampingBlockCylinderInitialPosition)
                        {
                            failtimes = 0;
                            break;
                        }

                        UtilsTools.Delay(5);

                        if (failtimes++ > 1000)
                        {

                            AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"夹持磁开到位感应超时");
                            alarmFrom.ShowDialog();
                        }
                    }
                    while (true);

                    //全程负压监控
                    if (!Input.ScrewGunPressureDetection)
                    {

                        AlarmFrom from = new AlarmFrom(
                            AlarmType.SingnalTimeOut,
                            context.BasicConfig.Station,
                            "吸钉中途负压异常，钉子可能掉落到产品内部，请检查");
                        from.ShowDialog();
                    }

                    //Step3:开始IO锁附
                    Output.ScrewGunTightenCylHomePos = false;
                    Output.ControllerUnloaded = false;
                    Output.ScrewGunTightenCylWorkingPos = true;
                    Output.ControllerForwardRotation = true;
                    Thread.Sleep(500);
                    Output.ControllerUnloaded = true;

                    //Step4:获取锁附结果判断螺丝枪是否锁附完成
                    var start = DateTime.Now;
                    do
                    {

                        var res = driver.GetScrewResult();
                        if (res.Success)
                        {

                            UtilsTools.Delay(300);

                            res = driver.GetScrewResult();
                            if (res.Success)
                            {

                                //获取数据
                                data = (List<OpReturnData>)res.Obj;

                                if (data.Count >= 2)
                                {

                                    //清除数据                            
                                    Output.ControllerUnloaded = false;
                                    break;
                                }
                            }
                        }

                        //超时报警
                        if ((DateTime.Now - start).TotalSeconds > 10)
                        {

                            driver.ClearData();
                            break;
                        }

                        UtilsTools.Delay(10);
                    }
                    while (true);

                    Output.ScrewGunVacuumValveOn = false;
                    #endregion

                    #region Step3 清理头部钉子数量
                    //var config = new NailsConfig();
                    //var headknum = string.IsNullOrEmpty(config.HeadAreaNums) ? 0 : int.Parse(config.HeadAreaNums);
                    //config.HeadAreaNums = "0";
                    //CfgHandle.write(config);

                    //hook = mainCore.CallBack("UpdateNailsInfo");
                    //if (hook != null) {
                    //    hook.call(null);
                    //}
                    #endregion

                    #region Step4 收批头
                    //检测吸钉管位置
                    do
                    {

                        Output.ScrewGunNailCylHomePos = true;
                        Output.ScrewGunNailCylWorkingPos = false;

                        if (!Input.ScrewGunSuctionNailCylinderWorkPosition
                            && Input.ScrewGunSuctionNailCylinderInitialPosition)
                        {

                            failtimes = 0;
                            break;
                        }

                        UtilsTools.Delay(5);

                        if (failtimes++ > 1000)
                        {

                            AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"吸钉磁开到位感应超时");
                            alarmFrom.ShowDialog();
                        }
                    }
                    while (true);

                    //检测批头位置
                    do
                    {

                        //收批头
                        Output.ScrewGunTightenCylHomePos = true;
                        Output.ScrewGunTightenCylWorkingPos = false;

                        if (Input.ScrewGunTighteningCylinderInitialPosition
                            && !Input.ScrewGunTighteningCylinderWorkPosition)
                        {

                            failtimes = 0;
                            break;
                        }

                        UtilsTools.Delay(5);

                        if (failtimes++ > 1000)
                        {

                            AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"批头到位磁开到位感应超时");
                            alarmFrom.ShowDialog();
                        }
                    }
                    while (true);

                    //检测鸟嘴位置
                    do
                    {

                        //收鸟嘴
                        Output.ScrewGunGripperCylHomePos = true;
                        Output.ScrewGunGripperCylWorkingPos = false;

                        if (!Input.ScrewGunClampingBlockCylinderWorkPosition
                            && Input.ScrewGunClampingBlockCylinderInitialPosition)
                        {
                            failtimes = 0;
                            break;
                        }

                        UtilsTools.Delay(5);

                        if (failtimes++ > 1000)
                        {

                            AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"夹持磁开到位感应超时");
                            alarmFrom.ShowDialog();
                        }
                    }
                    while (true);
                    #endregion

                    #region Step5 NG处理与数据处理
                    if (data != null && data.Count > 0)
                    {

                        var highresult = false;
                        double highdata = 0;
                        var value = new ParamValue("Value", 80);
                        var highret = driver6217.GetData(new ParamValue("Channel", Channel), value);
                        if (ret.Success)
                        {

                            var temp = double.Parse(value);
                            highdata = M * temp + B;
                            context.Log.LogInfo($"点位：{GuideID}；High：{data}");

                            if (highdata >= MinHigh && highdata <= MaxHigh)
                            {

                                highresult = true;
                            }
                        }
                        else
                        {

                            ErrHandle.SendWarnMsg($"点激光6217测量报错：{ret.Message}", context.BasicConfig.Station);
                        }

                        foreach (var temp in data)
                        {

                            temp.Num = GuideID.ToString();
                            temp.ProductSn = context.StationInfo.ProductSn;
                            temp.Mo = context.StationInfo.Mo;
                            temp.High = highdata.ToString();

                            database.InsertIngersollRandScrewData(new ParamValue("ScrewData", JsonConvert.SerializeObject(temp)));
                            context.Log.LogInfo($"{JsonConvert.SerializeObject(temp)}");

                            if (temp.Result == "NOK" || !highresult || data.Count < 2)
                            {

                                #region 刷新锁附
                                modle.GuideX = int.Parse(temps[0]);
                                modle.GuideY = int.Parse(temps[1]);
                                modle.Num = GuideID;
                                modle.SelectColor = Color.Red;
                                modle.Refresh = true;

                                hook = mainCore.CallBack("UpdateScrewGuideImage");
                                if (hook != null)
                                {
                                    hook.call(JsonConvert.SerializeObject(modle));
                                }
                                #endregion

                                MultiaxisScrewNgHandle(gtndriver, x, y);

                                return new ProcessResult(context.CurrentProcIndex - 1);
                            }
                        }

                        #region 刷新锁附
                        modle.GuideX = int.Parse(temps[0]);
                        modle.GuideY = int.Parse(temps[1]);
                        modle.Num = GuideID;
                        modle.SelectColor = Color.Green;
                        modle.Refresh = true;

                        hook = mainCore.CallBack("UpdateScrewGuideImage");
                        if (hook != null)
                        {
                            hook.call(JsonConvert.SerializeObject(modle));
                        }
                        #endregion

                        var config = new NailsConfig();
                        var headknum = string.IsNullOrEmpty(config.HeadAreaNums) ? 0 : int.Parse(config.HeadAreaNums);
                        config.HeadAreaNums = "0";
                        CfgHandle.write(config);

                        hook = mainCore.CallBack("UpdateNailsInfo");
                        if (hook != null)
                        {
                            hook.call(null);
                        }

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                    #endregion

                    #region Step6 控制器数据异常处理
                    if (data == null || data.Count < 2 )
                    {

                        AlarmFrom from = new AlarmFrom(AlarmType.ScrewNG, context.BasicConfig.Station,
                            $"未收到控制器锁附数据或者数据少于2条,检查2段是否丢失");
                        from.ShowDialog();
                        MultiaxisScrewNgHandle(gtndriver, x, y);
                    }
                    #endregion

                    driver.ClearData();

                    return new ProcessResult(context.CurrentProcIndex - 1);
                }
                else
                {

                    ErrHandle.SetErrStat(ErrorCode.GlinkGtnNoMatch);

                    return new ProcessResult(errorProcessIndex);
                }

            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("MultiAxesMonitorAirPresure", "锁附站监控气压")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult MultiAxesMonitorAirPresure(IProcedureContext context)
        {
            try
            {

                var Input = new AixsScrewIoIn();

                if (Input.PressureGaugeDetection)
                {

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                //气压报警
                AlarmFrom alarm = new AlarmFrom(AlarmType.Air_Pressure_Alarm, context.StationInfo.Station);
                alarm.ShowDialog();

                return new ProcessResult(context.CurrentProcIndex);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("MultiAxesMonitorDoor", "锁附站监控安全门")]
        [Param("MultiAxesName", DataType.String, "Mozu")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult MultiAxesMonitorDoor(IProcedureContext context)
        {
            try
            {

                var Input = new AixsScrewIoIn();
                var GtnDriverName = context.CurrentProc.Param("MultiAxesName");
                var gtndriver = Driver(GtnDriverName) as GtnDriver;

                if (Input.FrontDoorLockEngaged)
                {

                    //恢复既定速度
                    if ((int)gtndriver.GetMoveSpeed().Obj == 0)
                    {
                        gtndriver.SetMoveSpeed(new ParamValue("Speed", gtndriver.SetSpeed));
                    }

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                //设置速度
                gtndriver.SetMoveSpeed(new ParamValue("Speed", 0));

                //安全门报警
                AlarmFrom alarm = new AlarmFrom(AlarmType.DoorIsOpen, context.StationInfo.Station, $"安全门被打开，安全保护触发：模组速度被降低到0");
                alarm.ShowDialog();

                return new ProcessResult(context.CurrentProcIndex);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("NailsMateriaMoniror", "供钉机状态监控，缺料&&异常报错")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult NailsMateriaMoniror(IProcedureContext context)
        {
            try
            {

                var Input = new AixsScrewIoIn();
                var Output = new AixsScrewIoOut();

                if (!Input.NailingMachineFaultSignal && !Input.NailingMachineShortage)
                {

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                if (Input.NailingMachineFaultSignal)
                {

                    //自动复位
                    Output.SupplyNailerRemoteReset = true;
                    UtilsTools.Delay(1000);
                    Output.SupplyNailerRemoteReset = false;

                    UtilsTools.Delay(3000);

                    //供钉机报警
                    if (Input.NailingMachineFaultSignal)
                    {

                        AlarmFrom alarm = new AlarmFrom(
                            AlarmType.NailingMachineError, context.StationInfo.Station, "供钉机软件自动复位失败请联系设备、机械排查设备");
                        alarm.ShowDialog();
                    }
                }


                if (Input.NailingMachineShortage)
                {

                    AlarmFrom alarm = new AlarmFrom(AlarmType.NailingMachineShort, context.StationInfo.Station, "供钉机缺钉子");
                    alarm.ShowDialog();
                }

                return new ProcessResult(context.CurrentProcIndex);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("MultiAxesSpointCheckScrew", "模组扭矩点检")]
        [Param("PFDriverName", DataType.String, "PF4000")]
        [Param("Program", DataType.String, "1")]
        [Param("MultiAxesName", DataType.String, "Mozu")]
        [Param("ProductName", DataType.String, "A02")]
        [Param("MoveID", DataType.String, "100")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult MultiAxesSpointCheckScrew(IProcedureContext context)
        {
            try
            {

                var Pest = int.Parse(context.CurrentProc.Param("Program"));
                var PFDriverName = context.CurrentProc.Param("PFDriverName");
                var GtnDriverName = context.CurrentProc.Param("MultiAxesName");
                var driver = Driver(PFDriverName) as OpenProtocolDriver;
                var gtndriver = Driver(GtnDriverName) as GtnDriver;
                var Input = new AixsScrewIoIn();
                var Output = new AixsScrewIoOut();
                var failtimes = 0;
                List<OpReturnData> data = null;
                var tools = new UtilsTools();
                var database = tools.GetDatabaseDriver();

                if (context.StationInfo.TorqueSpotCheck)
                {

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                //查询该步点检是否12H内执行
                var spotcheckresult = database.GetSpotCheck(
                    new ParamValue("ProductName", context.StationInfo.ProductName),
                    new ParamValue("CheckName", "MultiAxesSpointCheckScrew"));
                if (spotcheckresult.Success)
                {

                    List<SpotCheckModle> spotchecks = JsonConvert.DeserializeObject<List<SpotCheckModle>>(spotcheckresult.Message);
                    for (int i = 0; i < spotchecks.Count; i++)
                    {

                        if ((DateTime.Now - spotchecks[i].CheckTime).TotalMinutes < 720)
                        {

                            context.Log.LogInfo($"上次点检时间：{spotchecks[i].CheckTime},至今：{(DateTime.Now - spotchecks[i].CheckTime).TotalMinutes / 60}H");
                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }
                    }
                }

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0)
                {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                if (driver != null && gtndriver != null)
                {

                    #region Step0 状态检测
                    if (Input.ScrewGunTighteningCylinderWorkPosition
                            || !Input.ScrewGunTighteningCylinderInitialPosition)
                    {
                        MessageBox.Show("流程状态不对，，请复位后重新启动");

                        return new ProcessResult(context.CurrentProcIndex);
                    }

                    //MessageBox.Show("缩回摇臂");
                    //摇臂缩回
                    Output.ScrewGunSwingArmCylWorkingPos = false;
                    Output.ScrewGunSwingArmCylHomePos = true;
                    do
                    {

                        if (Input.ScrewGunSwingArmCylinderInitialPosition
                            && !Input.ScrewGunSwingArmCylinderWorkPosition)
                        {
                            failtimes = 0;
                            break;
                        }

                        UtilsTools.Delay(5);

                        if (failtimes++ > 1000)
                        {

                            AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"摇臂磁开到位感应超时");
                            alarmFrom.ShowDialog();
                        }
                    }
                    while (true);

                    //伸出吸钉管
                    //MessageBox.Show("伸出吸钉管");
                    Output.ScrewGunNailCylHomePos = false;
                    Output.ScrewGunNailCylWorkingPos = true;
                    do
                    {

                        if (Input.ScrewGunSuctionNailCylinderWorkPosition
                            && !Input.ScrewGunSuctionNailCylinderInitialPosition)
                        {
                            failtimes = 0;
                            break;
                        }

                        UtilsTools.Delay(5);

                        if (failtimes++ > 1000)
                        {

                            AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"吸钉磁开到位感应超时");
                            alarmFrom.ShowDialog();
                        }
                    }
                    while (true);

                    ////开真空吸&&负压检测
                    ////MessageBox.Show("开真空吸&&负压检测");
                    //Output.ScrewGunVacuumValveOn = true;
                    //do {

                    //    if (Input.ScrewGunPressureDetection) {

                    //        break;
                    //    }

                    //    UtilsTools.Delay(5);

                    //    if (failtimes++ > 1000) {

                    //        AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"负压未达到");
                    //        alarmFrom.ShowDialog();
                    //    }
                    //}
                    //while (true);

                    #endregion

                    #region Step1 模组移动
                    int x, y, z;
                    var ret = database.GetAixsPointsINFO(context.CurrentProc.Param("ProductName"),
                        new ParamValue("PointsID", context.CurrentProc.Param("MoveID").Value));
                    if (ret.Success)
                    {

                        var temp = ret.Message.Split(':');
                        var msg = temp[1].Split(';');
                        x = int.Parse(msg[0]);
                        y = int.Parse(msg[1]);
                        z = int.Parse(msg[2]);
                    }
                    else
                    {

                        ErrHandle.SendWarnMsg($"{context.CurrentProc.Param("ProductName")}：" +
                            $"{context.CurrentProc.Param("MoveID").Value}，" +
                            $"未找到xyz的配置信息", context.BasicConfig.Station);
                        UtilsTools.Delay(10000);

                        return new ProcessResult(context.CurrentProcIndex);
                    }

                    ret = gtndriver.GetSafeMove(
                        new ParamValue("XPosition", x),
                        new ParamValue("YPosition", y),
                        new ParamValue("ZPosition", z));
                    if (!ret.Success)
                    {
                        return new ProcessResult(errorProcessIndex);
                    }

                    do
                    {

                        ret = gtndriver.GetMoveDone();
                        if (ret.Success && (bool)ret.Obj)
                        {
                            break;
                        }

                        Thread.Sleep(100);
                    }
                    while (true);

                    #endregion

                    #region Step2 锁附气缸运动
                    //打开鸟嘴
                    //MessageBox.Show("打开鸟嘴");
                    Output.ScrewGunGripperCylHomePos = false;
                    Output.ScrewGunGripperCylWorkingPos = true;
                    do
                    {

                        if (Input.ScrewGunClampingBlockCylinderWorkPosition
                            && !Input.ScrewGunClampingBlockCylinderInitialPosition)
                        {
                            break;
                        }

                        UtilsTools.Delay(5);

                        if (failtimes++ > 1000)
                        {

                            AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"夹持磁开到位感应超时");
                            alarmFrom.ShowDialog();
                        }
                    }
                    while (true);
                    #endregion

                    #region Step3 电批锁附
                    driver.ClearData();
                    //Step1:切换程序
                    var res = driver.ChangeOpPest(new ParamValue("Pest", Pest));
                    if (!res.Success)
                    {

                        AlarmFrom from = new AlarmFrom(AlarmType.ScrewGunErr, context.BasicConfig.Station, "切换程序错误");
                        from.ShowDialog();
                        return new ProcessResult(context.CurrentProcIndex);
                    }

                    //Step2:螺丝枪使能
                    res = driver.ControlGun(new ParamValue("GunEnable", true));
                    if (!res.Success)
                    {

                        AlarmFrom from = new AlarmFrom(AlarmType.ScrewGunErr, context.BasicConfig.Station, "使能异常");
                        from.ShowDialog();
                        return new ProcessResult(context.CurrentProcIndex);
                    }

                    //Step3:开始IO锁附
                    Output.ScrewGunTightenCylHomePos = false;
                    Output.ScrewGunTightenCylWorkingPos = true;
                    Output.ControllerForwardRotation = true;
                    Thread.Sleep(300);
                    Output.ControllerUnloaded = true;

                    //Step4:获取锁附结果判断螺丝枪是否锁附完成
                    var start = DateTime.Now;
                    do
                    {

                        res = driver.GetScrewResult();
                        if (res.Success)
                        {

                            UtilsTools.Delay(300);

                            res = driver.GetScrewResult();
                            if (res.Success)
                            {

                                //获取数据
                                data = (List<OpReturnData>)res.Obj;

                                //清除数据                            
                                //Output.ControllerForwardRotation = false;
                                Output.ControllerUnloaded = false;
                                break;
                            }
                        }

                        //超时报警
                        if ((DateTime.Now - start).TotalSeconds > 30)
                        {

                            AlarmFrom from = new AlarmFrom(AlarmType.ScrewNG, context.BasicConfig.Station, "未收到锁附数据");
                            from.ShowDialog();
                            driver.ClearData();
                            break;
                        }

                        UtilsTools.Delay(10);
                    }
                    while (true);

                    Output.ScrewGunVacuumValveOn = false;
                    #endregion

                    #region Step5 收批头Z拉升                   
                    //收吸钉管
                    Output.ScrewGunNailCylHomePos = true;
                    Output.ScrewGunNailCylWorkingPos = false;
                    do
                    {

                        if (!Input.ScrewGunSuctionNailCylinderWorkPosition
                            && Input.ScrewGunSuctionNailCylinderInitialPosition)
                        {
                            failtimes = 0;
                            break;
                        }

                        UtilsTools.Delay(5);

                        if (failtimes++ > 1000)
                        {

                            AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"吸钉磁开到位感应超时");
                            alarmFrom.ShowDialog();
                        }
                    }
                    while (true);

                    //收批头
                    Output.ScrewGunTightenCylHomePos = true;
                    Output.ScrewGunTightenCylWorkingPos = false;
                    do
                    {

                        if (Input.ScrewGunTighteningCylinderInitialPosition
                            && !Input.ScrewGunTighteningCylinderWorkPosition)
                        {
                            failtimes = 0;
                            break;
                        }

                        UtilsTools.Delay(5);

                        if (failtimes++ > 1000)
                        {

                            AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"批头到位磁开到位感应超时");
                            alarmFrom.ShowDialog();
                        }
                    }
                    while (true);

                    //收鸟嘴
                    Output.ScrewGunGripperCylHomePos = true;
                    Output.ScrewGunGripperCylWorkingPos = false;
                    do
                    {

                        if (!Input.ScrewGunClampingBlockCylinderWorkPosition
                            && Input.ScrewGunClampingBlockCylinderInitialPosition)
                        {
                            failtimes = 0;
                            break;
                        }

                        UtilsTools.Delay(5);

                        if (failtimes++ > 1000)
                        {

                            AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"夹持磁开到位感应超时");
                            alarmFrom.ShowDialog();
                        }
                    }
                    while (true);
                    #endregion

                    #region Step6 NG处理与数据处理
                    if (data.Count > 0)
                    {

                        foreach (var temp in data)
                        {

                            temp.Num = "0";
                            temp.ProductSn = "ASSEMBLE-SPOTCHECK";
                            temp.Mo = "ASSEMBLE-SPOTCHECK";

                            database.InsertIngersollRandScrewData(new ParamValue("ScrewData", JsonConvert.SerializeObject(temp)));
                            context.Log.LogInfo($"{JsonConvert.SerializeObject(temp)}");
                            if (temp.Result == "NOK")
                            {

                                //MultiaxisScrewNgHandle(gtndriver, x, y);

                                AlarmFrom alarm = new AlarmFrom(AlarmType.TorqueSpotCheckNG, context.BasicConfig.Station, "扭矩点检不合格");
                                alarm.ShowDialog();

                                driver.ClearData();
                                return new ProcessResult(context.CurrentProcIndex - 1);
                            }
                        }

                        driver.ClearData();

                        context.StationInfo.TorqueSpotCheck = true;

                        //记录点检数据
                        database.RecordSpotCheck(
                            new ParamValue("ProductName", context.StationInfo.ProductName),
                            new ParamValue("CheckName", "MultiAxesSpointCheckScrew"),
                            new ParamValue("CheckResult", "OK"));
                        context.StationInfo.BackUpConfig = true;

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                    #endregion

                    driver.ClearData();
                    database.RecordSpotCheck(
                        new ParamValue("ProductName", context.StationInfo.ProductName),
                        new ParamValue("CheckName", "MultiAxesSpointCheckScrew"),
                        new ParamValue("CheckResult", "NG"));

                    return new ProcessResult(context.CurrentProcIndex - 1);
                }
                else
                {

                    ErrHandle.SetErrStat(ErrorCode.GlinkGtnNoMatch);

                    return new ProcessResult(errorProcessIndex);
                }

            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("MultiaxisScrewLoadProject", "模组锁附加载锁附工程")]
        [Param("ProductCode", DataType.String, "10.81.07.000001232")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult MultiaxisScrewLoadProject(IProcedureContext context)
        {
            try
            {

                var evtdriver = new EvtDriver();
                var modle = new ScrewsInfoModle();
                //清除点位
                position.Clear();

                var ret = evtdriver.LoadProject(
                    new ParamValue("Station", context.BasicConfig.Station),
                    context.CurrentProc.Param("ProductCode"));
                if (ret.Success)
                {
                    var workproduce = JsonConvert.DeserializeObject<WorkProduce>(ret.Message);
                    if (workproduce.steps.Count > 0)
                    {

                        var tools = new UtilsTools();
                        int placeNumber = 1;

                        modle.ScrewGiudeImagePath = tools.DownloadImage(workproduce.imgs[0]);
                        var mainCore = new MainCore();
                        var hook = mainCore.CallBack("LoadScrewGuideImage");
                        if (hook != null)
                        {
                            hook.call(JsonConvert.SerializeObject(modle));
                        }

                        for (int i = 0; i < workproduce.steps.Count; i++)
                        {

                            if (workproduce.steps[i].TYPE == (int)WorkProduceStepType.LockGuide)
                            {

                                decimal b = (decimal)520 / 760;
                                modle.GuideX = Convert.ToInt32(workproduce.steps[i].X * b);
                                modle.GuideY = Convert.ToInt32(workproduce.steps[i].Y * b);
                                modle.Num = placeNumber;
                                modle.SelectColor = Color.Yellow;
                                modle.Refresh = true;

                                position.Add(placeNumber++, $"{modle.GuideX};{modle.GuideY}");
                            }
                        }
                    }

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }
                else
                {
                    MessageBox.Show("获取工程文件失败，请联系工艺进行确认！");
                }

                return new ProcessResult(context.CurrentProcIndex);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("CheckMultiaxisScrewTools", "检查模组锁附工装")]
        [Param("Type", DataType.String, "0101")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult CheckMultiaxisScrewTools(IProcedureContext context)
        {
            try
            {

                var Input = new AixsScrewIoIn();
                var type = int.Parse(context.CurrentProc.Param("Type"));
                var data = 0;

                if (Input.FixtureConfirmationSignal1)
                {
                    data += 1000;
                }

                if (Input.FixtureConfirmationSignal2)
                {
                    data += 100;
                }

                if (Input.FixtureConfirmationSignal3)
                {
                    data += 10;
                }

                if (Input.FixtureConfirmationSignal4)
                {
                    data += 1;
                }

                if (data == type)
                {

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                AlarmFrom alarm = new AlarmFrom(AlarmType.ToolsUseError);
                alarm.ShowDialog();

                return new ProcessResult(context.CurrentProcIndex);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }
    }
}
