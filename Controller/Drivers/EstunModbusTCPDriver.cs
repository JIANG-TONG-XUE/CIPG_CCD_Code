using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using EvtApp.Execption;

namespace EvtApp.Controller.Drivers
{

    //弃用

    /// <summary>
    /// 基于 Modbus TCP 的 Estun 机器人驱动 (符合 RCS2 V2.0 标准)
    /// 通信地址：控制柜网口3 (示教器 ETH1)，默认 IP 192.168.6.68，端口 502
    /// </summary>
    [Bean(Type = typeof(IDeviceDriver), Name = "EstunModbusTCPDriver", LifeTime = LifeTime.Transient)]
    [Param("Resource", DataType.String, "192.168.6.68:502", Description = "机器人控制柜 IP 和端口")]
    [Param("Timeout", DataType.Int32, 1500, Description = "Modbus 命令响应超时时间(ms)")]
    [Param("UnitId", DataType.Int32, 1, Description = "Modbus 单元标识符，通常为 1")]
    public class EstunModbusTCPDriver : DeviceDriver
    {
        private string _resource;
        private int _timeout;
        private byte _unitId = 1;
        private TcpClient _client;
        private readonly object _lock = new object();
        private System.Threading.Timer _heartbeatTimer;
        private bool _isHeartbeatRunning = false;

        #region 寄存器地址定义 (使用40001系列地址，与手册一致)
        // 只读区域 40001-40250
        private const ushort REG_HEARTBEAT = 40001;                // 心跳
        private const ushort REG_GLOBAL_SPEED_FB = 40002;          // 当前全局速比
        private const ushort REG_CMD_PERMISSION_FB = 40003;        // 命令权限反馈
        private const ushort REG_ROBOT_STATUS = 40004;             // 机器人状态
        private const ushort REG_PROG_NAME_FB_START = 40005;       // 当前加载的工程名 (10个寄存器)
        private const ushort REG_SIMDO_1_16 = 40015;               // 虚拟 DO 1-16
        private const ushort REG_SIMDO_17_32 = 40016;              // 虚拟 DO 17-32
        private const ushort REG_SIMDO_33_48 = 40017;              // 虚拟 DO 33-48
        private const ushort REG_SIMDO_49_64 = 40018;              // 虚拟 DO 49-64
        private const ushort REG_SIMDO_65_80 = 40019;              // 虚拟 DO 65-80
        private const ushort REG_SIMDO_81_96 = 40020;              // 虚拟 DO 81-96
        private const ushort REG_SIMDO_97_112 = 40021;             // 虚拟 DO 97-112
        private const ushort REG_SIMDO_113_128 = 40022;            // 虚拟 DO 113-128
        private const ushort REG_DO_1_16 = 40023;                  // 物理 DO 1-16
        private const ushort REG_DO_17_32 = 40024;                 // 物理 DO 17-32
        private const ushort REG_DI_1_16 = 40025;                  // 物理 DI 1-16
        private const ushort REG_DI_17_32 = 40026;                 // 物理 DI 17-32
        private const ushort REG_CMD_STATUS = 40027;               // 命令执行状态
        private const ushort REG_SIMAO_FLOAT_START = 40028;        // 虚拟 AO 浮点 1-32 (每路2寄存器)
        private const ushort REG_SIMAO_INT_START = 40092;          // 虚拟 AO 整数 33-64 (每路1寄存器)

