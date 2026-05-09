using EvtApp.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.UiModle.CommonModle
{
    public class LoginModle
    {
        static List<CallHandle> calls = new List<CallHandle>();
        
        bool loginClik = false;
        static bool close = false;
        
        public string Passwd = "";
        public string Account = "";

        public bool Login
        {
            set 
            {
                if (loginClik != value)
                {
                    loginClik = value;
                    for (int i = 0; i < calls.Count; i++)
                    {
                        if (calls[i].cmd == "login" )
                        {
                            if (!calls[i].call(Account + ";" + Passwd))
                            {
                                MessageBox.Show("Login 执行失败！！！");
                                loginClik = false;
                            }
                            else
                            {
                                Close = true;
                            }
                        }
                    }
                }
            }

            get
            {
                return loginClik;
            }
        }

        public static bool Close
        {
            set
            {
                if (close != value)
                {
                    close = value;
                    
                    for (int i = 0; i < calls.Count; i++)
                    {
                        if (calls[i].cmd == "close" && !calls[i].call(calls[i].obj))
                        {
                            MessageBox.Show("login close 执行失败！！！");
                        }
                    }
                    close = false;
                }
            }
            
            get
            {
                return false;
            }
        }

        public LoginModle(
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
