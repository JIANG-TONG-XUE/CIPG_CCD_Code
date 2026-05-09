using EvtApp.Execption;
using EvtApp.Tools;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller.Drivers {

    [Bean(Type = typeof(IDeviceDriver), Name = "BarometerDriver", LifeTime = LifeTime.Transient)]
    [Param("Port", DataType.String, "COM3", Description = "The Port of BarometerDriver")]
    [Param("BaudRate", DataType.Int32, 9600, Description = "The BaudRate of BarometerDriver")]
    public class BarometerDriver : DeviceDriver {

        private string _Port;
        private int _BaudRate;
        private SerialPort sp = null;
        protected virtual bool Available => (sp?.BytesToRead ?? 0) > 0;
        protected bool Opened => sp?.IsOpen ?? false;

        public BarometerDriver() {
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
                Log.LogError($"BarometerDriver Connect Error,{ex}");
            }
        }
        public override void Disconnect() {
            try {
                sp.Close();
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                Log.LogError($"BarometerDriver Disconnect Error,{ex}");
            }
        }
        public override void Dispose() {
            try {
                //Do Nothing
            } catch (Exception ex) {
                Log.LogError($"BarometerDriver Dispose Error,{ex}");
            }
        }
        public override void EmcStop() {
            //Do Nothing
        }

        [DriverHandler("GetBarometricvalue","获取气压数据")]
        [Param("Channel", DataType.String, "1")]
        [Param("K", DataType.String, "50")]
        [Param("B", DataType.String, "-150.7")]
        public DriverHandlerResult GetBarometricvalue(ParamValue Channel, ParamValue K, ParamValue B) {

            try {

                //2330310D注:为ASCII码形式的命令
                int channel = int.Parse(Channel);
                double ki = double.Parse(K);
                double bi = double.Parse(B);

                byte[] cmd = new byte[] { 0x23, 0x30, 0x31, 0x0D };
                sp.Write(cmd, 0, cmd.Length);

                DateTime beginTime = DateTime.Now;
                var Timeout = 1500;

                while (!Available) {
                    
                    if (!Opened) {
                        throw new ObjectDisposedException(this.GetType().Name, $"serial port {_Port} disposed");
                    }

                    if ((DateTime.Now - beginTime).TotalMilliseconds > Timeout) {
                        throw new TimeoutException($"read timeouted({Timeout})");
                    }

                    Task.Delay(20).Wait();
                }

                var available = sp.BytesToRead;
                byte[] buffer = new byte[available];
                var readSize = 0;

                while (readSize < available) {

                    var readLeng = sp.Read(buffer, readSize, buffer.Length);
                    if (readLeng == 0) {
                        break;
                    }
                    readSize += readLeng;
                }

                String RecvDataText = null;
                for (int i = 0; i < buffer.Length; i++) {
                    RecvDataText += (buffer[i].ToString("X2"));
                }
                sp.DiscardInBuffer();

                //string logData = RecvDataText;
                //logData = "气压表接收：" + logData;
                //Log.LogInfo(logData);

                int begin = 1;
                List<byte[]> datas = new List<byte[]>();
                var dataStrs = new List<string>();
                for (int i = 0; i < 8; i++) {
                    
                    byte[] data = new byte[7];
                    Array.Copy(buffer, begin, data, 0, 7);
                    datas.Add(data);
                    begin = begin + 7;
                    string a = Encoding.ASCII.GetString(data);
                    //double b = Convert.ToDouble(a);
                    //double b = double.TryParse(a);
                    dataStrs.Add(a);
                }

                //string temp = dataStrs[4].Substring(1);
                //double aInt = Convert.ToDouble(temp);
                //double value = aInt * ki + bi;

                string temp = dataStrs[4].Substring(1);
                double aInt;
                double value = 0;
                if (double.TryParse(temp, out aInt))
                {
                    value = aInt * ki + bi;
                    return new DriverHandlerResult(true, value.ToString(), value);
                }


                return new DriverHandlerResult(true, value.ToString(), value);
            } catch (Exception ex) {

                //ErrHandle.ReportWarn(ex);
                Log.LogError("[GetBarometricvalue]异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"[GetBarometricvalue]异常:" + ex.ToString());
            }

        }
    }
}
