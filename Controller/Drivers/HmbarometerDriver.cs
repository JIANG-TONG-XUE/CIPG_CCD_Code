using EvtApp.Execption;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller.Drivers
{

    [Bean(Type = typeof(IDeviceDriver), Name = "HmbarometerDriver", LifeTime = LifeTime.Transient)]
    [Param("BarometerPort", DataType.String, "COM3", Description = "The Port of BarometerDriver")]
    [Param("BarometerAddr", DataType.Int32, 1, Description = "The Address of BarometerDriver")]
    [Param("BaudRate", DataType.Int32, 115200, Description = "The BaudRate of BarometerDriver")]
    [Param("TimeOut", DataType.Int32, 3000, Description = "The TimeOut of BarometerDriver")]
    public class HmbarometerDriver : DeviceDriver
    {

        private string _Port;
        private int _BaudRate;
        private SerialPort sp = null;
        private int ID = 0;
        private int _TimeOut = 3000;

        public HmbarometerDriver()
        {
            base.DriverType = DriverType.Barometer;
        }

        public override void Initialize(IDriverModel model)
        {

            base.Initialize(model);
            this._Port = model.Param("Port").Val<string>();
            this._BaudRate = model.Param("BaudRate").Val<int>();
            this._TimeOut = model.Param("TimeOut").Val<int>();
        }

        public override void Connect()
        {
            try
            {

                if (sp == null)
                {

                    sp = new SerialPort();
                    sp.PortName = _Port;    //设置串口名
                    sp.BaudRate = _BaudRate;    //设置串口的波特率
                    sp.StopBits = StopBits.One;//设置停止位
                    sp.DataBits = 8;    //设置数据位
                    sp.Parity = Parity.Space;//设置校验
                    sp.ReadTimeout = -1;    //设置超时读取时间
                    sp.RtsEnable = true;
                    sp.ParityReplace = Convert.ToByte(10);
                }

                sp?.Open();
                Connected = true;
            }
            catch (Exception ex)
            {

                ErrHandle.ReportWarn(ex);
                Log.LogError($"BarometerDriver Connect Error,{ex}");
            }
        }

        public override void Disconnect()
        {
            try
            {
                sp.Close();
            }
            catch (Exception ex)
            {

                ErrHandle.ReportWarn(ex);
                Log.LogError($"BarometerDriver Disconnect Error,{ex}");
            }
        }

        public override void Dispose()
        {
            try
            {
                //Do Nothing
            }
            catch (Exception ex)
            {
                Log.LogError($"BarometerDriver Dispose Error,{ex}");
            }
        }

        public override void EmcStop()
        {
            //Do Nothing
        }

    }
}
