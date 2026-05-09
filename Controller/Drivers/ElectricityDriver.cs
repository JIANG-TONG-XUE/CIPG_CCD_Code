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
    [Bean(Type = typeof(IDeviceDriver), Name = "ElectricityDriver", LifeTime = LifeTime.Transient)]
    [Param("ElecPort", DataType.String, "COM3", Description = "The Port of ElectricityDriver")]
    [Param("ElecAddr", DataType.Int32, 1, Description = "The Address of ElectricityDriver")]
    [Param("BaudRate", DataType.Int32, 9600, Description = "The BaudRate of ElectricityDriver")]
    [Param("TimeOut", DataType.Int32, 3000, Description = "The TimeOut of ElectricityDriver")]
    public class ElectricityDriver : DeviceDriver {

        private string _Port;
        private int _BaudRate;
        private SerialPort sp = null;
        private int ID = 0;
        private int _TimeOut = 3000;

        public ElectricityDriver()
        {
            base.DriverType = DriverType.Electricity;
        }

        public override void Initialize(IDriverModel model)
        {

            base.Initialize(model);
            this._Port = model.Param("ElecPort").Val<string>();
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
                    sp.Parity = Parity.None;//设置校验
                    sp.ReadTimeout = -1;    //设置超时读取时间
                    sp.RtsEnable = true;
                    sp.ReadTimeout = -1;
                    sp.ParityReplace = Convert.ToByte(10);
                }

                sp?.Open();
                Connected = true;
            }
            catch (Exception ex)
            {

                ErrHandle.ReportWarn(ex);
                Log.LogError($"ElectricityDriver Connect Error,{ex}");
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
                Log.LogError($"ElectricityDriver Disconnect Error,{ex}");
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
                Log.LogError($"ElectricityDriver Dispose Error,{ex}");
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
                        TimeSpan timeout = TimeSpan.FromMilliseconds(_TimeOut);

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
                            //Log.LogError("静电仪发送命令超时，正在尝试重新发送");
                            retryCount--;
                        }
                    }
                    catch (Exception ex)
                    {

                        //Log.LogError("静电仪发送命令错误" + ex.ToString());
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
                MessageBox.Show("静电仪已经被关闭了。");
                //Log.LogError("静电已经被关闭了。");
            }
        }

        [DriverHandler("ReadElecStatAndAirPressure", "读取静电状态与气压表值")] 
        public IDriverHandlerResult ReadElecStatAndAirPressure()
        {

            try
            {
                var ElectrostaticStat = "异常";
                var AirPressure = 0;
                string RecvDataText = "";

                if (this.Connected)
                {
                    //修改
                    sp.BaudRate = 9600;
                    byte[] sendData = new byte[] { 0X3A, 0X00, 0X02, 
                        0X00, 0X01, 0X0A, 0X52, 0X00, 0X01, 0X01, 0X9B };
                    ReadResponse(sendData, ref RecvDataText);
                    if (RecvDataText.Length == 34)
                    {
                        var ElectrostaticValue = RecvDataText.Substring(22, 4);
                        string State1 = RecvDataText.Substring(20, 2);
                        string State2 = RecvDataText.Substring(26, 2);
                        if (State1 == "00" || State2 == "00")
                        {
                            ElectrostaticStat = "正常";
                        }
                        else
                        {
                            if (State1 == "01" || State2 == "01" || State1 == "02" || State2 == "02")
                            {
                                ElectrostaticStat = "报警";
                            }
                            else
                            {
                                if (State1 == "03" || State2 == "03")
                                {
                                    ElectrostaticStat = "离线";
                                }
                            }
                        }

                    }

                    Thread.Sleep(200);
                    sp.BaudRate = 19200;
                    sendData = new byte[] { 85, 4, 0, 1, 0, 1, 109, 222 };
                    ReadResponse(sendData,ref RecvDataText);
                    if (RecvDataText.Length == 14)
                    {
                        int airPressure = Convert.ToInt32(RecvDataText.Substring(6, 4), 16);
                        AirPressure = airPressure;
                    }
                    return new DriverHandlerResult(true, $"{ElectrostaticStat};{AirPressure}");
                }

                return new DriverHandlerResult(false, "读取静电状态失败");

            }
            catch (Exception ex)
            {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

    }
}
