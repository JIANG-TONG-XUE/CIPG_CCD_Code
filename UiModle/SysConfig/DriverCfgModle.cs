using EvtApp.Common;
using EvtApp.Controller;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.UiModle.SysConfig {
    public class DriverCfgModle: MainCore {
        
        private static List<string> _devices;
        private static string _devtype = "";
        private static string _selectdevice = "";
        private static string _deletedevice = "";
        private List<ParamModel> _params;
        private bool _save = false;

        public List<string> Devices { 
            set {
                _devices = value;
            }
            get {

                ParamValue[] pa = {
                    new ParamValue("DevicesList", " ")
                };

                CallHandle hook = CallBack("GetDevicesList",pa);
                if (hook!=null) {
                    hook.call(hook.obj);
                }

                var str = "";
                for (int i = 0; i < pa.Length; i++) {
                    str += pa[i];
                }

                if (!string.IsNullOrEmpty(str) && str.Length > 2) {
                    _devices = JsonConvert.DeserializeObject<List<string>>(str);
                }

                return _devices;
            }
        }
        public string DriverType {
            set {
                _devtype = value;
            }
            get {
                return _devtype;
            }
        }
        public List<ParamModel> Params {
            set {
                _params = value;
            }
            get {
                return _params;
            }
        }
        public string SelectDevice { 
            set {
                if (!Save) {
                    _selectdevice = value;

                    ParamValue[] pa = {
                    new ParamValue("Drivice", _selectdevice),
                    new ParamValue("Params", "Null")
                    };

                    CallHandle hook = CallBack("GetDevicesConfig", pa);
                    if (hook != null) {
                        hook.call(hook.obj);
                    }

                    var str = "";
                    for (int i = 1; i < pa.Length; i++) {
                        str += pa[i];
                    }

                    if (!string.IsNullOrEmpty(str) && str.Length > 10) {
                        Params = JsonConvert.DeserializeObject<List<ParamModel>>(str);
                    }
                }

            }
            get {
                return _selectdevice;
            }
        }
        public string DeleteDevice {
            set {
                if (!string.IsNullOrEmpty(value)) {
                    _deletedevice = value;
                    ParamValue[] pa = {
                        new ParamValue("Drivice", _deletedevice)
                    };

                    CallHandle hook = CallBack("DeleteDevice", pa);
                    if (hook != null) {
                        hook.call(hook.obj);
                    }
                }
            }
            get {
                return _deletedevice;
            }
        }

        public bool Save {
            set {
                if (!_save) {

                    _save = value;

                    ParamValue[] pa = {
                    new ParamValue("Drivice", _selectdevice),
                    new ParamValue("DriverType", _devtype),
                    new ParamValue("Params", JsonConvert.SerializeObject(_params))
                    };


                    CallHandle hook = CallBack("UpdateDevicesInfo", pa);
                    if (hook != null) {
                        hook.call(hook.obj);
                    }

                    _save = false;
                }
            }

            get {
                return _save;
            }
        }
    }
}
