//using EvtApp.Controller.Drivers;
//using EvtApp.Execption;
//using EvtApp.modle.AOI;
//using EvtApp.modle.Common;
//using EvtApp.modle.MOMInfoModel;
//using EvtApp.modle.Product;
//using EvtApp.Tools;
//using EvtApp.UI.Process;
//using EvtApp.UiModle;
//using Newtonsoft.Json;
//using Newtonsoft.Json.Linq;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace EvtApp.Controller.Handles {

//    [Bean(Type = typeof(IProcessController), Name = nameof(MomHandlecs))]
//    [StationType(StationType.Mes)]
//    [ProcessController("MomHandlecs", "MES流程校验")]
//    public class MomHandlecs : BaseDriverManager, IProcessController {

//        [ProcessHandler("MesGetMo", "获取工单号")]
//        [Param("Station", DataType.String, "JASS04-01A")]
//        [Param("RepleaseP01", DataType.String, "False")]
//        [Param("FailProcess", DataType.String, "WriteResponse")]
//        [Param("ErrorProcess", DataType.String, "Finalize")]
//        public IProcessResult MesGetMo(IProcedureContext context) {
//            try {


//                return new ProcessResult(context.CurrentProcIndex + 1);

//            } catch (Exception ex) {
//                context.CurrentProc.Result = ProcessStatus.Error;
//                context.Exception = ex;
//                context.Message = ex.Message;
//                ErrHandle.ReportWarn(ex);
//                UtilsTools.Delay(10000);

//                var errorProcess = context.CurrentProc.Param("ErrorProcess");
//                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
//                return new ProcessResult(errorProcessIndex);
//            }
//        }

//        [ProcessHandler("MesCheckStation", "工站校验")]
//        [Param("Station", DataType.String, "JASS04-01A")]
//        [Param("FailProcess", DataType.String, "WriteResponse")]
//        [Param("ErrorProcess", DataType.String, "Finalize")]
//        public IProcessResult MesCheckStation(IProcedureContext context) {
            
//            try {

//                var failProcess = context.CurrentProc.Param("FailProcess");
//                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
//                var mes = new MomDriver();

//                if (context.StationInfo.MesCheckIn) {

//                    //判断是否是点检产品
//                    context.StationInfo.SpotCheck = false;

//                    string WorkCenter = context.CurrentProc.Param("Station");
//                    if (context.StationInfo.UseDefaultStation) {
//                        WorkCenter = context.BasicConfig.Station;
//                    }

//                    var evtdriver = new EvtDriver();
//                    var evtret = evtdriver.CheckWorkcenterSN(
//                        new ParamValue("Sn", context.StationInfo.ProductSn),
//                        new ParamValue("Station", WorkCenter));
//                    if (evtret.Success) {

//                        context.StationInfo.SpotCheck = true;
//                        MessageBox.Show("点检产品！");

//                        return new ProcessResult(context.CurrentProcIndex + 1);
//                    }

//                    var staionCheck = mes.CheckTechRoute(
//                        new ParamValue("DeviceSn", ""),
//                        new ParamValue("WorkSn", WorkCenter),
//                        new ParamValue("ProgramName", ""),
//                        new ParamValue("OpTime", ""),
//                        new ParamValue("OpUser", context.StationInfo.Worker),
//                        new ParamValue("DataAuth", "1001"),
//                        new ParamValue("SerialNo", context.StationInfo.ProductSn));

//                    var checkResult = JsonConvert.DeserializeObject<MomResponsecs<object>>(staionCheck.Message);

//                    if (!checkResult.IsSuccess) {

//                        context.CurrentProc.Result = ProcessStatus.Fail;
//                        context.Message = $"Mes 工站校验NG：{checkResult.Msg}";

//                        var from = new CountdownFrom(15, $"Mes校验不做,匹配失败流程{context.Message}");
//                        from.ShowDialog();

//                        return new ProcessResult(failProcessIndex);
//                    }
//                    else if (checkResult.IsSuccess) {
                        
//                        return new ProcessResult(context.CurrentProcIndex + 1);
//                    }  

//                } 
//                else {

