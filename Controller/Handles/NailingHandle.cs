using EvtApp.Common.Config;
using EvtApp.Config;
using EvtApp.Controller.Drivers;
using EvtApp.modle;
using EvtApp.modle.NailsModel;
using Lib.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Handles {

    [Bean(Type = typeof(IProcessController), Name = nameof(NailingHandle))]
    [ProcessController("NailingHandle", "MainlogicFlowContorller")]
    public class NailingHandle : IProcessController {
        
        LogMgr nailLog = new LogMgr(LogType.NailLog);
        
        /// <summary>
        /// （锁付前用）吹钉
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        [ProcessHandler("SendNails")]
        [Param("Timeout", DataType.String, "10", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult SendNails(IProcedureContext context) {
            try
            {
                var output = new IOOutput();
                var input = new IOInput();
                var nailsmodel = new NailModle();
                var timeOut = int.Parse(context.CurrentProc.Param("Timeout"));
                nailsmodel.SendStat = 1;
                nailLog.LogInfo("判断气管ton");
                BasicModle cfg = new BasicModle();

                //判断气管是否有钉
                if (cfg.PipeNail)
                {
                    nailLog.LogInfo("气管有");
                    DateTime start = DateTime.Now;
                    output.ClearnModule_Blow = true;

                    while (true)
                    {
                        if (input.TightenNIP_DropTesting == true)
                        {
                            Thread.Sleep(1000);
                            output.ClearnModule_Blow = false;
                            nailsmodel.SendStat = 2;
                            cfg.PipeNail = false;
                            CfgHandle.write(cfg);
                            break;
                        }

                        //Task.Delay(5);
                        Thread.Sleep(5);
                    } 
                }
                else
                {
                    nailLog.LogInfo("气管无");
                    context.Message = "气管无螺钉";
                    context.CurrentProc.Result = ProcessStatus.Error;
                    nailsmodel.NailAlarm = true;
                    nailsmodel.SendStat = -1;
                }

                return new ProcessResult(context.CurrentProcIndex + 1);


            } catch (Exception ex) {
                
                context.Exception = ex;
                context.Message = ex.Message;
                context.CurrentProc.Result = ProcessStatus.Error;
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                return new ProcessResult(errorProcessIndex);
            }
        }
        
        /// <summary>
        /// 后台供钉
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        [ProcessHandler("ResetNails")]
        [Param("Timeout", DataType.String, "10", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult ResetNails(IProcedureContext context) {
            try
            {
                BasicModle bcfg = new BasicModle();
                if (!bcfg.PipeNail)
                {
                    var output = new IOOutput();
                    var input = new IOInput();
                    var nailsmodel = new NailModle();
                    var timeOut = int.Parse(context.CurrentProc.Param("Timeout"));
                    var start = DateTime.Now;

                    output.AskScrew = true;
                    Thread.Sleep(50);
                    output.AskScrew = false;
                    nailLog.LogInfo("要钉一次");

                    while (true)
                    {

                        if (input.NailFeeder_EnterClearPosition == true)
                        {
                            nailLog.LogInfo("螺钉清位到位一次");
                            break;
                        }

                        Thread.Sleep(5);
                    }

                    output.ScrewClearing = true;
                    Thread.Sleep(1000);
                    output.ScrewClearing = false;
                    output.SendScrewToReady = true;
                    nailLog.LogInfo("推钉一次");

                    start = DateTime.Now;
                    do
                    {
                        if (input.NailFeeder_OutClearPosition == true)
                        {
                            nailLog.LogInfo("气管位置到位一次");
                            BasicModle cfg = new BasicModle();
                            cfg.PipeNail = true;
                            CfgHandle.write(cfg);//增加一个变量 作业前判断，代替超时
                            break;
                        }
                        Thread.Sleep(5);
                    } while (true);

                    output.SendScrewToReady = false;

                    while (true)
                    {
                        Thread.Sleep(5);
                        if (input.ClearCylinder_ORG == true)
                        {
                            break;
                        }
                    }
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception ex) {
                
                context.Exception = ex;
                context.Message = ex.Message;
                context.CurrentProc.Result = ProcessStatus.Error;
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                return new ProcessResult(errorProcessIndex);
            }
        }
    }
}
