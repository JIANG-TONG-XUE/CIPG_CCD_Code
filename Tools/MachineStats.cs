using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EvtApp.Tools {

    public delegate bool MachineStatsHandle(object obj);

    public class MachineStats {

        private int _timeout = -1;
        private MachineStats _next;

        private object EventParams;
        private object CheckParams;
        private object TaskParams;
        private MachineStatsHandle TaskHandle;
        private MachineStatsHandle EventHandle;
        private MachineStatsHandle ErrorHandle;

        public MachineStats(MachineStatsHandle Eventhandle, object Eventparams) {
            EventHandle += Eventhandle;
            EventParams = Eventparams;
        }

        public void SetNext(MachineStats Next) {
            _next = Next;
        }

        public void SetAlarmCheck(MachineStatsHandle handle, object Checkparams) {
            ErrorHandle += handle;
            CheckParams = Checkparams;
        }

        public void SetTask(MachineStatsHandle handle, object Taskparams) {
            TaskHandle += handle;
            TaskParams = Taskparams;
        }

        public void SetTimeOut(int timeout) {
            _timeout = timeout;
        }

        public bool Start() {

            try {

                DateTime start = DateTime.Now;

                do {

                    //执行逻辑
                    TaskHandle?.Invoke(TaskParams);

                    //判断是否设置超时
                    if (_timeout > 0 && (DateTime.Now - start).TotalMilliseconds > _timeout) {
                        ErrorHandle?.Invoke(CheckParams);
                        return false;
                    }

                    Thread.Sleep(10);
                }
                while (!EventHandle.Invoke(EventParams));

                //如果设置下一状态，跳转下一状态
                if (_next != null) {
                    _next.Start();
                }

                return true;

            } catch (Exception err) {
                throw err;
            }
        }
    }
}