//                    //提示MES被屏蔽确认
//                    context.CurrentProc.Result = ProcessStatus.Error;
//                    context.Message = $"MES校验被屏蔽确认,请确认";
//                    //MessageBox.Show(context.Message);

//                    return new ProcessResult(context.CurrentProcIndex + 1);
//                }

//                return new ProcessResult(context.CurrentProcIndex);

//            } catch (Exception ex) {
                
//                context.CurrentProc.Result = ProcessStatus.Error;
//                context.Exception = ex;
//                context.Message = ex.Message;
//                ErrHandle.ReportWarn(ex);
//                UtilsTools.Delay(10000);

//                var errorProcess = context.CurrentProc.Param("ErrorProcess");
//                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
//                return new ProcessResult(errorProcessIndex);
//            }
//        }

//        [ProcessHandler("MesCheckSN", "校验SN")]
//        [Param("Station", DataType.String, "JASS04-01A")]
//        [Param("FailProcess", DataType.String, "WriteResponse")]
//        [Param("ErrorProcess", DataType.String, "Finalize")]
//        public IProcessResult MesCheckSN(IProcedureContext context) {
//            try {

            
//                var Ui = new ProductInfoModel();
//                context.StationInfo.StartWork = DateTime.Now;
//                Ui.Sn = context.StationInfo.ProductSn;
//                Ui.Type = context.StationInfo.ProductSn.Length == 39 ? context.StationInfo.ProductSn.Substring(9, 18) : "";

//                return new ProcessResult(context.CurrentProcIndex + 1);

//            } catch (Exception ex) {

//                context.CurrentProc.Result = ProcessStatus.Error;
//                context.Exception = ex;
//                context.Message = ex.Message;
//                ErrHandle.ReportWarn(ex);
//                MessageBox.Show($"MES异常：{ex}");

//                var errorProcess = context.CurrentProc.Param("ErrorProcess");
//                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
//                return new ProcessResult(errorProcessIndex);
//            }
//        }

//        [ProcessHandler("MesCheckOut", "过站校验")]
//        [Param("Station", DataType.String, "JASS04A-01A")]
//        [Param("NgCode", DataType.String, "A05")]
//        [Param("NgMsg", DataType.String, "自动锁附判定不良")]
//        [Param("CanPassNg", DataType.String, "false")]
//        [Param("FailProcess", DataType.String, "WriteResponse")]
//        [Param("ErrorProcess", DataType.String, "Finalize")]
//        public IProcessResult MesCheckOut(IProcedureContext context)
//        {
//            try
//            {
//                var mes = new MomDriver();
//                var tools = new UtilsTools();

//                if (context.StationInfo.SpotCheck) {

//                    MessageBox.Show("点检产品无需过站");

//                    return new ProcessResult(context.CurrentProcIndex + 1);
//                }

//                if (context.StationInfo.MesCheckOut)
//                {

//                    var errorProcess = context.CurrentProc.Param("ErrorProcess");
//                    var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
//                    var failProcess = context.CurrentProc.Param("FailProcess");
//                    var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);

//                    string WorkCenter = context.CurrentProc.Param("Station");
//                    if (context.StationInfo.UseDefaultStation) {
//                        WorkCenter = context.BasicConfig.Station;
//                    }

//                    //NG不判定不良
//                    var result = "OK";
//                    if (bool.Parse(context.CurrentProc.Param("CanPassNg"))) {
//                        result = (context.Result == ProcessStatus.NG) ? "NG" : "OK";
//                    } else {

//                        if (context.Result == ProcessStatus.NG) {

//                            context.Result = ProcessStatus.Pass;

//                            return new ProcessResult(context.CurrentProcIndex + 1);
//                        }
//                    }

//                    context.Result = ProcessStatus.Pass;

//                    var nginfo = "null";
//                    var ngcode = "null";

//                    if (result == "NG") {
//                        ngcode = context.CurrentProc.Param("NgCode");
//                        nginfo = context.CurrentProc.Param("NgMsg");
//                    }

//                    for (int i = 0; i < 3; i++) {

//                        var snpass = mes.DevicePassSnAct(
//                              new ParamValue("DeviceSn", ""),
//                              new ParamValue("WorkSn", WorkCenter),
//                              new ParamValue("ProgramName", ""),
//                              new ParamValue("ProSn", context.StationInfo.ProductSn),
//                              new ParamValue("Result", "OK"),
//                              new ParamValue("OpTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
//                              new ParamValue("OpUser", context.StationInfo.Worker),
//                              new ParamValue("DataAuth", "1001")
//                          );

