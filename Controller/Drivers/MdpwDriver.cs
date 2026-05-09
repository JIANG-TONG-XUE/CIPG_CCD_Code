using EvtApp.Execption;
using hzevt.Public.Model.Model;
using Newtonsoft.Json;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EvtApp.Controller.Drivers {

    [Bean(Type = typeof(IDeviceDriver), Name = "MdpwDriver", LifeTime = LifeTime.Transient)]
    [Param("Port", DataType.String, "COM3", Description = "The Port of MdpwDriver")]
    [Param("BaudRate", DataType.Int32, 115200, Description = "The BaudRate of MdpwDriver")]
    public class MdpwDriver : DeviceDriver {

        private string _Port;
        private int _BaudRate;
        private SerialPort sp = null;

        public MdpwDriver() {
            base.DriverType = DriverType.Mdpw;
        }

        public override void Initialize(IDriverModel model) {
            
            base.Initialize(model);
            this._Port = model.Param("Port").Val<string>();
            this._BaudRate = model.Param("BaudRate").Val<int>();
        }
        public override void Connect() {
            try {
                
                if (sp == null) {
                    
                    sp = new SerialPort();
                    sp.PortName = this._Port;
                    sp.BaudRate = this._BaudRate;
                    sp.StopBits = StopBits.One;
                    sp.DataBits = 8;
                    sp.Parity = Parity.None;
                    sp.ReadTimeout = -1;
                    //sp.RtsEnable = true;
                }

                sp.Open();
                Connected = true;
            
            }
            catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                Log.LogError($"EvtDriver Connect Error,{ex}");
            }
        }
        public override void Disconnect() {
            try {
                for (int i = 0; i < 10; i++)
                {

                    try
                    {
                        var ret = DLightControl(new ParamValue("Cmd", i.ToString()),
                            new ParamValue("Cmd", "0"),
                            new ParamValue("Cmd", "0"));
                    }
                    catch (Exception)
                    {

                    }
                }

                sp.Close();
            } 
            catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                Log.LogError($"EvtDriver Disconnect Error,{ex}");
            }
        }
        public override void Dispose() {
            try {
                //Do Nothing
            } 
            catch (Exception ex) {
                Log.LogError($"EvtDriver Dispose Error,{ex}");
            }
        }
        public override void EmcStop() {
            //Do Nothing
        }

        [DriverHandler("SetCommad")]
        [Param("Cmd", DataType.String, "A9,0B,00,C2,00", "A9:;0B;")]
        public DriverHandlerResult SetCommad(ParamValue Cmd) {

            try {
                
                byte[] bytes = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
                byte result = 0;
                
                var temp = Cmd.Value.Split(',');
                if (temp.Length != 5) { 
                    
                    return new DriverHandlerResult(false, "参数不合法!!!");
                }

                for (int i = 0; i < temp.Length; i++) {
                    
                    bytes[i] = Convert.ToByte(temp[i], 16);
                    result ^= bytes[i];
                }

                bytes[5] = result;
                sp.Write(bytes, 0, bytes.Length);
                Log.LogInfo($"发送：{Cmd}");
                Thread.Sleep(100);
               
                return new DriverHandlerResult(true, $"SetCommad:{Cmd} Succeed !!!");
            } 
            catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                Log.LogError("[MdpwDriver SetCommad]异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"[MdpwDriver SetCommad]异常:" + ex.ToString());
            }

        }

        [DriverHandler("DLightControl", "光源控制")]
        [Param("Channel", DataType.String, "1")]
        [Param("Enable", DataType.String, "1")]
        [Param("LightPower", DataType.String, "35")]
        public DriverHandlerResult DLightControl( ParamValue Channel, ParamValue Enable, ParamValue LightPower)
        {
            try
            {
                byte result = 0;
                var enable = int.Parse(Enable.Value);
                var temp = int.Parse(Channel);
                if (temp > 0 && temp < 5)
                {
                    byte ch = 0;
                    switch (temp)
                    {
                        case 1:
                            ch = 0x0B;
                            break;
                        case 2:
                            ch = 0x0C;
                            break;
                        case 3:
                            ch = 0X0D;
                            break;
                        case 4:
                            ch = 0X0E;
                            break;

                        default:
                            throw new Exception("参数不合法");
                    }

                    byte power = Convert.ToByte(LightPower.Value);
                    byte stat = (enable == 1) ? (byte)0x00 : (byte)0x01;
                    var cmd = new byte[] { 0xA9, ch, stat, power, 0x00, 0x0 }; //$"{0xA9},{ch},{stat},{power},00";

                    for (int index = 0; index < 5; index++)
                    {
                        result ^= cmd[index];
                    }

                    cmd[5] = result;

                    sp.Write(cmd, 0, cmd.Length);
                    Log.LogInfo($"发送：{cmd[0]},{cmd[1]},{cmd[2]},{cmd[3]},{cmd[4]},{cmd[5]}");

                    Thread.Sleep(100);
                }

                return new DriverHandlerResult(true, $"DLightControl SetCommad Success!!!");
            }
            catch (Exception ex)
            {

                ErrHandle.ReportWarn(ex);
                Log.LogError("[MdpwDriver DLightControl]异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"[MdpwDriver DLightControl]异常:" + ex.ToString());
            }
        }
    }
}
