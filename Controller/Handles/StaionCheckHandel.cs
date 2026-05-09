using EvtApp.Controller.Drivers;
using EvtApp.Execption;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller.Handles {
    [Bean(Type = typeof(IProcessController), Name = nameof(StaionCheckHandel))]
    [ProcessController("StaionCheck", "工站检查状态")]
    public class StaionCheckHandel : IProcessController {

        private static DateTime _start;
        private static DateTime _noticetime;
        private static DateTime _end;

        [ProcessHandler("MonitorCpuUsage","CPU监控")]
        [Param("AlarmValue", DataType.String, "0.9", "设定占比eg：0.9 => 90%")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult MonitorCpuUsage(IProcedureContext context) {

            try {

                var AlarmValue = float.Parse(context.CurrentProc.Param("AlarmValue"));
                PerformanceCounter cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
                float totalCpuUsage = 0;
                var times = 5;

                for (int i = 0; i < times; i++) // 可以取多次平均值以减少误差
                {
                    totalCpuUsage += cpuCounter.NextValue();
                    System.Threading.Thread.Sleep(10); // 每次取值后延迟一段时间
                }
                float averageCpuUsage = totalCpuUsage / times; // 计算平均值

                if (averageCpuUsage / 100 > AlarmValue) {

                    ErrHandle.SetErrStat(ErrorCode.CPUException);
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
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

        [ProcessHandler("MonitorMemUsage","监控内存")]
        [Param("AlarmValue", DataType.String, "6","设定内存 eg: 6=》6G")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult MonitorMemUsage(IProcedureContext context) {

            try {

                var AlarmValue = float.Parse(context.CurrentProc.Param("AlarmValue"));
                var memoryCounter = new PerformanceCounter("Memory", "% Committed Bytes In Use");
                var value = memoryCounter.NextValue();
                if (value > (AlarmValue * 1024)) {
                    ErrHandle.SetErrStat(ErrorCode.MemoryException);
                }

                return new ProcessResult(context.CurrentProcIndex + 1);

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

        [ProcessHandler("StayMonitor", "停留监控")]
        [Param("AlarmTime", DataType.String, "600", "设定分钟")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult StayMonitor(IProcedureContext context) {
            try {

                var AlarmValue = float.Parse(context.CurrentProc.Param("AlarmTime"));
                var time = (DateTime.Now - _start).TotalSeconds;

                if (time >= AlarmValue && time < 3600) {
                    if ((DateTime.Now - _noticetime).TotalSeconds > 60) {
                        _noticetime = DateTime.Now;

                        //Ding 推送
                    }
                }

                return new ProcessResult(context.CurrentProcIndex + 1);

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

        [ProcessHandler("SetStartTime", "设定开始时间")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult SetStartTime(IProcedureContext context) {
            try {

                _start = DateTime.Now;
                return new ProcessResult(context.CurrentProcIndex + 1);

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

        [ProcessHandler("SetEndTime", "设定结束时间")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult SetEndTime(IProcedureContext context) {
            try {

                _end = DateTime.Now;
                return new ProcessResult(context.CurrentProcIndex + 1);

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
    }
}
