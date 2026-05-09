using EvtApp.Common;
using EvtApp.Controller;
using EvtApp.Controller.Register;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.UiModle.DtweekModle {
    public class DriverToolsModle : MainCore {

        private static List<CallHandle> calls = new List<CallHandle>();
        private static List<string> _devices;
        private static string _selectdevice;

        private List<ParamModel> _Params { set; get; }
        public DriverHandler SelectDriver { set; get; }
        public List<string> Devices {
            set {
                _devices = value;
            }
            get {

                try
                {
                    ParamValue[] pa = {
                        new ParamValue("DevicesList", "Null")
                    };

                    CallHandle hook = CallBack("GetDevicesList", pa);
                    if (hook != null)
                    {
                        hook.call(hook.obj);
                    }

                    var str = "";
                    for (int i = 0; i < pa.Length; i++)
                    {
                        str += pa[i];
                    }

                    if (!string.IsNullOrEmpty(str))
                    {
                        _devices = JsonConvert.DeserializeObject<List<string>>(str);
                    }
                }
                catch (Exception) { 
                
                }

                if (_devices == null) {

                    _devices = new List<string>();
                    foreach (var d in InitDrivices) {
                        _devices.Add(d.Key);
                    }
                }

                return _devices;
            }
        }

        public List<string> Drivers = new List<string>();

        public string SelectDevice {
            set {

                _selectdevice = value;

                Drivers.Clear();
                if (InitDrivices.ContainsKey(value)) {

                    var msg = InitDrivices[value].Split(';');
                    for (int i = 0; i < RegisterMethods.DriverHandlers.Count; i++)
                    {
                        if (RegisterMethods.DriverHandlers[i].DriverName == msg[1])
                        {
                            Drivers.Add(RegisterMethods.DriverHandlers[i].HandlerName);
                        }
                    }
                }
                else {

                    try
                    {
                        ParamValue[] pa = {
                            new ParamValue("Drivice", _selectdevice)
                        };

                        CallHandle hook = CallBack("GetDevDriver", pa);
                        if (hook != null)
                        {
                            hook.call(hook.obj);
                        }

                        var str = "";
                        for (int i = 0; i < pa.Length; i++)
                        {
                            str += pa[i];
                        }

                        if (!string.IsNullOrEmpty(str))
                        {
                            var msg = str.Split(';');
                            for (int i = 0; i < RegisterMethods.DriverHandlers.Count; i++)
                            {
                                if (RegisterMethods.DriverHandlers[i].DriverName == msg[1])
                                {
                                    Drivers.Add(RegisterMethods.DriverHandlers[i].HandlerName);
                                }
                            }
                        }

                    }
                    catch (Exception)
                    {

                    }
                }

            }
            get {
                return _selectdevice;
            }
        }
        public string Handle {
            set {

                SelectDriver = null;

                if (!string.IsNullOrEmpty(_selectdevice) && !string.IsNullOrEmpty(value)) {
                    
                    //Ge tDriver
                    var driver = Driver(_selectdevice);
                    for (int i = 0; i < DriverHandlers.Count; i++) {
                        if (DriverHandlers[i].DriverName == driver.Name
                            && DriverHandlers[i].HandlerName == value) {
                            SelectDriver = DriverHandlers[i];
                            break;
                        }
                    }
                }
            }
        }
        
        public string ReslutMsg { set; get; }
        public string RunCmd { 
            set {
                if (SelectDriver!= null) {
                    List<ParamValue> pa = new List<ParamValue>();
                    var msg = JsonConvert.DeserializeObject<List<ParamModel>>(value);
                    for (int i =0; i < msg.Count; i++) {
                        pa.Add(new ParamValue(msg[i].Identify,msg[i].Value));
                    }
                    
                    var m = (IDriverHandlerResult)SelectDriver.Handler.Invoke(
                        SelectDriver.Driver, pa.ToArray());
                    ReslutMsg = $"结果：{m.Success}。详细：{m.Message}";
                }
            }
        }
    }
}
