using EvtApp.Controller.Bus;
using EvtApp.Execption;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Drivers
{
    [Bean(Type = typeof(IDeviceDriver), Name = "AngleDriver", LifeTime = LifeTime.Transient)]
    [Param("Port", DataType.String, "COM1", Description = "serial port name")]
    [Param("BaudRate", DataType.Int32, 9600, Description = "serial port communication baudrate")]
    [Param("Timeout", DataType.Int32, 1500, Description = "modbus command response read timeout(ms)")]
    public class AngleDriver : DeviceDriver
    {
        private string _port;
        private int _baudrate;
        private int _timeout;
        private SerialPort sp = null;

        public AngleDriver()
        {
            base.DriverType = DriverType.AngleDriver;
        }

        public override void Initialize(IDriverModel model)
        {

            base.Initialize(model);

            _port = model.Param("Port").Val<string>();
            _baudrate = model.Param("BaudRate").Val<int>();
            _timeout = model.Param("Timeout");

        }
        public override void Connect()
        {

            try
            {
                sp = new SerialPort();
                sp.PortName = _port;    //设置串口名
                sp.BaudRate = _baudrate;    //设置串口的波特率
                sp.StopBits = StopBits.One;//设置停止位
                sp.DataBits = 8;    //设置数据位
                sp.Parity = Parity.Even;//设置校验
                sp.ReadTimeout = -1;    //设置超时读取时间
                sp.RtsEnable = true;
                sp.Open();

                Connected = true;
            }
            catch (Exception ex)
            {

                Log.LogError($"AngleDriver Connect Error,{ex}");
                throw ex;
            }
        }
        public override void Disconnect()
        {
            try
            {
                sp?.Close();
                Connected = false;
            }
            catch (Exception ex)
            {
                Log.LogError($"AngleDriver Disconnect Error,{ex}");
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
                Log.LogError($"AngleDriver Dispose Error,{ex}");
            }
        }
        public override void EmcStop()
        {

            //Do Nothing
        }

        private void ReadResponse(byte[] cmd, ref string msg)
        {

            if (this.Connected)
            {

                int retryCount = 3; // 设置重试次数
                bool success = false;

                while (retryCount > 0 && !success)
                {

                    try
                    {

                        sp.Write(cmd, 0, cmd.Length);
                        success = true;

                        //设置超时时间
                        DateTime startTime = DateTime.Now;
                        TimeSpan timeout = TimeSpan.FromMilliseconds(_timeout);

                        //等待接收响应
                        while (sp.BytesToRead == 0 && DateTime.Now - startTime < timeout)
                        {
                            Thread.Sleep(10);
                        }

                        //等待接收完成
                        Thread.Sleep(30);

                        if (sp.BytesToRead > 0)
                        {

                            var RecvDataText = "";

                            // 读取并处理响应数据
                            Byte[] ReceivedData = new Byte[sp.BytesToRead];
                            sp.Read(ReceivedData, 0, ReceivedData.Length);
                            for (int i = 0; i < ReceivedData.Length; i++)
                            {
                                RecvDataText += (ReceivedData[i].ToString("X2"));
                            }

                            sp.DiscardInBuffer();
                            msg = RecvDataText;
                            break;

                        }
                        else
                        {
                            // 超时处理
                            //Log.LogError("编码器发送命令超时，正在尝试重新发送");
                            retryCount--;
                        }
                    }
                    catch (Exception ex)
                    {

                        //Log.LogError("编码器发送命令错误" + ex.ToString());
                        retryCount--;
                    }
                }

                if (retryCount == 0 && !success)
                {

                    //Log.LogError("静电仪发送命令失败");
                }
            }
            else
            {
                MessageBox.Show("编码器已经被关闭了。");
                Log.LogError("编码器已经被关闭了。");
            }


        }



        [DriverHandler("GetAngle", "获取编码器角度")]
        [Param("cdt", DataType.String, "360;4096;100")]
        public IDriverHandlerResult GetAngle(ParamValue cdt)
        {

            try
            {

                string x = "0", y = "0";
                List<byte[]> cmds = new List<byte[]>();
                cmds.Add(new byte[] { 0x01, 0x03, 0x00, 0x00, 0x00, 0x02, 0xC4, 0x0B });
                cmds.Add(new byte[] { 0x03, 0x03, 0x00, 0x00, 0x00, 0x02, 0xC5, 0xE9 });
                var RecvDataText = "";

                var cdts = cdt.ToString().Split(';');

                double c = double.Parse(cdts[0]);
                double d = double.Parse(cdts[1]);
                double t = double.Parse(cdts[2]);

                foreach (var cmd in cmds) {
                    
                    ReadResponse(cmd, ref RecvDataText);
                    if (RecvDataText.Length >= 10)
                    {
                        var EncoderID = RecvDataText.Substring(0, 2);
                        var tempdata = RecvDataText.Substring(6, 8);
                        var data = Convert.ToInt32((Convert.ToInt32(tempdata, 16) * c / d) * 100) / t;

                        if (EncoderID == "01")
                        {

                            x = data.ToString();
                        }
                        else if (EncoderID == "03")
                        {
                            y = data.ToString();
                        }

                    }
                }

                return new DriverHandlerResult(true, $"{x};{y}");
            }
            catch (Exception ex)
            {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }
    }

}
