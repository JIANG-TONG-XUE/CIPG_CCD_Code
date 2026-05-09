using EvtApp.Common.Config;
using EvtApp.Controller.Drivers;
using EvtApp.Execption;
using EvtApp.modle.Common;
using EvtApp.Tools;
using EvtApp.Ui.Common;
using EvtApp.UiModle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Handles {
    
    [Bean(Type = typeof(IProcessController), Name = nameof(RfidHandles))]
    [StationType(StationType.Common)]
    [ProcessController("RfidHandle", "MainlogicFlowContorller")]
    public class RfidHandles : BaseDriverManager, IProcessController {

        static int failtimes = 0;

        [ProcessHandler("WriteBoardSn")]
        [Param("RfidName", DataType.String, "Rfid", Description = "The Name of Rfid")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult WriteBoardSn(IProcedureContext context) {
            try {
                
                var DriverName = context.CurrentProc.Param("RfidName");               

                if (!string.IsNullOrEmpty(context.StationInfo.WaitWriteSN)) {

                    if (context.StationInfo.WaitWriteSN.Length != 39) {

                        var failProcess = context.CurrentProc.Param("FailProcess");
                        var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                        MessageBox.Show($"SN异常:{context.StationInfo.WaitWriteSN}");
                        context.StationInfo.WaitWriteSN = "";

                        return new ProcessResult(failProcessIndex);
                    }

                    context.RFID.SN = context.StationInfo.WaitWriteSN;
                    var boardInfoCh = new ParamValue("BoardInfo", context.RFID.BoardInfo);
                    var driver = Driver(DriverName) as RfidDriver;
                    if (driver != null) {
                        var ret = driver.WriteBoardInfo(boardInfoCh);
                        if (ret.Success == false) {

                            var failProcess = context.CurrentProc.Param("FailProcess");
                            var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                            context.Message = ret.Message;
                            MessageBox.Show($"RFID写入异常:{context.Message}");

                            return new ProcessResult(failProcessIndex);
                        }
                    } else {

                        var failProcess = context.CurrentProc.Param("FailProcess");
                        var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                        context.Message = $"Rfid配置异常，检查硬件配置：{DriverName}，无法读取Sn";
                        MessageBox.Show($"RFID写入异常:{context.Message}");

                        return new ProcessResult(failProcessIndex);
                    }

                    context.StationInfo.WaitWriteSN = "";

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                return new ProcessResult(context.CurrentProcIndex);
            } 
            catch (Exception ex) {
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("ReadBoardSn", "read serial number from rfid")]
        [Param("RfidName", DataType.String, "Rfid", Description = "The Name of Rfid")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult ReadBoardSn(IProcedureContext context) {
            try {

                var DriverName = context.CurrentProc.Param("RfidName");
                var Ui = new ProductInfoModel();
                var cfg = new BasicModle();
                UtilsTools.Delay(100);

                if (failtimes > 100) {

                    var error = context.CurrentProc.Param("ErrorProcess");
                    var errorIndex = context.GetProcessIndexByName(error.Value);
                    if (errorIndex < 0) {

                        errorIndex = context.CurrentProcIndex - 1;
                        UtilsTools.Delay(1000);
                    }

                    failtimes = 0;

                    return new ProcessResult(errorIndex);
                }

                var driver = Driver(DriverName) as RfidDriver;
                if (driver != null) {

                    var boardInfo = new ParamValue("BoardInfo", context.RFID.BoardInfo);

                    UtilsTools.Delay(500);
                    context.StationInfo.ProductSn = "";
                    //context.RFID.SN = "";//先清空SN
                    context.Log.LogInfo("清空SN" + context.StationInfo.ProductSn);
                    UtilsTools.Delay(500);

                    var ret = driver.ReadBoaradInfo(boardInfo);
                    if (ret.Success == false)
                    {
                        var failProcess = context.CurrentProc.Param("FailProcess");
                        var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                        context.Message = ret.Message;
                        failtimes++;

                        return new ProcessResult(failProcessIndex);
                    }

                    context.RFID.BoardInfo = boardInfo.Value;
                    context.StationInfo.ProductSn = context.RFID.SN;
                    context.StationInfo.ProductCode = context.RFID.ProductModel;
                    Ui.Sn = context.RFID.SN;
                    Ui.Type = context.RFID.ProductModel;
                    context.Log.LogInfo("SN：" + context.RFID.SN);

                    if (cfg.ProductCheck)
                    {

                        var tools = new UtilsTools();
                        var database = tools.GetDatabaseDriver();

                        ret = database.LoadProductCode(new ParamValue("ProductCode", context.RFID.ProductModel));
                        if (ret.Success)
                        {

                            if (ret.Message == context.StationInfo.ProductName)
                            {

                                failtimes = 0;
                                UtilsTools.Delay(2000);

                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }
                        }

                        AlarmFrom from = new AlarmFrom(
                            AlarmType.ProductIsNotMatch,
                            context.StationInfo.Station,
                            $"机种号{context.RFID.ProductModel}校验{context.StationInfo.ProductName}不匹配或未配置，请确认");
                        from.ShowDialog();

                        failtimes++;
                    }
                    else {

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                   

                    return new ProcessResult(context.CurrentProcIndex);
                } 
                else {

                    context.CurrentProc.Result = ProcessStatus.Error;
                    context.Message = $"Rfid配置异常，检查硬件配置：{DriverName}，无法读取Sn";
                    ErrHandle.SendWarnMsg(context.Message,context.StationInfo.Station);

                    var errorProcess = context.CurrentProc.Param("ErrorProcess");
                    var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                    if (errorProcessIndex < 0) {

                        errorProcessIndex = context.CurrentProcIndex;
                        UtilsTools.Delay(1000);
                    }

                    failtimes++;

                    return new ProcessResult(errorProcessIndex);
                }


            } catch (Exception ex) {
                
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("ProductCheck", "校验机种")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult ProductCheck(IProcedureContext context) {
            try {

                var tools = new UtilsTools();
                var driver = tools.GetDatabaseDriver();

                var ret = driver.LoadProductCode(new ParamValue("ProductCode", context.RFID.ProductModel));
                if (ret.Success) {
                    
                    if (ret.Message == context.StationInfo.ProductName) {

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                }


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
    }
}
