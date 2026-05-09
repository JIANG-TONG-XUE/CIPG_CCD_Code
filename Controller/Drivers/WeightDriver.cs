using EvtApp.Controller.Bus;
using EvtApp.Execption;
using EvtApp.Tools;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Drivers {

    [Bean(Type = typeof(IDeviceDriver), Name = "WeightDriver", LifeTime = LifeTime.Transient)]
    [Param("Port", DataType.String, "COM3", Description = "The Port of The WeightDriver")]
    [Param("BaudRate", DataType.Int32, 19200, Description = "The BaudRate of WeightDriver")]
    [Param("TimeOut", DataType.Int32, 1500, Description = "The TimeOut of WeightDriver")]
    public class WeightDriver : DeviceDriver {

        private string com = "";
        private int baudrate = 115200;
        private SerialPort sp = null;
        private int Timeout = 1500;
   

        public WeightDriver() {

            base.DriverType = DriverType.WeightContrller;
        }

        public override void Initialize(IDriverModel model) {

            base.Initialize(model);
            this.com = model.Param("Port").Val<string>();
            this.baudrate = model.Param("BaudRate").Val<int>();
            this.Timeout = model.Param("TimeOut").Val<int>();
        }
        public override void Connect() {
            try {

                if (!string.IsNullOrEmpty(com)) {
                    
                    if (sp == null) {

                        sp = new SerialPort();
                        sp.PortName = this.com;
                        sp.BaudRate = this.baudrate;
                        sp.StopBits = StopBits.One;
                        sp.DataBits = 8;
                        sp.Parity = Parity.None;
                        sp.ReadTimeout = -1;
                        sp.RtsEnable = true;
                    }
                    sp.Open();
                }

                Connected = true;

            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                Log.LogError($"EvtDriver Connect Error,{ex}");
            }
        }
        public override void Disconnect() {
            try {

                sp?.Close();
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
                        TimeSpan timeout = TimeSpan.FromMilliseconds(Timeout);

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
                            //Log.LogInfo($"接收数据：{msg}");
                            break;

                        }
                        else
                        {
                            // 超时处理
                            Log.LogError("称重发送命令超时，正在尝试重新发送");
                            retryCount--;
                        }
                    }
                    catch (Exception ex)
                    {

                        Log.LogError("称重发送命令错误" + ex.ToString());
                        retryCount--;
                    }
                }

                if (retryCount == 0 && !success)
                {

                    Log.LogError("称重发送命令失败");
                }
            }
            else
            {
                MessageBox.Show("称重已经被关闭了。");
                Log.LogError("称重已经被关闭了。");
            }
        }

        [DriverHandler("GetWeight")]
        public IDriverHandlerResult GetWeight() {

            var tools = new UtilsTools();
            var RecvDataText = "";
            byte[] cmd1 = new byte[] { 0x01, 0x03, 0x00, 0x00, 0x00, 0X08 };

            List<double> weightdata = new List<double>();

            try {
                // 计算 CRC16 校验，确保其结果符合大端字节序
                var cmd = UtilsTools.GetCRC16(cmd1);

                ReadResponse(cmd, ref RecvDataText);
                if (RecvDataText.Length >= 38)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        var data = RecvDataText.Substring(6 + i * 8, 8);
                        double c = 1000;
                        //刷新采样值
                        weightdata.Add(Convert.ToInt32(data, 16) / c);
                    }
                }

                return new DriverHandlerResult(true, JsonConvert.SerializeObject(weightdata));
            }
            catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }
    
        
    }
}