        // 写入区域 40251-40500
        private const ushort REG_CMD = 40251;                      // 操作指令寄存器
        private const ushort REG_HEARTBEAT_INTERVAL = 40252;       // 心跳间隔控制
        private const ushort REG_GLOBAL_SPEED_SET = 40253;         // 待设置的全局速度
        private const ushort REG_PROG_NAME_SET_START = 40254;      // 待加载的工程名 (10个寄存器)
        private const ushort REG_SIMDI_1_16 = 40264;               // 虚拟 DI 1-16
        private const ushort REG_SIMDI_17_32 = 40265;              // 虚拟 DI 17-32
        private const ushort REG_SIMDI_33_48 = 40266;              // 虚拟 DI 33-48
        private const ushort REG_SIMDI_49_64 = 40267;              // 虚拟 DI 49-64
        private const ushort REG_SIMDI_65_80 = 40268;              // 虚拟 DI 65-80
        private const ushort REG_SIMDI_81_96 = 40269;              // 虚拟 DI 81-96
        private const ushort REG_SIMDI_97_112 = 40270;             // 虚拟 DI 97-112
        private const ushort REG_SIMDI_113_128 = 40271;            // 虚拟 DI 113-128
        private const ushort REG_SIMAI_FLOAT_START = 40272;        // 虚拟 AI 浮点 1-32 (每路2寄存器)
        private const ushort REG_SIMAI_INT_START = 40336;          // 虚拟 AI 整数 33-64 (每路1寄存器)
        private const ushort REG_CMD_PERMISSION_SET = 40368;       // 命令权限设置 (写入0x11开启)
        private const ushort REG_JOG_MODE = 40369;                 // 点动模式选择 0连续 1寸动
        private const ushort REG_JOG_POS_START = 40370;            // 正方向点动 J1/X ~ J6/C (6个)
        private const ushort REG_JOG_NEG_START = 40376;            // 负方向点动 J1/X ~ J6/C (6个)
        private const ushort REG_TEACH_P = 40382;                  // 示教当前P变量 (写入1触发)
        private const ushort REG_SET_JOG_COORD = 40383;            // 设置点动坐标系
        private const ushort REG_SET_TOOL = 40384;                 // 设置工具坐标系 TOOLx
        private const ushort REG_SET_USER = 40385;                 // 设置用户坐标系 USERCOORx
        private const ushort REG_MOVE_TO_P = 40386;                // 直接运动到Px (0->1启动,1->0停止)
        private const ushort REG_MOVE_MODE = 40387;                // 直接运动方式 0 MovJ,1 MovL,2 MovArch,3 MovLArch
        private const ushort REG_ARCH_HEIGHT_LOW = 40388;          // 上升高度低位 (浮点)
        private const ushort REG_ARCH_HEIGHT_HIGH = 40389;         // 上升高度高位
        private const ushort REG_ARCH_DESCENT_LOW = 40390;         // 下降高度低位
        private const ushort REG_ARCH_DESCENT_HIGH = 40391;        // 下降高度高位
        private const ushort REG_ARCH_TURN_LOW = 40392;            // 转角值低位
        private const ushort REG_ARCH_TURN_HIGH = 40393;           // 转角值高位
        private const ushort REG_JOG_JOINT_STEP_LOW = 40394;       // 寸动关节步长低位
        private const ushort REG_JOG_JOINT_STEP_HIGH = 40395;      // 寸动关节步长高位
        private const ushort REG_JOG_LINEAR_STEP_LOW = 40396;      // 寸动线性步长低位
        private const ushort REG_JOG_LINEAR_STEP_HIGH = 40397;     // 寸动线性步长高位
        private const ushort REG_WRITE_P_DATA_START = 40398;       // 待写入P变量的数据 (20个寄存器: 6坐标*2 + mode + cfg1-6 + type)
        private const ushort REG_P_INDEX = 40420;                  // P变量序号 (用于读/写/运动)
        private const ushort REG_P_ARRAY_START = 40421;            // 点位数组P起始序号 (用于读取数组)
        private const ushort REG_P_ARRAY_OFFSET = 40422;           // 点位数组P偏移量
        #endregion

        public EstunModbusTCPDriver()
        {
            base.DriverType = DriverType.TcpIp;
        }

        public override void Initialize(IDriverModel model)
        {
            base.Initialize(model);
            _resource = model.Param("Resource").Val<string>();
            _timeout = model.Param("Timeout").Val<int>();
            _unitId = (byte)model.Param("UnitId").Val<int>();
        }

        public override void Connect()
        {
            try
            {
                lock (_lock)
                {
                    if (_client == null)
                        _client = new TcpClient();

                    var parts = _resource.Split(':');
                    var ip = parts[0];
                    var port = parts.Length > 1 ? int.Parse(parts[1]) : 502;

                    _client.Connect(ip, port);
                    _client.ReceiveTimeout = _timeout;
                    _client.SendTimeout = _timeout;

                    Connected = _client.Connected;
                    ////  开启命令权限
                    //EnableCommandAccess();
                    //Log.LogInfo("40368 中写入值 0x11(17)");

                    //// 检查是否有命令错误需要清除
                    //CheckAndClearError();
                    //Log.LogInfo(" 40027 寄存器的 bit13 值为 0");

                    //// 检查机器人状态
                    //var status = ReadHoldingRegisters(REG_ROBOT_STATUS, 1)[0];
                    //Log.LogInfo($"机器人状态: 0x{status:X4} (手动:{((status >> 0) & 1) == 1} 自动:{((status >> 1) & 1) == 1} 远程:{((status >> 2) & 1) == 1})");


                    // 确保处于远程模式
                    EnsureRemoteMode();


                    WriteSingleRegister(REG_CMD_PERMISSION_SET, 0x11);

                    // 在这里增加一个延时，等待机器人更新状态
                    Thread.Sleep(200); // 等待200毫秒

                    // 5. 验证权限是否开启成功
                    var permission = ReadHoldingRegisters(REG_CMD_PERMISSION_FB, 1)[0];
                    if (permission == 0x11)
                    {
                        Log.LogInfo("命令权限开启成功");
                    }
                    else
                    {
                        Log.LogInfo($"命令权限开启失败，当前值: 0x{permission:X2}，期望值: 0x11");
                    }

                    // 启动心跳，保持连接
                    StartHeartbeat();
                }
            }
            catch (Exception ex)
            {
                Connected = false;
                Log.LogError($"EstunModbusTCPDriver Connect Error: {ex}");
                throw;
            }
        }

        public override void Disconnect()
        {
            try
            {

                // 停止心跳
                _isHeartbeatRunning = false;
                _heartbeatTimer?.Dispose();
                _heartbeatTimer = null;

                lock (_lock)
                {
                    _client?.Close();
                    _client?.Dispose();
                    _client = null;
                    Connected = false;
                }
                Log.LogInfo($"EstunModbusTCPDriver disconnected from {_resource}");
            }
            catch (Exception ex)
            {
                Log.LogError($"EstunModbusTCPDriver Disconnect Error: {ex}");
            }
        }

        public override void Dispose()
        {
            Disconnect();
        }

        public override void EmcStop() { }

        #region Modbus 私有方法

        private static ushort _transactionId = 0;
        private static readonly object _transLock = new object();

