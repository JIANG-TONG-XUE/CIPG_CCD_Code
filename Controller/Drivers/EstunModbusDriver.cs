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
    /// <summary>
    /// 基于 Modbus TCP 的 Estun 机器人驱动 (符合 RCS2 V2.0 标准)
    /// 通信地址：控制柜网口3 (示教器 ETH1)，默认 IP 192.168.6.68，端口 502
    /// </summary>
    [Bean(Type = typeof(IDeviceDriver), Name = "EstunModbusDriver", LifeTime = LifeTime.Transient)]
    [Param("Resource", DataType.String, "192.168.6.68:502", Description = "机器人控制柜 IP 和端口")]
    [Param("Timeout", DataType.Int32, 3000, Description = "Modbus 命令响应超时时间(ms)")]
    [Param("UnitId", DataType.Int32, 1, Description = "Modbus 单元标识符，通常为 1")]
    public class EstunModbusDriver : DeviceDriver
    {
        private string resource;
        private int timeout;
        private byte unitId = 1;
        private TcpClient tcpClient;
        private NetworkStream stream;
        private readonly object _lock = new object();
        private object lockObj = new object();
        private System.Threading.Timer _heartbeatTimer;
        private bool isHeartbeatRunning = false;
        private ushort transactionId = 0;

        #region 寄存器地址定义 (使用40001系列地址，与手册一致)
        // 只读区域 40001-40250
        private const ushort REG_HEARTBEAT = 40001;
        private const ushort REG_GLOBAL_SPEED_FB = 40002;
        private const ushort REG_CMD_PERMISSION_FB = 40003;
        private const ushort REG_ROBOT_STATUS = 40004;
        private const ushort REG_PROG_NAME_FB_START = 40005;
        private const ushort REG_SIMDO_1_16 = 40015;
        private const ushort REG_SIMDO_17_32 = 40016;
        private const ushort REG_SIMDO_33_48 = 40017;
        private const ushort REG_SIMDO_49_64 = 40018;
        private const ushort REG_SIMDO_65_80 = 40019;
        private const ushort REG_SIMDO_81_96 = 40020;
        private const ushort REG_SIMDO_97_112 = 40021;
        private const ushort REG_SIMDO_113_128 = 40022;
        private const ushort REG_DO_1_16 = 40023;
        private const ushort REG_DO_17_32 = 40024;
        private const ushort REG_DI_1_16 = 40025;
        private const ushort REG_DI_17_32 = 40026;
        private const ushort REG_CMD_STATUS = 40027;
        private const ushort REG_SIMAO_FLOAT_START = 40028;
        private const ushort REG_SIMAO_INT_START = 40092;

        // 写入区域 40251-40500
        private const ushort REG_CMD = 40251;
        private const ushort REG_HEARTBEAT_INTERVAL = 40252;
        private const ushort REG_GLOBAL_SPEED_SET = 40253;
        private const ushort REG_PROG_NAME_SET_START = 40254;
        private const ushort REG_SIMDI_1_16 = 40264;
        private const ushort REG_SIMDI_17_32 = 40265;
        private const ushort REG_SIMDI_33_48 = 40266;
        private const ushort REG_SIMDI_49_64 = 40267;
        private const ushort REG_SIMDI_65_80 = 40268;
        private const ushort REG_SIMDI_81_96 = 40269;
        private const ushort REG_SIMDI_97_112 = 40270;
        private const ushort REG_SIMDI_113_128 = 40271;
        private const ushort REG_SIMAI_FLOAT_START = 40272;
        private const ushort REG_SIMAI_INT_START = 40336;
        private const ushort REG_CMD_PERMISSION_SET = 40368;
        private const ushort REG_JOG_MODE = 40369;
        private const ushort REG_JOG_POS_START = 40370;
        private const ushort REG_JOG_NEG_START = 40376;
        private const ushort REG_TEACH_P = 40382;
        private const ushort REG_SET_JOG_COORD = 40383;
        private const ushort REG_SET_TOOL = 40384;
        private const ushort REG_SET_USER = 40385;
        private const ushort REG_MOVE_TO_P = 40386;
        private const ushort REG_MOVE_MODE = 40387;
        private const ushort REG_ARCH_HEIGHT_LOW = 40388;
        private const ushort REG_ARCH_HEIGHT_HIGH = 40389;
        private const ushort REG_ARCH_DESCENT_LOW = 40390;
        private const ushort REG_ARCH_DESCENT_HIGH = 40391;
        private const ushort REG_ARCH_TURN_LOW = 40392;
        private const ushort REG_ARCH_TURN_HIGH = 40393;
        private const ushort REG_JOG_JOINT_STEP_LOW = 40394;
        private const ushort REG_JOG_JOINT_STEP_HIGH = 40395;
        private const ushort REG_JOG_LINEAR_STEP_LOW = 40396;
        private const ushort REG_JOG_LINEAR_STEP_HIGH = 40397;
        private const ushort REG_WRITE_P_DATA_START = 40398;
        private const ushort REG_P_INDEX = 40420;
        private const ushort REG_P_ARRAY_START = 40421;
        private const ushort REG_P_ARRAY_OFFSET = 40422;
        #endregion

        public EstunModbusDriver()
        {
            base.DriverType = DriverType.TcpIp;
        }

        public override void Initialize(IDriverModel model)
        {
            base.Initialize(model);
            resource = model.Param("Resource").Val<string>();
            timeout = model.Param("Timeout").Val<int>();
            unitId = (byte)model.Param("UnitId").Val<int>();
        }

        public override void Connect()
        {
            try
            {
                lock (_lock)
                {
                    if (tcpClient == null)
                        tcpClient = new TcpClient();

                    var parts = resource.Split(':');
                    var ip = parts[0];
                    var port = parts.Length > 1 ? int.Parse(parts[1]) : 502;

                    IAsyncResult result = tcpClient.BeginConnect(ip, port, null, null);
                    bool success = result.AsyncWaitHandle.WaitOne(timeout);
                    if (success)
                    {
                        tcpClient.EndConnect(result);
                        stream = tcpClient.GetStream();
                        stream.ReadTimeout = timeout;
                        stream.WriteTimeout = timeout;
                        Connected = true;
                        StartHeartbeat();
                        EnsureRemoteMode();
                        Log.LogInfo($"EstunModbusDriver connected to {resource}");
                    }
                    else
                    {
                        tcpClient.Close();
                        throw new TimeoutException($"连接超时 ({timeout}ms)");
                    }
                }
            }
            catch (Exception ex)
            {
                Connected = false;
                Log.LogError($"EstunModbusDriver Connect Error: {ex}");
                throw;
            }
        }

        public override void Disconnect()
        {
            try
            {
                isHeartbeatRunning = false;
                _heartbeatTimer?.Dispose();
                _heartbeatTimer = null;

                lock (_lock)
                {
                    stream?.Close();
                    stream?.Dispose();
                    tcpClient?.Close();
                    tcpClient?.Dispose();
                    stream = null;
                    tcpClient = null;
                    Connected = false;
                }
                Log.LogInfo($"EstunModbusDriver disconnected from {resource}");
            }
            catch (Exception ex)
            {
                Log.LogError($"EstunModbusDriver Disconnect Error: {ex}");
            }
        }

        public override void Dispose()
        {
            Disconnect();
        }

        public override void EmcStop() { }

        #region Modbus 核心方法

        private void StartHeartbeat()
        {
            if (isHeartbeatRunning) return;
            isHeartbeatRunning = true;

            // 首次5秒后执行，之后每次回调中再重设
            _heartbeatTimer = new System.Threading.Timer(HeartbeatCallback, null, 3000, Timeout.Infinite);
            Log.LogInfo("心跳线程已启动，间隔3秒");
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
                    // 读取心跳寄存器（仅用于保持连接）
                  ReadHoldingRegisters(REG_HEARTBEAT, 1);
                }
                catch (Exception ex)
                {
                    Log.LogError($"心跳失败: {ex.Message}");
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

        /// <summary>
        /// 构建读请求（功能码0x03/0x04）
        /// </summary>
        private byte[] BuildReadRequest(byte slaveID, int functionCode, int startAddress, int length)
        {
            // 将PLC地址（40001起始）转换为协议地址（0起始）
            int protocolAddress = startAddress - 40001;
            if (protocolAddress < 0)
                throw new ArgumentException($"无效的PLC地址: {startAddress}，必须 >= 40001");

            List<byte> request = new List<byte>();

            transactionId++;
            if (transactionId > 65535) transactionId = 0;

            // MBAP头
            request.Add((byte)(transactionId >> 8));
            request.Add((byte)(transactionId & 0xFF));
            request.Add(0x00);
            request.Add(0x00);
            request.Add(0x00);
            request.Add(0x06); // 后续字节数（从站ID+功能码+地址+数量=6）

            // PDU
            request.Add(slaveID);
            request.Add((byte)functionCode);
            request.Add((byte)(protocolAddress >> 8));
            request.Add((byte)(protocolAddress & 0xFF));
            request.Add((byte)(length >> 8));
            request.Add((byte)(length & 0xFF));

            return request.ToArray();
        }

        /// <summary>
        /// 构建写单个寄存器请求（功能码0x06）
        /// </summary>
        private byte[] BuildWriteRequest(byte slaveID, int startAddress, int value)
        {
            int protocolAddress = startAddress - 40001;
            if (protocolAddress < 0)
                throw new ArgumentException($"无效的PLC地址: {startAddress}，必须 >= 40001");

            List<byte> request = new List<byte>();

            transactionId++;
            if (transactionId > 65535) transactionId = 0;

            request.Add((byte)(transactionId >> 8));
            request.Add((byte)(transactionId & 0xFF));
            request.Add(0x00);
            request.Add(0x00);
            request.Add(0x00);
            request.Add(0x06); // 长度固定为6

            request.Add(slaveID);
            request.Add(0x06);
            request.Add((byte)(protocolAddress >> 8));
            request.Add((byte)(protocolAddress & 0xFF));
            request.Add((byte)(value >> 8));
            request.Add((byte)(value & 0xFF));

            return request.ToArray();
        }

        /// <summary>
        /// 发送请求并返回完整响应（MBAP头 + PDU）
        /// </summary>
        //
        private byte[] SendReceive(byte[] request)
        {
            lock (lockObj)
            {
                try
                {
                    // 清空接收缓冲区
                    if (stream.DataAvailable)
                    {
                        byte[] clearBuffer = new byte[1024];
                        while (stream.DataAvailable)
                        {
                            stream.Read(clearBuffer, 0, clearBuffer.Length);
                        }
                    }

                    // 发送数据
                    stream.Write(request, 0, request.Length);
                    stream.Flush();
                    //Log.LogInfo($"发送: {BitConverter.ToString(request)}");

                    // 接收数据 - 先读取MBAP头 (7字节)
                    byte[] header = new byte[7];
                    int headerBytesRead = 0;
                    DateTime startTime = DateTime.Now;
                    int timeout = this.timeout;

                    // 读取MBAP头
                    while (headerBytesRead < 7 && (DateTime.Now - startTime).TotalMilliseconds < timeout)
                    {
                        if (stream.DataAvailable)
                        {
                            int bytesRead = stream.Read(header, headerBytesRead, 7 - headerBytesRead);
                            if (bytesRead > 0) headerBytesRead += bytesRead;
                        }
                        else
                        {
                            Thread.Sleep(10);
                        }
                    }

                    if (headerBytesRead < 7)
                        throw new TimeoutException("接收MBAP头超时");

                    // 解析数据长度
                    int dataLength = (header[4] << 8) + header[5];

                    // 【关键修正】长度包含了单元ID(1字节)，实际PDU长度 = dataLength - 1
                    int pduLength = dataLength > 0 ? dataLength - 1 : 0;

                    //Log.LogInfo($"MBAP头: 事务ID={(header[0] << 8) | header[1]}, 数据长度={dataLength}, PDU长度={pduLength}");

                    // 读取PDU数据
                    byte[] pduData = new byte[pduLength];
                    int pduBytesRead = 0;
                    startTime = DateTime.Now;

                    while (pduBytesRead < pduLength && (DateTime.Now - startTime).TotalMilliseconds < timeout)
                    {
                        if (stream.DataAvailable)
                        {
                            int bytesRead = stream.Read(pduData, pduBytesRead, pduLength - pduBytesRead);
                            if (bytesRead > 0) pduBytesRead += bytesRead;
                        }
                        else
                        {
                            Thread.Sleep(10);
                        }
                    }

                    if (pduBytesRead < pduLength)
                        throw new TimeoutException($"接收PDU数据超时: 期望{pduLength}字节, 实际{pduBytesRead}字节");

                    // 组合完整响应
                    byte[] response = new byte[7 + pduLength];
                    Array.Copy(header, 0, response, 0, 7);
                    Array.Copy(pduData, 0, response, 7, pduLength);

                    //Log.LogInfo($"接收: {BitConverter.ToString(response)}");

                    // 检查异常响应
                    if (pduLength >= 2)
                    {
                        byte func = pduData[0]; // pduData[0] 是功能码
                        if (func >= 0x80 && pduLength >= 3)
                        {
                            byte errCode = pduData[1];
                            throw new Exception($"Modbus错误: {GetModbusErrorCode(errCode)} (0x{errCode:X2})");
                        }
                    }

                    return response;
                }
                catch (Exception ex)
                {
                    Log.LogError($"通讯错误: {ex.Message}");
                    throw;
                }
            }
        }


        /// <summary>
        /// 读取保持寄存器（功能码0x03）
        /// </summary>
        public ushort[] ReadHoldingRegisters(ushort startAddress, ushort quantity)
        {
            if (quantity == 0 || quantity > 125)
                throw new ArgumentException("读取数量必须在1~125之间");

            byte[] request = BuildReadRequest(unitId, 0x03, startAddress, quantity);
            byte[] response = SendReceive(request);

            // 解析寄存器值（从PDU中提取）
            int byteCount = response[8];
            if (byteCount != quantity * 2)
                throw new Exception($"响应字节数不匹配: 期望{quantity * 2}, 实际{byteCount}");

            ushort[] values = new ushort[quantity];
            for (int i = 0; i < quantity; i++)
            {
                int idx = 9 + i * 2;
                values[i] = (ushort)((response[idx] << 8) | response[idx + 1]);
            }
            return values;
        }

        /// <summary>
        /// 写单个寄存器（功能码0x06）
        /// </summary>
        public void WriteSingleRegister(ushort address, ushort value)
        {
            byte[] request = BuildWriteRequest(unitId, address, value);
            byte[] response = SendReceive(request);

            // 验证响应内容（可选）
            byte func = response[7];
            if (func != 0x06)
                throw new Exception($"写响应功能码错误: 0x{func:X2}");
            // 可进一步验证地址和值
        }

        private string GetModbusErrorCode(byte errorCode)
        {
            switch (errorCode)
            {
                case 0x01: return "非法功能码";
                case 0x02: return "非法数据地址";
                case 0x03: return "非法数据值";
                case 0x04: return "从站设备故障";
                case 0x05: return "确认";
                case 0x06: return "从站设备忙";
                case 0x08: return "存储奇偶校验错";
                case 0x0A: return "网关路径不可用";
                case 0x0B: return "网关目标设备无响应";
                default: return "未知错误";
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

                    WriteSingleRegister(REG_CMD, 0);
                    Thread.Sleep(1000);
                    WriteSingleRegister(REG_CMD, 64);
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

        #endregion

        #region 对外公开的驱动方法

        [DriverHandler("ReadHoldingRegisterV2")]
        [Param("address", DataType.String, "40001", Description = "起始PLC地址（如40001）")]
        [Param("num", DataType.String, "1", Description = "寄存器数量")]
        public IDriverHandlerResult ReadHoldingRegisterV2(ParamValue address, ParamValue num)
        {
            try
            {
                if (!Connected) return new DriverHandlerResult(false, "未连接");
                ushort addr = ushort.Parse(address);
                ushort count = ushort.Parse(num);
                var values = ReadHoldingRegisters(addr, count);
                string result = string.Join(", ", values.Select(v => $"0x{v:X4}"));
                Log.LogInfo($"ReadHoldingRegister: 地址={addr}, 数量={count}, 值=[{result}]");
                return new DriverHandlerResult(true, $"值: [{result}]");
            }
            catch (Exception ex)
            {
                Log.LogError($"ReadHoldingRegister Error: {ex}");
                return new DriverHandlerResult(false, ex.Message);
            }
        }

        [DriverHandler("WriteRegisterV2")]
        [Param("address", DataType.String, "40001", Description = "PLC地址（如40001）")]
        [Param("value", DataType.String, "1", Description = "要写入的值（0~65535）")]
        public IDriverHandlerResult WriteRegisterV2(ParamValue address, ParamValue value)
        {
            try
            {
                if (!Connected) return new DriverHandlerResult(false, "未连接");
                ushort addr = ushort.Parse(address);
                ushort val = ushort.Parse(value);

                Log.LogInfo($"写寄存器: 地址={addr}, 值=0x{val:X4}");
                WriteSingleRegister(addr, val);

                // 验证写入（读回确认）
                var readback = ReadHoldingRegisters(addr, 1);
                if (readback.Length > 0 && readback[0] == val)
                {
                    Log.LogInfo($"写入成功，回读确认=0x{readback[0]:X4}");
                    return new DriverHandlerResult(true, $"写入成功，回读确认=0x{readback[0]:X4}");
                }
                else
                {
                    Log.LogInfo($"写入后回读不一致，期望0x{val:X4}，实际0x{readback[0]:X4}");
                    return new DriverHandlerResult(false, $"写入后回读不一致，期望0x{val:X4}，实际0x{readback[0]:X4}");
                }
                   
            }
            catch (Exception ex)
            {
                Log.LogError($"WriteRegister Error: {ex}");
                return new DriverHandlerResult(false, ex.Message);
            }
        }

        /// <summary>
        /// 设置机器人点位（自定义协议，使用40336/40337等）
        /// </summary>
        [DriverHandler("SetRobotPiontV2")]
        [Param("pointNum", DataType.String, "1")]
        public IDriverHandlerResult SetRobotPiontV2(ParamValue pointNum)
        {
            try
            {
                if (!Connected) return new DriverHandlerResult(false, "未连接");
                ushort pointNumber = ushort.Parse(pointNum);

                Log.LogInfo($"发送机器人点位{pointNumber}，写入40337");
                WriteSingleRegister(40337, pointNumber);
                Thread.Sleep(500);

                var readBack = ReadHoldingRegisters(40092, 1);
                if (readBack.Length > 0 && readBack[0] == 1)
                {
                    Log.LogInfo("机器人已回复确认 (40092=1)");
                    WriteSingleRegister(40337, 0); // 复位
                    return new DriverHandlerResult(true, $"点位{pointNumber}设置成功");
                }
                else
                {
                    Log.LogInfo($"机器人未确认，40092={readBack[0]}");
                    return new DriverHandlerResult(false, $"机器人未回复确认 (40092={readBack[0]})");
                }
            }
            catch (Exception ex)
            {
                Log.LogError($"SetRobotPiont Error: {ex}");
                return new DriverHandlerResult(false, ex.Message);
            }
        }

        /// <summary>
        /// 等待机器人到位（自定义协议，使用40093/40338等）
        /// </summary>
        [DriverHandler("WaitRobotInPlaceV2")]
        [Param("Timeout", DataType.String, "10000", Description = "超时时间(ms)")]
        public IDriverHandlerResult WaitRobotInPlaceV2(ParamValue Timeout)
        {
            try
            {
                if (!Connected) return new DriverHandlerResult(false, "未连接");
                int timeoutMs = int.Parse(Timeout);
                int elapsed = 0;
                int interval = 100;

                Log.LogInfo($"等待机器人到位，超时{timeoutMs}ms");

                // 轮询40093直到为1
                bool inPlace = false;
                while (elapsed < timeoutMs)
                {
                    var val = ReadHoldingRegisters(40093, 1);
                    if (val.Length > 0 && val[0] == 1)
                    {
                        inPlace = true;
                        Log.LogInfo($"机器人已到位 (40093=1)");
                        break;
                    }
                    Thread.Sleep(interval);
                    elapsed += interval;
                }

                if (!inPlace)
                {
                    Log.LogError($"等待到位超时");
                    return new DriverHandlerResult(false, "等待到位超时");
                }

                // 发送完成信号：40338=1
                WriteSingleRegister(40338, 1);
                Thread.Sleep(200);

                // 等待机器人回复（40093变为0）
                elapsed = 0;
                bool ack = false;
                while (elapsed < timeoutMs)
                {
                    var val = ReadHoldingRegisters(40093, 1);
                    if (val.Length > 0 && val[0] == 0)
                    {
                        ack = true;
                        Log.LogInfo("机器人已回复 (40093=0)");
                        break;
                    }
                    Thread.Sleep(interval);
                    elapsed += interval;
                }

                // 复位40338=0
                WriteSingleRegister(40338, 0);

                if (ack)
                    return new DriverHandlerResult(true, "机器人到位交互完成");
                else
                    return new DriverHandlerResult(false, "等待机器人回复超时");
            }
            catch (Exception ex)
            {
                Log.LogError($"WaitRobotInPlace Error: {ex}");
                return new DriverHandlerResult(false, ex.Message);
            }
        }


        #endregion
    }
}