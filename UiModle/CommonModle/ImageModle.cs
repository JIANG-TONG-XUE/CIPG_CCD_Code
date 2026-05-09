using EvtApp.Common;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.UiModle.CommonModle
{
    public class ImageModle
    {
        static List<CallHandle> calls = new List<CallHandle>();
        public string Station = "";

        public Image SetEsop
        {
            set {
                if (value != null)
                {
                    for (int i = 0; i< calls.Count; i++)
                    {
                        if (calls[i].cmd == Station + "SetEsop")
                        {
                            if (!calls[i].call(value))
                            {
                                MessageBox.Show("SetImage 执行失败！！！");

                            }
                        }
                    }
                }
            }
        }

        public ImageModle(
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
