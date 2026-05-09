using EvtApp.Execption;
using EvtApp.Tools;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EvtApp.Controller.Drivers {
    
    [Bean(Type = typeof(IDeviceDriver), Name = "FrequencyTransformerDriver", LifeTime = LifeTime.Transient)]
    [Param("Port", DataType.String, "COM3", Description = "The Port of FrequencyTransformerDriver")]
    [Param("BaudRate", DataType.Int32, 115200, Description = "The BaudRate of FrequencyTransformerDriver")]
    public class FrequencyTransformerDriver : DeviceDriver {
        
        private string _Port;
        private int _BaudRate;
        private SerialPort sp = null;

        public FrequencyTransformerDriver() {
            base.DriverType = DriverType.FrequencyTransformer;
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
                    sp.RtsEnable = true;
                }

                sp.Open();
                Connected = true;

            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                Log.LogError($"FrequencyTransformerDriver Connect Error,{ex}");
            }
        }
        public override void Disconnect() {
            try {
                sp.Close();
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                Log.LogError($"FrequencyTransformerDriver Disconnect Error,{ex}");
            }
        }
        public override void Dispose() {
            try {
                //Do Nothing
            } catch (Exception ex) {
                Log.LogError($"FrequencyTransformerDriver Dispose Error,{ex}");
            }
        }
        public override void EmcStop() {
            //Do Nothing
        }


        [DriverHandler("SetFrequency")]
        [Param("Frequency", DataType.String, "1111")]
        public DriverHandlerResult SetFrequency(ParamValue Frequency) {

            try {

                var frequency = int.Parse(Frequency);
                byte[] bs = new byte[2];
                bs[0] = (byte)(frequency >> 8);
                bs[1] = (byte)(frequency & 0xff);
                byte[] readyCmd = { 0x01, 0x06, 0x20, 0x01, bs[0], bs[1] };

                var bytes = UtilsTools.GetCRC16(readyCmd);
                sp?.Write(bytes, 0, bytes.Length);

                Log.LogDebug($"设置变频：{Frequency}");

                return new DriverHandlerResult(true, $"SetCommad:{Frequency} Succeed !!!");
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                Log.LogError("[MdpwDriver SetCommad]异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"[MdpwDriver SetCommad]异常:" + ex.ToString());
            }

        }
    }
}