        private void StartHeartbeat()
        {
            if (_isHeartbeatRunning) return;
            _isHeartbeatRunning = true;

            // 使用立即执行 + 不自动重复，在回调中手动控制下一次
            _heartbeatTimer = new System.Threading.Timer(HeartbeatCallback, null, 3000, Timeout.Infinite);
            Log.LogInfo("心跳线程已启动，每3秒发送一次心跳");
        }

        private void HeartbeatCallback(object state)
        {
            try
            {
                if (!Connected)
                {
                    _heartbeatTimer?.Change(3000, Timeout.Infinite);
                    return;
                }

                try
                {
                    var heartbeat = ReadHoldingRegisters(40001, 1);
                }
                catch (Exception ex)
                {
                    Log.LogError($"心跳失败: {ex.Message}");
                    // 可选：尝试重连
                }
            }
            catch (Exception ex)
            {
                Log.LogError($"心跳回调异常: {ex}");
            }
            finally
            {
                // 安排下一次心跳（3秒后）
                _heartbeatTimer?.Change(3000, Timeout.Infinite);
            }
        }

        private ushort GetNextTransactionId()
        {
            lock (_transLock)
            {
                _transactionId++;
                if (_transactionId == 0) _transactionId = 1;
                return _transactionId;
            }
        }

        private byte[] SendModbusRequest(byte[] request)
        {
            lock (_lock)
            {
                if (_client == null || !_client.Connected)
                    throw new Exception("Modbus TCP 客户端未连接");

                var stream = _client.GetStream();
                stream.Write(request, 0, request.Length);

                // 读取响应头（至少 6 字节）
                byte[] header = new byte[6];
                int read = 0;
                while (read < 6)
                {
                    int n = stream.Read(header, read, 6 - read);
                    if (n == 0) throw new Exception("连接关闭");
                    read += n;
                }

                ushort length = (ushort)((header[4] << 8) | header[5]);
                byte[] response = new byte[6 + length];
                Array.Copy(header, response, 6);

                read = 0;
                while (read < length)
                {
                    int n = stream.Read(response, 6 + read, length - read);
                    if (n == 0) throw new Exception("连接关闭");
                    read += n;
                }

                // 检查 Modbus 异常
                if (response[7] > 0x80)
                    throw new Exception($"Modbus 异常错误码: {response[8]}");

                return response;
            }
        }

        private byte[] BuildRequest(byte functionCode, ushort startAddress, ushort quantityOrValue, byte[] data = null)
        {
            int pduLength;
            byte[] request;

            // 验证地址范围 (40001-41500)
            if (startAddress < 40001 || startAddress > 41500)
                throw new ArgumentException($"地址 {startAddress} 超出范围 (40001-41500)");

            // 转换地址：Modbus协议中地址从0开始，40001对应0
            ushort modbusAddress = (ushort)(startAddress - 40001);

            switch (functionCode)
            {
                case 0x03: // 读保持寄存器
                case 0x04: // 读输入寄存器
                    pduLength = 5;
                    request = new byte[7 + pduLength];

                    request[7] = functionCode;
                    request[8] = (byte)(modbusAddress >> 8);
                    request[9] = (byte)modbusAddress;
                    request[10] = (byte)(quantityOrValue >> 8);  // quantityOrValue 是寄存器数量
                    request[11] = (byte)quantityOrValue;
                    break;

                case 0x06: // 写单个寄存器
                    pduLength = 5;
                    request = new byte[7 + pduLength];

                    request[7] = functionCode;
                    request[8] = (byte)(modbusAddress >> 8);
                    request[9] = (byte)modbusAddress;

                    // 对于写单个寄存器，data 包含要写入的值
                    if (data != null && data.Length >= 2)
                    {
                        // 使用 data 中的值（兼容现有调用）
                        request[10] = data[0];
                        request[11] = data[1];
                    }                
                    break;

                case 0x10: // 写多个寄存器
                    if (data == null || data.Length == 0)
                        throw new ArgumentException("写多个寄存器时必须提供数据");

                    pduLength = 6 + data.Length;
                    request = new byte[7 + pduLength];

                    request[7] = functionCode;
                    request[8] = (byte)(modbusAddress >> 8);
                    request[9] = (byte)modbusAddress;
                    request[10] = (byte)(quantityOrValue >> 8);  // quantityOrValue 是寄存器数量
                    request[11] = (byte)quantityOrValue;
                    request[12] = (byte)data.Length;
                    Array.Copy(data, 0, request, 13, data.Length);
                    break;

                default:
                    throw new NotSupportedException($"不支持的功能码: 0x{functionCode:X2}");
            }

            // 设置MBAP头
            ushort transId = GetNextTransactionId();
            request[0] = (byte)(transId >> 8);
            request[1] = (byte)transId;
            request[2] = 0;
            request[3] = 0;
            request[4] = (byte)(pduLength >> 8);
            request[5] = (byte)pduLength;
            request[6] = _unitId;

            return request;
        }



        /// <summary> 读取保持寄存器 (功能码 0x03) </summary>
        private ushort[] ReadHoldingRegisters(ushort startAddress, ushort quantity)
        {
            var request = BuildRequest(0x03, startAddress, quantity);
            var response = SendModbusRequest(request);
            ushort[] values = new ushort[quantity];
            for (int i = 0; i < quantity; i++)
            {
                values[i] = (ushort)((response[9 + i * 2] << 8) | response[10 + i * 2]);
            }

            return values;
        }

