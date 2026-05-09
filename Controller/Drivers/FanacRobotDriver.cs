using EvtApp.Controller.Bus;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Drivers {
    [Bean(Type = typeof(IDeviceDriver), Name = "FanacRobotDriver", LifeTime = LifeTime.Transient)]
    [Param("ModbusResource", DataType.String, "192.168.1.11:502:255", Description = "modbus tcp connection resource")]
    [Param("Timeout", DataType.Int32, 1500, Description = "modbus command response read timeout(ms)")]
    public class FanacRobotDriver : DeviceDriver {

        private string _modbusresource;
        private int _timeout = 0;
        private ModbusTcpClient _Client;
        private Task _keepalive;

        private List<bool> DIs { get; } = new List<bool>();
        private List<ushort> DIWord { get; } = new List<ushort>();
        private List<ushort> DOWord { get; set; } = new List<ushort>();
        public string Message { set; get; }

        public FanacRobotDriver() {
            base.DriverType = DriverType.Modbus;
        }

        public override void Initialize(IDriverModel model) {

            base.Initialize(model);
            _modbusresource = model.Param("ModbusResource");
            _timeout = model.Param("Timeout");
        }
        public override void Connect() {
            
            try {

                //ModbusTcp
                if (_Client == null) {
                    _Client = new ModbusTcpClient(_modbusresource, _timeout);
                }

                _Client?.Disconnect();
                _Client?.Connect();

                //启动心跳报文
                if (_keepalive == null) {
                    _keepalive = new Task(() => KeepAlive());
                    _keepalive.Start();
                }

                this.Connected = _Client.Connected;
                Log.LogInfo($"{_modbusresource}, {Name} connected, {_modbusresource}");
            
            } catch (Exception ex) {

                this.Connected = false;
                Log.LogError($"{_modbusresource}; {Name} connected " +
                    $"{_modbusresource};Failed: {ex}");
                throw ex;
            }
        }
        public override void Disconnect() {
            try {

                _Client?.Disconnect();

                Log.LogInfo($"{_modbusresource}, {Name} disconnected");
            } catch (Exception except) {
                Log.LogError($"{_modbusresource}, {Name} disconnect with error:{except}");
            }
            this.Connected = false;
        }
        public override void Dispose() {
            try {
                Disconnect();
                _Client = null;
            } catch (Exception except) {
                Log.LogError($"{_modbusresource} driver dispose fail:{except}");
            }
        }
        public override void EmcStop() {
            //Do Nothing
        }

        #region Internal Helps
        /// <summary>
        /// 机械臂 Modbus 保活信号
        /// </summary>
        private void KeepAlive() {
            
            int FailTimes = 0;
            var data = new byte[8];

            var channel = new ModbusTcpReadRequest("H0",0x3, 15);
            var request1 = _Client.SendRead(channel);
            if (request1.Response.Length > 0) {
                var ReceiveData = request1.Response;
                var DataText = "";
                for (int i = 0; i < ReceiveData.Length; i++) {
                    DataText += $" {ReceiveData[i].ToString("X2")} ";
                }

                if (ReceiveData.Length > 8) {

                    byte[] aimDataInPut = { 0x0, 0x0, 0x0, 0x15, 0xFF, 0x1 };
                    byte[] aimDataOutPut = { 0x0, 0x0, 0x0, 0x21, 0xFF, 0x3 };
                    byte[] receiveTypeData = new byte[6];

                    Array.Copy(ReceiveData, 2, receiveTypeData, 0, 6);

                    if (CompareArray(aimDataInPut, receiveTypeData)) {
                        HandleDIDate(ReceiveData);
                    }

                    if (CompareArray(aimDataOutPut, receiveTypeData)) {
                        HandleDODate(ReceiveData);
                    }
                }
            }

            do {
                try {

                    //GetDIValue
                    data = new byte[144];
                    var readchannel = new ModbusTcpReadRequest("C10000",0x1,144);
                    var readrequest = _Client.SendRead(readchannel);

                    if (readrequest.Response.Length == 0) {
                        FailTimes++;
                        Log.LogError($"[KeepAlive]:{readrequest.Message}");
                    } else {
                        
                        FailTimes = 0;
                        var tcpReceiveData = readrequest.Response;
                        var RecvDataText = "";
                        for (int i = 0; i < tcpReceiveData.Length; i++) {
                            RecvDataText += $" {tcpReceiveData[i].ToString("X2")} ";
                        }

                        if (tcpReceiveData.Length > 8) {
                            
                            byte[] aimDataInPut = {  0x0, 0x0, 0x0, 0x15, 0xFF, 0x1 };
                            byte[] aimDataOutPut = { 0x0, 0x0, 0x0, 0x13, 0xFF, 0x3 };
                            byte[] receiveTypeData = new byte[6];
                            
                            Array.Copy(tcpReceiveData, 2, receiveTypeData, 0, 6);
                            
                            if (CompareArray(aimDataInPut, receiveTypeData)) {
                                HandleDIDate(tcpReceiveData);
                            }

                            if (CompareArray(aimDataOutPut, receiveTypeData)) {
                                HandleDODate(tcpReceiveData);
                            }
                        }
                    }

                    //SetDOValue
                    var request = SendDataToRobot();
                    if (request == null) {
                        FailTimes++;
                    }
                    else if (!request.Success) {
                        FailTimes++;
                        Log.LogError($"机械臂[KeepAlive]:{request.Message}");
                    } else {
                        FailTimes = 0;
                    }

                    Thread.Sleep(20);

                    if (FailTimes > 3) {
                        Connect();
                    }

                } catch (Exception ex) {
                    Log.LogError($"机械臂[KeepAlive]:{ex}");
                }
            } while (this.Connected);

            _keepalive = null;

            if (FailTimes > 5) {
                Disconnect();
                Connect();
                MessageBox.Show(
                    $"机械臂断开连接，" +
                    $"确认后自动重连，" +
                    $"如一直无法恢复，请重启软件和机械臂。");
            }
        }
        /// <summary>
        /// 设置 比特位
        /// </summary>
        /// <param name="data"></param>
        /// <param name="index"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private ushort Set_Bit(ushort data, int index, bool value) {
            if (index > 16 || index < 1)
                throw new ArgumentOutOfRangeException();
            int v = index < 2 ? index : (2 << (index - 2));
            return value ? (ushort)(data | v) : (ushort)(data & ~v);
        }
        /// <summary>
        /// 对比报文
        /// </summary>
        /// <param name="array1"></param>
        /// <param name="array2"></param>
        /// <returns></returns>
        private bool CompareArray(byte[] array1, byte[] array2) {
            if (array1.Length != array2.Length) {
                return false;
            }
            for (int i = 0; i < array1.Length; i++) {
                if (array1[i] != array2[i]) {
                    return false;
                }
            }
            return true;
        }
        /// <summary>
        /// Modbus 发送信号
        /// </summary>
        /// <returns></returns>
        private IRpcRequest SendDataToRobot() {
            var datas = new List<byte[]>();
            try {
                lock (DOWord) {

                    for (int i = 0; i < DOWord.Count; i++) {
                        ushort word = DOWord[i];
                        byte word_H = (byte)(word >> 8);
                        byte word_L = (byte)(word & 0xff);
                        byte[] data = { word_L, word_H };
                        datas.Add(data);
                    }
                }

                var wdata = new byte[datas.Count * 2];
                for (int i = 0; i < datas.Count; i++) {
                    Array.Copy(datas[i].Reverse().ToArray(), 0, wdata, 2 * i, 2);
                }

                var writechannel = new ModbusTcpWriteRequest("C0",0x10, wdata);
                return _Client.SendWrite(writechannel);

            } catch (Exception ex) {

                Log.LogError($"发送机械臂指令失败：{ex}");
                return null;
            }
        }
        private void HandleDIDate(byte[] datas) {

            lock (DIs) {
                lock (DIWord) {
                    DIs.Clear();

                    for (int i = 9; i < datas.Length; i++) {
                        byte data = datas[i];

                        for (short j = 0; j < 8; j++) {
                            DIs.Add(GetBit(data, j));
                        }
                    }

                    DIWord.Clear();
                    for (int i = 9; i < datas.Length; i++) {
                        byte data1 = datas[i];
                        byte data2 = datas[i + 1];
                        ushort data = (ushort)(data2 * 16 * 16 + data1);
                        i++;
                        DIWord.Add(data);
                    }
                }
            }
        }
        private void HandleDODate(byte[] datas) {
            lock (DOWord) {
                DOWord.Clear();

                for (int i = 9; i < datas.Length; i++) {
                    byte data1 = datas[i];
                    byte data2 = datas[i + 1];
                    ushort data = (ushort)(data2 * 16 * 16 + data1);
                    i++;
                    DOWord.Add(data);
                }
            }
        }
        private bool GetBit(byte data, short index) {
            byte x = 1;
            switch (index) {
                case 0: { x = 0x01; } break;
                case 1: { x = 0x02; } break;
                case 2: { x = 0x04; } break;
                case 3: { x = 0x08; } break;
                case 4: { x = 0x10; } break;
                case 5: { x = 0x20; } break;
                case 6: { x = 0x40; } break;
                case 7: { x = 0x80; } break;
                default: { return false; }
            }
            bool result = false;
            if ((data & x) == x) {
                result = true;
            }
            return result;
        }

        public bool SetOutputUshortCatch(Dictionary<ushort, ushort> Keys)
        {

            try
            {
                foreach (var key in Keys) {

                    var index = (ushort)(key.Key + 3);
                    if (index > DOWord.Count) { 
                    
                        return false;
                    }

                    lock (DOWord)  {

                        DOWord[index] = key.Value;
                        //Set DOWord To Robot Now
                        Log.LogInfo($"机械臂设置Ushort输出(SetOutputUshort)：{index} ==》{key.Value}");
                    }
                }

                var request = SendDataToRobot();
                if (request != null && request.Success){
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                Log.LogError($"机械臂设置Ushort输出(SetOutputUshort)：{ex.StackTrace};{ex.Message}");
                return false;
            }
        }
        #endregion

        #region driver handler

        [DriverHandler("ReadInputBit")]
        [Param("Command", DataType.UInt16, 65 , Description = "ReadInputBit From DIs")]
        public IDriverHandlerResult ReadInputBit(ParamValue command) {
            try {
                var index = ushort.Parse(command);
                var result = false;

                if (index <= 32) {
                    return new DriverHandlerResult(false, $"Point error, default>32");
                }
                
                if (DIs.Count >= (index - 32) ) {
                    lock (DIs) {
                        result = DIs[--index - 32];
                    }

                    return new DriverHandlerResult(true, $"Get Succeed!:{result}", result);
                }

                return new DriverHandlerResult(false, "Get Failed!");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("ReadInputUshort")]
        [Param("Command", DataType.UInt16, 0, Description = "ReadInputUshort From DIs")]
        public IDriverHandlerResult ReadInputUshort(ParamValue command) {

            try {
                var index = ushort.Parse(command);
                index = (ushort)(index + 3);
                bool ret = false;
                var result = 0;

                if (DIWord.Count >= index) {
                    lock (DIWord) {
                        result = DIWord[index];
                        command.Val(result);
                        ret = true;
                    }
                    
                    return new DriverHandlerResult(ret, $"Get Successed!:{result}"); ;
                }
                
                return new DriverHandlerResult(false, "Get Failed!"); ;
            } catch (Exception ex) {
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("SetOutputUshort")]
        [Param("Channel", DataType.UInt16, 1, Description = "")]
        [Param("Value", DataType.UInt16, 1, Description = "")]
        public IDriverHandlerResult SetOutputUshort(ParamValue Channel, ParamValue Value) {

            try {
                
                var index = ushort.Parse(Channel);
                var value = ushort.Parse(Value);
                index = (ushort)(index + 3);

                if (DOWord.Count >= index) {
                    lock (DOWord) {
                        
                        DOWord[index] = value;

                        //Set DOWord To Robot Now
                        Log.LogInfo($"机械臂设置Ushort输出(SetOutputUshort)：{Channel} ==》{Value}");
                        var request = SendDataToRobot();
                        if (request != null && request.Success) {
                            return new DriverHandlerResult(true, request.Message);
                        }
                    }

                    return new DriverHandlerResult(true, $"Set Successed!{index}:{value}"); ;
                }

                return new DriverHandlerResult(false, $"Set Failed! 设置 {index} +3 > {DOWord.Count}"); ;
            } catch (Exception ex) {
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("SetOutPutBit")]
        [Param("Channel", DataType.UInt16, 36,  Description = "")]
        [Param("Value", DataType.Bool, false,  Description = "")]
        public IDriverHandlerResult SetOutPutBit(ParamValue Channel, ParamValue Value) {

            try {
                var index = ushort.Parse(Channel);
                var value = bool.Parse(Value);

                if (index <= 32) {
                    return new DriverHandlerResult(false, $"Point error, default > 32");
                }
                
                index = (ushort)(index - 32);
                int wordIndex = (index - 1) / 16;
                int bitIndex = (index) % 16;
                lock (DOWord) {
                    
                    DOWord[wordIndex] = Set_Bit(DOWord[wordIndex], bitIndex, value);
                    
                    //Set DOWord To Robot Now
                    var request = SendDataToRobot();
                    if (request!= null && request.Success) {

                        //Log.LogInfo($"机械臂设置Bool输出(SetOutPutBit)：{Channel} ==》{Value}");
                        return new DriverHandlerResult(true, request.Message);
                    }
                }

                return new DriverHandlerResult(false, $"设置失败，请见日志");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("FancRobotStart")]
        public IDriverHandlerResult FancRobotStart() {

            for (int index = 0; index < 10; index++) {

                if (this.Connected) {

                    //设置保持信号
                    SetOutPutBit(new ParamValue("Channel", 33), new ParamValue("Value", true));
                    SetOutPutBit(new ParamValue("Channel", 34), new ParamValue("Value", true));
                    SetOutPutBit(new ParamValue("Channel", 35), new ParamValue("Value", true));
                    SetOutPutBit(new ParamValue("Channel", 40), new ParamValue("Value", true));
                    Thread.Sleep(100);

                    //翻转信号清除报警
                    SetOutPutBit(new ParamValue("Channel", 36), new ParamValue("Value", true));
                    SetOutPutBit(new ParamValue("Channel", 37), new ParamValue("Value", true));
                    Thread.Sleep(100);
                    SetOutPutBit(new ParamValue("Channel", 36), new ParamValue("Value", false));
                    SetOutPutBit(new ParamValue("Channel", 37), new ParamValue("Value", false));
                    Thread.Sleep(3000);

                    //判断机械臂状态
                    var ret = ReadInputBit(new ParamValue("Command", 38));
                    if (ret.Success && (bool)ret.Obj == true) {
                        Message = "机器人处于报警状态";
                        return new DriverHandlerResult(false,Message);
                    }
                    ret = ReadInputBit(new ParamValue("Command", 67));
                    if (ret.Success && (bool)ret.Obj == false) {
                        Message = "机器人处于非自动状态";
                        return new DriverHandlerResult(false, Message);
                    }

                    //设置信号
                    SetOutPutBit(new ParamValue("Channel", 41), new ParamValue("Value", true));
                    Thread.Sleep(100);
                    SetOutPutBit(new ParamValue("Channel", 49), new ParamValue("Value", true));

                    //判断就位信号
                    for (int i = 0; i < 30; i++) {
                        Thread.Sleep(100);
                        var ret43 = ReadInputBit(new ParamValue("Command", 43));
                        var ret51 = ReadInputBit(new ParamValue("Command", 51));

                        if (!ret43.Success || !ret51.Success || !(bool)ret43.Obj || !(bool)ret51.Obj) {
                            Message = "43 || 51 未就位";
                            continue;
                        }

                        Message = "";
                        break;
                    }

                    if (!string.IsNullOrEmpty(Message)) {
                        return new DriverHandlerResult(false, Message);
                    }

                    //判断启动信号
                    SetOutPutBit(new ParamValue("Channel", 38), new ParamValue("Value", true));
                    Thread.Sleep(100);
                    SetOutPutBit(new ParamValue("Channel", 38), new ParamValue("Value", false));
                    Thread.Sleep(3000);

                    ret = ReadInputBit(new ParamValue("Command", 35));
                    if (ret.Success && !(bool)ret.Obj) {
                        Message = "机器人程序未启动";
                        return new DriverHandlerResult(false, Message);
                    }

                    break;
                }

                Thread.Sleep(100);
            }

            Log.LogInfo($"机械臂程序已启动！！！");

            return new DriverHandlerResult(true, "FancRobot Start Succeed!!!");
        }
        #endregion

    }
}