//                        // 解析返回结果
//                        var response = JsonConvert.DeserializeObject<MomResponsecs<object>>(snpass.Message);
//                        if (!response.IsSuccess) {

//                            context.Message = $"Mes SN过站失败：{response.Msg}";
//                            MessageBox.Show($"{context.Message},点击确认后，会继续尝试过站，当尝试{i + 1}/3次后，将自动放行");
//                        } else {
//                            if (response.IsSuccess) {

//                                //插入过站数据到数据库里
//                                var database = tools.GetDatabaseDriver();
//                                database.RecordProductWorkInfo(
//                                    new ParamValue("ProductSN", context.StationInfo.ProductSn),
//                                    new ParamValue("ProductCode", context.StationInfo.ProductSn.Substring(9, 18)),
//                                    new ParamValue("StartTime", context.StationInfo.StartWork.ToString("yyyy-MM-dd HH:mm:ss")),
//                                    new ParamValue("EndTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
//                                    new ParamValue("WorkTime", (DateTime.Now - context.StationInfo.StartWork).TotalSeconds.ToString()));

//                                Task.Run(() => {
//                                    UtilsTools.UpdateWorkInfoShow();
//                                });

//                                Task.Run(() => {

//                                    var from = new CountdownFrom(3, $"[{context.StationInfo.ProductSn}]测试完成进行{result}过站：{snpass.Message}");
//                                    from.ShowDialog();
//                                });

//                                if (context.StationInfo.ChangeToOutSN && result == "OK")
//                                {


//                                    Task.Run(() => {

//                                        var from = new CountdownFrom(3, $"工艺配置条码转换，即将进行条码转换！");
//                                        from.ShowDialog();
//                                    });


//                                    for (int index = 0; index < 3; index++)
//                                    {

                                        
//                                        ////var ress = mes.BindRelationSn(new ParamValue("ProductSN", context.StationInfo.ProductSn));
//                                        //if (!ress.Success)
//                                        //{
//                                        //    var from = new CountdownFrom(3, $"条码转换失败:{ress.Message}.重复尝试:{i + 1}/{3}.");
//                                        //    from.ShowDialog();
//                                        //}
//                                        //else
//                                        //{

//                                        //    break;
//                                        //}
//                                    }
//                                }

//                                context.Result = ProcessStatus.Pass;
//                                return new ProcessResult(context.CurrentProcIndex + 1);
//                            }

//                            context.Message = $"Mes SN过站失败：{snpass.Message}";
//                            MessageBox.Show($"{context.Message},点击确认后，会继续尝试过站，当尝试{i + 1}/3次后，将自动放行");
//                        }
//                    }

//                    return new ProcessResult(context.CurrentProcIndex + 1);
//                }
//                else
//                {
//                    //提示MES被屏蔽确认
//                    context.CurrentProc.Result = ProcessStatus.Error;
//                    context.Message = $"MES校验被屏蔽确认,请确认";
//                    //MessageBox.Show(context.Message);
//                    context.Result = ProcessStatus.Pass;

//                    return new ProcessResult(context.CurrentProcIndex + 1);
//                }

//            }
//            catch (Exception ex)
//            {
//                context.CurrentProc.Result = ProcessStatus.Error;
//                context.Exception = ex;
//                context.Message = ex.Message;
//                ErrHandle.ReportWarn(ex);
//                UtilsTools.Delay(10000);

//                var errorProcess = context.CurrentProc.Param("ErrorProcess");
//                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
//                return new ProcessResult(errorProcessIndex);
//            }
//        }

//        [ProcessHandler("ClampLink", "绑定烤炉夹紧工装")]
//        [Param("cmd", DataType.String, "TORREFY_CLAMP_LINK", Description = "")]
//        [Param("work_order", DataType.String, "202102006", Description = "")]
//        [Param("mo_number", DataType.String, "202102006", Description = "")]
//        [Param("workstation_sn", DataType.String, "JPRE00-14", Description = "")]
//        [Param("FailProcess", DataType.String, "WriteResponse")]
//        [Param("ErrorProcess", DataType.String, "Finalize")]
//        public IProcessResult ClampLink(IProcedureContext context)
//        {
//            try
//            {