        /// <summary> 写单个寄存器 (功能码 0x06) </summary>
        private void WriteSingleRegister(ushort address, ushort value)
        {
            byte[] data = new byte[] { (byte)(value >> 8), (byte)( value & 0xFF) };
            var request = BuildRequest(0x06, address, 1, data);
            SendModbusRequest(request);
        }

        /// <summary> 写多个寄存器 (功能码 0x10) </summary>
        private void WriteMultipleRegisters(ushort startAddress, ushort[] values)
        {
            byte[] data = new byte[values.Length * 2];
            for (int i = 0; i < values.Length; i++)
            {
                data[i * 2] = (byte)(values[i] >> 8);
                data[i * 2 + 1] = (byte)values[i];
            }
            var request = BuildRequest(0x10, startAddress, (ushort)values.Length, data);
            SendModbusRequest(request);
        }

        /// <summary> 开启命令权限 (写入 0x11 到 40368) </summary>
        private void EnableCommandAccess()
        {
            try
            {
                WriteSingleRegister(REG_CMD_PERMISSION_SET, 0x11);
                Log.LogInfo("命令权限写入成功");
            }
            catch (Exception ex)
            {
                Log.LogError($"EnableCommandAccess 失败: {ex.Message}");
                throw;
            }
        }

        /// <summary> 检查命令执行状态，如果有错误则复位 (bit13 为 1) </summary>
        private void CheckAndClearError()
        {
            try
            {
                var status = ReadHoldingRegisters(REG_CMD_STATUS, 1)[0];
                if ((status & 0x2000) != 0) // bit13
                {
                    Log.LogInfo("检测到命令执行错误，正在进行复位...");
                    

                    WriteSingleRegister(REG_CMD, 1024);
                    Thread.Sleep(100);
                    //WriteSingleRegister(REG_CMD, 16);
                    //Thread.Sleep(100);
                    Log.LogInfo("命令错误复位完成");
                }
            }
            catch (Exception ex)
            {
                Log.LogError($"CheckAndClearError 失败: {ex.Message}");
            }
        }

        /// <summary> 确保机器人处于远程模式 </summary>
        private void EnsureRemoteMode()
        {
            try
            {
                // 读取机器人状态寄存器 40004
                var status = ReadHoldingRegisters(REG_ROBOT_STATUS, 1)[0];
                // 记录当前模式
                Log.LogInfo($"机器人状态: 0x{status:X4} (手动:{((status >> 0) & 1) == 1} 自动:{((status >> 1) & 1) == 1} 远程:{((status >> 2) & 1) == 1})");
                // bit2 表示远程模式
                bool isRemote = ((status >> 2) & 1) == 1;

                if (!isRemote)
                {
                    Log.LogInfo("机器人不在远程模式，尝试切换到远程模式...");

                    // 发送切换远程模式的命令 (bit6 置1)
                    WriteCommand(64); // 64 = 2^6

                    // 等待模式切换完成
                    Thread.Sleep(500);

                    // 再次检查是否切换成功
                    status = ReadHoldingRegisters(REG_ROBOT_STATUS, 1)[0];
                    // 记录切换后的状态
                    Log.LogInfo($"切换后状态: 0x{status:X4} (手动:{((status >> 0) & 1) == 1} 自动:{((status >> 1) & 1) == 1} 远程:{((status >> 2) & 1) == 1})");
                    isRemote = ((status >> 2) & 1) == 1;
                    if (isRemote)
                        Log.LogInfo("成功切换到远程模式");
                    else
                        Log.LogInfo("切换到远程模式失败，请检查示教器上的钥匙开关是否在远程位置");
                }
                else
                {
                    Log.LogInfo("机器人已在远程模式");
                }
            }
            catch (Exception ex)
            {
                Log.LogError($"EnsureRemoteMode 失败: {ex.Message}");
            }
        }

        /// <summary> 向命令寄存器写入触发值（先写 0 再写目标值） </summary>
        /// 往 40251 寄存器中写入值 2(bit1 置为 1)，即可触发上/下励磁命令，机器人将会上励磁。(先写0再写2)
        /// 往 40251 寄存器中写入值 4(bit2 置为 1)，即可触发启动程序运行命令
        /// 往 40251 寄存器中写入值 8(bit3 置为 1)，程序暂停
        /// 往 40251 寄存器中写入值 16(bit2 置为 1)，即清除报警

        private void WriteCommand(ushort value)
        {
            WriteSingleRegister(REG_CMD, 0);
            Thread.Sleep(1000);
            WriteSingleRegister(REG_CMD, value);
        }

        /// <summary> 将浮点数转换为两个寄存器值（低位在前，高位在后） </summary>
        private ushort[] FloatToRegisters(float value)
        {
            byte[] bytes = BitConverter.GetBytes(value);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(bytes); // 转换为大端字节序

            // 按低位寄存器在前，高位在后
            return new ushort[]
            {
                (ushort)((bytes[2] << 8) | bytes[3]), // 低16位
                (ushort)((bytes[0] << 8) | bytes[1])  // 高16位
            };
        }

