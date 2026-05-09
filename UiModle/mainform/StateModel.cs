using EvtApp.Controller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.UiModle
{
    public class StateModel : MainCore
    {
        private void updateStateInfo()
        {
            var hook = CallBack("UpdateStateInfo");
            if (hook != null)
            {
                hook.call(this);
            }
        }
        private static bool mes = false;
        private static bool zh = false;
        private static bool httpl = false;
        private static bool robot = false;

        public bool MES
        {
            set
            {
                mes = value;
                updateStateInfo();
            }
            get
            {
                return mes;
            }
        }
        public bool ZH
        {
            set
            {
                zh = value;
                updateStateInfo();
            }
            get
            {
                return zh;
            }
        }
        public bool Httplink
        {
            set
            {
                httpl = value;
                updateStateInfo();
            }
            get
            {
                return httpl;
            }
        }
        public bool Robot
        {
            set
            {
                robot = value;
                updateStateInfo();
            }
            get
            {
                return robot;
            }
        }
    }
}
