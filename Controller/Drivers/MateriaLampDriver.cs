using EvtApp.Execption;
using EvtApp.Tools;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Drivers {

    [Bean(Type = typeof(IDeviceDriver), Name = "MateriaLampDriver", LifeTime = LifeTime.Transient)]
    [Param("Port", DataType.String, "COM3", Description = "The Port of MateriaLampDriver")]
    [Param("LampCount", DataType.Int32, 7, Description = "The Port of MateriaLampDriver")]
    [Param("BaudRate", DataType.Int32, 115200, Description = "The BaudRate of MateriaLampDriver")]
    [Param("TimeOut", DataType.Int32, 3000, Description = "The TimeOut of MateriaLampDriver")]
    public class MateriaLampDriver : DeviceDriver {

        private string _Port;
        private int _BaudRate;
        private SerialPort sp = null;
        private int ID = 0;
        private int _TimeOut = 3000;
        public Dictionary<int, bool> keyValues = new Dictionary<int, bool>();
        private object lockobj = new object();

        private int SetId {
            set {

                if (0 != value) {
                    
                    ClearAddress();
                    UtilsTools.Delay(200);
                    SetAddress(value);
                }
            }
        }

        public int LmapCount = 7;
        public MateriaLampDriver() {
            base.DriverType = DriverType.MateriaLamp;
        }

        public override void Initialize(IDriverModel model) {

            base.Initialize(model);
            this._Port = model.Param("Port").Val<string>();
            this._BaudRate = model.Param("BaudRate").Val<int>();
            this._TimeOut = model.Param("TimeOut").Val<int>();
            this.LmapCount = model.Param("LampCount").Val<int>();
        }
        public override void Connect() {
            try {

                if (sp == null) {

                    sp = new SerialPort();
                    sp.PortName = _Port;    //设置串口名
                    sp.BaudRate = 38400;    //设置串口的波特率
                    sp.StopBits = StopBits.One;//设置停止位
                    sp.DataBits = 8;    //设置数据位
                    sp.Parity = Parity.Space;//设置校验
                    sp.ReadTimeout = -1;    //设置超时读取时间
                    sp.RtsEnable = true;
                    sp.ParityReplace = Convert.ToByte(10);
                }

                sp?.Open();
                Connected = true;

                for (int i = 0; i < LmapCount; i++) {
                    int time = 1 * 16 + 2;
                    ID = i + 1;
                    //SetId = ID;
                    SetOcclusionTime(time);
                    UtilsTools.Delay(100);
                }

                for (int i = 0; i < LmapCount; i++) {
                    int color = 7 * 16 + 1;
                    ID = i + 1;
                    SetOcclusionColor(color);
                    UtilsTools.Delay(100);
                }

            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                Log.LogError($"MateriaLampDriver Connect Error,{ex}");
            }
        }
        public override void Disconnect() {
            try {
                sp.Close();
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                Log.LogError($"MateriaLampDriver Disconnect Error,{ex}");
            }
        }
        public override void Dispose() {
            try {
                //Do Nothing
            } catch (Exception ex) {
                Log.LogError($"MateriaLampDriver Dispose Error,{ex}");
            }
        }
        public override void EmcStop() {
            //Do Nothing
        }

        private void SetOcclusionColor(int colorIndex) {
            var msg = "";
            byte[] readyCmd = { Convert.ToByte(ID), 0x06, 0x00, 0xCE, 0x00, Convert.ToByte(colorIndex) };
            SendCommand(readyCmd, ref msg);
        }

        private void SetOcclusionTime(int time) {
            var msg = "";
            byte[] readyCmd = { Convert.ToByte(ID), 0x06, 0x00, 0xD2, 0x00, Convert.ToByte(time) };
            SendCommand(readyCmd, ref msg);
        }
        private void ClearAddress() {
            var msg = "";
            byte[] readyCmd = { Convert.ToByte(ID), 0x06, 0x00, 0xC9, 0x00, 0x00 };
            SendCommand(readyCmd,ref msg);
        }
        private void SetAddress(int SetID) {

            var msg = "";
            byte[] readyCmd = { 0x00, 0x06, 0x00, 0xC9, 0x00, Convert.ToByte(SetID) };
            ID = SetID;
            SendCommand(readyCmd,ref msg);
        }
        private void SetLigthColor(int colorIndex) {

            var msg = "";
            byte[] readyCmd = { Convert.ToByte(ID), 0x06, 0x00, 0x03, Convert.ToByte(colorIndex), 0x50 };
            SendCommand(readyCmd,ref msg);
        }
        private void SetNumber(int number) {

            var msg = "";
            byte[] readyCmd = { Convert.ToByte(ID), 0x06, 0x00, 0x04, 0x00, Convert.ToByte(number) };
            SendCommand(readyCmd,ref msg);
        }
        private void ClearData() {

            var msg = "";
            byte[] readyCmd = { Convert.ToByte(ID), 0x06, 0x00, 0x01, 0x00, 0x00 };
            SendCommand(readyCmd,ref msg);
        }
        private void SendCommand(byte[] readyCmd,ref string msg) {

            byte[] command = { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
            byte[] check16 = BytesCheck.GetCRC16(readyCmd, true);
            readyCmd.CopyTo(command, 0);
            check16.CopyTo(command, readyCmd.Length);
            ReadResponse(command,ref msg);
        }

        private void SP_DataReceived(object sender, SerialDataReceivedEventArgs e) {
            
            UtilsTools.Delay(20);    //延时20ms等待接收完数据
            
            try {
                Byte[] ReceivedData = new Byte[sp.BytesToRead];
                sp.Read(ReceivedData, 0, ReceivedData.Length);
                String RecvDataText = null;
                for (int i = 0; i < ReceivedData.Length; i++) {
                    RecvDataText += (ReceivedData[i].ToString("X2"));
                }
                sp.DiscardInBuffer();

                string logData = RecvDataText;

                logData = "接收：" + logData;

            } catch (Exception ex) {
                Log.LogError($"{ex.Message};{ex.StackTrace}");
            }

        }
        private void SendCmd(byte[] cmd) {

            if (this.Connected) {
                try {                           
                    
                    sp.Write(cmd, 0, cmd.Length);

                } catch (Exception ex) {

                    //MessageBox.Show("物料灯发送命令错误" + ex.ToString());
                    Log.LogError("物料灯发送命令错误" + ex.ToString());
                }
            }
        }
        private bool ReadCheck(int id) {

            var ret = false;
            var msg = "";
            byte[] readyCmd = { Convert.ToByte(id), 0x03, 0x00, 0x01, 0x00, 0x01 };

            if (!keyValues.ContainsKey(id)) {
                keyValues.Add(id,false);
                                
            }

            SendCommand(readyCmd,ref msg);

            if (!String.IsNullOrEmpty(msg)) {
                
                if (msg.Length == 14) {

                    string dataType = msg.Substring(2, 6);
                    if (dataType == "030200") {                       
                        var _id = Convert.ToInt32(msg.Substring(0, 2));
                        if (_id == id) {
                            var state = msg.Substring(8, 2);
                            if (state == "00") {
                                ret = false;
                            } else {
                                ret = true;
                            }
                        }
                    }

                    keyValues[id] = ret;
                }
            }

            return ret;
        }
        private void ReadResponse(byte[] cmd,ref string msg) {

            if (this.Connected) {

                lock (lockobj) {

                    int retryCount = 2; // 设置重试次数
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
                                UtilsTools.Delay(10);
                            }

                            //等待接收完成
                            UtilsTools.Delay(20);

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
                                Log.LogError("物料灯发送命令超时，正在尝试重新发送");
                                retryCount--;
                            }
                        }
                        catch (Exception ex)
                        {

                            //MessageBox.Show("物料灯发送命令错误" + ex.ToString());
                            Log.LogError("物料灯发送命令错误" + ex.ToString());
                            retryCount--;
                        }
                    }

                    if (retryCount == 0 && !success)
                    {

                        Log.LogError("物料灯发送命令失败");
                    }
                }
            } 
            else {

                Log.LogError("物料灯已经被关闭了。");
            }
        }

        [DriverHandler("SetMateriaLampColor","设置物料灯颜色")]
        [Param("Id", DataType.Int32, 0)]
        [Param("Color", DataType.Int32, 0)]
        public IDriverHandlerResult SetMateriaLampColor(ParamValue Id,ParamValue Color) {

            try {

                if (this.Connected) {

                    var _id = int.Parse(Id);
                    var _color = int.Parse(Color);

                    ID = _id;
                    
                    SetLigthColor(_color);
                    
                    return new DriverHandlerResult(true, "");
                }

                return new DriverHandlerResult(false, "设置物料灯颜色失败，无法设置");

            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("SetMateriaLampNum", "设置物料灯数量")]
        [Param("Id", DataType.Int32, 0)]
        [Param("Num", DataType.Int32, 0)]
        public IDriverHandlerResult SetMateriaLampNum(ParamValue Id, ParamValue Num) {

            try {

                if (this.Connected) {

                    var _id = int.Parse(Id);
                    var _num = int.Parse(Num);

                    ID = _id;
                    SetNumber(_num);

                    return new DriverHandlerResult(true, "");
                }

                return new DriverHandlerResult(false, "设置物料灯数量失败，无法设置");

            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("ClearMateriaLampStat", "清除物料灯状态")]
        [Param("Id", DataType.Int32, 0)]
        public IDriverHandlerResult ClearMateriaLampStat(ParamValue Id) {

            try {

                if (this.Connected) {

                    var _id = int.Parse(Id);
                    ID = _id;

                    ClearData();
                    return new DriverHandlerResult(true, "");
                }

                return new DriverHandlerResult(false, "清除物料灯状态，无法设置");

            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }
        [DriverHandler("ClearAllMateriaLampStat", "清除物料灯状态")]
        public IDriverHandlerResult ClearAllMateriaLampStat() {

            try {

                if (this.Connected) {

                    for(int i = 0; i < this.LmapCount; i++) {

                        ID = i + 1;
                        ClearData();
                    }
                    return new DriverHandlerResult(true, "");
                }

                return new DriverHandlerResult(false, "清除物料灯状态，无法设置");

            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("GetMateriaLampStat", "获取物料灯状态")]
        [Param("Id", DataType.Int32, 0)]
        public IDriverHandlerResult GetMateriaLampStat(ParamValue Id) {

            try {

                if (this.Connected) {

                    var _id = int.Parse(Id);
                    ID = _id;

                    ReadCheck(_id);

                    return new DriverHandlerResult(true, "");
                }

                return new DriverHandlerResult(false, "获取物料灯状态，无法设置");

            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("GetAllMateriaLampStat", "获取所有物料灯状态")]
        public IDriverHandlerResult GetAllMateriaLampStat() {

            try {

                if (this.Connected)
                {


                    for (int i = 0; i < this.LmapCount; i++)
                    {

                        ReadCheck(i + 1);
                    }


                    return new DriverHandlerResult(true, "");
                }

                return new DriverHandlerResult(false, "清除物料灯状态，无法设置");

            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }
    }
}
