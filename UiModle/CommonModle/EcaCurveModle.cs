using EvtApp.Common;
using EvtApp.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.UiModle.CommonModle
{
    public class EcaCurveModle
    {
        static List<CallHandle> calls = new List<CallHandle>();
        public string EcaCurveName = "";

        public List<Points> points
        {
            set {
                for (int i = 0; i < calls.Count; i++)
                {
                    if (calls[i].cmd == EcaCurveName + "UpdateCurve")
                    {
                        calls[i].call(value);
                    }
                }
            }
        }

        public ChatInfo chatinfo
        {
            set
            {
                for (int i = 0; i < calls.Count; i++)
                {
                    if (calls[i].cmd == EcaCurveName + "ReloadCurve")
                    {
                        calls[i].call(value);
                    }
                }
            }
        }

        public EcaCurveModle(
            string cmd = null, CallBack call = null, object obj = null)
        {
            if (cmd != null && call != null)
            {
                CallHandle handle = new CallHandle();
                handle.cmd = cmd;
                handle.call = call;
                handle.obj = obj;
                calls.Add(handle);
            }
        }
    }
}
