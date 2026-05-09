using EvtApp.Controller.Drivers;
using EvtApp.Execption;
using EvtApp.modle.IOModle;
using EvtApp.Tools;
using EvtApp.Ui.Common;
using hzevt.Public.Model.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EvtApp.Controller.Handles
{
    [Bean(Type = typeof(IProcessController), Name = nameof(OldCcdHandle))]
    [StationType(StationType.AOI)]
    [ProcessController("OldCcdHandle", "旧款CCD程序")]
    public class OldCcdHandle : BaseDriverManager, IProcessController
    {
        [ProcessHandler("OldCcdWaitProduct", "等待产品到位")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult OldCcdWaitProduct(IProcedureContext context)
        {
            try
            {

                var Input = new CcdIoIn();
                var Output = new CcdIoOut();

                Output.WorkJackUp = false;
                Output.WorkJackDown = true;

                Output.WorkStopDown = false;
                Output.CacheStopDown = false;

                ////上下层倍速链打开
                Output.GreenLamp = true;
                Output.UpChainMotor = true;
                Output.LowerChainMotor = true;

                //工作位有产品
                if (Input.WorkArrive)
                {

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                if (Input.CacheArrive && !Input.WorkArrive)
                {

                    Output.CacheStopDown = true;
                    UtilsTools.Delay(1000);
                    Output.CacheStopDown = false;//缓存抬起防连扳

                    if (!Input.CacheArrive)
                    {
                        Output.CacheStopDown = false;//缓存抬起防连扳
                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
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

        [ProcessHandler("OldCcdReleaseProduct", "产品放行")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult OldCcdReleaseProduct(IProcedureContext context)
        {
            try
            {

                var Input = new CcdIoIn();
                var Output = new CcdIoOut();
                var evtdriver = new EvtDriver();
                var NextUpRequre = false;

                //判断下站是否要料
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

                if (NextUpRequre || Input.UpRequreMaterialAllow)
                {
                    //工作阻挡&工作位下降
                    Output.WorkStopDown = true;
                    Output.WorkJackUp = false;
                    Output.WorkJackDown = true;
                }

                //工作位后光电感应
                if (Input.WorkLeave)
                {
                    Output.WorkStopDown = false;

                    return new ProcessResult(context.CurrentProcIndex + 1);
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

        [ProcessHandler("OldCcdUpProduct", "工作顶升")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult OldCcdUpProduct(IProcedureContext context)
        {
            try
            {

                var Input = new CcdIoIn();
                var Output = new CcdIoOut();

                var start = DateTime.Now;
                do
                {

                    Output.WorkJackUp = true;
                    Output.WorkJackDown = false;

                    if (Input.WorkJackUpSensor)
                    {
                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }

                    if ((DateTime.Now - start).TotalSeconds > 15)
                    {

                        Output.WorkJackUp = false;
                        Output.WorkJackDown = true;

                        AlarmFrom alarm = new AlarmFrom(
                            AlarmType.SingnalTimeOut,
                            context.StationInfo.Station,
                            "顶升异常请检查后解锁重新顶升");
                        alarm.ShowDialog();
                        break;
                    }
                }
                while (true);

                return new ProcessResult(context.CurrentProcIndex);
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

        [ProcessHandler("OldCcdUploadself", "上传设备信息")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult OldCcdUploadself(IProcedureContext context)
        {
            try
            {

                var Input = new CcdIoIn();
                var Output = new CcdIoOut();
                var evtdriver = new EvtDriver();

                EquipMentInstantInfo equipMentInstantInfo = new EquipMentInstantInfo();
                List<EquipMentInstantInfo> equipMentInstantInfos = new List<EquipMentInstantInfo>();
                EquipmentInfo equipmentInfo = new EquipmentInfo();
                UserInfo userInfo = new hzevt.Public.Model.Model.UserInfo();
                ProduceInfo produceInfo = new hzevt.Public.Model.Model.ProduceInfo();

                equipmentInfo.WorkstatioName = context.BasicConfig.Station;
                equipmentInfo.DemandStatus1 = Convert.ToInt32(!Input.CacheArrive);
                equipmentInfo.DemandStatus2 = Convert.ToInt32(!Input.LowerArrive);

                userInfo.Account = context.StationInfo.Worker;
                equipMentInstantInfo.equipmentInfo = equipmentInfo;
                equipMentInstantInfo.UpdateTime = DateTime.Now;
                equipMentInstantInfo.produceInfo = produceInfo;
                equipMentInstantInfo.userInfo = userInfo;

                equipMentInstantInfos.Add(equipMentInstantInfo);

                if (Input.LowerArrive)
                {
                    //放行不要料
                    Output.DownstreamAllowFeeding = false;
                    Output.LowerBlockDown = true;
                }
                else
                {
                    Output.LowerBlockDown = false;
                    Output.DownstreamAllowFeeding = true;
                }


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

        [ProcessHandler("OldCCDLightOn", "灯源亮")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult OldCCDLightOn(IProcedureContext context)
        {
            try
            {

                var tools = new UtilsTools();
                var failProcess = context.CurrentProc.Param("ErrorProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                var Input = new CcdIoIn();
                var Output = new CcdIoOut();

                Output.Cameralight = true;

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

        [ProcessHandler("OldCCDLightOff", "灯源灭")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult OldCCDLightOff(IProcedureContext context)
        {
            try
            {

                var tools = new UtilsTools();
                var failProcess = context.CurrentProc.Param("ErrorProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                var Input = new CcdIoIn();
                var Output = new CcdIoOut();

                Output.Cameralight = false;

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
    }
}
