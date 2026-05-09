using EvtApp.Controller;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.UiModle
{
    public class Controlmodel : MainCore
    {
        public static bool bt_lock = false;
        public static string  code = "";
        private static int stat = 0;
        class Buttonexchangecon
        {
            public int stat = 0;
            public string code = "";
        }
        /// <summary>
        /// 1:复位  2：运行  3：停止  4:关闭
        /// </summary>
        /// <returns></returns>
        public int Run
        {
            get
            {
                return stat;
            }

            set
            {
                if (!bt_lock)
                {
                    bt_lock = true;
                    stat = value;
                    Buttonexchangecon buttonexchangecon = new Buttonexchangecon
                    {
                        stat = stat,
                        code = code
                    };
                    var hook = CallBack("AppControl");
                    if (hook != null)
                    {
                        hook.call(JsonConvert.SerializeObject(buttonexchangecon));
                    }

                    bt_lock = false;
                }
            }
        }

        public string ProductSn {
            set {
                var hook = CallBack("SetMainPicture");
                if (hook != null) {
                    hook.call(value);
                }
            }
        }
        public PictureBox SetMainPicture {
            set {
                var hook = CallBack("SetMainPicture");
                if (hook != null) {
                    hook.call(value);
                }
            }
        }
    }
}
