using EvtApp.Common;
using EvtApp.Controller;
using EvtApp.Controller.Drivers;
using EvtApp.modle;
using EvtApp.Tools;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.UiModle.SysConfig {
    public class SetIoModle: MainCore {

        private static List<IoModle> _ios = new List<IoModle>();
        private static string _name = " ";
        private static string _board = " ";
        private static string _desc = " ";
        private static int _mod = -1;
        private static int _index = -1;
        private static bool _showin = false;
        private static bool _showout = false;
        private static bool _isoutput = false;

        public string IoName { 
            set {
                _name = value;
            }
            get {
                return _name;
            }
        }
        public string IoBoard {
            get {
                var tools = new UtilsTools();
                var driver = tools.GetDatabaseDriver();

                if (driver != null) {
                    var ret = driver.GetIOBoard();
                    if (ret.Success) {
                        _board = ret.Message;
                    }
                } 

                return _board;
            }
        }
        public string Desc {
            set {
                _desc = value;
            }
            get {
                return _desc;
            }
        }
        public int Mod {
            set {
                _mod = value;
            }
            get {
                return _mod;
            }
        }
        public int Index {
            set {
                _index = value;
            }
            get {
                return _index;
            }
        }
        public bool IsOutPut { 
            set {
                _isoutput = value;
            }
            get {
                return _isoutput;
            }
        }
        public bool ShowIn {
            set {
                _showin = value;
            }
            get {
                return _showin;
            }
        }
        public bool ShowOut {
            set {
                _showout = value;
            }
            get {
                return _showout;
            }
        }

        public bool Save {
            set {
                if (!string.IsNullOrEmpty(_name)
                    && !string.IsNullOrEmpty(_board)
                    && !string.IsNullOrEmpty(_desc)
                    && _mod >=0 
                    && _index >= 0) {

                    var tools = new UtilsTools();
                    var driver = tools.GetDatabaseDriver();

                    if (driver != null) {
                        driver.InsertIO(new ParamValue("IOName", _name),
                            new ParamValue("Board", _board),
                            new ParamValue("Mod", _mod),
                            new ParamValue("Index", _index),
                            new ParamValue("IsOutPut", _isoutput),
                            new ParamValue("Desc", _desc));
                    }
                }
            }
        }
        public bool Delete { 
            set {
                if (!string.IsNullOrEmpty(_name)) {
                    var tools = new UtilsTools();
                    var driver = tools.GetDatabaseDriver();

                    if (driver != null)
                    {
                        driver.DeleteIO(new ParamValue("IOName", _name));
                    }
                }
                //ParamValue[] pa = {    
                //    new ParamValue("IOName", _name)    
                //};

                //CallHandle hook = CallBack("DeleteIO", pa);
                //if (hook != null) {
                //    hook.call(hook.obj);
                //}
            }
        }

        public bool LoadIO {
            set {


                var tools = new UtilsTools();
                var driver = tools.GetDatabaseDriver();
                var IoMsg = new ParamValue("IoMsg", "  ");

                if (driver != null) {
                    driver.GetIOConfig(
                        IoMsg,
                        new ParamValue("IOName", _name),
                        new ParamValue("Mod", _mod),
                        new ParamValue("IsOutput", (ShowOut && ShowIn) ? 0 : (ShowOut ? 1 : 2))
                        );
                }

                if (!string.IsNullOrEmpty(IoMsg)) {
                    _ios = JsonConvert.DeserializeObject<List<IoModle>>(IoMsg);
                }
            }
        }

        public List<IoModle> IOMsgs { 
            get {
                return _ios;
            } 
        }
    }
}