        /// <summary> 将两个寄存器值（低位在前，高位在后）转换为浮点数 </summary>
        private float RegistersToFloat(ushort low, ushort high)
        {
            byte[] bytes = new byte[4];
            bytes[0] = (byte)(high >> 8);
            bytes[1] = (byte)high;
            bytes[2] = (byte)(low >> 8);
            bytes[3] = (byte)low;

            if (BitConverter.IsLittleEndian)
                Array.Reverse(bytes);

            return BitConverter.ToSingle(bytes, 0);
        }

        /// <summary> 将程序名字符串转换为10个寄存器的值 </summary>
        private ushort[] ProgramNameToRegisters(string progName)
        {
            // 格式 "工程名.程序名"，最多20字符
            byte[] bytes = Encoding.ASCII.GetBytes(progName);
            if (bytes.Length > 20) throw new Exception("程序名过长，最多20个字符");

            List<ushort> regs = new List<ushort>();
            for (int i = 0; i < bytes.Length; i += 2)
            {
                byte b1 = bytes[i];
                byte b2 = (i + 1 < bytes.Length) ? bytes[i + 1] : (byte)0;
                // 高字节存后一个字符，低字节存前一个字符
                regs.Add((ushort)((b2 << 8) | b1));
            }
            // 补足10个寄存器
            while (regs.Count < 10) regs.Add(0);
            return regs.ToArray();
        }

        #endregion