//                var mes = new MomDriver();
//                var cmd = context.CurrentProc.Param("cmd").Value;
//                var stations = context.CurrentProc.Param("workstation_sn");
//                var mo_number = context.StationInfo.Mo;
//                var work_order = context.StationInfo.Mo;
//                var sn = context.StationInfo.ProductSn;
//                var model = sn.Length == 39 ? sn.Substring(9, 18) : "";
//                var emp_no = context.StationInfo.Worker;
//                var extension = "FIX_SN=" + context.StationInfo.FixtureToolsSn
//                    + ",EMP_NO=" + emp_no;

//                var failProcess = context.CurrentProc.Param("FailProcess");
//                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);

//                if (context.StationInfo.MesCheckIn)
//                {
//                    if (emp_no == "20240712001" || string.IsNullOrEmpty(emp_no))
//                    {
//                        context.Message = $"请登录员工账号";
//                        MessageBox.Show(context.Message);

//                        return new ProcessResult(failProcess);
//                    }

//                    if (context.StationInfo.FixtureToolsSn != null)
//                    {

//                        FixSnInfo[] snListJson = new FixSnInfo[] {
//                            new FixSnInfo()
//                            {
//                                Seq = "1",
//                                ProSn = sn
//                            }
//                        };
//                        // 调用治具上线
//                        var fixResult = mes.SaveFixOnline(
//                            new ParamValue("OpType", "1"),  // 1：上治具
//                            new ParamValue("DeviceSn", ""),
//                            new ParamValue("WorkSn", stations),
//                            new ParamValue("JigSn", context.StationInfo.FixtureToolsSn), 
//                            new ParamValue("OpTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
//                            new ParamValue("OpUser", context.StationInfo.Worker),
//                            new ParamValue("DataAuth", "1001"),
//                            new ParamValue("SnListJson", snListJson)
//                        );

//                        // 解析治具上线结果
//                        var fixResponse = JsonConvert.DeserializeObject<MomResponsecs<object>>(fixResult.Message);

//                       if(fixResponse.IsSuccess)
//                        {
//                            CountdownFrom countdownFrom = new CountdownFrom(1, $"绑定成功");
//                            countdownFrom.ShowDialog();

//                            return new ProcessResult(context.CurrentProcIndex + 1);
//                        }
//                        else
//                        {
//                            MessageBox.Show($"工装绑定失败:{fixResponse.Msg}");
//                        }

//                    }
                                              
//                }
//                else
//                {

//                    //提示MES被屏蔽确认
//                    context.Message = $"MES校验被屏蔽确认,请确认";
//                    MessageBox.Show(context.Message);
//                }

//                context.Result = ProcessStatus.Fail;
//                return new ProcessResult(context.CurrentProcIndex);

//            }
//            catch (Exception ex)
//            {
//                context.CurrentProc.Result = ProcessStatus.Error;
//                context.Exception = ex;
//                context.Message = ex.Message;

//                var errorProcess = context.CurrentProc.Param("ErrorProcess");
//                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);

//                return new ProcessResult(errorProcessIndex);
//            }
//        }

//        [ProcessHandler("ChangeToOutSN", "条码转换")]
//        [Param("FailProcess", DataType.String, "WriteResponse")]
//        [Param("ErrorProcess", DataType.String, "Finalize")]
//        public IProcessResult ChangeToOutSN(IProcedureContext context)
//        {
//            try
//            {

//                context.StationInfo.ChangeToOutSN = true;

//                return new ProcessResult(context.CurrentProcIndex + 1);

//            }
//            catch (Exception ex)
//            {

//                context.CurrentProc.Result = ProcessStatus.Error;
//                context.Exception = ex;
//                context.Message = ex.Message;
//                ErrHandle.ReportWarn(ex);
//                MessageBox.Show($"MES异常：{ex}");

//                var errorProcess = context.CurrentProc.Param("ErrorProcess");
//                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
//                return new ProcessResult(errorProcessIndex);
//            }
//        }


//    }
//}
