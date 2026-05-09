using EvtApp.Controller.Drivers;
using EvtApp.Execption;
using EvtApp.Tools;
using EvtApp.Ui.Common;
using EvtApp.UiModle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EvtApp.Controller.Handles
{
    [Bean(Type = typeof(IProcessController), Name = nameof(HttpServerHandle))]
    [StationType(StationType.Common)]
    [ProcessController("HttpServerHandle", "MainlogicFlowContorller")]
    public class HttpServerHandle : BaseDriverManager, IProcessController
    {
        private List<Task> _tasks = new List<Task>();

        [ProcessHandler("PushServerInfo", "推送服务器信息到客户端")]
        [Param("HttpServer", DataType.String, "Http1")]
        [Param("GetWays", DataType.String, "172.19.18;192.168.163;192.168.162;")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult PushServerInfo(IProcedureContext context)
        {
            try
            {
                var DriverName = context.CurrentProc.Param("HttpServer");
                var driver = Driver(DriverName) as EHttpServerDriver;
                var getwaystr = context.CurrentProc.Param("GetWays");
                var getways = getwaystr.Value.Split(';');

                foreach (var itm in getways)
                {
                    if (_tasks.Count < 10)
                    {

                        _tasks.Add(

                            Task.Run(() => {
                                try
                                {
                                    driver.PushServerInfo(new ParamValue("GetWay", itm));
                                }
                                catch (Exception) { }

                            })
                        );
                    }
                    else {

                        for (int i = 0; i < _tasks.Count; i++) {

                            if (_tasks[i].IsCompleted) {

                                _tasks[i] = Task.Run(() =>
                                {

                                    try
                                    {
                                        driver.PushServerInfo(new ParamValue("GetWay", itm));
                                    }
                                    catch (Exception) { }

                                });
                            }
                        }
                    }
                }

                Thread.Sleep(1000);

                var res = driver.ConfirmConflictIp();
                if (res.Success) {

                    ErrHandle.SendWarnMsg(res.Message,(string)res.Obj);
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
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
        }
    }
}
