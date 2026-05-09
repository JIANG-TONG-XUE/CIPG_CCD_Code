using EvtApp.Controller.Drivers;
using EvtApp.UI.Process;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Handles
{
   
    [Bean(Type = typeof(IProcessController), Name = nameof(SmtPlcHandle))]
    [StationType(StationType.SmtHandle)]
    [ProcessController("SmtPlcHandle", "MainlogicFlowContorller")]
    public class SmtPlcHandle : BaseDriverManager, IProcessController
    {
        Dictionary<string, int> keySNs = new Dictionary<string, int>();
        string keytoolsSn = "";

        #region 文信唯工
        [ProcessHandler("GetSNFromPlc", "获取SN")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult GetSNFromPlc(IProcedureContext context)
        {
            try
            {

                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;

                var res = driver.TcpClientGetMsg();
                if (res.Success) {

                    var temp = driver.TcpClientGetMsg().Message;
                    if (!string.IsNullOrEmpty(temp))
                    {

                        var msgs = JsonConvert.DeserializeObject<List<string>>(temp);
                        for (int j = 0; j < msgs.Count; j++)
                        {
                            if ( msgs[j].Contains("\n"))
                            {

                                var datas = msgs[j].Split('\n');
                                if (!keySNs.ContainsKey(datas[1].Trim()))
                                {

                                    keySNs.Add(datas[1].Trim(), int.Parse(datas[0]));
                                    driver.TcpClientCleMsg();

                                    driver.TcpClienSendMsg(new ParamValue("Msg", "OK"));

                                    return new ProcessResult(context.CurrentProcIndex + 1);
                                }
                                else {

                                    var from = new CountdownFrom(
                                        3,
                                        $"SN：{datas[1].Trim()}已经包含");
                                    from.ShowDialog();
                                    driver.TcpClientCleMsg();
                                }
                            }
                        }
                    }
                }


                return new ProcessResult(context.CurrentProcIndex);
            }
            catch (Exception ex)
            {
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("WaitPlcBindSignal", "获取治具编号")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult WaitPlcBindSignal(IProcedureContext context)
        {
            try
            {

                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;

                var res = driver.TcpClientGetMsg();
                if (res.Success)
                {

                    var temp = driver.TcpClientGetMsg().Message;
                    if (!string.IsNullOrEmpty(temp))
                    {

                        var msgs = JsonConvert.DeserializeObject<List<string>>(temp);
                        for (int j = 0; j < msgs.Count; j++)
                        {
                            if (msgs[j].Contains("\n") && msgs[j].Contains("END"))
                            {
                                var datas = msgs[j].Split('\n');
                                keytoolsSn = datas[0].Trim();

                                return new ProcessResult(context.CurrentProcIndex + 1);
                            }
                        }
                    }
                }


                return new ProcessResult(context.CurrentProcIndex);
            }
            catch (Exception ex)
            {
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("BindSnWithKeyTools", "绑定关键键与治具")]
        [Param("TcpClient", DataType.String, "TcpClient", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult BindSnWithKeyTools(IProcedureContext context)
        {
            try
            {

                var driver = Driver(context.CurrentProc.Param("TcpClient")) as TcpClientDriver;
                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);

                var mes = new MesDriver();
                var result = "OK";

                foreach (var itm in keySNs) {

                    var res = mes.BMW_FIX_LINK_SN(
                        new ParamValue("Sn", itm.Key),
                        new ParamValue("ToolSn", keytoolsSn),
                        new ParamValue("EMP_NO", "003057C"),
                        new ParamValue("SEQ",itm.Value)
                        );
                    if (!res.Success)
                    {
                        result = "NG";
                        var from = new CountdownFrom(
                            3,
                            $"绑定失败：{res.Message}");
                        from.ShowDialog();
                    }
                }

                driver.TcpClienSendMsg(new ParamValue("Msg", result));
                keytoolsSn = "";
                keySNs.Clear();


                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.Log.LogError($"BindSnWithKeyTools Failed:{ex.Message}");

                return new ProcessResult(context.CurrentProcIndex);
            }
        }
        #endregion

        #region 信捷SMT过站
        #endregion
    
    }
}
