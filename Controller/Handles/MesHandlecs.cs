using EvtApp.Controller.Drivers;
using EvtApp.Execption;
using EvtApp.modle.Common;
using EvtApp.modle.MOMInfoModel;
using EvtApp.modle.Product;
using EvtApp.Tools;
using EvtApp.Ui.Common;
using EvtApp.UI.Process;
using EvtApp.UiModle;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Handles {

    [Bean(Type = typeof(IProcessController), Name = nameof(MesHandlecs))]
    [StationType(StationType.Mes)]
    [ProcessController("MesHandlecs", "MES流程校验")]
    public class MesHandlecs : BaseDriverManager, IProcessController {

        [ProcessHandler("MesGetMo", "获取工单号")]
        [Param("Station", DataType.String, "JASS04-01A")]
        [Param("RepleaseP01", DataType.String, "False")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult MesGetMo(IProcedureContext context) {
            try {

                var mes = new MesDriver();
                var Ui = new ProductInfoModel();
                var RepleaseP01 = bool.Parse(context.CurrentProc.Param("RepleaseP01"));

                if (!context.StationInfo.MesCheckIn) {
                    //提示MES被屏蔽确认
                    context.CurrentProc.Result = ProcessStatus.Error;
                    context.Message = $"MES校验被屏蔽确认,请确认";
                    MessageBox.Show(context.Message);
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                if (context.StationInfo.SpotCheck) {

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                if (context.StationInfo.UseNewMes)
                {
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                var mo = mes.EVT_GET_MO(new ParamValue("SerialNo", context.StationInfo.ProductSn));
                if (mo.Message.Contains("NG"))
                {

                    context.Result = ProcessStatus.Fail;
                    ErrHandle.SetErrStat(ErrorCode.MesError);
                    ErrHandle.SendWarnMsg("MES校验获取制令单号失败：请联系MES处理。系统将于30s后自动重新校验",
                        context.CurrentProc.Param("Station"));
                    UtilsTools.Delay(30000);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                var moinfo = mo.Message.Substring(3, mo.Message.Length - 3);
                if (RepleaseP01)
                {
                    moinfo = moinfo.Replace("A01", "P01");
                }

                Ui.Mo = moinfo;
                context.StationInfo.Mo = moinfo;

                return new ProcessResult(context.CurrentProcIndex + 1);

            } catch (Exception ex) {
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("MesCheckStation", "工站校验")]
        [Param("Station", DataType.String, "JASS04-01A")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult MesCheckStation(IProcedureContext context) {
            
            try {

                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                var mes = new MesDriver();
                var mom = new MomDriver();

                if (context.StationInfo.MesCheckIn) {

                    //判断是否是点检产品
                    context.StationInfo.SpotCheck = false;

                    string WorkCenter = context.CurrentProc.Param("Station");
                    if (context.StationInfo.UseDefaultStation) {
                        WorkCenter = context.BasicConfig.Station;
                    }

                    var evtdriver = new EvtDriver();
                    var evtret = evtdriver.CheckWorkcenterSN(
                        new ParamValue("Sn", context.StationInfo.ProductSn),
                        new ParamValue("Station", WorkCenter));
                    if (evtret.Success) {

                        context.StationInfo.SpotCheck = true;
                        MessageBox.Show("点检产品！");

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }

                    if (int.Parse(context.RFID.CheckType) == 1) {

                        //var from = new CountdownFrom(15, $"点检载板，直接放行");
                        //from.ShowDialog();
                        //return new ProcessResult(failProcessIndex);
                        context.StationInfo.SpotCheck = true;
                        MessageBox.Show("点检产品！");

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }

                    #region MOM
                    if (context.StationInfo.UseNewMes)
                    {

                      var staionCheck = mom.CheckTechRoute(
                      new ParamValue("DeviceSn"," "),
                      new ParamValue("WorkSn", WorkCenter),
                      new ParamValue("ProgramName"," "),
                      new ParamValue("OpTime"," "),
                      new ParamValue("OpUser", context.StationInfo.Worker),
                      new ParamValue("DataAuth","1001"),
                      new ParamValue("SerialNo", context.StationInfo.ProductSn));

                        var checkResult = JsonConvert.DeserializeObject<MomResponsecs<object>>(staionCheck.Message);

                        if (!checkResult.IsSuccess)
                        {
                            context.Result = ProcessStatus.Fail;
                            context.Message = $"MOM工站校验NG\n\r{checkResult.Msg}";

                            var from = new CountdownFrom(5, $"{context.Message}");
                            from.ShowDialog();
                            MessageBox.Show(context.Message);

                            return new ProcessResult(failProcessIndex);
                        }
                        else if (checkResult.IsSuccess)
                        {

                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }
                    }

                     #endregion

                    var StaionCheck = mes.IS_WORKSTATION_ROUTE(
                        new ParamValue("SerialNo", context.StationInfo.ProductSn),
                        new ParamValue("StationSN", WorkCenter));
                    if (StaionCheck.Message.Contains("NG")) {

                        context.Result = ProcessStatus.Fail;
                        context.Message = $"Mes 工站校验NG：{StaionCheck.Message}";

                        var from = new CountdownFrom(5, $"{context.Message}");
                        from.ShowDialog();
                        MessageBox.Show(context.Message);

                        return new ProcessResult(failProcessIndex);
                    }
                    else if (StaionCheck.Message.Contains("OK") ) {
                        
                        return new ProcessResult(context.CurrentProcIndex + 1);
                    } 
                    else {

                        ErrHandle.SendWarnMsg($"MES校验工站返回值异常{StaionCheck.Message}：请联系MES处理。系统将于30s后自动重新校验", context.CurrentProc.Param("Station"));
                        MessageBox.Show($"MES校验工站返回值异常{StaionCheck.Message}：请联系MES处理。重新校验", context.CurrentProc.Param("Station"));
                    }

                } 
                else {

                    //提示MES被屏蔽确认
                    context.CurrentProc.Result = ProcessStatus.Error;
                    context.Message = $"MES校验被屏蔽确认,请确认";
                    //MessageBox.Show(context.Message);

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                return new ProcessResult(context.CurrentProcIndex);

            } catch (Exception ex) {
                
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);
                MessageBox.Show(ex.Message);

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("MesCheckStationBeforeWriteSN", "在写SN前进行工站校验")]
        [Param("Station", DataType.String, "JASS04-01A")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult MesCheckStationBeforeWriteSN(IProcedureContext context)
        {

            try
            {

                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                var mes = new MesDriver();
                var mom = new MomDriver();

                if (context.StationInfo.MesCheckIn)
                {

                    //判断是否是点检产品
                    context.StationInfo.SpotCheck = false;

                    string WorkCenter = context.CurrentProc.Param("Station");
                    if (context.StationInfo.UseDefaultStation)
                    {
                        WorkCenter = context.BasicConfig.Station;
                    }

                    var evtdriver = new EvtDriver();
                    var evtret = evtdriver.CheckWorkcenterSN(
                        new ParamValue("Sn", context.StationInfo.WaitWriteSN),
                        new ParamValue("Station", WorkCenter));
                    if (evtret.Success)
                    {

                        context.StationInfo.SpotCheck = true;
                        MessageBox.Show("点检产品！");

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }

                    if (int.Parse(context.RFID.CheckType) == 1)
                    {

                        //var from = new CountdownFrom(15, $"点检载板，直接放行");
                        //from.ShowDialog();
                        //return new ProcessResult(failProcessIndex);
                        context.StationInfo.SpotCheck = true;
                        MessageBox.Show("点检产品！");

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }

                    #region MOM
                    if (context.StationInfo.UseNewMes)
                    {

                        var staionCheck = mom.CheckTechRoute(
                        new ParamValue("DeviceSn", " "),
                        new ParamValue("WorkSn", WorkCenter),
                        new ParamValue("ProgramName", " "),
                        new ParamValue("OpTime", " "),
                        new ParamValue("OpUser", context.StationInfo.Worker),
                        new ParamValue("DataAuth", "1001"),
                        new ParamValue("SerialNo", context.StationInfo.WaitWriteSN));

                        var checkResult = JsonConvert.DeserializeObject<MomResponsecs<object>>(staionCheck.Message);

                        if (!checkResult.IsSuccess)
                        {
                            //context.Result = ProcessStatus.Fail;
                            context.Message = $"MOM工站校验NG\n\r{checkResult.Msg}";

                            var from = new CountdownFrom(5, $"{context.Message}");
                            from.ShowDialog();
                            MessageBox.Show(context.Message);

                            return new ProcessResult(failProcessIndex);
                        }
                        else if (checkResult.IsSuccess)
                        {

                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }
                    }

                    #endregion

                    var StaionCheck = mes.IS_WORKSTATION_ROUTE(
                        new ParamValue("SerialNo", context.StationInfo.WaitWriteSN),
                        new ParamValue("StationSN", WorkCenter));
                    if (StaionCheck.Message.Contains("NG"))
                    {

                        //context.Result = ProcessStatus.Fail;
                        context.Message = $"Mes 工站校验NG：{StaionCheck.Message}";

                        var from = new CountdownFrom(5, $"{context.Message}");
                        from.ShowDialog();
                        MessageBox.Show(context.Message);

                        return new ProcessResult(failProcessIndex);
                    }
                    else if (StaionCheck.Message.Contains("OK"))
                    {

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                    else
                    {

                        ErrHandle.SendWarnMsg($"MES校验工站返回值异常{StaionCheck.Message}：请联系MES处理。系统将于30s后自动重新校验", context.CurrentProc.Param("Station"));
                        MessageBox.Show($"MES校验工站返回值异常{StaionCheck.Message}：请联系MES处理。重新校验", context.CurrentProc.Param("Station"));
                    }

                }
                else
                {

                    //提示MES被屏蔽确认
                    context.CurrentProc.Result = ProcessStatus.Error;
                    context.Message = $"MES校验被屏蔽确认,请确认";
                    MessageBox.Show(context.Message);

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                return new ProcessResult(context.CurrentProcIndex);

            }
            catch (Exception ex)
            {

                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);
                MessageBox.Show(ex.Message);

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                return new ProcessResult(errorProcessIndex);
            }
        }
        [ProcessHandler("MesCheckSN", "校验SN")]
        [Param("Station", DataType.String, "JASS04-01A")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult MesCheckSN(IProcedureContext context) {
            try {

                var mes = new MesDriver();
                var Station = context.CurrentProc.Param("Station");

                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);

                if (context.StationInfo.SpotCheck) {

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                string WorkCenter = context.CurrentProc.Param("Station");
                if (context.StationInfo.UseDefaultStation) {
                    WorkCenter = context.BasicConfig.Station;
                }

                if (context.StationInfo.MesCheckIn) {

                    if (context.StationInfo.UseNewMes)
                    {
                        context.StationInfo.StartWork = DateTime.Now;
                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                        var sncheck = mes.EVT_PASS_CHECK_G2(
                        new ParamValue("StationSN", WorkCenter),
                        new ParamValue("ModelNo", context.StationInfo.Mo),
                        new ParamValue("SerialNo", context.StationInfo.ProductSn),
                        new ParamValue("PersonName", context.StationInfo.Worker)
                        );

                    if (sncheck.Message.Contains("NG")) {

                        var from = new CountdownFrom(15, $"Mes校验不做，{sncheck.Message}");
                        from.ShowDialog();

                        context.Log.LogInfo($"Mes校验失败：{sncheck.Message}"+ " SN："+ context.StationInfo.ProductSn);
                        context.Result = ProcessStatus.Fail;

                        return new ProcessResult(failProcessIndex);

                    } else if (sncheck.Message.Contains("OK")) {

                        context.Result = ProcessStatus.Pass;
                        context.Log.LogInfo($"Mes校验通过：{sncheck.Message}" + " SN：" + context.StationInfo.ProductSn);
                        context.StationInfo.StartWork = DateTime.Now;
                        return new ProcessResult(context.CurrentProcIndex + 1);
                    } else {

                        context.Log.LogInfo("Mes校验返回值不包含OK或者NG,即将自动放行：" + " SN：" + context.StationInfo.ProductSn);
                        var from = new CountdownFrom(15, $"Mes校验重试");
                        from.ShowDialog();

                        return new ProcessResult(context.CurrentProcIndex);
                    }

                } 
                else {

                    //提示MES被屏蔽确认
                    context.CurrentProc.Result = ProcessStatus.Error;
                    context.Message = $"MES校验被屏蔽确认,请确认";
                    MessageBox.Show(context.Message);
                }
                
                context.StationInfo.StartWork = DateTime.Now;

                return new ProcessResult(context.CurrentProcIndex + 1);

            } catch (Exception ex) {

                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);
                MessageBox.Show($"MES异常：{ex}");

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("ChangeToOutSN", "条码转换")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult ChangeToOutSN(IProcedureContext context)
        {
            try
            {

                context.StationInfo.ChangeToOutSN = true;

                return new ProcessResult(context.CurrentProcIndex + 1);

            }
            catch (Exception ex)
            {

                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);
                MessageBox.Show($"MES异常：{ex}");

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("CheckPassTime", "")]
        [Param("LimitTime", DataType.String, "14")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult CheckPassTime(IProcedureContext context)
        {
            try
            {

                var mes = new MesDriver();
                var mins = int.Parse(context.CurrentProc.Param("LimitTime"));

                var res = mes.GetSwjGroupInfo(new ParamValue("Sn",context.StationInfo.ProductSn));
                if (res.Success) {

                    var groupInfo = res.Obj as GroupInfoData;
                    if (groupInfo != null)
                    {
                        context.Log.LogInfo($"获取到组信息 - 产品: {groupInfo.ProductSn}, 工单: {groupInfo.MoNumber}, 组: {groupInfo.GroupName}," +
                            $" 入站时间: {groupInfo.InStationTime}");

                        if (!string.IsNullOrEmpty(groupInfo.InStationTime))
                        {
                            if (DateTime.TryParse(groupInfo.InStationTime, out DateTime inStationTime))
                            {
                                // 计算时间差
                                var currentTime = DateTime.Now;
                                var timeSpan = currentTime - inStationTime;
                                var totalMinutes = timeSpan.TotalMinutes;

                                context.Log.LogInfo($"时间检查 - 当前时间: {currentTime:yyyy-MM-dd HH:mm:ss}, 入站时间: {inStationTime:yyyy-MM-dd HH:mm:ss}, 时间差: {totalMinutes:F2}分钟");
                                
                                //时间已经超过 mins 限制的分钟数
                                if (totalMinutes < mins)
                                {
                                    context.Result = ProcessStatus.Fail;
                                }
                            }
                        }
                    }
                }
                
                return new ProcessResult(context.CurrentProcIndex + 1);

            }
            catch (Exception ex)
            {

                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);
                MessageBox.Show($"MES异常：{ex}");

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("MesCheckOut", "过站校验")]
        [Param("Station", DataType.String, "JASS04A-01A")]
        [Param("NgCode", DataType.String, "A8")]
        [Param("NgMsg", DataType.String, "CCD检测NG")]
        [Param("CanPassNg", DataType.String, "true")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult MesCheckOut(IProcedureContext context)
        {
            try
            {
                var mes = new MesDriver();
                var mom = new MomDriver();
              
                var tools = new UtilsTools();
                var database = tools.GetDatabaseDriver();

                if (context.StationInfo.SpotCheck) {

                    MessageBox.Show("点检产品无需过站");
                    context.Log.LogInfo("点检产品无需过站：" + " SN：" + context.StationInfo.ProductSn);
                    database.RecordSpotCheck(
                   new ParamValue("ProductName", context.StationInfo.ProductSn.Substring(18, 9)),
                   new ParamValue("CheckName", "AOISoptCheck"),
                   new ParamValue("CheckResult", "OK"));

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                if (context.StationInfo.MesCheckOut)
                {

                    var errorProcess = context.CurrentProc.Param("ErrorProcess");
                    var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                    var failProcess = context.CurrentProc.Param("FailProcess");
                    var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);

                    string WorkCenter = context.CurrentProc.Param("Station");
                    if (context.StationInfo.UseDefaultStation) {
                        WorkCenter = context.BasicConfig.Station;
                    }
                       
                    var result = (context.Result == ProcessStatus.NG) ? "NG" : "OK";
                    var nginfo = "null";
                    var ngcode = "null";

                    if (result == "NG") {

                        ngcode = context.CurrentProc.Param("NgCode");
                        nginfo = context.CurrentProc.Param("NgMsg");
                        
                    }

                    #region MOM
                    if (context.StationInfo.UseNewMes)
                    {
                        for (int i = 0; i < 3; i++)
                        {

                            var snpass = mom.DevicePassSnAct(
                                  new ParamValue("DeviceSn", " "),
                                  new ParamValue("WorkSn", WorkCenter),
                                  new ParamValue("ProgramName", " "),
                                  new ParamValue("ProSn", context.StationInfo.ProductSn),
                                  new ParamValue("Result", result),
                                  new ParamValue("OpTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
                                  new ParamValue("OpUser", context.StationInfo.Worker),
                                  new ParamValue("DataAuth", "1001")
                              );

                            // 解析返回结果
                            var response = JsonConvert.DeserializeObject<MomResponsecs<object>>(snpass.Message);
                            if (!response.IsSuccess)
                            {

                                context.Message = $"Mes SN过站失败：{response.Msg}";
                                MessageBox.Show($"{context.Message},点击确认后，会继续尝试过站，当尝试{i + 1}/3次后，将自动放行");
                            }
                            else
                            {
                                //插入过站数据到数据库里
                                database.RecordProductWorkInfo(
                                    new ParamValue("ProductSN", context.StationInfo.ProductSn),
                                    new ParamValue("ProductCode", context.StationInfo.ProductSn.Substring(9, 18)),
                                    new ParamValue("StartTime", context.StationInfo.StartWork.ToString("yyyy-MM-dd HH:mm:ss")),
                                    new ParamValue("EndTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
                                    new ParamValue("WorkTime", (DateTime.Now - context.StationInfo.StartWork).TotalSeconds.ToString()));

                                Task.Run(() => {
                                    UtilsTools.UpdateWorkInfoShow();
                                });

                                Task.Run(() => {

                                    var from = new CountdownFrom(3, $"[{context.StationInfo.ProductSn}]测试完成进行{result}过站：{snpass.Message}");
                                    from.ShowDialog();
                                });

                                if (context.StationInfo.ChangeToOutSN && result == "OK")
                                {

                                    Task.Run(() => {

                                        var from = new CountdownFrom(3, $"工艺配置条码转换，即将进行条码转换！");
                                        from.ShowDialog();
                                    });


                                    for (int index = 0; index < 3; index++)
                                    {
         
                                        var bindInfo = mom.GetProOutBindInfo(
                                                new ParamValue("DataAuth", "1001"),
                                                new ParamValue("ProSn", context.StationInfo.ProductSn),
                                                new ParamValue("OutSn", " ")); // 如果只查产品SN，出厂条码传空

                                        // 解析绑定记录结果
                                        var bindResponse = JsonConvert.DeserializeObject<MomResponsecs<ProOutBindData>>(bindInfo.Message);
                                        if (bindResponse == null 
                                            && !bindResponse.IsSuccess)
                                        { 
                                            context.Message = $"Mes 出厂条码查询失败：{bindResponse.Msg}";
                                            var from = new CountdownFrom(3, $"{ context.Message}.重复尝试:{i + 1}/{3}.");
                                            from.ShowDialog();
                                            continue;
                                        }

                                        if (bindResponse.IsSuccess && bindResponse.Data != null)
                                        {
                                        
                                            var snList = bindResponse.Data.SnList.OrderByDescending(a=>a.BingTime).ToList();

                                            if (snList != null && snList.Count > 0)
                                            {
                                                // 获取第一个绑定项
                                                var firstItem = snList[0];
                                                string outSn = firstItem.OutSn;  
                                                var bindActInfo = mom.DeviceProOutSnBindAct(
                                                    new ParamValue("DeviceSn", " "),
                                                    new ParamValue("WorkSn", WorkCenter),
                                                    new ParamValue("ProSn", context.StationInfo.ProductSn),
                                                    new ParamValue("OutSn", outSn),
                                                    new ParamValue("OpTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
                                                    new ParamValue("OpUser", context.StationInfo.Worker),
                                                    new ParamValue("DataAuth", "1001"));

                                                // 解析绑定结果
                                                var bindActResponse = JsonConvert.DeserializeObject<MomResponsecs<object>>(bindActInfo.Message);
                                                if (!bindActResponse.IsSuccess)
                                                {
                                                    context.Message = $"Mes 出厂条码绑定失败：{bindActResponse.Msg}";
                                                    var from = new CountdownFrom(3, $"{ context.Message}.重复尝试:{i + 1}/{3}.");
                                                    from.ShowDialog();
                                                    continue;
                                                }
                                                else
                                                {
                                                    context.Message = $"Mes 出厂条码绑定成功";
                                                    var from = new CountdownFrom(3, context.Message);
                                                    from.ShowDialog();
                                                    break;
                                                }
                                            }
                                              

                                        }

                                        
                                    }

                                    context.Result = ProcessStatus.Pass;
                                    return new ProcessResult(context.CurrentProcIndex + 1);
                                }

                                context.Result = ProcessStatus.Pass;
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }
                        }

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                    #endregion

                    for (int i = 0; i < 3; i++) {

                        var snpass = mes.Sn_Pass_Staion(
                            new ParamValue("ModelNo", context.StationInfo.Mo),
                            new ParamValue("SerialNo", context.StationInfo.ProductSn),
                            new ParamValue("StationSN", WorkCenter),
                            new ParamValue("ResultStr", result),
                            new ParamValue("Ng_Code", ngcode),
                            new ParamValue("Ng_Info", nginfo),
                            new ParamValue("PersonName", context.StationInfo.Worker)
                            );

                        if (snpass.Message.Contains("NG")) {

                            context.Message = $"Mes SN过站失败：{snpass.Message}";
                            context.Log.LogInfo($"Mes SN过站失败：{snpass.Message}" + " SN：" + context.StationInfo.ProductSn);

                            var from = new CountdownFrom(5, $"{context.Message},点击确认后，会继续尝试过站，当尝试{i + 1}/3次后，将自动放行");
                            from.ShowDialog();

                        } 
                        else {

                            if (snpass.Message.Contains("OK")) {

                                //插入过站数据到数据库里                              
                                database.RecordProductWorkInfo(
                                    new ParamValue("ProductSN", context.StationInfo.ProductSn),
                                    new ParamValue("ProductCode", context.StationInfo.ProductCode),
                                    new ParamValue("StartTime", context.StationInfo.StartWork.ToString("yyyy-MM-dd HH:mm:ss")),
                                    new ParamValue("EndTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
                                    new ParamValue("WorkTime", (DateTime.Now - context.StationInfo.StartWork).TotalSeconds.ToString()));
                                context.Log.LogInfo($"{context.StationInfo.ProductSn} 测试完成进行{result}过站。\n\rMES 过站返回：{snpass.Message}");

                                Task.Run(()=> {
                                    UtilsTools.UpdateWorkInfoShow();
                                });

                                Task.Run(()=> {

                                    var from = new CountdownFrom(3, $"[{context.StationInfo.ProductSn}]测试完成进行{result}过站：{snpass.Message}");
                                    from.ShowDialog();
                                });

                                //条码转换
                                if (context.StationInfo.ChangeToOutSN && result == "OK") {


                                    Task.Run(() => {

                                        var from = new CountdownFrom(3, $"工艺配置条码转换，即将进行条码转换！");
                                        from.ShowDialog();
                                    });


                                    for (int index = 0; index < 3; index++) {

                                        var ress = mes.BindRelationSn(new ParamValue("ProductSN", context.StationInfo.ProductSn));
                                        if (!ress.Success)
                                        {
                                            var from = new CountdownFrom(3, $"条码转换失败:{ress.Message}.重复尝试:{i+1}/{3}.");
                                            from.ShowDialog();
                                        }
                                        else {

                                            break;
                                        }
                                    }
                                }

                                context.Result = ProcessStatus.Pass;
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }

                            context.Message = $"Mes SN过站失败：{snpass.Message}";
                            MessageBox.Show($"{context.Message},点击确认后，会继续尝试过站，当尝试{i + 1}/3次后，将自动放行");
                        }
                    }

                    context.Result = ProcessStatus.PassFail;

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }
                else
                {
                    //提示MES被屏蔽确认
                    context.CurrentProc.Result = ProcessStatus.Error;
                    context.Message = $"MES校验被屏蔽确认,请确认";
                    //MessageBox.Show(context.Message);
                    context.Result = ProcessStatus.Pass;

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

            }
            catch (Exception ex)
            {
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("MesCheckRepairStation", "工站返修校验")]
        [Param("Stations", DataType.String, "JASS04-01A,JASS04-01B")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult MesCheckRepairStation(IProcedureContext context) {
            try {

                var mes = new MesDriver();
                var stations = context.CurrentProc.Param("Stations").Value.Split(',') ;
                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);

                if (context.StationInfo.MesCheckIn) {

                    var sncheck = mes.EVT_PASS_CHECK_G2(
                        new ParamValue("StationSN", stations[0]),
                        new ParamValue("ModelNo", context.StationInfo.Mo),
                        new ParamValue("SerialNo", context.StationInfo.ProductSn),
                        new ParamValue("PersonName", context.StationInfo.Worker)
                        );

                    if (sncheck.Message.Contains("OK")) {

                        context.CurrentProc.Result = ProcessStatus.Pass;
                        return new ProcessResult(context.CurrentProcIndex + 1);
                    } 
                    else if (sncheck.Message.Contains("未完成")) {
                        
                        for (int i = 0; i < stations.Length; i++) {

                            if (sncheck.Message.Contains(stations[i])) {

                                context.CurrentProc.Result = ProcessStatus.Pass;
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }
                        }
                    } 

                } else {

                    //提示MES被屏蔽确认
                    context.Message = $"MES校验被屏蔽确认,请确认";
                    MessageBox.Show(context.Message);
                }

                context.Result = ProcessStatus.Fail;

                return new ProcessResult(failProcessIndex);

            } catch (Exception ex) {
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("MesUploadTestData", "上传测试数据")]
        [Param("Stations", DataType.String, "JASS04-01A")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult MesUploadTestData(IProcedureContext context) {
            try {

                var mes = new MesDriver();
                var stations = context.CurrentProc.Param("Stations").Value.Split(',');
                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);

                if (context.StationInfo.MesCheckIn) {

                    var sncheck = mes.EVT_PASS_CHECK_G2(
                        new ParamValue("StationSN", stations[0]),
                        new ParamValue("ModelNo", context.StationInfo.Mo),
                        new ParamValue("SerialNo", context.StationInfo.ProductSn),
                        new ParamValue("PersonName", context.StationInfo.Worker)
                        );

                    if (sncheck.Message.Contains("OK")) {

                        context.CurrentProc.Result = ProcessStatus.Pass;
                        return new ProcessResult(context.CurrentProcIndex + 1);
                    } else if (sncheck.Message.Contains("未完成")) {

                        for (int i = 0; i < stations.Length; i++) {

                            if (sncheck.Message.Contains(stations[i])) {

                                context.CurrentProc.Result = ProcessStatus.Pass;
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }
                        }
                    }

                } else {

                    //提示MES被屏蔽确认
                    context.Message = $"MES校验被屏蔽确认,请确认";
                    MessageBox.Show(context.Message);
                }

                context.Result = ProcessStatus.Fail;
                return new ProcessResult(context.CurrentProcIndex);

            } catch (Exception ex) {
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("BindSnAndMo", "绑定制令单和SN")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult BindSnAndMo(IProcedureContext context)
        {
            try
            {
                var mes = new MesDriver();
                var FailProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(FailProcess.Value);

                if (string.IsNullOrEmpty(context.StationInfo.Mo)) {

                    //请输入工单
                    var from = new WriteCodeFrom("请输入工单，回车完成");
                    from.ShowDialog();
                    context.StationInfo.Mo = from.ProductSN;

                    var Ui = new ProductInfoModel();
                    Ui.Sn = context.StationInfo.ProductSn;
                    Ui.Type = context.StationInfo.ProductSn.Substring(9, 18);
                    Ui.Mo = context.StationInfo.Mo;
                }

                var res = mes.GetQueryParames(
                    new ParamValue("MoNumber", context.StationInfo.Mo),
                    new ParamValue("Sn", context.StationInfo.ProductSn)
                    );
                if (!res.Success) {

                    CountdownFrom from = new CountdownFrom(5, 
                        $"工单：{context.StationInfo.Mo};{res.Message}",
                        "绑定壳体");
                    from.ShowDialog();

                    return new ProcessResult(failProcessIndex);
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                return new ProcessResult(errorProcessIndex);
            }
        }

    }
}
