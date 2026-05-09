using EvtApp.Execption;
using EvtApp.modle.ScrewData;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EvtApp.Controller.Drivers {

    [Bean(Type = typeof(IDeviceDriver), Name = "SpotcheckDriver", LifeTime = LifeTime.Transient)]
    [Param("Port", DataType.String, "COM3", Description = "The Port of SpotcheckDriver")]
    [Param("BaudRate", DataType.Int32, 9600, Description = "The BaudRate of SpotcheckDriver")]
    public class SpotcheckDriver : DeviceDriver {

        private string _Port;
        private int _BaudRate;
        private SerialPort sp = null;

        public SpotcheckDriver() {
            base.DriverType = DriverType.Spotcheck;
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
                Log.LogError($"EvtDriver Connect Error,{ex}");
            }
        }
        public override void Disconnect() {
            try {
                sp.Close();
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                Log.LogError($"EvtDriver Disconnect Error,{ex}");
            }
        }
        public override void Dispose() {
            try {
                //Do Nothing
            } catch (Exception ex) {
                Log.LogError($"EvtDriver Dispose Error,{ex}");
            }
        }
        public override void EmcStop() {
            //Do Nothing
        }


        [DriverHandler("SetKeepMode","设置保持模式")]
        public DriverHandlerResult SetKeepMode() {

            try {

                byte[] bytes = new byte[] { 0x85, 0x13, 0x03, 0x95 };

                sp.Write(bytes, 0, bytes.Length);
                
                return new DriverHandlerResult(true, $"SetKeepMode Succeed !!!");
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                Log.LogError("[SpotcheckDriver SetKeepMode]异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"[SpotcheckDriver SetKeepMode]异常:" + ex.ToString());
            }

        }

        [DriverHandler("GetCheckResult", "获取点检数据结果")]
        [Param("Pest", DataType.String, "1")]
        public DriverHandlerResult GetCheckResult(ParamValue Pest) {

            try {

                var opdata = new OpReturnData();
                byte[] bytes = new byte[] { 0x85, 0x13, 0x01, 0x97 };
                sp.Write(bytes, 0, bytes.Length);

                Thread.Sleep(1000);
                
                byte[] buffer = new byte[9]; // 接收缓冲区
                int bytesRead = sp.Read(buffer, 0, buffer.Length); // 读取串口返回的数据
                byte[] receiveData = new byte[bytesRead];
                Array.Copy(buffer, receiveData, bytesRead);
                string asciiString = Encoding.ASCII.GetString(receiveData); // 将接收到的字节转化为对应的ASCII字符
                decimal num;
                if (asciiString.Length >= 8) {
                    decimal.TryParse(asciiString.Substring(4, 4), out num);
                    opdata.Torque = (num /= 1000).ToString();
                }

                opdata.PestStr = Pest;
                opdata.ProductSn = "ASSEMBLE-SPOTCHECK";
                opdata.Mo = "ASSEMBLE-SPOTCHECK";
                opdata.Num = "0";
                opdata.Time = DateTime.Now.ToString();

                return new DriverHandlerResult(true, $"GetCheckResult Succeed !!!");
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                Log.LogError("[SpotcheckDriver GetCheckResult]异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"[SpotcheckDriver GetCheckResult]异常:" + ex.ToString());
            }

        }
    }
}