        [DriverHandler("LoadProgramModubus")]
        [Param("Prjname", DataType.String, "estun")]
        [Param("Programname", DataType.String, "main")]
        public IDriverHandlerResult LoadProgramModubus(ParamValue Prjname, ParamValue Programname)
        {
            try
            {
                if (!Connected) return new DriverHandlerResult(false, "Not connected");
                CheckAndClearError();

                string fullName = $"{Prjname}.{Programname}";
                var progRegs = ProgramNameToRegisters(fullName);
                WriteMultipleRegisters(REG_PROG_NAME_SET_START, progRegs);
                WriteCommand(128); // bit7 置1
                return new DriverHandlerResult(true, $"LoadProgram {fullName} triggered");
            }
            catch (Exception ex)
            {
                Log.LogError($"LoadProgram Error: {ex}");
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("SetSpeed")]
        [Param("Speed", DataType.Int32, 1)]
        public IDriverHandlerResult SetSpeed(ParamValue Speed)
        {
            try
            {
                if (!Connected) return new DriverHandlerResult(false, "Not connected");
                CheckAndClearError();

                int speed = int.Parse(Speed);
                if (speed < 0 || speed > 100) throw new Exception("Speed must be 0-100");
                WriteSingleRegister(REG_GLOBAL_SPEED_SET, (ushort)speed);
                WriteCommand(512); // bit9 置1
                return new DriverHandlerResult(true, $"SetSpeed {speed} triggered");
            }
            catch (Exception ex)
            {
                Log.LogError($"SetSpeed Error: {ex}");
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        // 向命令寄存器写入触发值（先写 0 再写目标值）
        /// 往 40251 寄存器中写入值 2(bit1 置为 1)，即可触发上/下励磁命令，机器人将会上励磁。(先写0再写2)
        /// 往 40251 寄存器中写入值 4(bit2 置为 1)，即可触发启动程序运行命令
        /// 往 40251 寄存器中写入值 8(bit3 置为 1)，程序暂停
        /// 往 40251 寄存器中写入值 16(bit2 置为 1)，即清除报警
        [DriverHandler("ProgControlModubus")]
        [Param("Mode", DataType.Bool, true)]
        public IDriverHandlerResult ProgControlModubus(ParamValue Mode)
        {
            try
            {
                if (!Connected) return new DriverHandlerResult(false, "Not connected");
                CheckAndClearError();

                bool run = bool.Parse(Mode);
                if (run)
                {


                    // 1. 先清除暂停信号（bit3置0）
                    var currentCmd = ReadHoldingRegisters(REG_CMD, 1)[0];
                    if ((currentCmd & 0x08) != 0) // 如果暂停位为1
                    {
                        Log.LogInfo("暂停位为1");
                        WriteSingleRegister(REG_CMD, (ushort)(currentCmd & ~0x08));
                        Thread.Sleep(100);
                    }

                    Log.LogInfo("启动机器人");
                    WriteCommand(4);  // bit2 启动
                    // 立即读取确认
                    var cmdAfter = ReadHoldingRegisters(REG_CMD, 1)[0];
                    Log.LogInfo($"启动命令写入后 40251 = 0x{cmdAfter:X4}");

                    // 启动后轮询40027，检查bit2（成功）或bit13（错误）
                    for (int i = 0; i < 25; i++)
                    {
                        cmdAfter = ReadHoldingRegisters(REG_CMD_STATUS, 1)[0];
                        var rs = ReadHoldingRegisters(REG_ROBOT_STATUS, 1)[0];
                        Log.LogInfo($"轮询{i}: 40027=0x{cmdAfter:X4}, 40004=0x{rs:X4}, 程序运行={(rs & 0x40) != 0}");

                        if ((cmdAfter & 0x04) != 0) { Log.LogInfo("启动成功"); break; }
                        if ((cmdAfter & 0x2000) != 0) { Log.LogError("启动报错，需复位"); break; }
                        Thread.Sleep(200);
                    }
                    Log.LogInfo("ProgControlModubus运行完成");
                }
                else
                {
                    Log.LogInfo("暂停机器人");
                    WriteSingleRegister(REG_CMD, 8);  // bit3 暂停
                }
                   
                return new DriverHandlerResult(true, $"ProgControl set to {run}");
            }
            catch (Exception ex)
            {
                Log.LogError($"ProgControl Error: {ex}");
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("SetRobotProgram")]
        [Param("programNum", DataType.String, "1")]
        public IDriverHandlerResult SetRobotProgram(ParamValue program)
        {
            if (!Connected) return new DriverHandlerResult(false, "Not connected");
            ushort prog = ushort.Parse(program);
            Log.LogInfo($"发送机种号，寄存器地址40336尝试写入值: 0x{prog:X4}");
            WriteSingleRegister(40336, prog);
            Thread.Sleep(200);
            // 写入后读取
            var afterVal = ReadHoldingRegisters(40336, 1)[0];
            Log.LogInfo($"写入后读取: 0x{afterVal:X4}");

            if (afterVal == prog)
            {
                return new DriverHandlerResult(true, $"写入机种号{prog}成功");
            }
            return new DriverHandlerResult(false, $"写入机种号{prog}失败");
        }
        [DriverHandler("SetRobotPiont")]
        [Param("pointNum", DataType.String, "1")]
        public IDriverHandlerResult SetRobotPiont(ParamValue pointNum)
        {
            ushort pointNumber = ushort.Parse(pointNum);
            Log.LogInfo($"发送机器人点位{pointNumber}，寄存器地址40337写入 0x{pointNumber:X4}");
            WriteSingleRegister(40337, pointNumber);
            Thread.Sleep(500);
            var read_40092 = ReadHoldingRegisters(40092, 1)[0];
            Log.LogInfo($"寄存器地址40092读取:0x{read_40092:X4}");
            if (read_40092 != 1)
            {
                //MessageBox.Show($"寄存器地址40092值为{read_40092},机器人未回复");
                return new DriverHandlerResult(false, $"寄存器地址40092值为{read_40092},机器人未回复");
            }
            Log.LogInfo($"寄存器地址40337写入0进行复位");
            WriteSingleRegister(40337, 0);

            return new DriverHandlerResult(true, $"SetRobotPiont{pointNum} success");
        }

        [DriverHandler("WaitRobotInPlace")]
        [Param("Timeout", DataType.String, "10000", Description = "超时时间(ms)")]
        public IDriverHandlerResult WaitRobotInPlace(ParamValue Timeout)
        {
            try
            {
                int timeout = int.Parse(Timeout);
                int elapsed = 0;
                int checkInterval = 100; // 100ms检查一次

                Log.LogInfo($"开始等待机器人到位，超时时间: {timeout}ms");

                // 1. 循环等待到位信号
                bool isInPlace = false;
                while (elapsed < timeout)
                {
                    var readValue = ReadHoldingRegisters(40093, 1)[0];

                    if (readValue == 1)
                    {
                        isInPlace = true;
                        Log.LogInfo($"机器人已到位，40093=0x{readValue:X4}");
                        break;
                    }

                    Thread.Sleep(checkInterval);
                    elapsed += checkInterval;

                    if (elapsed % 1000 == 0) // 每秒日志一次
                        Log.LogInfo($"等待到位中... 当前值:0x{readValue:X4}, 已等待:{elapsed}ms");
                }

                if (!isInPlace)
                {
                    Log.LogError($"等待机器人到位超时 ({timeout}ms)");
                    MessageBox.Show($"等待机器人到位超时 ({timeout}ms)");
                    return new DriverHandlerResult(false, "等待机器人到位超时");
                }

                // 2. 发送完成信号
                Log.LogInfo($"机器人已到位，向40338写入1");
                WriteSingleRegister(40338, 1);
                Thread.Sleep(200);

                // 3. 等待机器人回复（40093变0）
                elapsed = 0;
                bool ackReceived = false;
                while (elapsed < timeout) //
                {
                    var readValue = ReadHoldingRegisters(40093, 1)[0];

                    if (readValue == 0)
                    {
                        ackReceived = true;
                        Log.LogInfo($"机器人已回复，40093=0x{readValue:X4}");
                        break;
                    }

                    Thread.Sleep(checkInterval);
                    elapsed += checkInterval;
                }

                if (!ackReceived)
                {
                    Log.LogInfo("等待机器人回复超时，但可能已到位");
                    // 可以选择继续执行或返回错误
                }

                // 4. 复位信号
                Log.LogInfo($"向40338写入0进行复位");
                WriteSingleRegister(40338, 0);

                // 5. 最终确认
                Thread.Sleep(100);
                var finalValue = ReadHoldingRegisters(40093, 1)[0];
                Log.LogInfo($"最终40093值: 0x{finalValue:X4}");

                if (finalValue == 0)
                {
                    return new DriverHandlerResult(true, "机器人到位交互完成");
                }
                else
                {
                    MessageBox.Show($"机器人到位交互异常，40093={finalValue}");
                    return new DriverHandlerResult(false, $"机器人到位交互异常，40093={finalValue}");
                }
            }
            catch (Exception ex)
            {
                Log.LogError($"WaitRobotInPlace Error: {ex}");
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        
        [DriverHandler("GetIO")]
        [Param("Index", DataType.Int32, 1)]
        [Param("Type", DataType.Int32, 11)]
        [Param("IoNum", DataType.Int32, 1)]
        [Param("Value", DataType.String, "")]
        public IDriverHandlerResult GetIO(ParamValue Index, ParamValue Type, ParamValue IoNum, ParamValue value)
        {
            try
            {
                if (!Connected) return new DriverHandlerResult(false, "Not connected");

                int index = int.Parse(Index);
                int type = int.Parse(Type);
                string resultValue = "";

                switch (type)
                {
                    case 11: // 物理DI
                        {
                            int regIndex = (index - 1) / 16;
                            int bit = (index - 1) % 16;
                            ushort regAddr = (ushort)(REG_DI_1_16 + regIndex);
                            var regs = ReadHoldingRegisters(regAddr, 1);
                            bool val = ((regs[0] >> bit) & 1) == 1;
                            resultValue = val ? "1" : "0";
                        }
                        break;
                    case 12: // 物理DO
                        {
                            int regIndex = (index - 1) / 16;
                            int bit = (index - 1) % 16;
                            ushort regAddr = (ushort)(REG_DO_1_16 + regIndex);
                            var regs = ReadHoldingRegisters(regAddr, 1);
                            bool val = ((regs[0] >> bit) & 1) == 1;
                            resultValue = val ? "1" : "0";
                        }
                        break;
                    case 13: // 虚拟AI
                        {
                            if (index >= 1 && index <= 32)
                            {
                                ushort start = (ushort)(REG_SIMAI_FLOAT_START + (index - 1) * 2);
                                var regs = ReadHoldingRegisters(start, 2);
                                float f = RegistersToFloat(regs[0], regs[1]);
                                resultValue = f.ToString("F2");
                            }
                            else if (index >= 33 && index <= 64)
                            {
                                ushort start = (ushort)(REG_SIMAI_INT_START + (index - 33));
                                var regs = ReadHoldingRegisters(start, 1);
                                short s = (short)regs[0];
                                resultValue = s.ToString();
                            }
                            else throw new Exception("AI index must be 1-64");
                        }
                        break;
                    case 14: // 虚拟AO
                        {
                            if (index >= 1 && index <= 32)
                            {
                                ushort start = (ushort)(REG_SIMAO_FLOAT_START + (index - 1) * 2);
                                var regs = ReadHoldingRegisters(start, 2);
                                float f = RegistersToFloat(regs[0], regs[1]);
                                resultValue = f.ToString("F2");
                            }
                            else if (index >= 33 && index <= 64)
                            {
                                ushort start = (ushort)(REG_SIMAO_INT_START + (index - 33));
                                var regs = ReadHoldingRegisters(start, 1);
                                short s = (short)regs[0];
                                resultValue = s.ToString();
                            }
                            else throw new Exception("AO index must be 1-64");
                        }
                        break;
                    default:
                        throw new Exception($"Unsupported IO type: {type}");
                }

                value.Val(resultValue);
                return new DriverHandlerResult(true, $"GetIO success: {resultValue}");
            }
            catch (Exception ex)
            {
                Log.LogError($"GetIO Error: {ex}");
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("SetIO")]
        [Param("Index", DataType.Int32, 1)]
        [Param("Type", DataType.Int32, 11)]
        [Param("Value", DataType.String, "1")]
        public IDriverHandlerResult SetIO(ParamValue Index, ParamValue Type, ParamValue Value)
        {
            try
            {
                if (!Connected) return new DriverHandlerResult(false, "Not connected");

                int index = int.Parse(Index);
                int type = int.Parse(Type);
                string valStr = Value.Value.Trim();

                switch (type)
                {
                    case 11: // 虚拟DI (可写)
                        {
                            if (index < 1 || index > 128) throw new Exception("DI index must be 1-128");
                            bool setValue = valStr == "1";
                            int regIndex = (index - 1) / 16;
                            int bit = (index - 1) % 16;
                            ushort regAddr = (ushort)(REG_SIMDI_1_16 + regIndex);
                            var regs = ReadHoldingRegisters(regAddr, 1);
                            ushort current = regs[0];
                            if (setValue)
                                current |= (ushort)(1 << bit);
                            else
                                current &= (ushort)~(1 << bit);
                            WriteSingleRegister(regAddr, current);
                        }
                        break;
                    case 13: // 虚拟AI (可写)
                        {
                            if (index >= 1 && index <= 32)
                            {
                                if (!double.TryParse(valStr, out double dval)) throw new Exception("Invalid float value");
                                float fval = (float)dval;
                                var regs = FloatToRegisters(fval);
                                ushort start = (ushort)(REG_SIMAI_FLOAT_START + (index - 1) * 2);
                                WriteMultipleRegisters(start, regs);
                            }
                            else if (index >= 33 && index <= 64)
                            {
                                if (!short.TryParse(valStr, out short ival)) throw new Exception("Invalid integer value");
                                ushort start = (ushort)(REG_SIMAI_INT_START + (index - 33));
                                WriteSingleRegister(start, (ushort)ival);
                            }
                            else throw new Exception("AI index must be 1-64");
                        }
                        break;
                    case 12: // 虚拟DO (只读)
                    case 14: // 虚拟AO (只读)
                        throw new Exception($"IO type {type} is read-only, cannot write");
                    default:
                        throw new Exception($"Unsupported IO type for SetIO: {type}");
                }

                return new DriverHandlerResult(true, $"SetIO success: {Index}-{Type}-{Value}");
            }
            catch (Exception ex)
            {
                Log.LogError($"SetIO Error: {ex}");
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("EnableRobot")]
        [Param("Enable", DataType.Bool, true, Description = "true:上使能, false:下使能")]
        public IDriverHandlerResult EnableRobot(ParamValue Enable)
        {
            try
            {
                if (!Connected) return new DriverHandlerResult(false, "Not connected");
                CheckAndClearError();
                WriteCommand(2); // bit1 触发上/下使能
                return new DriverHandlerResult(true, $"EnableRobot triggered");
            }
            catch (Exception ex)
            {
                Log.LogError($"EnableRobot Error: {ex}");
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("ResetRobot")]
        public IDriverHandlerResult ResetRobot()
        {
            try
            {
                if (!Connected) return new DriverHandlerResult(false, "Not connected");
                CheckAndClearError();
                WriteCommand(16); // bit4 复位清除报警
                return new DriverHandlerResult(true, "ResetRobot triggered");
            }
            catch (Exception ex)
            {
                Log.LogError($"ResetRobot Error: {ex}");
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("SetMode")]
        [Param("Mode", DataType.Int32, 0, Description = "0:手动,1:自动,2:远程")]
        public IDriverHandlerResult SetMode(ParamValue Mode)
        {
            try
            {
                if (!Connected) return new DriverHandlerResult(false, "Not connected");
                CheckAndClearError();
                int mode = int.Parse(Mode);
                switch (mode)
                {
                    case 0: WriteCommand(32); break; // bit5 切换到手动
                    case 1:
                    case 2: WriteCommand(64); break; // bit6 切换自动/远程
                    default: throw new Exception("Mode must be 0,1,2");
                }
                return new DriverHandlerResult(true, $"SetMode {mode} triggered");
            }
            catch (Exception ex)
            {
                Log.LogError($"SetMode Error: {ex}");
                return new DriverHandlerResult(false, ex.ToString());
            }
        }


        [DriverHandler("ReloadAutoStart")]
        public IDriverHandlerResult ReloadAutoStart()
        {
            try
            {
                if (!Connected) return new DriverHandlerResult(false, "Not connected");
                CheckAndClearError();
                WriteCommand(16384); // bit14 重新加载远程自启动程序
                return new DriverHandlerResult(true, "ReloadAutoStart triggered");
            }
            catch (Exception ex)
            {
                Log.LogError($"ReloadAutoStart Error: {ex}");
                return new DriverHandlerResult(false, ex.ToString());
            }
        }


        [DriverHandler("ReadHoldingRegister")]
        [Param("address", DataType.String,"40001", Description = "")]
        [Param("num", DataType.String, "1", Description = "")]

        public IDriverHandlerResult ReadHoldingRegister(ParamValue address, ParamValue num)
        {
            try
            {
                if (!Connected) return new DriverHandlerResult(false, "Not connected");
                var res = ReadHoldingRegisters(ushort.Parse(address), (ushort.Parse(num)));
                string values = string.Join(", ", res.Select(v => $"0x{v:X4}"));
                Log.LogInfo($"ReadHoldingRegister，地址={address}, 数量={num}, 值: [{values}]");
                return new DriverHandlerResult(true,$"地址 ={ address }, 数量 ={ num}, 值:[{ values}]");
            }
            catch (Exception ex)
            {
                Log.LogError($"ReadHoldingRegister Error: {ex}");
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("WriteRegister")]
        [Param("address", DataType.String, "40001", Description = "")]
        [Param("value", DataType.String, "1", Description = "")]
        public IDriverHandlerResult WriteRegister(ParamValue address, ParamValue value)
        {
            try
            {
                if (!Connected) return new DriverHandlerResult(false, "Not connected");

                ushort addr = ushort.Parse(address);
                ushort writeVal = ushort.Parse(value);

                Log.LogInfo($"=== 开始写入寄存器 {addr} ===");
                Log.LogInfo($"尝试写入值: 0x{writeVal:X4} ({writeVal})");

                // 写入前先读取一次

                var beforeVal = ReadHoldingRegisters(addr, 1)[0];
                Log.LogInfo($"写入前读取: 0x{beforeVal:X4}");
                

                // 执行写入
                WriteSingleRegister(addr, writeVal);
                Log.LogInfo($"写入命令已发送");

                // 等待一下
                Thread.Sleep(200);

                // 写入后读取
                var afterVal = ReadHoldingRegisters(addr, 1)[0];
                Log.LogInfo($"写入后读取: 0x{afterVal:X4}");

                // 再等待一下再读一次
                Thread.Sleep(200);
                var afterVal2 = ReadHoldingRegisters(addr, 1)[0];
                Log.LogInfo($"写入后500ms读取: 0x{afterVal2:X4}");

                Log.LogInfo($"=== 写入寄存器 {addr} 完成 ===");

                return new DriverHandlerResult(true,
                    $"写入:0x{writeVal:X4}, 写入前:0x{beforeVal:X4}, 写入后:0x{afterVal:X4}, 500ms后:0x{afterVal2:X4}");
            }
            catch (Exception ex)
            {
                Log.LogError($"WriteRegister Error: {ex}");
                return new DriverHandlerResult(false, ex.ToString());
            }
        }
    }


}
           