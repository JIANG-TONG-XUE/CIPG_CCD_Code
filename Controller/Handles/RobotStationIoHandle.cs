using EvtApp.modle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EvtApp.Controller.Handles {

    [Bean(Type = typeof(IProcessController), Name = nameof(RobotStationIoHandle))]
    [StationType(StationType.RobotScrew)]
    [ProcessController("IoHandle", "MainlogicFlowContorller")]
    public class RobotStationIoHandle : IProcessController {
        
        [ProcessHandler("WaitProduct", "read serial number from rfid")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult WaitProduct(IProcedureContext context) {
            try {
                var output = new IOOutput();
                var input = new IOInput();

                output.UpMove = true;
                output.LowerMove = true;

                //缓存位板卡 -》工作位
                if (input.CatchSensor_2 && !input.WorkSensor1) {
                    output.CatchStop1 = false;
                    output.CatchStop2 = true;
                } 

                //工作位
                if (input.WorkSensor1) {

                    output.CatchStop1 = false;
                    output.CatchStop2 = false;

                    return new ProcessResult(context.CurrentProcIndex +1);
                }

                //继续等待载板到位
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

        [ProcessHandler("ReleaseProduct", "read serial number from rfid")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult ReleaseProduct(IProcedureContext context) {
            try {

                var output = new IOOutput();
                var input = new IOInput();

                //工作位
                if (input.WorkSensor1) {

                    output.WorkStop1 = true;
                    output.CatchStop2 = false;

                    return new ProcessResult(context.CurrentProcIndex + 1);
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

        [ProcessHandler("Lowerloop", "read serial number from rfid")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult Lowerloop(IProcedureContext context) {
            try {
                var output = new IOOutput();
                var input = new IOInput();

                //缓存位1 - 》缓存位2
                if (input.CatchSensor_1 && !input.CatchSensor_2) {
                    output.CatchStop1 = true;
                    output.CatchStop2 = false;
                }

                var Flag = true;
                
                //下层流动
                if (!input.LowerWorkSensor) {

                
                } else {

                    //下层离开无板或下层上站要料进行放行
                    if (!input.LowerWorkLeave || Flag) {
                        output.LowerStop = true;
                    } else {
                        output.LowerStop = false;
                    }
                }

                return new ProcessResult(context.CurrentProcIndex +1);
            } catch (Exception ex) {
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("GetNGMaterialPosition", "获取NG料带一个放料位置")]
        [Param("Timeout", DataType.String, "10", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult GetNGMaterialPosition(IProcedureContext context)
        {
            try
            {
                var output = new IOOutput();
                var input = new IOInput();
                var timeOut = int.Parse(context.CurrentProc.Param("Timeout"));
                var start = DateTime.Now;

                if (!input.NGSensor_entrance)
                {
                    context.Message = "NG料带有放料位置，允许放料";                  
                }
                if (input.NGSensor_entrance && input.NGSensor_export)
                {
                    context.Message = "NG料带满料，不允许放料";
                }
                if (input.NGSensor_entrance)
                {
                    output.NgMove = true;
                    int moveTime = 4;
                    DateTime begintime = DateTime.Now;
                    do
                    {
                        if ((DateTime.Now - begintime).TotalSeconds > moveTime)
                        {
                            break;
                        }
                        Thread.Sleep(10);
                        if (input.NGSensor_export)
                        {
                            context.Message = "NG料带出料极限！";
                            output.NgMove = false;
                            output.TowerNG = true;
                            break;
                        }
                    } while (true);
                    output.NgMove = false;
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex)
            {
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("CoverMaterialControl", "盖板取料控制")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult CoverMaterialControl(IProcedureContext context)
        {
            try
            {
                var output = new IOOutput();
                var input = new IOInput();
                int timeOut = 5;
                DateTime beginTime = DateTime.Now;

                if (input.CoverFeederTesting_1 == true && input.CoverFeederTesting_2 == true)
                {
                    context.Message = "料位有料";
                }
                else
                {
                    output.ReqCoverFeeder = true;
                    Thread.Sleep(50);
                    output.ReqCoverFeeder = false;
                    while (true)
                    {
                        Thread.Sleep(10);
                        if ((DateTime.Now - beginTime).TotalSeconds > timeOut)
                        {
                            context.Message = "供料机出料超时！";
                            break;
                        }
                        else if (input.CoverFeederTesting_1 == true && input.CoverFeederTesting_2 == true)
                        {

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

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                return new ProcessResult(errorProcessIndex);
            }
        }
    }
}
