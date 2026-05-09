using EvtApp.Controller.Drivers;
using EvtApp.Execption;
using EvtApp.modle.IOModle;
using EvtApp.Tools;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EvtApp.modle;
using EvtApp.modle.PumpingModel;
using hzevt.Public.Model.Model;
using EvtApp.modle.Common;
using EvtApp.Ui.SysConfig;

namespace EvtApp.Controller.Handles
{

    [Bean(Type = typeof(IProcessController), Name = nameof(PumpingHandle))]
    [StationType(StationType.PumpingStation)]
    [ProcessController("PumpingHandle", "抽真空工站")]
    public class PumpingHandle : BaseDriverManager, IProcessController
    {

        private DateTime LastRelease;
        private DateTime StartKeep;
        private DateTime StartJackUp;

        private bool FirstCheck = true;
        private bool PresureChat = false;
        private MainCore maincore = new MainCore();

        [ProcessHandler("CacheRequire", "缓存位要料")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult CacheRequire(IProcedureContext context)
        {
            try
            {

                var Input = new PumpingIoIn();
                var Output = new PumpingIoOut();

                //缓存位无料,向上站要料
                if (!Input.CacheArrive && !Input.CacheLeave)
                {

                    var evtdriver = new EvtDriver();
                    var equipMentInstantInfo = new EquipMentInstantInfo();
                    var equipMentInstantInfos = new List<EquipMentInstantInfo>();
                    var equipmentInfo = new EquipmentInfo();
                    var userInfo = new UserInfo();
                    var produceInfo = new ProduceInfo();

                    equipmentInfo.WorkstatioName = context.BasicConfig.Station;
                    equipmentInfo.DemandStatus1 = Convert.ToInt32(!Input.CacheArrive);

                    userInfo.Account = context.StationInfo.Worker;
                    equipMentInstantInfo.equipmentInfo = equipmentInfo;
                    equipMentInstantInfo.UpdateTime = DateTime.Now;
                    equipMentInstantInfo.produceInfo = produceInfo;
                    equipMentInstantInfo.userInfo = userInfo;

                    equipMentInstantInfos.Add(equipMentInstantInfo);

                    evtdriver.SyncEquipMeInstantInfo(new ParamValue("einfo", JsonConvert.SerializeObject(equipMentInstantInfos)));

                    //向上站要料
                    Output.UpRequreMaterial = true;
                }
                else
                {
                    Output.UpRequreMaterial = false;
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

        [ProcessHandler("CacheWait", "缓存位等待")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult CacheWait(IProcedureContext context)
        {
            try
            {

                var Input = new PumpingIoIn();
                var Output = new PumpingIoOut();

                //缓存位上下层链条启动
                Output.CacheLow = true;
                Output.CacheUp = true;
                //Output.CacheStop = false;

                //工作位上下层链条启动
                Output.UpChainMotor = true;
                Output.LowerChainMotor = true;
                Output.WorkStopDown = false;

                if (Input.CacheArrive == false)
                {
                    return new ProcessResult(context.CurrentProcIndex);
                }
                else
                {
                    UtilsTools.Delay(1000);
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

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

        [ProcessHandler("CacheRealse", "缓存位放行")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult CacheRealse(IProcedureContext context)
        {
            try
            {

                var Input = new PumpingIoIn();
                var Output = new PumpingIoOut();

                //缓存位上下层链条启动
                Output.CacheLow = true;
                Output.CacheUp = true;
                //Output.CacheStop = false;

                //工作位上下层链条启动
                Output.UpChainMotor = true;
                Output.LowerChainMotor = true;
                Output.WorkStopDown = false;

                //缓存位有料，工作位无料,并向下站放料
                if (Input.CacheArrive
                    && Input.WorkArrive == false
                    && Input.WorkLeave == false)
                {
                    //放料
                    //Output.UpRequreMaterial = false;
                    Output.CacheStop = true;
                    context.Log.LogInfo("缓存位放料");
                    UtilsTools.Delay(3000);

                    //放料完成
                    //Output.UpRequreMaterial = true;
                    Output.CacheStop = false;
                    context.Log.LogInfo("缓存位放料完成");

                }

                //工作位或离开有料，不要料
                if (Input.WorkArrive && !Input.WorkLeave)
                {

                    UtilsTools.Delay(1000);
                    if (Input.NextRequreMaterial)
                    {
                        //配置提前放板，就提前进入等待产品放行
                        var failProcess = context.CurrentProc.Param("FailProcess");
                        var failrProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                        if (failrProcessIndex > 0)
                        {
                            context.Log.LogInfo("配置提前放板，进入流程:" + failProcess);
                            return new ProcessResult(failrProcessIndex);
                        }
                    }
                    if (Input.NextRaleasing)
                    {
                        return new ProcessResult(context.CurrentProcIndex);
                    }
                    context.Log.LogInfo("缓存位放料完成");
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                return new ProcessResult(context.CurrentProcIndex);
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

        [ProcessHandler("PumpingWaitProduct", "等待产品到位")]
        [Param("IsAllowRequire", DataType.String, "True")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult PumpingWaitProduct(IProcedureContext context)
        {
            try
            {

                var Input = new PumpingIoIn();
                var Output = new PumpingIoOut();
                var require = bool.Parse(context.CurrentProc.Param("IsAllowRequire"));
                //下层无阻挡，滚轮常开
                Output.LowerChainMotor = true;
                //上层滚轮常开
                Output.UpChainMotor = true;

                if (Input.WorkArrive && !Input.WorkLeave)
                {

                    Output.UpRequreMaterial = false;
                    context.Log.LogInfo("产品已到位，进入下一流程");
                    
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }
                else
                {
                    Output.UpRequreMaterial = true;
                    //允许根据工作位光电向上站网络要料
                    if (require)
                    {
                        var evtdriver = new EvtDriver();
                        var equipMentInstantInfo = new EquipMentInstantInfo();
                        var equipMentInstantInfos = new List<EquipMentInstantInfo>();
                        var equipmentInfo = new EquipmentInfo();
                        var userInfo = new UserInfo();
                        var produceInfo = new ProduceInfo();

                        equipmentInfo.WorkstatioName = context.BasicConfig.Station;
                        equipmentInfo.DemandStatus1 = Convert.ToInt32(!Input.WorkArrive);

                        userInfo.Account = context.StationInfo.Worker;
                        equipMentInstantInfo.equipmentInfo = equipmentInfo;
                        equipMentInstantInfo.UpdateTime = DateTime.Now;
                        equipMentInstantInfo.produceInfo = produceInfo;
                        equipMentInstantInfo.userInfo = userInfo;

                        equipMentInstantInfos.Add(equipMentInstantInfo);


                        evtdriver.SyncEquipMeInstantInfo(new ParamValue("einfo", JsonConvert.SerializeObject(equipMentInstantInfos)));

                    }
                    

                }

                return new ProcessResult(context.CurrentProcIndex);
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

        [ProcessHandler("PumpingWorkDown", "真空罩降下，带安全光栅保护")]
        [Param("TimeOut", DataType.String, "5", Description = "next process if fail")]
        [Param("IsCacheExist", DataType.String, "False")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult PumpingWorkDown(IProcedureContext context)
        {
            try
            {

                var Input = new PumpingIoIn();
                var Output = new PumpingIoOut();
                var tools = new UtilsTools();
                var database = tools.GetDatabaseDriver();

                //由于抽真空时会将阻挡气缸抽降下去导致撞到真空罩，上层滚轮关闭
                Output.UpChainMotor = false;
                Output.UpRequreMaterial = false;


                PumpingDataModel pumpParams = new PumpingDataModel();
                var res = database.GetParamsConfig(
                    new ParamValue("ProductCode", context.StationInfo.ProductCode),
                    new ParamValue("ParamsType", "PumpingParms"));
                if (!res.Success)
                {

                    //调出配置页面
                    PumpingParmsSet from = new PumpingParmsSet(context.StationInfo.ProductCode, pumpParams);
                    from.ShowDialog();

                    return new ProcessResult(context.CurrentProcIndex);
                }
                else
                {
                    pumpParams = JsonConvert.DeserializeObject<PumpingDataModel>(res.Message);
                }

                if (FirstCheck)
                {

                    PumpingParmsSet from = new PumpingParmsSet(context.StationInfo.ProductCode, pumpParams, true);
                    from.ShowDialog();
                    if (from.ParamsChange)
                    {

                        return new ProcessResult(context.CurrentProcIndex);
                    }

                    FirstCheck = false;
                }
                //var tools = new UtilsTools();
                var msg = "";
                var failtimes = 0;
                var counts = 0;
                var timeout = int.Parse(context.CurrentProc.Param("TimeOut"));

                var exist = bool.Parse(context.CurrentProc.Param("IsCacheExist"));

                var evtdriver = new EvtDriver();
                var equipMentInstantInfo = new EquipMentInstantInfo();
                var equipMentInstantInfos = new List<EquipMentInstantInfo>();
                var equipmentInfo = new EquipmentInfo();
                var userInfo = new UserInfo();
                var produceInfo = new ProduceInfo();

                equipmentInfo.WorkstatioName = context.BasicConfig.Station;

                //根据是否有缓存位上传设备状态
                if (exist)
                {
                    equipmentInfo.DemandStatus1 = Convert.ToInt32(!Input.CacheArrive);
                    context.Log.LogInfo("根据缓存位光电上传设备要料信息");
                }
                else
                {
                    equipmentInfo.DemandStatus1 = Convert.ToInt32(!Input.WorkArrive && !Input.WorkLeave);
                    context.Log.LogInfo("根据工作位光电上传设备要料信息");
                }


                userInfo.Account = context.StationInfo.Worker;
                equipMentInstantInfo.equipmentInfo = equipmentInfo;
                equipMentInstantInfo.UpdateTime = DateTime.Now;
                equipMentInstantInfo.produceInfo = produceInfo;
                equipMentInstantInfo.userInfo = userInfo;

                equipMentInstantInfos.Add(equipMentInstantInfo);

                evtdriver.SyncEquipMeInstantInfo(new ParamValue("einfo", JsonConvert.SerializeObject(equipMentInstantInfos)));


                //判断离开
                if (!Input.WorkLeave)
                {

                    do
                    {

                        //光栅报警检查
                        if (Input.ImportSafetyGrating == false
                            || Input.ExportSafetyGrating == false
                            || Input.WorkLeave == true)
                        {

                            do
                            {

                                Output.WorkJackDown = false;
                                Output.WorkJackDown1 = false;
                                Output.WorkJackUP = true;
                                Output.Pumping = false;
                                Output.Deflate = true;
                                Output.Deflate1 = true;
                                failtimes++;
                                UtilsTools.Delay(1000);

                                if (failtimes > 20)
                                {
                                    msg = "\n\r此外，真空罩子尝试拉起失败，检查是否卡住或气压、电源异常。";
                                    break;
                                }
                            }
                            while (!Input.WorkJackUPSensor);

                            tools.SetAlarm(false, false, true, true);
                            MessageBox.Show($"安全光栅报警，无法继续运行。{msg}",
                                "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            tools.SetAlarm(true, false, false, false);

                            return new ProcessResult(context.CurrentProcIndex);
                        }

                        context.Log.LogInfo("真空罩开始下降");
                        Output.Deflate = false;
                        Output.Deflate1 = false;
                        Output.Pumping = true;
                        Output.WorkJackUP = false;
                        Output.WorkJackDown = true;
                        Output.WorkJackDown1 = true;


                        if (counts++ > timeout * 10)
                        {

                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }

                        UtilsTools.Delay(100);
                    }
                    while (!Input.WorkJackLowerSensor);
                }
                context.Log.LogInfo("真空罩下降完成");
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

        [ProcessHandler("Pumping", "真空抽气")]
        [Param("Drivices", DataType.String, "Air", Description = "气压表名 — 动态修改不生效")]
        [Param("Channel", DataType.String, "1", Description = "数据通道 — 动态修改不生效")]
        [Param("K", DataType.String, "50", Description = "数据K值 — 动态修改不生效")]
        [Param("B", DataType.String, "-150.7", Description = "数据B值 — 动态修改不生效")]
        [Param("PressureMin", DataType.String, "-95", Description = "气压下限 — 动态可修改")]
        [Param("PressureMax", DataType.String, "-85", Description = "气压上限 — 动态可修改")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "失败流程")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "错误流程")]
        public IProcessResult Pumping(IProcedureContext context)
        {
            try
            {

                var Input = new PumpingIoIn();
                var Output = new PumpingIoOut();
                //var Dpresure = double.Parse(context.CurrentProc.Param("PressureMax"));
                var tools = new UtilsTools();
                var database = tools.GetDatabaseDriver();

                //从服务端查询（保留待填写）查询成功写入数据库

                //从数据库根据料号查询
                PumpingDataModel pumpParams = new PumpingDataModel();
                var res = database.GetParamsConfig(
                    new ParamValue("ProductCode", context.StationInfo.ProductCode),
                    new ParamValue("ParamsType", "PumpingParms"));
                if (!res.Success)
                {

                    //调出配置页面
                    PumpingParmsSet from = new PumpingParmsSet(context.StationInfo.ProductCode, pumpParams);
                    from.ShowDialog();

                    return new ProcessResult(context.CurrentProcIndex);
                }
                else
                {
                    pumpParams = JsonConvert.DeserializeObject<PumpingDataModel>(res.Message);
                }

                if (FirstCheck)
                {

                    PumpingParmsSet from = new PumpingParmsSet(context.StationInfo.ProductCode, pumpParams, true);
                    from.ShowDialog();
                    if (from.ParamsChange)
                    {

                        return new ProcessResult(context.CurrentProcIndex);
                    }

                    FirstCheck = false;
                }

                var Dpresure = double.Parse(pumpParams.PressureMax);

                var driver = Driver(context.CurrentProc.Param("Drivices")) as BarometerDriver;
                var ret = driver.GetBarometricvalue(
                    context.CurrentProc.Param("Channel"),
                    context.CurrentProc.Param("K"),
                    context.CurrentProc.Param("B")
                    );
                if (ret.Success)
                {

                    double pressure = (double)ret.Obj;
                    if (pressure < Dpresure)
                    {
                        StartKeep = DateTime.Now;

                        context.Log.LogInfo("真空抽气完成，进入保压流程");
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
                UtilsTools.Delay(1000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("KeepPressure", "保压调节")]
        [Param("Drivices", DataType.String, "Air", Description = "气压表名 — 动态修改不生效")]
        [Param("Channel", DataType.String, "1", Description = "数据通道 — 动态修改不生效")]
        [Param("K", DataType.String, "50", Description = "数据K值 — 动态修改不生效")]
        [Param("B", DataType.String, "-150.7", Description = "数据B值 — 动态修改不生效")]
        [Param("AirPressureMin", DataType.String, "-95", Description = "气压下限 — 动态可修改")]
        [Param("AirPressureMax", DataType.String, "-85", Description = "气压上限 — 动态可修改")]
        [Param("KeepPressureMin", DataType.String, "-93")]
        [Param("KeepPressureMax", DataType.String, "-87")]
        [Param("HoldingTime", DataType.String, "40")]
        [Param("AdvancePressure", DataType.String, "2")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult KeepPressure(IProcedureContext context)
        {
            try
            {
                var Input = new PumpingIoIn();
                var Output = new PumpingIoOut();
                var tools = new UtilsTools();
                var database = tools.GetDatabaseDriver();

                //double pressureUpper = double.Parse(context.CurrentProc.Param("AirPressureMax"));//获取规定气压上限值 
                //double pressureLower = double.Parse(context.CurrentProc.Param("AirPressureMin"));//获取规定气压下限值                
                //double keeppressureMax = double.Parse(context.CurrentProc.Param("KeepPressureMax"));//获取规定保压上限值 
                //double keeppressureMin = double.Parse(context.CurrentProc.Param("KeepPressureMin"));//获取规定保压下限值   
                //double holdtime = double.Parse(context.CurrentProc.Param("HoldingTime"));//获取规定保压时间
                //double AdvancePressure = double.Parse(context.CurrentProc.Param("AdvancePressure"));//获取规定保压时间

                //从服务端查询（保留待填写）

                //从数据库根据料号查询
                PumpingDataModel pumpParams = new PumpingDataModel();
                var res = database.GetParamsConfig(
                    new ParamValue("ProductCode", context.StationInfo.ProductCode),
                    new ParamValue("ParamsType", "PumpingParms"));
                if (!res.Success)
                {

                    //调出配置页面
                    PumpingParmsSet from = new PumpingParmsSet(context.StationInfo.ProductCode, pumpParams);
                    from.ShowDialog();

                    return new ProcessResult(context.CurrentProcIndex);
                }
                else
                {
                    pumpParams = JsonConvert.DeserializeObject<PumpingDataModel>(res.Message);
                }

                if (FirstCheck)
                {

                    PumpingParmsSet from = new PumpingParmsSet(context.StationInfo.ProductCode, pumpParams, true);
                    from.ShowDialog();
                    if (from.ParamsChange)
                    {

                        return new ProcessResult(context.CurrentProcIndex);
                    }

                    FirstCheck = false;
                }

                double pressureUpper = double.Parse(pumpParams.PressureMax);//获取规定气压上限值 
                double pressureLower = double.Parse(pumpParams.PressureMin);//获取规定气压下限值                
                double keeppressureMax = double.Parse(pumpParams.KeepPressureMax);//获取规定保压上限值 
                double keeppressureMin = double.Parse(pumpParams.KeepPressureMin);//获取规定保压下限值   
                double holdtime = double.Parse(pumpParams.KeepTime);//获取规定保压时间
                double AdvancePressure = double.Parse(pumpParams.PressureAdvance);//获取规定保压时间

                var model = new PumpingAirModle();
                //model.KeepTime = context.CurrentProc.Param("HoldingTime");
                //model.PressureMax = context.CurrentProc.Param("AirPressureMax");
                //model.PressureMin = context.CurrentProc.Param("AirPressureMin");

                model.KeepTime = Convert.ToString(double.Parse(pumpParams.KeepTime));
                model.PressureMax = Convert.ToString(double.Parse(pumpParams.PressureMax));
                model.PressureMin = Convert.ToString(double.Parse(pumpParams.PressureMin));

                var hook = maincore.CallBack("GetPumpingParameter");
                if (hook != null)
                {
                    hook.call(JsonConvert.SerializeObject(model));
                }

                var driver = Driver(context.CurrentProc.Param("Drivices")) as BarometerDriver;
                var ret = driver.GetBarometricvalue(
                    context.CurrentProc.Param("Channel"),
                    context.CurrentProc.Param("K"),
                    context.CurrentProc.Param("B")
                    );
                if (ret.Success)
                {
                    double pressure = (double)ret.Obj;

                    //超出规定气压下限，停止抽气
                    if (pressure < keeppressureMin + AdvancePressure)
                    {
                        Output.Pumping = false;
                        //context.Log.LogInfo("超出规定气压下限，停止抽气");
                    }
                    //未达到保压上限
                    if (pressure > keeppressureMax)
                    {
                        Output.Pumping = true;
                        //context.Log.LogInfo("未达到保压上限，继续抽气");
                    }

                    //到达保压时间
                    if ((DateTime.Now - StartKeep).TotalSeconds >= holdtime)
                    {
                        StartJackUp = DateTime.Now;
                        context.Log.LogInfo("到达保压时间，真空罩准备抬升");
                        return new ProcessResult(context.CurrentProcIndex + 1);

                    }
                }
                else
                {

                    //异常逻辑
                }

                return new ProcessResult(context.CurrentProcIndex);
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

        [ProcessHandler("PumpingWorkUp", "真空罩升起，带安全光栅保护")]
        [Param("Drivices", DataType.String, "Air")]
        [Param("Channel", DataType.String, "1")]
        [Param("K", DataType.String, "50")]
        [Param("B", DataType.String, "-150.7")]
        [Param("TimeOut", DataType.String, "5", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult PumpingWorkUp(IProcedureContext context)
        {
            try
            {

                var Input = new PumpingIoIn();
                var Output = new PumpingIoOut();
                var tools = new UtilsTools();
                var msg = "";
                var timeout = int.Parse(context.CurrentProc.Param("TimeOut"));

                Output.Pumping = false;
                Output.Deflate = true;
                Output.Deflate1 = true;

                var driver = Driver(context.CurrentProc.Param("Drivices")) as BarometerDriver;
                var ret = driver.GetBarometricvalue(
                    context.CurrentProc.Param("Channel"),
                    context.CurrentProc.Param("K"),
                    context.CurrentProc.Param("B")
                    );
                if (ret.Success)
                {
                    double pressure = (double)ret.Obj;

                    //放气完成，可以升起真空罩
                    if (pressure > -3)
                    {
                        //context.Log.LogInfo("放气完成，升起真空罩");
                        Output.WorkJackDown = false;
                        Output.WorkJackDown1 = false;
                        Output.WorkJackUP = true;

                        //真空罩抬升到位
                        if (Input.WorkJackUPSensor)
                        {
                            Output.Deflate = false;
                            Output.Deflate1 = false;
                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }

                        //真空罩抬升超时
                        if ((DateTime.Now - StartJackUp).TotalSeconds > 45)
                        {
                            context.Log.LogInfo("真空罩抬升超时");
                            Output.Deflate = false;
                            Output.Deflate1 = false;

                            tools.SetAlarm(false, false, true, true);
                            MessageBoxButtons messButton = MessageBoxButtons.OKCancel;
                            DialogResult result = MessageBox.Show($"请确认:真空罩抬升到位超时,是否可以放行;如果信号异常联系设备电气调节\n\r" +
                                $"确定 ----》放行\n\r" +
                                $"取消 ----》不放行等待到位\n\r", "提示", messButton);
                            if (result == DialogResult.OK)
                            {

                                tools.SetAlarm(true, false, false, false);
                                context.Log.LogInfo("人工点击确定，进入下一流程");

                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }
                            context.Log.LogInfo("人工点击取消，重新判断真空罩抬升是否到位");
                            StartJackUp = DateTime.Now;//刷新升起真空罩时间
                            tools.SetAlarm(true, false, false, false);

                            return new ProcessResult(context.CurrentProcIndex);
                        }
                    }
                }

                return new ProcessResult(context.CurrentProcIndex);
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

        [ProcessHandler("StartAirPresureChat", "开始绘制压力曲线图表")]
        [Param("Drivices", DataType.String, "Air")]
        [Param("Channel", DataType.String, "1")]
        [Param("K", DataType.String, "50")]
        [Param("B", DataType.String, "-150.7")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if  process error")]
        public IProcessResult StartAirPresureChat(IProcedureContext context)
        {
            try
            {

                PresureChat = true;
                bool ready = false;

                Task.Run(() =>
                {

                    var driver = Driver(context.CurrentProc.Param("Drivices")) as BarometerDriver;

                    do
                    {
                        ready = true;
                        var ret = driver.GetBarometricvalue(
                            context.CurrentProc.Param("Channel"),
                            context.CurrentProc.Param("K"),
                            context.CurrentProc.Param("B")
                            );
                        if (ret.Success)
                        {
                            double pressure = (double)ret.Obj;

                            var hook = maincore.CallBack("AirChatChange");
                            if (hook != null)
                            {
                                hook.call(pressure.ToString());
                            }

                            var model = new PumpingAirModle();
                            model.CurrentPressure = pressure.ToString();
                            var hook1 = maincore.CallBack("GetPumpingParameter");
                            if (hook1 != null)
                            {
                                hook1.call(JsonConvert.SerializeObject(model));
                            }
                            //context.Log.LogInfo($"气压曲线值：{pressure}");
                        }

                        UtilsTools.Delay(950);
                    }
                    while (PresureChat);
                });

                do
                {

                    UtilsTools.Delay(100);
                }
                while (!ready);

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

        [ProcessHandler("StopAirPresureChat", "停止绘制压力曲线图表")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult StopAirPresureChat(IProcedureContext context)
        {
            try
            {

                var maincore = new MainCore();
                PresureChat = false;
                var hook = maincore.CallBack("AirChatClear");
                if (hook != null)
                {
                    hook.call(" ");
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

        [ProcessHandler("PumpingProductLeave", "产品放行")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult PumpingProductLeave(IProcedureContext context)
        {
            try
            {

                var Input = new PumpingIoIn();
                var Output = new PumpingIoOut();

                Output.SleeveLamp1 = true;

                if (Input.NextRequreMaterial)
                {

                    Output.WorkStopDown = true;//工作阻挡
                    Output.UpChainMotor = true;//上层滚轮
                    Output.SleeveLamp1 = false;//请求放料信号
                    Output.Releasing = true;//产品放行中

                    context.Log.LogInfo("下站要料，放行产品");
                    UtilsTools.Delay(2000);
                }

                //工作位和离开光电都已经没有产品了
                if (Input.WorkLeave == false && Input.WorkArrive == false)
                {
                    //UtilsTools.Delay(1000);
                    Output.WorkStopDown = false;//工作阻挡
                    Output.UpRequreMaterial = true;//向上站要料
                    Output.SleeveLamp1 = false;//请求放料信号
                    Output.Releasing = false;//产品放行中
                    LastRelease = DateTime.Now;
                    context.Log.LogInfo("产品放行完成");

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                return new ProcessResult(context.CurrentProcIndex);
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

    }
}
