using EvtApp.Controller.Drivers;
using EvtApp.Execption;
using EvtApp.modle.AOI;
using EvtApp.modle.Common;
using EvtApp.modle.MOMInfoModel;
using EvtApp.Tools;
using EvtApp.Ui.Common;
using EvtApp.UI.Process;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Handles {


    [Bean(Type = typeof(IProcessController), Name = nameof(PlcHandle))]
    [StationType(StationType.H5uPlc)]
    [ProcessController("PlcHandle", "Plc操作流程")]
    public class PlcHandle : BaseDriverManager, IProcessController {

        [ProcessHandler("WaitPlcMSignal", "等待多个PLC触发信号")]
        [Param("DriverName", DataType.String, "H5U", Description = "The name of mes driver")]
        [Param("Addr", DataType.String, "5600", Description = "The name of mes driver")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult WaitPlcMSignal(IProcedureContext context) {
            
            try {

                var addrstr = context.CurrentProc.Param("Addr").Value;
                var plc = Driver(context.CurrentProc.Param("DriverName")) as HCPlcDriver;

                if (addrstr.Contains(',')) {

                    var addrs = addrstr.Split(',');
                    for (int i = 0; i < addrs.Length; i++) {

                        var addr = int.Parse(addrs[i]);
                        
                        var ret = plc.ReadBool(new ParamValue("Addr", addr));
                        if (ret.Success) {

                            if ((bool)ret.Obj) {

                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }

                            UtilsTools.Delay(500);
                        }
                    }
                }
                else {
                    var ret = plc.ReadBool(new ParamValue("Addr", int.Parse(addrstr)));
                    if (ret.Success) {

                        if ((bool)ret.Obj) {

                            context.CurrentProc.Result = ProcessStatus.Pass;
                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }

                        UtilsTools.Delay(500);
                    }
                }

                return new ProcessResult(context.CurrentProcIndex);
            } 
            catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("WaitPlcSignal", "等待PLC触发信号")]
        [Param("DriverName", DataType.String, "H5U", Description = "The name of mes driver")]
        [Param("Addr", DataType.String, "5600", Description = "The name of mes driver")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult WaitPlcSignal(IProcedureContext context) {

            try {

                var addr = context.CurrentProc.Param("Addr").Value;
                var plc = Driver(context.CurrentProc.Param("DriverName")) as HCPlcDriver;
                var ret = plc.ReadBool(new ParamValue("Addr", int.Parse(addr)));
                if (ret.Success) {

                    if ((bool)ret.Obj) {

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }

                    UtilsTools.Delay(500);
                }

                return new ProcessResult(context.CurrentProcIndex);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("ReadProductSn", "读取产品SN")]
        [Param("DriverName", DataType.String, "H5U", Description = "The name of mes driver")]
        [Param("Addr", DataType.String, "5600", Description = "The name of mes driver")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult ReadProductSn(IProcedureContext context) {
            try {

                var addr = int.Parse(context.CurrentProc.Param("Addr"));
                var plc = Driver(context.CurrentProc.Param("DriverName")) as HCPlcDriver;
                var count = 24;

                var ret = plc.ReadString(new ParamValue("Addr", addr), new ParamValue("Count", count));
                if (ret.Success) {

                    var temp = (string)ret.Obj;
                    if (temp.Length == 39)
                    {

                        context.StationInfo.ProductSn = temp;
                        context.Log.LogInfo($"SN:{context.StationInfo.ProductSn}");

                        context.CurrentProc.Result = ProcessStatus.Pass;
                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }

                    
                } 
                else {

                    ErrHandle.SetErrStat(ErrorCode.ReadPlcErr);
                    context.CurrentProc.Result = ProcessStatus.Error;

                    return new ProcessResult(context.CurrentProcIndex);
                }


                return new ProcessResult(context.CurrentProcIndex);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("ReadHigh", "读取模拟量高度")]
        [Param("DriverName", DataType.String, "H5U", Description = "The name of mes driver")]
        [Param("Addr", DataType.String, "5600", Description = "The name of mes driver")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult ReadHigh(IProcedureContext context) {
            try {

                var addr = int.Parse(context.CurrentProc.Param("Addr"));
                var plc = Driver(context.CurrentProc.Param("DriverName")) as HCPlcDriver;

                var ret = plc.ReadFloat(new ParamValue("Addr", addr));
                if (ret.Success) {

                    var temp = (float)ret.Obj;
                    context.StationInfo.ScrewHigh = temp;

                    context.CurrentProc.Result = ProcessStatus.Pass;
                    return new ProcessResult(context.CurrentProcIndex + 1);
                } else {

                    ErrHandle.SetErrStat(ErrorCode.ReadPlcErr);
                    context.CurrentProc.Result = ProcessStatus.Error;

                    return new ProcessResult(context.CurrentProcIndex);
                }
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("ReplyPlcMSignal", "响应PLC信号")]
        [Param("DriverName", DataType.String, "H5U", Description = "The name of mes driver")]
        [Param("Addr", DataType.String, "5600", Description = "The name of mes driver")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult ReplyPlcMSignal(IProcedureContext context) {
            try {

                var Value = 0;
                var addr = int.Parse(context.CurrentProc.Param("Addr"));
                var plc = Driver(context.CurrentProc.Param("DriverName")) as HCPlcDriver;
                var failProcess = context.CurrentProc.Param("ErrorProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                Value = (context.Result == ProcessStatus.Fail) ? (Value = 77) : (Value = 99);

                var ret = plc.WriteInt(new ParamValue("Addr", addr), new ParamValue("Count", Value));
                if (ret.Success) {

                    if (Value == 99) {
                        return new ProcessResult(context.CurrentProcIndex + 1);
                    } 
                    else {
                        return new ProcessResult(failProcessIndex);
                    }
                } else {

                    //ErrHandle.SetErrStat(ErrorCode.ReadPlcErr);
                    return new ProcessResult(context.CurrentProcIndex);
                }
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("WaitPlcPassSignal", "等待PLC触发过站信号")]
        [Param("DriverName", DataType.String, "H5U", Description = "The name of mes driver")]
        [Param("Addr", DataType.String, "5600", Description = "The name of mes driver")]
        [Param("NGAddr", DataType.String, "5600", Description = "The name of mes driver")]
        [Param("NGReplay", DataType.String, "5600", Description = "The name of mes driver")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult WaitPlcPassSignal(IProcedureContext context) {
            try {

                var addr = context.CurrentProc.Param("Addr").Value;
                var ngaddr = context.CurrentProc.Param("NGAddr").Value;
                var ngreplayaddr = context.CurrentProc.Param("NGReplay").Value;
                var plc = Driver(context.CurrentProc.Param("DriverName")) as HCPlcDriver;

                var ngret = plc.ReadBool(new ParamValue("Addr", int.Parse(ngaddr)));
                if (ngret.Success) {

                    if ((bool)ngret.Obj) {
                        
                        context.Result = ProcessStatus.Fail;
                        
                        plc.WriteInt(
                            new ParamValue("Addr", int.Parse(ngreplayaddr)),
                            new ParamValue("Value", 99)
                            );

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                }

                var ret = plc.ReadBool(new ParamValue("Addr", int.Parse(addr)));
                if (ret.Success) {

                    if ((bool)ret.Obj) {

                        context.Result = ProcessStatus.Pass;
                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                } 

                return new ProcessResult(context.CurrentProcIndex);
            } 
            catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("WritePlcMSignal", "PLC写入信号")]
        [Param("DriverName", DataType.String, "H5U")]
        [Param("Addr", DataType.String, "5600")]
        [Param("Value", DataType.String, "5600")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult WritePlcMSignal(IProcedureContext context) {

            try {

                var addrstr = context.CurrentProc.Param("Addr").Value;
                var plc = Driver(context.CurrentProc.Param("DriverName")) as HCPlcDriver;

                var ret = plc.WriteInt(
                    new ParamValue("Addr", int.Parse(addrstr)),
                    new ParamValue("Value", int.Parse(context.CurrentProc.Param("Value"))));
                if (ret.Success) {
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                UtilsTools.Delay(500);

                return new ProcessResult(context.CurrentProcIndex);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {

                    errorProcessIndex = context.CurrentProcIndex;
                }
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("WaitPlcDSignal", "等待PLC信号")]
        [Param("DriverName", DataType.String, "H5U")]
        [Param("Addr", DataType.String, "5600")]
        [Param("Value", DataType.String, "5600")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult WaitPlcDSignal(IProcedureContext context) {

            try {

                var addrstr = context.CurrentProc.Param("Addr").Value;
                var plc = Driver(context.CurrentProc.Param("DriverName")) as HCPlcDriver;

                var ret = plc.ReadInt( new ParamValue("Addr", int.Parse(addrstr)));
                if (ret.Success) {
                    
                    if ((int)ret.Obj == int.Parse(context.CurrentProc.Param("Value"))) {
                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                    
                }

                UtilsTools.Delay(500);

                return new ProcessResult(context.CurrentProcIndex);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {

                    errorProcessIndex = context.CurrentProcIndex;
                }
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }


        [ProcessHandler("ReplyPlcPassResult", "响应PLC过站结果")]
        [Param("DriverName", DataType.String, "H5U", Description = "The name of mes driver")]
        [Param("Addr", DataType.String, "5600", Description = "The name of mes driver")]
        [Param("OKReply", DataType.String, "5600", Description = "The name of mes driver")]
        [Param("NGReply", DataType.String, "5600", Description = "The name of mes driver")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult ReplyPlcPassResult(IProcedureContext context)
        {
            try
            {

                var Value = 0;
                var addr = int.Parse(context.CurrentProc.Param("Addr"));
                var plc = Driver(context.CurrentProc.Param("DriverName")) as HCPlcDriver;
                var failProcess = context.CurrentProc.Param("ErrorProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                var okvalue = int.Parse(context.CurrentProc.Param("OKReply"));
                var ngvalue = int.Parse(context.CurrentProc.Param("NGReply"));
                Value = (context.Result == ProcessStatus.Fail) ? (Value = ngvalue) : (Value = okvalue);

                var ret = plc.WriteInt(new ParamValue("Addr", addr), new ParamValue("Value", Value));
                if (ret.Success)
                {

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }
                else
                {

                    //ErrHandle.SetErrStat(ErrorCode.ReadPlcErr);
                    return new ProcessResult(context.CurrentProcIndex);
                }
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("WaitFx3PlcSignal", "等待FX3PLC信号")]
        [Param("DriverName", DataType.String, "plc")]
        [Param("Addr", DataType.String, "R10")]
        [Param("Value", DataType.String, "5600")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult WaitFx3PlcSignal(IProcedureContext context)
        {

            try
            {

                var addrstr = context.CurrentProc.Param("Addr").Value;
                var plc = Driver(context.CurrentProc.Param("DriverName")) as MitsubishiFx3uDriver;

                var ret = plc.ReadDevice(new ParamValue("DeviceName", addrstr));
                if (ret.Success)
                {

                    if ((int)ret.Obj == int.Parse(context.CurrentProc.Param("Value")))
                    {
                        context.Result = ProcessStatus.Pass;

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }

                }

                UtilsTools.Delay(500);

                return new ProcessResult(context.CurrentProcIndex);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0)
                {

                    errorProcessIndex = context.CurrentProcIndex;
                }
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("WriteFx3PlcSignal", "写入FX3PLC信号")]
        [Param("DriverName", DataType.String, "plc")]
        [Param("Addr", DataType.String, "R10")]
        [Param("Value", DataType.String, "5600")]
        [Param("NgValue", DataType.String, "5600")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult WriteFx3PlcSignal(IProcedureContext context)
        {

            try
            {

                var addrstr = context.CurrentProc.Param("Addr").Value;
                var plc = Driver(context.CurrentProc.Param("DriverName")) as MitsubishiFx3uDriver;
                int value = (context.Result == ProcessStatus.NG 
                    || context.Result == ProcessStatus.Fail) ? int.Parse(context.CurrentProc.Param("NgValue")): int.Parse(context.CurrentProc.Param("Value"));

                var ret = plc.WriteDevice(
                    new ParamValue("DeviceName", addrstr),
                    new ParamValue("DValue", value));
                if (ret.Success)
                {
                    if (context.Result == ProcessStatus.NG 
                        || context.Result == ProcessStatus.Fail) {
                       
                        var failProcess = context.CurrentProc.Param("ErrorProcess");
                        var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                        if (failProcessIndex >= 0) { 
                        
                            return new ProcessResult(failProcessIndex);
                        }
                    }

                    return new ProcessResult(context.CurrentProcIndex + 1);

                }

                UtilsTools.Delay(500);

                return new ProcessResult(context.CurrentProcIndex);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0)
                {

                    errorProcessIndex = context.CurrentProcIndex;
                }
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("ReadFX3ProductSn", "读取产品SN")]
        [Param("DriverName", DataType.String, "plc", Description = "The name of mes driver")]
        [Param("Addr", DataType.String, "R1100", Description = "The name of mes driver")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult ReadFX3ProductSn(IProcedureContext context)
        {
            try
            {

                var addr = context.CurrentProc.Param("Addr").Value;
                var plc = Driver(context.CurrentProc.Param("DriverName")) as MitsubishiFx3uDriver;
                int count = 100;

                var ret = plc.ReadDeviceString(
                    new ParamValue("DeviceName", addr),
                    new ParamValue("CharCount",count),
                    new ParamValue("BytesPerChar", 1),
                    new ParamValue("TrimNull",true),
                    new ParamValue("IsBigEndian",false)
                    );
                if (ret.Success)
                {

                    var temp = (string)ret.Obj;
                    if (temp.Length == 39)
                    {

                        context.StationInfo.ProductSn = temp;
                        context.StationInfo.ProductCode = temp.Substring(18, 9);
                        context.Log.LogInfo($"SN:{context.StationInfo.ProductSn}");
                        context.CurrentProc.Result = ProcessStatus.Pass;

                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                }
                else
                {

                    ErrHandle.SetErrStat(ErrorCode.ReadPlcErr);
                    context.CurrentProc.Result = ProcessStatus.Error;
                    

                    return new ProcessResult(context.CurrentProcIndex);
                }


                return new ProcessResult(context.CurrentProcIndex);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("WirteFX3ProductSn", "写入产品SN")]
        [Param("DriverName", DataType.String, "PLC", Description = "The name of mes driver")]
        [Param("Addr", DataType.String, "R1100", Description = "The name of mes driver")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult WirteFX3ProductSn(IProcedureContext context)
        {
            try
            {

                var addr = context.CurrentProc.Param("Addr").Value;
                var plc = Driver(context.CurrentProc.Param("DriverName")) as MitsubishiFx3uDriver;

                var ret = plc.WriteDeviceStringEx(
                    new ParamValue("DeviceName", addr),
                    new ParamValue("StringValue", context.StationInfo.WaitWriteSN),
                    new ParamValue("EncodingType", "ASCII"),
                    new ParamValue("MaxLength", 0),
                    new ParamValue("PadWithNulls", false),
                    new ParamValue("IsBigEndian", false)
                    );
                if (ret.Success)
                {
                    context.StationInfo.WaitWriteSN = string.Empty;

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }
                else
                {

                    ErrHandle.SetErrStat(ErrorCode.ReadPlcErr);
                    context.CurrentProc.Result = ProcessStatus.Error;

                    return new ProcessResult(context.CurrentProcIndex);
                }
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("VisionSetFX3Offset", "")]
        [Param("DriverName", DataType.String, "plc", Description = "The name of mes driver")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "The name of mes driver")]
        [Param("Addr", DataType.String, "R0", Description = "The name of mes driver")]
        [Param("Value", DataType.String, "301", Description = "The name of mes driver")]
        [Param("ReAddr", DataType.String, "R1", Description = "The name of mes driver")]
        [Param("OKValue", DataType.String, "3011", Description = "The name of mes driver")]
        [Param("NGValue", DataType.String, "3012", Description = "The name of mes driver")]
        [Param("VisionCmd", DataType.String, "P1T1", Description = "The name of mes driver")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult VisionSetFX3Offset(IProcedureContext context)
        {
            try
            {

                //Step1:读取任务号
                var addrstr = context.CurrentProc.Param("Addr").Value;
                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                var plc = Driver(context.CurrentProc.Param("DriverName")) as MitsubishiFx3uDriver;
                var guidemsgs = context.CurrentProc.Param("VisionCmd").Value;

                int XOffset = 0, YOffset = 0, AOffset = 0;

                var ret = plc.ReadDevice(new ParamValue("DeviceName", addrstr));
                if (ret.Success)
                {

                    if ((int)ret.Obj == int.Parse(context.CurrentProc.Param("Value")))
                    {

                        //清理
                        driver.TcpClientCleMsg();

                        //Step2: 发送视觉检测
                        var Msg = new ParamValue("Msg", guidemsgs);
                        var res = driver.TcpClienSendMsg(Msg);
                        if (!ret.Success)
                        {

                            MessageBox.Show($"引导视觉命令发送失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                            context.Result = ProcessStatus.NoFound;

                            return new ProcessResult(context.CurrentProcIndex);
                        }

                        for (int i = 0; i < 5; i++)
                        {
                            UtilsTools.Delay(500);
                            var tempmsg1 = driver.TcpClientGetMsg();
                            if (tempmsg1.Success)
                            {
                                break;
                            }
                        }
                       

                        //Step3：处理视觉检测并发送偏移量
                        var tempmsg = driver.TcpClientGetMsg();
                        if (tempmsg.Success)
                        {

                            var msgs = JsonConvert.DeserializeObject<List<string>>(tempmsg.Message);
                            for (int j = 0; j < msgs.Count; j++)
                            {

                                if (msgs[j].Contains("OK;0;0;"))
                                {

                                    var pmsg = msgs[j].Split(';');
                                    var xp = double.Parse(pmsg[3]);
                                    var yp = double.Parse(pmsg[4]);
                                    var ap = double.Parse(pmsg[5]);

                                    //Step4:计算偏移量
                                    XOffset = (int)(xp * 1000);
                                    YOffset = (int)(yp * 1000);
                                    AOffset = (int)(ap * 1000);
                                    
                                    driver.TcpClientCleMsg();

                                    context.Log.LogInfo($"{context.StationInfo.ProductSn},原始数据：{xp}；{yp}；{ap};plc设置：{XOffset}-{YOffset}-{AOffset}");


                                    //Step5：写入plc
                                    plc.WriteDobleDevice(
                                         new ParamValue("DeviceName", "R20"),
                                        new ParamValue("DValue", XOffset));

                                    plc.WriteDobleDevice(
                                         new ParamValue("DeviceName", "R22"),
                                        new ParamValue("DValue", YOffset));

                                    plc.WriteDobleDevice(
                                         new ParamValue("DeviceName", "R24"),
                                        new ParamValue("DValue", AOffset));

                                    plc.WriteDevice(
                                        context.CurrentProc.Param("ReAddr"),
                                        new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue")))
                                    );

                                    return new ProcessResult(context.CurrentProcIndex + 1);
                                }

                                if (msgs[j].Contains("NG"))
                                {

                                    plc.WriteDevice(
                                        context.CurrentProc.Param("ReAddr"),
                                        new ParamValue("DValue", int.Parse(context.CurrentProc.Param("NGValue")))
                                    );

                                }

                            }

                            //清理
                            driver.TcpClientCleMsg();
                        }
                        else
                        {
                            var from = new CountdownFrom(5, $"视觉引导未正确响应,重新尝试中...");
                            from.ShowDialog();
                          
                        }

                    }

                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                MessageBox.Show($"{ex.StackTrace};{ex.Message}");
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }


        [ProcessHandler("VisionCheck", "视觉检测")]
        [Param("DriverName", DataType.String, "plc", Description = "The name of mes driver")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "The name of mes driver")]
        [Param("Addr", DataType.String, "R0", Description = "The name of mes driver")]
        [Param("Value", DataType.String, "301", Description = "The name of mes driver")]
        [Param("ReAddr", DataType.String, "R1", Description = "The name of mes driver")]
        [Param("OKValue", DataType.String, "3011", Description = "The name of mes driver")]
        [Param("NGValue", DataType.String, "3012", Description = "The name of mes driver")]
        [Param("VisionCmd", DataType.String, "P1T1", Description = "The name of mes driver")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult VisionCheck(IProcedureContext context)
        {
            try
            {

                //Step1:读取任务号
                var addrstr = context.CurrentProc.Param("Addr").Value;
                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                var plc = Driver(context.CurrentProc.Param("DriverName")) as MitsubishiFx3uDriver;
                var guidemsgs = context.CurrentProc.Param("VisionCmd").Value;

                var ret = plc.ReadDevice(new ParamValue("DeviceName", addrstr));
                if (ret.Success)
                {

                    if ((int)ret.Obj == int.Parse(context.CurrentProc.Param("Value")))
                    {

                        //清理
                        driver.TcpClientCleMsg();

                        //Step2: 发送视觉检测
                        var Msg = new ParamValue("Msg", guidemsgs);
                        var res = driver.TcpClienSendMsg(Msg);
                        if (!ret.Success)
                        {

                            MessageBox.Show($"引导视觉命令发送失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                            context.Result = ProcessStatus.NoFound;

                            return new ProcessResult(context.CurrentProcIndex);
                        }

                        UtilsTools.Delay(1000);

                        //Step3：处理视觉检测并发送偏移量
                        var tempmsg = driver.TcpClientGetMsg();
                        if (tempmsg.Success)
                        {

                            var msgs = JsonConvert.DeserializeObject<List<string>>(tempmsg.Message);
                            for (int j = 0; j < msgs.Count; j++)
                            {

                                if (msgs[j].Contains("OK"))
                                {

                                    plc.WriteDevice(
                                        context.CurrentProc.Param("ReAddr"),
                                        new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue")))
                                    );

                                    return new ProcessResult(context.CurrentProcIndex + 1);
                                }

                                if (msgs[j].Contains("NG"))
                                {

                                    plc.WriteDevice(
                                        context.CurrentProc.Param("ReAddr"),
                                        new ParamValue("DValue", int.Parse(context.CurrentProc.Param("NGValue")))
                                    );

                                }

                            }

                            //清理
                            driver.TcpClientCleMsg();
                        }
                        else
                        {
                            var from = new CountdownFrom(3, $"视觉引导未正确响应,重新尝试中...");
                            from.ShowDialog();

                            return new ProcessResult(context.CurrentProcIndex);
                        }

                    }

                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                MessageBox.Show($"{ex.StackTrace};{ex.Message}");
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("Keyence3DwithPLCMeasure", "PLC与基恩士3D激光测量")]
        [Param("Program", DataType.String, "1")]
        [Param("WaitSeconds", DataType.String, "1")]
        [Param("DriverName", DataType.String, "plc", Description = "The name of mes driver")]
        [Param("TcpClient", DataType.String, "Keyence3D", Description = "The name of mes driver")]
        [Param("Addr", DataType.String, "R0", Description = "The name of mes driver")]
        [Param("Value", DataType.String, "1801", Description = "The name of mes driver")]
        [Param("ReAddr", DataType.String, "R1", Description = "The name of mes driver")]
        [Param("OKValue", DataType.String, "18011", Description = "The name of mes driver")]
        [Param("NGValue", DataType.String, "18012", Description = "The name of mes driver")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult Keyence3DwithPLCMeasure(IProcedureContext context)
        {
            try
            {
                //Step1:读取任务号
                var addrstr = context.CurrentProc.Param("Addr").Value;
                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                var plc = Driver(context.CurrentProc.Param("DriverName")) as MitsubishiFx3uDriver;
                var DriverName = context.CurrentProc.Param("DriverName");
                var program = int.Parse(context.CurrentProc.Param("Program"));
                var waittime = int.Parse(context.CurrentProc.Param("WaitSeconds"));

                if (driver == null)
                {

                    context.Message = $"TcpClientDriver {DriverName}：未配置，未找到！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                var ret = plc.ReadDevice(new ParamValue("DeviceName", addrstr));
                if (ret.Success)
                {
                    if ((int)ret.Obj == int.Parse(context.CurrentProc.Param("Value")))
                    {
                        //清除历史数据
                        driver.TcpClientCleMsg();
                        var failtimes = 0;
                        bool isOK = false;

                        //Step1:设置切换线激光程序
                        var rangeCmd = new RangeCmd();
                        rangeCmd.cmd = "TS" + program;
                        if (!driver.Connected)
                        {
                            driver.Connect();
                        }

                        ret = driver.TcpClienSendMsg(new ParamValue("Msg", JsonConvert.SerializeObject(rangeCmd)));
                        if (!ret.Success)
                        {

                            //通知
                            ErrHandle.SendWarnMsg($"发送视觉检测失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                            return new ProcessResult(context.CurrentProcIndex);
                        }

                        context.Log.LogInfo($"发送激光检测指令：{JsonConvert.SerializeObject(rangeCmd)}");
                        do
                        {

                            var temp = driver.TcpClientGetMsg().Message;
                            if (!string.IsNullOrEmpty(temp))
                            {
                                // 第一步：直接解析接收到的字符串
                                string jsonString = temp; // 这里可能已经是正确的 JSON 字符串

                                // 第二步：解析为字符串数组
                                List<string> stringArray = JsonConvert.DeserializeObject<List<string>>(jsonString);

                                // 第三步：解析每个内部 JSON 字符串
                                List<Result> results = new List<Result>();

                                foreach (string innerJson in stringArray)
                                {
                                    Result result = JsonConvert.DeserializeObject<Result>(innerJson);
                                    if (result != null)
                                    {
                                        isOK = result.isOK;
                                    }

                                }
                                break;
                            }
                            UtilsTools.Delay(200);

                            if (failtimes > 0 && failtimes % 100 == 0)
                            {

                                MessageBox.Show("发送激光指令未响应");

                                //客户端重连
                                driver?.Disconnect();
                                driver?.Connect();
                                UtilsTools.Delay(500);
                                driver.TcpClienSendMsg(new ParamValue("Msg", JsonConvert.SerializeObject(rangeCmd)));

                            }
                            failtimes++;
                        }
                        while (failtimes / 100 <= 2);

                        //Step2:等待激光测量完毕
                        UtilsTools.Delay(waittime * 100);


                        if (isOK)
                        {

                            //AlarmFrom alarm = new AlarmFrom(
                            //            AlarmType.PointLaser_Measurement_Judge,
                            //            context.StationInfo.Station,
                            //            $"3D激光检测NG，请人工介入判定，如不合格或者无法调整请打不良!");
                            //alarm.ShowDialog();

                            //MessageBoxButtons messButton = MessageBoxButtons.YesNo;
                            //var result = MessageBox.Show($"人工判定是否符合范围\n\r" +
                            //    $"是 -------> 确认无误，系统正常进行下一步\n\r" +
                            //    $"否 -------> 系统判定NG", "提示", messButton);
                            //if (result == DialogResult.Yes)
                            //{

                            //    context.Result = ProcessStatus.Pass;
                            //}
                            //else
                            //{

                            //    var mes = new MesDriver();
                            //    do
                            //    {
                            //        if (context.StationInfo.SpotCheck)
                            //        {

                            //            MessageBox.Show("点检产品无需过站");
                            //            context.Log.LogInfo("点检产品无需过站：" + " SN：" + context.StationInfo.ProductSn);
                            //            break;
                            //        }
                            //        var ress = mes.Sn_Pass_Staion(
                            //            new ParamValue("ModelNo", context.StationInfo.Mo),
                            //            new ParamValue("SerialNo", context.StationInfo.ProductSn),
                            //            new ParamValue("Station", context.StationInfo.Station),
                            //            new ParamValue("ResultStr", "NG"),
                            //            new ParamValue("Ng_Code", "A01"),
                            //            new ParamValue("Ng_Info", "3D激光测量异常，人工判定NG"),
                            //            new ParamValue("PersonName", context.StationInfo.UnlockUser)
                            //        );
                            //        if (ress.Message.Contains("NG"))
                            //        {

                            //            MessageBox.Show($"打不良失败：{ress.Message}");
                            //        }
                            //        else
                            //        {

                            //            break;
                            //        }
                            //    }
                            //    while (true);

                            //    context.Result = ProcessStatus.Pass;

                            //    return new ProcessResult(0);

                            //}
                            plc.WriteDevice(
                                       context.CurrentProc.Param("ReAddr"),
                                       new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue")))
                                   );
                            //UtilsTools.SaveImage("OK", context.StationInfo.ProductSn);                          
                        }
                        else
                        {
                            plc.WriteDevice(
                                      context.CurrentProc.Param("ReAddr"),
                                      new ParamValue("DValue", int.Parse(context.CurrentProc.Param("NGValue")))
                                  );
                            //UtilsTools.SaveImage("NG", context.StationInfo.ProductSn);
                        }
                    }

                }
                else
                {
                    var from = new CountdownFrom(5, $"读取PLC检测点位未正确响应,重新尝试中...");
                    from.ShowDialog();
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

        [ProcessHandler("Keyence3DwithPLCMeasureWithAlarm", "PLC与基恩士3D激光测量(带报警)")]
        [Param("Program", DataType.String, "1")]
        [Param("WaitSeconds", DataType.String, "1")]
        [Param("DriverName", DataType.String, "plc", Description = "The name of mes driver")]
        [Param("TcpClient", DataType.String, "Keyence3D", Description = "The name of mes driver")]
        [Param("Addr", DataType.String, "R0", Description = "The name of mes driver")]
        [Param("Value", DataType.String, "1801", Description = "The name of mes driver")]
        [Param("ReAddr", DataType.String, "R1", Description = "The name of mes driver")]
        [Param("OKValue", DataType.String, "18011", Description = "The name of mes driver")]
        [Param("NGValue", DataType.String, "18012", Description = "The name of mes driver")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult Keyence3DwithPLCMeasureWithAlarm(IProcedureContext context)
        {
            try
            {
                //Step1:读取任务号
                var addrstr = context.CurrentProc.Param("Addr").Value;
                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                var plc = Driver(context.CurrentProc.Param("DriverName")) as MitsubishiFx3uDriver;
                var DriverName = context.CurrentProc.Param("DriverName");
                var program = int.Parse(context.CurrentProc.Param("Program"));
                var waittime = int.Parse(context.CurrentProc.Param("WaitSeconds"));
                var mes = new MesDriver();
                var mom = new MomDriver();
                var tools = new UtilsTools();


                if (driver == null)
                {

                    context.Message = $"TcpClientDriver {DriverName}：未配置，未找到！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                var ret = plc.ReadDevice(new ParamValue("DeviceName", addrstr));
                if (ret.Success)
                {
                    if ((int)ret.Obj == int.Parse(context.CurrentProc.Param("Value")))
                    {
                        //清除历史数据
                        driver.TcpClientCleMsg();
                        var failtimes = 0;
                        bool isOK = false;

                        //Step1:设置切换线激光程序
                        var rangeCmd = new RangeCmd();
                        rangeCmd.cmd = "TS" + program;
                        if (!driver.Connected)
                        {
                            driver.Connect();
                        }

                        ret = driver.TcpClienSendMsg(new ParamValue("Msg", JsonConvert.SerializeObject(rangeCmd)));
                        if (!ret.Success)
                        {

                            //通知
                            ErrHandle.SendWarnMsg($"发送视觉检测失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                            return new ProcessResult(context.CurrentProcIndex);
                        }

                        context.Log.LogInfo($"发送激光检测指令：{JsonConvert.SerializeObject(rangeCmd)}");
                        do
                        {

                            var temp = driver.TcpClientGetMsg().Message;
                            if (!string.IsNullOrEmpty(temp))
                            {
                                // 第一步：直接解析接收到的字符串
                                string jsonString = temp; // 这里可能已经是正确的 JSON 字符串

                                // 第二步：解析为字符串数组
                                List<string> stringArray = JsonConvert.DeserializeObject<List<string>>(jsonString);

                                // 第三步：解析每个内部 JSON 字符串
                                List<Result> results = new List<Result>();

                                foreach (string innerJson in stringArray)
                                {
                                    Result result = JsonConvert.DeserializeObject<Result>(innerJson);
                                    if (result != null)
                                    {
                                        isOK = result.isOK;
                                    }

                                }
                                break;
                            }
                            UtilsTools.Delay(200);

                            if (failtimes > 0 && failtimes % 100 == 0)
                            {

                                MessageBox.Show("发送激光指令未响应");

                                //客户端重连
                                driver?.Disconnect();
                                driver?.Connect();
                                UtilsTools.Delay(500);
                                driver.TcpClienSendMsg(new ParamValue("Msg", JsonConvert.SerializeObject(rangeCmd)));

                            }
                            failtimes++;
                        }
                        while (failtimes / 100 <= 2);

                        //Step2:等待激光测量完毕
                        UtilsTools.Delay(waittime * 100);


                        if (!isOK)
                        {

                            AlarmFrom alarm = new AlarmFrom(
                                        AlarmType.PointLaser_Measurement_Judge,
                                        context.StationInfo.Station,
                                        $"3D激光检测NG，请人工介入判定，如不合格或者无法调整请打不良!");
                            alarm.ShowDialog();

                            MessageBoxButtons messButton = MessageBoxButtons.YesNo;
                            var result = MessageBox.Show($"人工判定是否符合范围\n\r" +
                                $"是 -------> 确认无误，系统正常进行下一步\n\r" +
                                $"否 -------> 系统判定NG", "提示", messButton);
                            if (result == DialogResult.Yes)
                            {

                                context.Result = ProcessStatus.Pass;
                                plc.WriteDevice(
                                    context.CurrentProc.Param("ReAddr"),
                                    new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue")))
                                );
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }
                            else
                            {

                                if (context.StationInfo.SpotCheck)
                                {


                                    MessageBox.Show("点检产品无需过站");
                                    context.Log.LogInfo("点检产品无需过站：" + " SN：" + context.StationInfo.ProductSn);
                                    context.Result = ProcessStatus.Pass;
                                    plc.WriteDevice(
                                    context.CurrentProc.Param("ReAddr"),
                                    new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue"))));
                                    return new ProcessResult(context.CurrentProcIndex + 1);
                                }

                                #region MOM                      
                                if (context.StationInfo.UseNewMes)
                                {
                                    for (int i = 0; i < 3; i++)
                                    {

                                        var snpass = mom.DevicePassSnAct(
                                              new ParamValue("DeviceSn", " "),
                                              new ParamValue("WorkSn", context.StationInfo.Station),
                                              new ParamValue("ProgramName", " "),
                                              new ParamValue("ProSn", context.StationInfo.ProductSn),
                                              new ParamValue("Result", "NG"),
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
                                            var database = tools.GetDatabaseDriver();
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



                                            context.Result = ProcessStatus.Pass;
                                            return new ProcessResult(context.CurrentProcIndex + 1);
                                        }
                                    }

                                    return new ProcessResult(context.CurrentProcIndex + 1);
                                }
                                #endregion

                                #region MES
                                for (int i = 0; i < 3; i++)
                                {


                                    var snpass = mes.Sn_Pass_Staion(
                                        new ParamValue("ModelNo", context.StationInfo.Mo),
                                        new ParamValue("SerialNo", context.StationInfo.ProductSn),
                                        new ParamValue("StationSN", context.StationInfo.Station),
                                        new ParamValue("ResultStr", "NG"),
                                        new ParamValue("Ng_Code", "A8"),
                                        new ParamValue("Ng_Info", "CCD检测NG"),
                                        new ParamValue("PersonName", context.StationInfo.Worker)
                                        );

                                    if (snpass.Message.Contains("NG"))
                                    {

                                        context.Message = $"Mes SN过站失败：{snpass.Message}";
                                        context.Log.LogInfo($"Mes SN过站失败：{snpass.Message}" + " SN：" + context.StationInfo.ProductSn);

                                        var from = new CountdownFrom(5, $"{context.Message},点击确认后，会继续尝试过站{i + 1}/3次");
                                        from.ShowDialog();

                                    }
                                    else
                                    {

                                        if (snpass.Message.Contains("OK"))
                                        {

                                            //插入过站数据到数据库里                              
                                            var database = tools.GetDatabaseDriver();
                                            database.RecordProductWorkInfo(
                                                new ParamValue("ProductSN", context.StationInfo.ProductSn),
                                                new ParamValue("ProductCode", context.StationInfo.ProductCode),
                                                new ParamValue("StartTime", context.StationInfo.StartWork.ToString("yyyy-MM-dd HH:mm:ss")),
                                                new ParamValue("EndTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
                                                new ParamValue("WorkTime", (DateTime.Now - context.StationInfo.StartWork).TotalSeconds.ToString()));
                                            context.Log.LogInfo($"{context.StationInfo.ProductSn} 测试完成进行NG过站。\n\rMES 过站返回：{snpass.Message}");

                                            Task.Run(() => {
                                                UtilsTools.UpdateWorkInfoShow();
                                            });

                                            Task.Run(() => {

                                                var from = new CountdownFrom(3, $"[{context.StationInfo.ProductSn}]测试完成进行NG过站：{snpass.Message}");
                                                from.ShowDialog();
                                            });

                                            return new ProcessResult(context.CurrentProcIndex + 1);
                                        }

                                    }
                                }

                                #endregion

                            }


                        }
                        else
                        {
                            plc.WriteDevice(
                                      context.CurrentProc.Param("ReAddr"),
                                      new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue")))
                                  );
                        }
                    }

                }
                else
                {
                    var from = new CountdownFrom(5, $"读取PLC检测点位未正确响应,重新尝试中...");
                    from.ShowDialog();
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

        [ProcessHandler("DetermineInspectionMode", "校验点检模式")]
        [Param("DriverName", DataType.String, "plc")]
        [Param("Addr", DataType.String, "R1")]
        [Param("Interval", DataType.String, "12", Description = "点检周期")]
        [Param("Value", DataType.String, "11", Description ="校验合格返回值")]
        [Param("NgValue", DataType.String, "12", Description = "校验不合格返回值")]
        [Param("TipsValue", DataType.String, "13", Description = "提示点检返回值")]
        [Param("HaltValue", DataType.String, "14", Description = "强制点检返回值")]
        [Param("SpotValue", DataType.String, "15", Description = "当前点检产品返回值")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult DetermineInspectionMode(IProcedureContext context)
        {
            try
            {
                var addrstr = context.CurrentProc.Param("Addr").Value;
                var plc = Driver(context.CurrentProc.Param("DriverName")) as MitsubishiFx3uDriver;
                int interval = int.Parse(context.CurrentProc.Param("Interval")); // 保留参数兼容，实际不再用小时判断
                int value = int.Parse(context.CurrentProc.Param("Value"));        // 正常值
                int tipsValue = int.Parse(context.CurrentProc.Param("TipsValue"));// 提示点检值
                int haltValue = int.Parse(context.CurrentProc.Param("HaltValue"));// 强制点检值
                int ngValue = int.Parse(context.CurrentProc.Param("NgValue"));    // NG值
                int spotValue = int.Parse(context.CurrentProc.Param("SpotValue"));// 点检中值

                var tools = new UtilsTools();
                var database = tools.GetDatabaseDriver();
                var failProcess = context.CurrentProc.Param("ErrorProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);

                // 1. NG/Fail 处理
                if (context.Result == ProcessStatus.NG || context.Result == ProcessStatus.Fail)
                {
                    plc.WriteDevice(new ParamValue("DeviceName", addrstr), new ParamValue("DValue", ngValue));
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                // 2. 点检模式（点检机投入时）
                if (context.StationInfo.SpotCheck)
                {
                    MessageBox.Show("识别到点检模式，若本站需要装透气伐，请确认点检机透气伐已经拆除！！！");
                    MessageBox.Show("请确认点检机透气伐已经拆除！！！,否则会造成撞击！");
                    MessageBox.Show("重要的事情说三遍，请确认点检机透气伐已经拆除！");
                    plc.WriteDevice(new ParamValue("DeviceName", addrstr), new ParamValue("DValue", spotValue));
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                // 3. 查询最近一次点检记录
                var spotcheckresult = database.GetSpotCheck(
                    new ParamValue("ProductName", context.StationInfo.ProductSn.Substring(18, 9)),
                    new ParamValue("CheckName", "AOISoptCheck"),
                    new ParamValue("Days", 3));

                if (!spotcheckresult.Success)
                {
                    context.Log.LogError($"查询点检记录失败：{spotcheckresult.Message}");
                    MessageBox.Show("未找到点检记录，请执行点检");
                    plc.WriteDevice(new ParamValue("DeviceName", addrstr), new ParamValue("DValue", haltValue));
                    return new ProcessResult(failProcessIndex);
                }

                var spotchecks = JsonConvert.DeserializeObject<List<SpotCheckModle>>(spotcheckresult.Message);

                // 4. 没有点检记录 → 强制点检
                if (spotchecks == null || spotchecks.Count == 0)
                {
                    context.Log.LogInfo("无点检记录，强制点检");
                    MessageBox.Show("未找到点检记录，请执行点检");
                    plc.WriteDevice(new ParamValue("DeviceName", addrstr), new ParamValue("DValue", haltValue));
                    return new ProcessResult(failProcessIndex);
                }

                var latestSpotCheck = spotchecks.OrderByDescending(s => s.CheckTime).First();
                var now = DateTime.Now;

                // 5. 计算当前应负责的班次窗口
                var window = GetCurrentShiftWindow(now);
                DateTime windowStart = window.Item1;
                DateTime windowEnd = window.Item2;
                string windowName = window.Item3;

                context.Log.LogInfo($"最近点检时间：{latestSpotCheck.CheckTime}，当前应负责班次窗口：{windowName} [{windowStart:MM-dd HH:mm} ~ {windowEnd:MM-dd HH:mm}]");

                // 6. 判断最近点检是否发生在本班次窗口开始之后（窗口内点检或欠检后补检均算）
                bool isCheckedInCurrentShift = latestSpotCheck.CheckTime >= windowStart;

                if (isCheckedInCurrentShift)
                {
                    // 本班次已点检（含窗口内点检、欠检后补检）→ 正常
                    var nextWindowStart = GetNextShiftWindowStart(windowEnd);
                    var remainHours = (nextWindowStart - now).TotalHours;
                    context.Log.LogInfo($"本班次已点检（最近点检 {latestSpotCheck.CheckTime:MM-dd HH:mm}），距离下次点检窗口还有约 {remainHours:F1} 小时");
                    plc.WriteDevice(new ParamValue("DeviceName", addrstr), new ParamValue("DValue", value));
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                // 7. 本班次未点检
                bool isInWindow = now >= windowStart && now <= windowEnd;

                if (!isInWindow)
                {
                    // 已过窗口结束仍未点检 → 欠检，强制点检
                    context.Log.LogInfo($"本班次窗口已过（{windowName}），仍未点检，强制点检");
                    MessageBox.Show($"本班次（{windowName}）尚未点检，请立即执行点检");
                    plc.WriteDevice(new ParamValue("DeviceName", addrstr), new ParamValue("DValue", haltValue));
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                // 在窗口内但未点检
                var minutesToWindowEnd = (windowEnd - now).TotalMinutes;

                if (minutesToWindowEnd <= 5)
                {
                    context.Log.LogInfo($"本班次窗口剩余 {minutesToWindowEnd:F0} 分钟，仍未点检，提示尽快点检");
                    MessageBox.Show($"本班次（{windowName}）即将结束，请尽快投点检机,否则即将停线");
                    plc.WriteDevice(new ParamValue("DeviceName", addrstr), new ParamValue("DValue", tipsValue));
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }
                else
                {
                    context.Log.LogInfo($"本班次窗口内尚未点检，剩余 {minutesToWindowEnd:F0} 分钟");
                    plc.WriteDevice(new ParamValue("DeviceName", addrstr), new ParamValue("DValue", tipsValue));
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }
            }
            catch (Exception ex)
            {
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0)
                {
                    errorProcessIndex = context.CurrentProcIndex;
                }
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);
                return new ProcessResult(errorProcessIndex);
            }
        }

        /// <summary>
        /// 获取"当前时间应负责的班次窗口"。
        /// 早班窗口：08:30 ~ 10:30；晚班窗口：20:30 ~ 22:30
        /// 规则：
        ///   - 在窗口内 → 返回本窗口
        ///   - 早班窗口结束 ~ 晚班窗口开始（10:30~20:30）→ 返回当天早班窗口（早班欠检要补）
        ///   - 晚班窗口结束 ~ 次日 08:30（22:30~次日08:30）→ 返回当天晚班窗口（晚班欠检要补）
        ///   - 00:00~08:30 → 返回前一天晚班窗口（属于前一晚班次）
        /// </summary>
        private Tuple<DateTime, DateTime, string> GetCurrentShiftWindow(DateTime now)
        {
            var todayMorningStart = now.Date.AddHours(8).AddMinutes(30);
            var todayMorningEnd = now.Date.AddHours(10).AddMinutes(30);
            var todayNightStart = now.Date.AddHours(20).AddMinutes(30);
            var todayNightEnd = now.Date.AddHours(22).AddMinutes(30);

            // 早班窗口内
            if (now >= todayMorningStart && now <= todayMorningEnd)
                return Tuple.Create(todayMorningStart, todayMorningEnd, "早班点检");

            // 早班窗口结束后 ~ 晚班窗口开始前：仍归早班（早班欠检）
            if (now > todayMorningEnd && now < todayNightStart)
                return Tuple.Create(todayMorningStart, todayMorningEnd, "早班点检");

            // 晚班窗口内
            if (now >= todayNightStart && now <= todayNightEnd)
                return Tuple.Create(todayNightStart, todayNightEnd, "晚班点检");

            // 晚班窗口结束后（当天 22:30 之后）：归当天晚班
            if (now > todayNightEnd)
                return Tuple.Create(todayNightStart, todayNightEnd, "晚班点检");

            // 00:00 ~ 08:30：归前一天晚班
            var yesterdayNightStart = todayNightStart.AddDays(-1);
            var yesterdayNightEnd = todayNightEnd.AddDays(-1);
            return Tuple.Create(yesterdayNightStart, yesterdayNightEnd, "晚班点检");
        }

        /// <summary>
        /// 根据当前窗口结束时间，计算下一个班次窗口的开始时间（用于日志提示）
        /// </summary>
        private DateTime GetNextShiftWindowStart(DateTime currentWindowEnd)
        {
            // 早班结束 10:30 → 下一个是当天晚班 20:30
            // 晚班结束 22:30 → 下一个是次日早班 08:30
            if (currentWindowEnd.Hour < 12)
                return currentWindowEnd.Date.AddHours(20).AddMinutes(30);
            else
                return currentWindowEnd.Date.AddDays(1).AddHours(8).AddMinutes(30);
        }


        [ProcessHandler("ReadAlarmInfo", "读取报警信息")]
        [Param("DriverName", DataType.String, "plc")]
        [Param("MainAddr", DataType.String, "R1003")]
        [Param("DescAddr", DataType.String, "R1004")]
        [Param("AgainAddr", DataType.String, "M1214")]
        [Param("NGAddr", DataType.String, "M1215")]
        [Param("OKAddr", DataType.String, "M1227")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult ReadAlarmInfo(IProcedureContext context)
        {

            try
            {
                var mainAddrStr = context.CurrentProc.Param("MainAddr").Value;
                var descAddrStr = context.CurrentProc.Param("DescAddr").Value;
                var againAddrStr = context.CurrentProc.Param("AgainAddr").Value;
                var ngAddrStr = context.CurrentProc.Param("NGAddr").Value;
                var okAddrStr = context.CurrentProc.Param("OKAddr").Value;
                var plc = Driver(context.CurrentProc.Param("DriverName")) as MitsubishiFx3uDriver;

                var ret = plc.ReadDevice(new ParamValue("DeviceName", mainAddrStr));
                AlarmMessageUtils alarmUtils = new AlarmMessageUtils();
                var mes = new MesDriver();
                var mom = new MomDriver();
                var tools = new UtilsTools();
                if (ret.Success)
                {

                    int alarmCode = (int)ret.Obj;
                    // 没有报警
                    if (alarmCode == 0)
                    {
                        UtilsTools.Delay(3000);
                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }

                    string alarmMessage = alarmUtils.GetAlarmMessage(alarmCode);

                    // 1004需要读取描述地址获取具体原因
                    if (alarmCode == 1004)
                    {
                        var descRet = plc.ReadDevice(new ParamValue("DeviceName", descAddrStr));
                        if (descRet.Success)
                        {
                            int detailCode = (int)descRet.Obj;
                            string detailMessage = alarmUtils.GetDetailMessageFor1004(detailCode);
                            alarmMessage = $"{alarmMessage} - {detailMessage}";
                        }
                    }

                    context.Log.LogInfo($"获取到报警信息{alarmMessage}");
                    // 弹窗报警
                    AlarmFrom alarm = new AlarmFrom(
                        AlarmType.Visual_Inspection_NG,
                        context.StationInfo.Station,
                        alarmMessage);
                    alarm.ShowDialog();
                    MessageBoxButtons messButton = MessageBoxButtons.OKCancel;
                    DialogResult result = MessageBox.Show($"解锁后，请确认流程是否异常：\n\r" +
                        $"确认 ---> 重测或打不良\n\r" +
                        $"取消 ---> 人工判定OK", "提示", messButton);
                    if (result == DialogResult.OK)
                    {
                        DialogResult resultAgain = MessageBox.Show($"是否进行重测：\n\r" +
                      $"确认 ---> 重测\n\r" +
                      $"取消 ---> 打不良", "提示", messButton);
                        if (resultAgain != DialogResult.OK)
                        {
                            ret = plc.WriteDevice(new ParamValue("DeviceName", ngAddrStr), new ParamValue("MValue", 1));
                            context.Result = ProcessStatus.NG;
                            context.Log.LogInfo($"写入ng寄存器{ngAddrStr}：1，写入结果{ret.Success}");
                            if (context.StationInfo.SpotCheck)
                            {


                                MessageBox.Show("点检产品无需过站");
                                context.Log.LogInfo("点检产品无需过站：" + " SN：" + context.StationInfo.ProductSn);
                                context.Result = ProcessStatus.Pass;
                                plc.WriteDevice(
                                context.CurrentProc.Param("ReAddr"),
                                new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue"))));
                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }
                            #region MOM
                            if (context.StationInfo.UseNewMes)
                            {
                                for (int i = 0; i < 3; i++)
                                {

                                    var snpass = mom.DevicePassSnAct(
                                          new ParamValue("DeviceSn", " "),
                                          new ParamValue("WorkSn", context.StationInfo.Station),
                                          new ParamValue("ProgramName", " "),
                                          new ParamValue("ProSn", context.StationInfo.ProductSn),
                                          new ParamValue("Result", "NG"),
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
                                        var database = tools.GetDatabaseDriver();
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

   

                                        context.Result = ProcessStatus.Pass;
                                        return new ProcessResult(context.CurrentProcIndex + 1);
                                    }
                                }

                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }
                            #endregion

                            #region MES
                            for (int i = 0; i < 3; i++)
                            {
                             
                             
                                var snpass = mes.Sn_Pass_Staion(
                                    new ParamValue("ModelNo", context.StationInfo.Mo),
                                    new ParamValue("SerialNo", context.StationInfo.ProductSn),
                                    new ParamValue("StationSN", context.StationInfo.Station),
                                    new ParamValue("ResultStr", "NG"),
                                    new ParamValue("Ng_Code", "A8"),
                                    new ParamValue("Ng_Info", "CCD检测NG"),
                                    new ParamValue("PersonName", context.StationInfo.Worker)
                                    );

                                if (snpass.Message.Contains("NG"))
                                {

                                    context.Message = $"Mes SN过站失败：{snpass.Message}";
                                    context.Log.LogInfo($"Mes SN过站失败：{snpass.Message}" + " SN：" + context.StationInfo.ProductSn);

                                    var from = new CountdownFrom(5, $"{context.Message},点击确认后，会继续尝试过站{i + 1}/3次");
                                    from.ShowDialog();

                                }
                                else
                                {

                                    if (snpass.Message.Contains("OK"))
                                    {

                                        //插入过站数据到数据库里                              
                                        var database = tools.GetDatabaseDriver();
                                        database.RecordProductWorkInfo(
                                            new ParamValue("ProductSN", context.StationInfo.ProductSn),
                                            new ParamValue("ProductCode", context.StationInfo.ProductCode),
                                            new ParamValue("StartTime", context.StationInfo.StartWork.ToString("yyyy-MM-dd HH:mm:ss")),
                                            new ParamValue("EndTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
                                            new ParamValue("WorkTime", (DateTime.Now - context.StationInfo.StartWork).TotalSeconds.ToString()));
                                        context.Log.LogInfo($"{context.StationInfo.ProductSn} 测试完成进行NG过站。\n\rMES 过站返回：{snpass.Message}");

                                        Task.Run(() => {
                                            UtilsTools.UpdateWorkInfoShow();
                                        });

                                        Task.Run(() => {

                                            var from = new CountdownFrom(3, $"[{context.StationInfo.ProductSn}]测试完成进行NG过站：{snpass.Message}");
                                            from.ShowDialog();
                                        });

                                        return new ProcessResult(context.CurrentProcIndex + 1);
                                    }

                                }
                            }

                            #endregion
                        }
                        else
                        {
                            ret = plc.WriteDevice(new ParamValue("DeviceName", againAddrStr), new ParamValue("MValue", 1));
                            context.Log.LogInfo($"写入重测寄存器{againAddrStr}：1，写入结果{ret.Success}");
                        }

                           
                    }
                    else
                    {

                        ret = plc.WriteDevice(new ParamValue("DeviceName", okAddrStr), new ParamValue("MValue", 1));
                        context.Log.LogInfo($"写入ok寄存器{okAddrStr}：1，写入结果{ret.Success}");
                    }

                    UtilsTools.Delay(3000);
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                UtilsTools.Delay(3000);
                return new ProcessResult(context.CurrentProcIndex);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0)
                {

                    errorProcessIndex = context.CurrentProcIndex;
                }
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("LableInfoCheck", "上传标签信息")]
        [Param("DriverName", DataType.String, "plc", Description = "The name of mes driver")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "The name of mes driver")]
        [Param("Addr", DataType.String, "R0", Description = "The name of mes driver")]
        [Param("Value", DataType.String, "301", Description = "The name of mes driver")]
        [Param("ReAddr", DataType.String, "R1", Description = "The name of mes driver")]
        [Param("OKValue", DataType.String, "3011", Description = "The name of mes driver")]
        [Param("NGValue", DataType.String, "3012", Description = "The name of mes driver")]
        [Param("VisionCmd", DataType.String, "P1T1", Description = "The name of mes driver")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult LableInfoCheck(IProcedureContext context)
        {
            try
            {
                var mes = new MesDriver();
                //Step1:读取任务号
                var addrstr = context.CurrentProc.Param("Addr").Value;
                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                var plc = Driver(context.CurrentProc.Param("DriverName")) as MitsubishiFx3uDriver;
                var guidemsgs = context.CurrentProc.Param("VisionCmd").Value;

                var ret = plc.ReadDevice(new ParamValue("DeviceName", addrstr));
                if (ret.Success)
                {

                    if ((int)ret.Obj == int.Parse(context.CurrentProc.Param("Value")))
                    {

                        if (context.StationInfo.SpotCheck)
                        {
                            plc.WriteDevice(
                                context.CurrentProc.Param("ReAddr"),
                                new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue")))
                            );
                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }
                        //清理
                        driver.TcpClientCleMsg();

                        //Step2: 发送视觉检测
                        var Msg = new ParamValue("Msg", guidemsgs);
                        var res = driver.TcpClienSendMsg(Msg);
                        if (!ret.Success)
                        {

                            MessageBox.Show($"标签信息检测发送失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                            context.Result = ProcessStatus.NoFound;

                            return new ProcessResult(context.CurrentProcIndex);
                        }

                        UtilsTools.Delay(1000);

                        //Step3：处理标签信息检测
                        var tempmsg = driver.TcpClientGetMsg();
                        if (tempmsg.Success)
                        {
                            var msgs = tempmsg.Message;
                            if (msgs.Contains("NG"))
                            {
                                MessageBox.Show("视觉标签信息检测异常，请联系设备技术员调试视觉");
                                return new ProcessResult(context.CurrentProcIndex);
                            }
                            // 清洗数据：去掉 [ ] " 
                            string cleanMsgs = msgs
                                .Replace("[", "")
                                .Replace("]", "")
                                .Replace("\"", "")
                                .Trim();
                            //测试
                            TestAOIDataModle modle = new TestAOIDataModle(
                                "默认标签",
                                context.StationInfo.ProductSn,
                               cleanMsgs.Split(';')
                                );
                            var labledata = new ParamValue("data", JsonConvert.SerializeObject(modle));
                            var result = mes.Test_Upload_Lable2(labledata);

                            context.Log.LogInfo($"上传数据{JsonConvert.SerializeObject(modle)}\n\r" +
                                $"返回结果{JsonConvert.SerializeObject(result.Message)}");

                            if (!result.Success)
                            {

                                MessageBox.Show($"上传标签数据异常，{result.Message}");

                                return new ProcessResult(context.CurrentProcIndex);
                            }
                            plc.WriteDevice(
                                      context.CurrentProc.Param("ReAddr"),
                                      new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue")))
                                  );
                            driver.TcpClientCleMsg();

                            return new ProcessResult(context.CurrentProcIndex + 1);
                       
                        }
                        else
                        {
                            var from = new CountdownFrom(3, $"标签信息检测未正确响应,重新尝试中...");
                            from.ShowDialog();

                            return new ProcessResult(context.CurrentProcIndex);
                        }

                    }

                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                MessageBox.Show($"{ex.StackTrace};{ex.Message}");
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("GetLableInfo", "获取标签信息，不上传")]
        [Param("DriverName", DataType.String, "plc", Description = "The name of mes driver")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "The name of mes driver")]
        [Param("Addr", DataType.String, "R0", Description = "The name of mes driver")]
        [Param("Value", DataType.String, "301", Description = "The name of mes driver")]
        [Param("ReAddr", DataType.String, "R1", Description = "The name of mes driver")]
        [Param("OKValue", DataType.String, "3011", Description = "The name of mes driver")]
        [Param("NGValue", DataType.String, "3012", Description = "The name of mes driver")]
        [Param("VisionCmd", DataType.String, "P1T1", Description = "The name of mes driver")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult GetLableInfo(IProcedureContext context)
        {
            try
            {
                var mes = new MesDriver();
                //Step1:读取任务号
                var addrstr = context.CurrentProc.Param("Addr").Value;
                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                var plc = Driver(context.CurrentProc.Param("DriverName")) as MitsubishiFx3uDriver;
                var guidemsgs = context.CurrentProc.Param("VisionCmd").Value;

                var ret = plc.ReadDevice(new ParamValue("DeviceName", addrstr));
                if (ret.Success)
                {

                    if ((int)ret.Obj == int.Parse(context.CurrentProc.Param("Value")))
                    {

                        if (context.StationInfo.SpotCheck)
                        {
                            plc.WriteDevice(
                                context.CurrentProc.Param("ReAddr"),
                                new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue")))
                            );
                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }
                        //清理
                        driver.TcpClientCleMsg();

                        //Step2: 发送视觉检测
                        var Msg = new ParamValue("Msg", guidemsgs);
                        var res = driver.TcpClienSendMsg(Msg);
                        if (!ret.Success)
                        {

                            MessageBox.Show($"标签信息检测发送失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                            context.Result = ProcessStatus.NoFound;

                            return new ProcessResult(context.CurrentProcIndex);
                        }

                        UtilsTools.Delay(1000);

                        //Step3：处理标签信息检测
                        var tempmsg = driver.TcpClientGetMsg();
                        if (tempmsg.Success)
                        {
                            var msgs = tempmsg.Message;
                            if (msgs.Contains("NG"))
                            {
                                MessageBox.Show("视觉标签信息检测异常，请联系设备技术员调试视觉");
                                return new ProcessResult(context.CurrentProcIndex);
                            }
                            // 清洗数据：去掉 [ ] " 
                            string cleanMsgs = msgs
                                .Replace("[", "")
                                .Replace("]", "")
                                .Replace("\"", "")
                                .Trim();

                            context.StationInfo.IP = cleanMsgs;
                            context.Log.LogInfo($"获取到的标签信息：{cleanMsgs}");
                            plc.WriteDevice(
                                      context.CurrentProc.Param("ReAddr"),
                                      new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue")))
                                  );
                            driver.TcpClientCleMsg();

                            return new ProcessResult(context.CurrentProcIndex + 1);

                        }
                        else
                        {
                            var from = new CountdownFrom(3, $"标签信息检测未正确响应,重新尝试中...");
                            from.ShowDialog();

                            return new ProcessResult(context.CurrentProcIndex);
                        }

                    }

                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                MessageBox.Show($"{ex.StackTrace};{ex.Message}");
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }


        [ProcessHandler("VisionCheckAboveOutCode", "检测壳体上面标签场外码")]
        [Param("DriverName", DataType.String, "plc", Description = "The name of mes driver")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "The name of mes driver")]
        [Param("Addr", DataType.String, "R0", Description = "The name of mes driver")]
        [Param("Value", DataType.String, "301", Description = "The name of mes driver")]
        [Param("ReAddr", DataType.String, "R1", Description = "The name of mes driver")]
        [Param("OKValue", DataType.String, "3011", Description = "The name of mes driver")]
        [Param("NGValue", DataType.String, "3012", Description = "The name of mes driver")]
        [Param("VisionCmd", DataType.String, "P1T1", Description = "The name of mes driver")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult VisionCheckAboveOutCode(IProcedureContext context)
        {
            try
            {
                var mes = new MesDriver();
                var mom = new MomDriver();
                var tools = new UtilsTools();
                //Step1:读取任务号
                var addrstr = context.CurrentProc.Param("Addr").Value;
                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                var plc = Driver(context.CurrentProc.Param("DriverName")) as MitsubishiFx3uDriver;
                var guidemsgs = context.CurrentProc.Param("VisionCmd").Value;

                var ret = plc.ReadDevice(new ParamValue("DeviceName", addrstr));
                if (ret.Success)
                {

                    if ((int)ret.Obj == int.Parse(context.CurrentProc.Param("Value")))
                    {
                        //清理
                        driver.TcpClientCleMsg();
                        //Step2: 发送视觉检测
                        var Msg = new ParamValue("Msg", guidemsgs);
                        var res = driver.TcpClienSendMsg(Msg);
                        if (!ret.Success)
                        {
                            MessageBox.Show($"引导视觉命令发送失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                            context.Result = ProcessStatus.NoFound;

                            return new ProcessResult(context.CurrentProcIndex);
                        }

                        UtilsTools.Delay(1000);

                        //Step3：处理视觉检测
                        var tempmsg = driver.TcpClientGetMsg();
                        if (tempmsg.Success)
                        {
                            var msgs = JsonConvert.DeserializeObject<List<string>>(tempmsg.Message);
                            for (int j = 0; j < msgs.Count; j++)
                            {
                                if (msgs[j].Contains("OK"))
                                {
                                    var msg = msgs[j].Split(';');
                                    if (msg.Length == 1)
                                    {
                                        plc.WriteDevice(
                                         context.CurrentProc.Param("ReAddr"),
                                         new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue"))));

                                        return new ProcessResult(context.CurrentProcIndex + 1);
                                    }


                                }

                                if (msgs[j].Contains("NG"))
                                {
                                    var msg = msgs[j].Split(';');
                                    if (msg.Length == 1)
                                    {
                                        plc.WriteDevice(
                                           context.CurrentProc.Param("ReAddr"),
                                           new ParamValue("DValue", int.Parse(context.CurrentProc.Param("NGValue")))
                                       );
                                        return new ProcessResult(context.CurrentProcIndex + 1);
                                    }
                                }

                                string lableOutSn = msgs[j].Split(';')[1];
                                if (context.StationInfo.UseNewMes)
                                {
                                    var bindInfo = mom.GetProOutBindInfo(
                                           new ParamValue("DataAuth", "1001"),
                                           new ParamValue("ProSn", context.StationInfo.ProductSn),
                                           new ParamValue("OutSn", " ")); // 如果只查产品SN，出厂条码传空

                                    // 解析绑定记录结果
                                    var bindResponse = JsonConvert.DeserializeObject<MomResponsecs<ProOutBindData>>(bindInfo.Message);
                                    if (bindResponse == null
                                        || !bindResponse.IsSuccess)
                                    {
                                        context.Message = $"Mes 出厂条码查询失败：{bindResponse.Msg}";
                                        MessageBox.Show(context.Message);
                                        var from = new AlarmFrom(AlarmType.Visual_Inspection_NG, context.StationInfo.Station,
                                                            context.Message);
                                        from.ShowDialog();
                                        MessageBoxButtons messButton = MessageBoxButtons.OKCancel;
                                        DialogResult result = MessageBox.Show($"  context.Message\r\n" +
                                            $"确认 ---> 判定OK\r\n" +
                                            $"取消 --->打不良 ", $"提示", messButton);
                                        if (result != DialogResult.OK)
                                        {
                                            if (context.StationInfo.SpotCheck)
                                            {

                                                MessageBox.Show("点检产品无需过站");
                                                context.Log.LogInfo("点检产品无需过站：" + " SN：" + context.StationInfo.ProductSn);
                                                context.Result = ProcessStatus.Pass;
                                                plc.WriteDevice(
                                                context.CurrentProc.Param("ReAddr"),
                                                new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue"))));
                                                return new ProcessResult(context.CurrentProcIndex + 1);
                                            }

                                            #region MOM
                                            if (context.StationInfo.UseNewMes)
                                            {
                                                for (int i = 0; i < 3; i++)
                                                {

                                                    var snpass = mom.DevicePassSnAct(
                                                          new ParamValue("DeviceSn", " "),
                                                          new ParamValue("WorkSn", context.StationInfo.Station),
                                                          new ParamValue("ProgramName", " "),
                                                          new ParamValue("ProSn", context.StationInfo.ProductSn),
                                                          new ParamValue("Result", "NG"),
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
                                                        var database = tools.GetDatabaseDriver();
                                                        database.RecordProductWorkInfo(
                                                            new ParamValue("ProductSN", context.StationInfo.ProductSn),
                                                            new ParamValue("ProductCode", context.StationInfo.ProductSn.Substring(9, 18)),
                                                            new ParamValue("StartTime", context.StationInfo.StartWork.ToString("yyyy-MM-dd HH:mm:ss")),
                                                            new ParamValue("EndTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
                                                            new ParamValue("WorkTime", (DateTime.Now - context.StationInfo.StartWork).TotalSeconds.ToString()));

                                                        Task.Run(() =>
                                                        {
                                                            UtilsTools.UpdateWorkInfoShow();
                                                        });

                                                        Task.Run(() =>
                                                        {

                                                            var from1 = new CountdownFrom(3, $"[{context.StationInfo.ProductSn}]测试完成进行{result}过站：{snpass.Message}");
                                                            from1.ShowDialog();
                                                        });



                                                        context.Result = ProcessStatus.Pass;
                                                        plc.WriteDevice(
                                                                context.CurrentProc.Param("ReAddr"),
                                                                new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue")))
                                                    );
                                                        return new ProcessResult(context.CurrentProcIndex + 1);
                                                    }
                                                }

                                                return new ProcessResult(context.CurrentProcIndex + 1);
                                            }
                                            #endregion

                                            #region MES
                                            for (int i = 0; i < 3; i++)
                                            {


                                                var snpass = mes.Sn_Pass_Staion(
                                                    new ParamValue("ModelNo", context.StationInfo.Mo),
                                                    new ParamValue("SerialNo", context.StationInfo.ProductSn),
                                                    new ParamValue("StationSN", context.StationInfo.Station),
                                                    new ParamValue("ResultStr", "NG"),
                                                    new ParamValue("Ng_Code", "A8"),
                                                    new ParamValue("Ng_Info", "CCD检测NG"),
                                                    new ParamValue("PersonName", context.StationInfo.Worker)
                                                    );

                                                if (snpass.Message.Contains("NG"))
                                                {

                                                    context.Message = $"Mes SN过站失败：{snpass.Message}";
                                                    context.Log.LogInfo($"Mes SN过站失败：{snpass.Message}" + " SN：" + context.StationInfo.ProductSn);

                                                    var from1 = new CountdownFrom(5, $"{context.Message},点击确认后，会继续尝试过站{i + 1}/3次");
                                                    from1.ShowDialog();

                                                }
                                                else
                                                {

                                                    if (snpass.Message.Contains("OK"))
                                                    {

                                                        context.Log.LogInfo($"{context.StationInfo.ProductSn} 测试完成进行NG过站。\n\rMES 过站返回：{snpass.Message}");

                                                        Task.Run(() =>
                                                        {
                                                            UtilsTools.UpdateWorkInfoShow();
                                                        });

                                                        Task.Run(() =>
                                                        {

                                                            var from1 = new CountdownFrom(3, $"[{context.StationInfo.ProductSn}]测试完成进行NG过站：{snpass.Message}");
                                                            from1.ShowDialog();
                                                        });
                                                        plc.WriteDevice(
                                                                context.CurrentProc.Param("ReAddr"),
                                                                new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue")))
                                                    );
                                                        return new ProcessResult(context.CurrentProcIndex + 1);
                                                    }

                                                }
                                            }

                                            #endregion
                                        }
                                        else
                                        {
                                            plc.WriteDevice(
                                                                context.CurrentProc.Param("ReAddr"),
                                                                new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue")))
                                                    );
                                            return new ProcessResult(context.CurrentProcIndex + 1);
                                        }

                                    }

                                    if (bindResponse.IsSuccess && bindResponse.Data != null)
                                    {

                                        var snList = bindResponse.Data.SnList.OrderByDescending(a => a.BingTime).ToList();

                                        if (snList != null && snList.Count > 0)
                                        {
                                            // 获取第一个绑定项
                                            var firstItem = snList[0];
                                            string realseSn = firstItem.OutSn;
                                            if (!(realseSn == lableOutSn))
                                            {
                                                var from = new AlarmFrom(AlarmType.Visual_Inspection_NG, context.StationInfo.Station,
                                                              $"现载板厂内码：{context.StationInfo.ProductSn}；\r\n现载板厂内码绑定的厂外码：{realseSn}；\r\n" +
                                                              $"壳体上面标签厂外码：{lableOutSn}\r\n");
                                                from.ShowDialog();
                                                MessageBoxButtons messButton = MessageBoxButtons.OKCancel;
                                                DialogResult result = MessageBox.Show($"壳体上面标签的厂外码->现载板产品绑定的厂外码不匹配\r\n" +
                                                    $"厂内码：{context.StationInfo.ProductSn}；\r\n现载板产品厂内码绑定的厂外码：{realseSn}；\r\n" +
                                                    $"壳体上面标签厂外码：{lableOutSn}\r\n" +
                                                    $"确认 ---> 判定OK\r\n" +
                                                    $"取消 --->打不良 ", $"提示", messButton);
                                                if (result != DialogResult.OK)
                                                {
                                                    if (context.StationInfo.SpotCheck)
                                                    {


                                                        MessageBox.Show("点检产品无需过站");
                                                        context.Log.LogInfo("点检产品无需过站：" + " SN：" + context.StationInfo.ProductSn);
                                                        context.Result = ProcessStatus.Pass;
                                                        plc.WriteDevice(
                                                        context.CurrentProc.Param("ReAddr"),
                                                        new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue"))));
                                                        return new ProcessResult(context.CurrentProcIndex + 1);
                                                    }

                                                    #region MOM
                                                    if (context.StationInfo.UseNewMes)
                                                    {
                                                        for (int i = 0; i < 3; i++)
                                                        {

                                                            var snpass = mom.DevicePassSnAct(
                                                                  new ParamValue("DeviceSn", " "),
                                                                  new ParamValue("WorkSn", context.StationInfo.Station),
                                                                  new ParamValue("ProgramName", " "),
                                                                  new ParamValue("ProSn", context.StationInfo.ProductSn),
                                                                  new ParamValue("Result", "NG"),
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
                                                                var database = tools.GetDatabaseDriver();
                                                                database.RecordProductWorkInfo(
                                                                    new ParamValue("ProductSN", context.StationInfo.ProductSn),
                                                                    new ParamValue("ProductCode", context.StationInfo.ProductSn.Substring(9, 18)),
                                                                    new ParamValue("StartTime", context.StationInfo.StartWork.ToString("yyyy-MM-dd HH:mm:ss")),
                                                                    new ParamValue("EndTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
                                                                    new ParamValue("WorkTime", (DateTime.Now - context.StationInfo.StartWork).TotalSeconds.ToString()));

                                                                Task.Run(() =>
                                                                {
                                                                    UtilsTools.UpdateWorkInfoShow();
                                                                });

                                                                Task.Run(() =>
                                                                {

                                                                    var from1 = new CountdownFrom(3, $"[{context.StationInfo.ProductSn}]测试完成进行{result}过站：{snpass.Message}");
                                                                    from1.ShowDialog();
                                                                });



                                                                context.Result = ProcessStatus.Pass;
                                                                plc.WriteDevice(
                                                                        context.CurrentProc.Param("ReAddr"),
                                                                        new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue")))
                                                            );
                                                                return new ProcessResult(context.CurrentProcIndex + 1);
                                                            }
                                                        }

                                                        return new ProcessResult(context.CurrentProcIndex + 1);
                                                    }
                                                    #endregion

                                                    #region MES
                                                    for (int i = 0; i < 3; i++)
                                                    {


                                                        var snpass = mes.Sn_Pass_Staion(
                                                            new ParamValue("ModelNo", context.StationInfo.Mo),
                                                            new ParamValue("SerialNo", context.StationInfo.ProductSn),
                                                            new ParamValue("StationSN", context.StationInfo.Station),
                                                            new ParamValue("ResultStr", "NG"),
                                                            new ParamValue("Ng_Code", "A8"),
                                                            new ParamValue("Ng_Info", "CCD检测NG"),
                                                            new ParamValue("PersonName", context.StationInfo.Worker)
                                                            );

                                                        if (snpass.Message.Contains("NG"))
                                                        {

                                                            context.Message = $"Mes SN过站失败：{snpass.Message}";
                                                            context.Log.LogInfo($"Mes SN过站失败：{snpass.Message}" + " SN：" + context.StationInfo.ProductSn);

                                                            var from1 = new CountdownFrom(5, $"{context.Message},点击确认后，会继续尝试过站{i + 1}/3次");
                                                            from1.ShowDialog();

                                                        }
                                                        else
                                                        {

                                                            if (snpass.Message.Contains("OK"))
                                                            {

                                                                context.Log.LogInfo($"{context.StationInfo.ProductSn} 测试完成进行NG过站。\n\rMES 过站返回：{snpass.Message}");

                                                                Task.Run(() =>
                                                                {
                                                                    UtilsTools.UpdateWorkInfoShow();
                                                                });

                                                                Task.Run(() =>
                                                                {

                                                                    var from1 = new CountdownFrom(3, $"[{context.StationInfo.ProductSn}]测试完成进行NG过站：{snpass.Message}");
                                                                    from1.ShowDialog();
                                                                });
                                                                plc.WriteDevice(
                                                                        context.CurrentProc.Param("ReAddr"),
                                                                        new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue")))
                                                            );
                                                                return new ProcessResult(context.CurrentProcIndex + 1);
                                                            }

                                                        }
                                                    }

                                                    #endregion
                                                }
                                                else
                                                {
                                                    plc.WriteDevice(
                                                                        context.CurrentProc.Param("ReAddr"),
                                                                        new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue")))
                                                            );
                                                    return new ProcessResult(context.CurrentProcIndex + 1);
                                                }
                                            }
                                            else
                                            {
                                                Task.Run(() =>
                                                {

                                                    var from = new CountdownFrom(3, $"壳体上面标签的厂外码\r\n现载板产品绑定的厂外码\r\n匹配通过");
                                                    from.ShowDialog();
                                                });

                                                plc.WriteDevice(
                                                   context.CurrentProc.Param("ReAddr"),
                                                   new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue")))
                                               );

                                                return new ProcessResult(context.CurrentProcIndex + 1);
                                            }

                                        }



                                    }
                                }
                                else
                                {
                                    var mesOutSn = mes.EVT_GET_REALSE_SN(new ParamValue("SerialNo", context.StationInfo.ProductSn));
                                    context.Log.LogInfo($"厂内码：{context.StationInfo.ProductSn}；mes：{mesOutSn.Message};壳体标签厂外码码：{ msgs[j]}");
                                    if (mesOutSn.Success)
                                    {
                                        string mesSn = mesOutSn.Message.Substring(3, mesOutSn.Message.Length - 3);

                                        if (!(mesSn == lableOutSn))
                                        {
                                            var from = new AlarmFrom(AlarmType.Visual_Inspection_NG, context.StationInfo.Station,
                                                $"厂内码：{context.StationInfo.ProductSn}；厂内码绑定的厂外码：{mesSn};" +
                                                $"壳体标签厂外码：{lableOutSn}");
                                            from.ShowDialog();
                                            MessageBox.Show($"壳体上面标签场外码和产品绑定场外码不匹配");
                                        }
                                    }
                                    else
                                    {
                                        MessageBox.Show("未能通过MES，根据场内码获取厂外码");
                                    }

                                    plc.WriteDevice(
                                        context.CurrentProc.Param("ReAddr"),
                                        new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue")))
                                    );

                                    return new ProcessResult(context.CurrentProcIndex + 1);
                                }
                            }

                            //清理
                            driver.TcpClientCleMsg();
                        }
                        else
                        {
                            var from = new CountdownFrom(3, $"视觉引导未正确响应,重新尝试中...");
                            from.ShowDialog();

                            return new ProcessResult(context.CurrentProcIndex);
                        }


                    }
              }

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                MessageBox.Show($"{ex.StackTrace};{ex.Message}");
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }


        [ProcessHandler("VisionCheckShellCode", "检测侧边壳体码")]
        [Param("DriverName", DataType.String, "plc", Description = "The name of mes driver")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "The name of mes driver")]
        [Param("Addr", DataType.String, "R0", Description = "The name of mes driver")]
        [Param("Value", DataType.String, "301", Description = "The name of mes driver")]
        [Param("ReAddr", DataType.String, "R1", Description = "The name of mes driver")]
        [Param("OKValue", DataType.String, "3011", Description = "The name of mes driver")]
        [Param("NGValue", DataType.String, "3012", Description = "The name of mes driver")]
        [Param("VisionCmd", DataType.String, "P1T1", Description = "The name of mes driver")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult VisionCheckShellCode(IProcedureContext context)
        {
            try
            {
                var mes = new MesDriver();
                var mom = new MomDriver();
                //Step1:读取任务号
                var addrstr = context.CurrentProc.Param("Addr").Value;
                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                var plc = Driver(context.CurrentProc.Param("DriverName")) as MitsubishiFx3uDriver;
                var guidemsgs = context.CurrentProc.Param("VisionCmd").Value;
                var ret = plc.ReadDevice(new ParamValue("DeviceName", addrstr));
                var tools = new UtilsTools();
                if (ret.Success)
                {

                    if ((int)ret.Obj == int.Parse(context.CurrentProc.Param("Value")))
                    {

                        //清理
                        driver.TcpClientCleMsg();

                        //Step2: 发送视觉检测
                        var Msg = new ParamValue("Msg", guidemsgs);
                        var res = driver.TcpClienSendMsg(Msg);
                        if (!ret.Success)
                        {

                            MessageBox.Show($"引导视觉命令发送失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                            context.Result = ProcessStatus.NoFound;

                            return new ProcessResult(context.CurrentProcIndex);
                        }

                        UtilsTools.Delay(1000);

                        //Step3：获取壳体码
                        var tempmsg = driver.TcpClientGetMsg();
                        if (tempmsg.Success)
                        {

                            var msgs = JsonConvert.DeserializeObject<List<string>>(tempmsg.Message);
                            for (int j = 0; j < msgs.Count; j++)
                            {

                                if (msgs[j].Contains("OK"))
                                {
                                    var msgArray = msgs[j].Split(';');
                                    if (msgArray.Length == 1)
                                    {
                                        plc.WriteDevice(
                                         context.CurrentProc.Param("ReAddr"),
                                         new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue"))));

                                        return new ProcessResult(context.CurrentProcIndex + 1);
                                    }

                                    if (context.StationInfo.UseNewMes)
                                    {
                                        // ★ 新增：登录重试 5 次
                                        string token = null;
                                        string lastLoginError = null;
                                        for (int p = 0; p < 5; p++)
                                        {
                                            try
                                            {
                                                var retMom = mom.LoginVerification(
                                                    new ParamValue("MES_USER", "EVT001"),
                                                    new ParamValue("PassWord", "Aa#edc4rfv5tgb"));
                                                var resMom = JsonConvert.DeserializeObject<MomResponsecs<LoginItem>>(retMom.Message);

                                                if (resMom != null && resMom.IsSuccess
                                                    && resMom.Data != null
                                                    && !string.IsNullOrEmpty(resMom.Data.AccessToken))
                                                {
                                                    token = resMom.Data.AccessToken;
                                                    context.Log.LogInfo($"[MES登录] 第{p + 1}次登录成功");
                                                    break;
                                                }
                                                lastLoginError = resMom?.Msg ?? "返回为空";
                                                context.Log.LogInfo($"[MES登录] 第{p + 1}/5次失败：{lastLoginError}");
                                            }
                                            catch (Exception ex)
                                            {
                                                lastLoginError = ex.Message;
                                                context.Log.LogInfo($"[MES登录] 第{p + 1}/5次异常：{ex.Message}");
                                            }
                                            if (p < 4)
                                            {
                                                Thread.Sleep(1000);
                                                continue;
                                            }

                                        }
                                            if (string.IsNullOrEmpty(token))
                                            {
                                                plc.WriteDevice(context.CurrentProc.Param("ReAddr"),
                                                new ParamValue("DValue", int.Parse(context.CurrentProc.Param("NGValue"))));                                        
                                                MessageBox.Show($"自动登录获取token失败(已重试5次): {lastLoginError}\r\n注意:本次产品无法校验壳体码");
                                                context.Log.LogInfo($"自动登录获取token失败(已重试5次): {lastLoginError}");
                                                return new ProcessResult(context.CurrentProcIndex + 1);
                                            }
    
                                                var componentResult = mom.QueryProductComponentInfo(
                                                    new ParamValue("KEYP_SN", msgArray[1]),
                                                    new ParamValue("LIMIT", "20"),
                                                    new ParamValue("PAGE", "1"),
                                                    new ParamValue("IS_VALID", "Y"),
                                                    new ParamValue("Token", token));
                                                var componentResponse = JsonConvert.DeserializeObject<MomResponsecs<MomComponentData>>(componentResult.Message);
                                                if (componentResponse.IsSuccess
                                                    && componentResponse.Data.items.Count != 0)
                                                {

                                                    // 获取第一个匹配的组件信息
                                                    var componentItem = componentResponse.Data.items.OrderByDescending(a => a.createTime).ToList()[0];

                                                    // 提取 proSn 数组中的第一个值
                                                    if (componentItem.proSn != null && componentItem.proSn.Count > 0)
                                                    {
                                                        var bindInfo = mom.GetProOutBindInfo(
                                                            new ParamValue("DataAuth", "1001"),
                                                            new ParamValue("ProSn", context.StationInfo.ProductSn),
                                                            new ParamValue("OutSn", " ")); // 如果只查产品SN，出厂条码传空

                                                        // 解析绑定记录结果
                                                        var bindResponse = JsonConvert.DeserializeObject<MomResponsecs<ProOutBindData>>(bindInfo.Message);
                                                        if (bindResponse == null
                                                            || !bindResponse.IsSuccess)
                                                        {
                                                           
                                                            plc.WriteDevice(context.CurrentProc.Param("ReAddr"),
                                                            new ParamValue("DValue", int.Parse(context.CurrentProc.Param("NGValue"))));
                                                            context.Message = $"Mes 绑定记录查询失败：{bindResponse.Msg}";
                                                            MessageBox.Show(context.Message);
                                                            return new ProcessResult(context.CurrentProcIndex + 1);
                                                }

                                                        if (bindResponse.IsSuccess && bindResponse.Data != null)
                                                        {

                                                            var snList = bindResponse.Data.SnList.OrderByDescending(a => a.BingTime).ToList();

                                                            if (snList != null && snList.Count > 0)
                                                            {
                                                                // 获取第一个绑定项
                                                                var firstItem = snList[0];
                                                                string realseSn = firstItem.OutSn;
                                                                if (!(context.StationInfo.ProductSn == componentItem.proSn[0]))
                                                                {
                                                                    var from = new AlarmFrom(AlarmType.Visual_Inspection_NG, context.StationInfo.Station,
                                                                        $"现载板产品厂内码：{context.StationInfo.ProductSn}；\r\n现载板产品厂内码绑定的厂外码：{realseSn}；\r\n" +
                                                                        $"壳体码绑定的厂内码：{componentItem.proSn[0]}\r\n");
                                                                    from.ShowDialog();
                                                                    MessageBoxButtons messButton = MessageBoxButtons.OKCancel;
                                                                    DialogResult result = MessageBox.Show($"壳体码绑定的厂内码->现载板产品绑定的厂内码不匹配\r\n" +
                                                                        $"现载板产品厂内码：{context.StationInfo.ProductSn}\r\n；现载板产品厂内码绑定的厂外码：{realseSn}；\r\n" +
                                                                        $"壳体码绑定的厂内码：{componentItem.proSn[0]}\r\n" +
                                                                        $"确认 ---> 判定OK\r\n" +
                                                                        $"取消 --->打不良 ", $"提示", messButton);
                                                                    if (result != DialogResult.OK)
                                                                    {
                                                                        if (context.StationInfo.SpotCheck)
                                                                        {

                                                                            MessageBox.Show("点检产品无需过站");
                                                                            context.Log.LogInfo("点检产品无需过站：" + " SN：" + context.StationInfo.ProductSn);
                                                                            context.Result = ProcessStatus.Pass;
                                                                            plc.WriteDevice(
                                                                            context.CurrentProc.Param("ReAddr"),
                                                                            new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue"))));
                                                                            return new ProcessResult(context.CurrentProcIndex + 1);
                                                                        }

                                                                        #region MOM
                                                                        if (context.StationInfo.UseNewMes)
                                                                        {
                                                                            for (int i = 0; i < 3; i++)
                                                                            {

                                                                                var snpass = mom.DevicePassSnAct(
                                                                                      new ParamValue("DeviceSn", " "),
                                                                                      new ParamValue("WorkSn", context.StationInfo.Station),
                                                                                      new ParamValue("ProgramName", " "),
                                                                                      new ParamValue("ProSn", context.StationInfo.ProductSn),
                                                                                      new ParamValue("Result", "NG"),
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
                                                                                    var database = tools.GetDatabaseDriver();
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

                                                                                        var from1 = new CountdownFrom(3, $"[{context.StationInfo.ProductSn}]测试完成进行{result}过站：{snpass.Message}");
                                                                                        from1.ShowDialog();
                                                                                    });



                                                                                    context.Result = ProcessStatus.Pass;
                                                                                    plc.WriteDevice(
                                                                                   context.CurrentProc.Param("ReAddr"),
                                                                                   new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue")))
                                       );
                                                                                    return new ProcessResult(context.CurrentProcIndex + 1);
                                                                                }
                                                                            }

                                                                            return new ProcessResult(context.CurrentProcIndex + 1);
                                                                        }
                                                                        #endregion

                                                                        #region MES
                                                                        for (int i = 0; i < 3; i++)
                                                                        {


                                                                            var snpass = mes.Sn_Pass_Staion(
                                                                                new ParamValue("ModelNo", context.StationInfo.Mo),
                                                                                new ParamValue("SerialNo", context.StationInfo.ProductSn),
                                                                                new ParamValue("StationSN", context.StationInfo.Station),
                                                                                new ParamValue("ResultStr", "NG"),
                                                                                new ParamValue("Ng_Code", "A8"),
                                                                                new ParamValue("Ng_Info", "CCD检测NG"),
                                                                                new ParamValue("PersonName", context.StationInfo.Worker)
                                                                                );

                                                                            if (snpass.Message.Contains("NG"))
                                                                            {

                                                                                context.Message = $"Mes SN过站失败：{snpass.Message}";
                                                                                context.Log.LogInfo($"Mes SN过站失败：{snpass.Message}" + " SN：" + context.StationInfo.ProductSn);

                                                                                var from1 = new CountdownFrom(5, $"{context.Message},点击确认后，会继续尝试过站{i + 1}/3次");
                                                                                from1.ShowDialog();

                                                                            }
                                                                            else
                                                                            {

                                                                                if (snpass.Message.Contains("OK"))
                                                                                {

                                                                                    context.Log.LogInfo($"{context.StationInfo.ProductSn} 测试完成进行NG过站。\n\rMES 过站返回：{snpass.Message}");

                                                                                    Task.Run(() => {
                                                                                        UtilsTools.UpdateWorkInfoShow();
                                                                                    });

                                                                                    Task.Run(() => {

                                                                                        var from1 = new CountdownFrom(3, $"[{context.StationInfo.ProductSn}]测试完成进行NG过站：{snpass.Message}");
                                                                                        from1.ShowDialog();
                                                                                    });

                                                                                    return new ProcessResult(context.CurrentProcIndex + 1);
                                                                                }

                                                                            }
                                                                        }

                                                                        #endregion
                                                                    }
                                                                    else
                                                                    {
                                                                        plc.WriteDevice(
                                                                                context.CurrentProc.Param("ReAddr"),
                                                                                new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue")))
                                                                    );
                                                                        return new ProcessResult(context.CurrentProcIndex + 1);
                                                                    }

                                                                }
                                                                else
                                                                {
                                                                    Task.Run(() => {

                                                                        var from = new CountdownFrom(3, $"壳体码绑定的厂内码\r\n现载板产品绑定的厂内码\r\n匹配通过");
                                                                        from.ShowDialog();
                                                                    });
                                                                    plc.WriteDevice(
                                                                       context.CurrentProc.Param("ReAddr"),
                                                                       new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue")))
                                                                   );

                                                                    return new ProcessResult(context.CurrentProcIndex + 1);
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                             
                                                else
                                                {
                                                    //MessageBox.Show($"壳体码:{msgArray[1]}\r\n未查询到产品绑定信息");
                                                    var from = new AlarmFrom(AlarmType.Visual_Inspection_NG, context.StationInfo.Station,
                                                                  $"壳体码:{msgArray[1]}\r\n未查询到产品绑定信息");
                                                    from.ShowDialog();
                                                    MessageBoxButtons messButton = MessageBoxButtons.OKCancel;
                                                    DialogResult result = MessageBox.Show($"壳体码:{msgArray[1]}\r\n未查询到产品绑定信息" +
                                                        $"确认 ---> 判定OK\r\n" +
                                                        $"取消 --->打不良 ", $"提示", messButton);
                                                    if (result != DialogResult.OK)
                                                    {
                                                        if (context.StationInfo.SpotCheck)
                                                        {

                                                            MessageBox.Show("点检产品无需过站");
                                                            context.Log.LogInfo("点检产品无需过站：" + " SN：" + context.StationInfo.ProductSn);
                                                            context.Result = ProcessStatus.Pass;
                                                            plc.WriteDevice(
                                                            context.CurrentProc.Param("ReAddr"),
                                                            new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue"))));
                                                            return new ProcessResult(context.CurrentProcIndex + 1);
                                                        }

                                                        #region MOM
                                                        if (context.StationInfo.UseNewMes)
                                                        {
                                                            for (int i = 0; i < 3; i++)
                                                            {

                                                                var snpass = mom.DevicePassSnAct(
                                                                      new ParamValue("DeviceSn", " "),
                                                                      new ParamValue("WorkSn", context.StationInfo.Station),
                                                                      new ParamValue("ProgramName", " "),
                                                                      new ParamValue("ProSn", context.StationInfo.ProductSn),
                                                                      new ParamValue("Result", "NG"),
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
                                                                    var database = tools.GetDatabaseDriver();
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

                                                                        var from1 = new CountdownFrom(3, $"[{context.StationInfo.ProductSn}]测试完成进行{result}过站：{snpass.Message}");
                                                                        from1.ShowDialog();
                                                                    });



                                                                    context.Result = ProcessStatus.Pass;
                                                                    plc.WriteDevice(
                                                                   context.CurrentProc.Param("ReAddr"),
                                                                   new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue")))
                       );
                                                                    return new ProcessResult(context.CurrentProcIndex + 1);
                                                                }
                                                            }

                                                            return new ProcessResult(context.CurrentProcIndex + 1);
                                                        }
                                                        #endregion

                                                        #region MES
                                                        for (int i = 0; i < 3; i++)
                                                        {


                                                            var snpass = mes.Sn_Pass_Staion(
                                                                new ParamValue("ModelNo", context.StationInfo.Mo),
                                                                new ParamValue("SerialNo", context.StationInfo.ProductSn),
                                                                new ParamValue("StationSN", context.StationInfo.Station),
                                                                new ParamValue("ResultStr", "NG"),
                                                                new ParamValue("Ng_Code", "A8"),
                                                                new ParamValue("Ng_Info", "CCD检测NG"),
                                                                new ParamValue("PersonName", context.StationInfo.Worker)
                                                                );

                                                            if (snpass.Message.Contains("NG"))
                                                            {

                                                                context.Message = $"Mes SN过站失败：{snpass.Message}";
                                                                context.Log.LogInfo($"Mes SN过站失败：{snpass.Message}" + " SN：" + context.StationInfo.ProductSn);

                                                                var from1 = new CountdownFrom(5, $"{context.Message},点击确认后，会继续尝试过站{i + 1}/3次");
                                                                from1.ShowDialog();

                                                            }
                                                            else
                                                            {

                                                                if (snpass.Message.Contains("OK"))
                                                                {

                                                                    context.Log.LogInfo($"{context.StationInfo.ProductSn} 测试完成进行NG过站。\n\rMES 过站返回：{snpass.Message}");

                                                                    Task.Run(() => {
                                                                        UtilsTools.UpdateWorkInfoShow();
                                                                    });

                                                                    Task.Run(() => {

                                                                        var from1 = new CountdownFrom(3, $"[{context.StationInfo.ProductSn}]测试完成进行NG过站：{snpass.Message}");
                                                                        from1.ShowDialog();
                                                                    });

                                                                    return new ProcessResult(context.CurrentProcIndex + 1);
                                                                }

                                                            }
                                                        }

                                                        #endregion
                                                    }
                                                    else
                                                    {
                                                        plc.WriteDevice(
                                                                context.CurrentProc.Param("ReAddr"),
                                                                new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue")))
                                                    );
                                                        return new ProcessResult(context.CurrentProcIndex + 1);
                                                    }
                                                }


                                        


                                    }
                                    else
                                    {
                                        //根据壳体KeySN获取产品SN
                                        var bindProductSN = mes.GetProductSnByKeySn(new ParamValue("KeySN", msgArray[1]));
                                        if (bindProductSN.Success)
                                        {
                                            var mesOutSn = mes.EVT_GET_REALSE_SN(new ParamValue("SerialNo", context.StationInfo.ProductSn));
                                            if (mesOutSn.Success)
                                            {

                                                context.Log.LogInfo($"厂内码：{context.StationInfo.ProductSn}；mes绑定的厂外码：{mesOutSn.Message};壳体绑定的产品码：{bindProductSN.Message}");
                                                string mesSn = mesOutSn.Message.Substring(3, mesOutSn.Message.Length - 3);
                                                string bindSn = bindProductSN.Message;
                                                if (!(context.StationInfo.ProductSn == bindSn))
                                                {
                                                    var from = new AlarmFrom(AlarmType.Visual_Inspection_NG, context.StationInfo.Station,
                                                        $"厂内码：{context.StationInfo.ProductSn}；厂内码绑定的厂外码：{mesSn};" +
                                                        $"壳体绑定的产品码：{bindSn}");
                                                    from.ShowDialog();
                                                    MessageBox.Show($"侧边壳体码绑定的场外码和产品绑定场外码不匹配");
                                                    plc.WriteDevice(
                                                      context.CurrentProc.Param("ReAddr"),
                                                      new ParamValue("DValue", int.Parse(context.CurrentProc.Param("NGValue"))));

                                                }
                                            }
                                            else
                                            {
                                                MessageBox.Show("未能通过MES，根据场内码获取厂外码");
                                            }
                                        }
                                        else
                                        {
                                            MessageBox.Show(bindProductSN.Message);
                                        }
                                    }

                                    plc.WriteDevice(
                                        context.CurrentProc.Param("ReAddr"),
                                        new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue")))
                                    );

                                    return new ProcessResult(context.CurrentProcIndex + 1);
                                }

                                if (msgs[j].Contains("NG"))
                                {
                                    var msg = msgs[j].Split(';');
                                    if (msg.Length == 1)
                                    {
                                        plc.WriteDevice(
                                           context.CurrentProc.Param("ReAddr"),
                                           new ParamValue("DValue", int.Parse(context.CurrentProc.Param("NGValue")))
                                       );

                                        return new ProcessResult(context.CurrentProcIndex + 1);
                                    }
                                    //MessageBox.Show("检测侧边壳体码失败，三码检验功能未能正常启用！");
                                    var from = new CountdownFrom(3, $"检测侧边壳体码失败，重新尝试中...");
                                    from.ShowDialog();
                                    plc.WriteDevice(
                                        context.CurrentProc.Param("ReAddr"),
                                        new ParamValue("DValue", int.Parse(context.CurrentProc.Param("NGValue")))
                                    );

                                }

                            }

                            //清理
                            driver.TcpClientCleMsg();
                        }
                        else
                        {
                            var from = new CountdownFrom(3, $"视觉引导未正确响应,重新尝试中...");
                            from.ShowDialog();

                            return new ProcessResult(context.CurrentProcIndex);
                        }

                    }

                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                MessageBox.Show($"{ex.StackTrace};{ex.Message}");
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("CheckShellLabelUpload", "检测侧边壳体码,并上传标签信息")]
        [Param("DriverName", DataType.String, "plc", Description = "The name of mes driver")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "The name of mes driver")]
        [Param("Addr", DataType.String, "R0", Description = "The name of mes driver")]
        [Param("Value", DataType.String, "301", Description = "The name of mes driver")]
        [Param("ReAddr", DataType.String, "R1", Description = "The name of mes driver")]
        [Param("OKValue", DataType.String, "3011", Description = "The name of mes driver")]
        [Param("NGValue", DataType.String, "3012", Description = "The name of mes driver")]
        [Param("VisionCmd", DataType.String, "P1T1", Description = "The name of mes driver")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult CheckShellLabelUpload(IProcedureContext context)
        {
            try
            {
                var mes = new MesDriver();
                var mom = new MomDriver();
                //Step1:读取任务号
                var addrstr = context.CurrentProc.Param("Addr").Value;
                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                var plc = Driver(context.CurrentProc.Param("DriverName")) as MitsubishiFx3uDriver;
                var guidemsgs = context.CurrentProc.Param("VisionCmd").Value;
                var ret = plc.ReadDevice(new ParamValue("DeviceName", addrstr));
                var tools = new UtilsTools();
                if (ret.Success)
                {

                    if ((int)ret.Obj == int.Parse(context.CurrentProc.Param("Value")))
                    {

                        //清理
                        driver.TcpClientCleMsg();

                        //Step2: 发送视觉检测
                        var Msg = new ParamValue("Msg", guidemsgs);
                        var res = driver.TcpClienSendMsg(Msg);
                        if (!ret.Success)
                        {

                            MessageBox.Show($"引导视觉命令发送失败：{ret.Message},请检查处理", context.BasicConfig.Station);
                            context.Result = ProcessStatus.NoFound;

                            return new ProcessResult(context.CurrentProcIndex);
                        }

                        UtilsTools.Delay(1000);

                        //Step3：获取壳体码
                        var tempmsg = driver.TcpClientGetMsg();
                        if (tempmsg.Success)
                        {

                            var msgs = JsonConvert.DeserializeObject<List<string>>(tempmsg.Message);
                            for (int j = 0; j < msgs.Count; j++)
                            {

                                if (msgs[j].Contains("OK"))
                                {
                                    var msgArray = msgs[j].Split(';');
                                    if (msgArray.Length == 1)
                                    {
                                        plc.WriteDevice(
                                         context.CurrentProc.Param("ReAddr"),
                                         new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue"))));

                                        return new ProcessResult(context.CurrentProcIndex + 1);
                                    }

                                    // 取第一个 ';' 之后的所有数据（保留中间的 ';'）
                                    string shellCode = string.Join(";", msgArray.Skip(1));

                                    context.Log.LogInfo("获取的壳体码为：" + shellCode);
                                    context.StationInfo.IP = context.StationInfo.IP=="" ? shellCode : context.StationInfo.IP + ";" + shellCode;

                                    TestAOIDataModle modle = new TestAOIDataModle(
                                                             "默认标签",
                                                             context.StationInfo.ProductSn,
                                                             context.StationInfo.IP.Split(';')
                                                             );
                                    var labledata = new ParamValue("data", JsonConvert.SerializeObject(modle));
                                    var result = mes.Test_Upload_Lable2(labledata);
                                

                                context.Log.LogInfo($"上传数据{JsonConvert.SerializeObject(modle)}\n\r" +
                                        $"返回结果{JsonConvert.SerializeObject(result.Message)}");

                                    if (!result.Success)
                                    {

                                        MessageBox.Show($"上传标签数据异常，{result.Message}");

                                        return new ProcessResult(context.CurrentProcIndex);
                                    }
                                    plc.WriteDevice(
                                        context.CurrentProc.Param("ReAddr"),
                                        new ParamValue("DValue", int.Parse(context.CurrentProc.Param("OKValue")))
                                    );
                                    context.StationInfo.IP = "";
                                    return new ProcessResult(context.CurrentProcIndex + 1);
                                }

                                if (msgs[j].Contains("NG"))
                                {
                                    var msg = msgs[j].Split(';');
                                    if (msg.Length == 1)
                                    {
                                        plc.WriteDevice(
                                           context.CurrentProc.Param("ReAddr"),
                                           new ParamValue("DValue", int.Parse(context.CurrentProc.Param("NGValue")))
                                       );

                                        return new ProcessResult(context.CurrentProcIndex + 1);
                                    }
                                    //MessageBox.Show("检测侧边壳体码失败，三码检验功能未能正常启用！");
                                    var from = new CountdownFrom(3, $"检测侧边壳体码失败，重新尝试中...");
                                    from.ShowDialog();
                                    plc.WriteDevice(
                                        context.CurrentProc.Param("ReAddr"),
                                        new ParamValue("DValue", int.Parse(context.CurrentProc.Param("NGValue")))
                                    );

                                }

                            }

                            //清理
                            driver.TcpClientCleMsg();
                        }
                        else
                        {
                            var from = new CountdownFrom(3, $"视觉引导未正确响应,重新尝试中...");
                            from.ShowDialog();

                            return new ProcessResult(context.CurrentProcIndex);
                        }

                    }

                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;
                MessageBox.Show($"{ex.StackTrace};{ex.Message}");
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

    }
}
