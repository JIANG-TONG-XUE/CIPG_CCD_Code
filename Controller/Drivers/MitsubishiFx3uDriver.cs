using MitsubishiComWrapper; // 引用新的DLL
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EvtApp.Controller.Drivers {

    [Bean(Type = typeof(IDeviceDriver), Name = "MitsubishiFx3uDriver", LifeTime = LifeTime.Transient)]
    [Param("LogicalStationNumber", DataType.Int32, 1, Description = "MX Component logical station number")]
    [Param("Password", DataType.String, "", Description = "PLC connection password")]
    public class MitsubishiFx3uDriver : DeviceDriver {

        private IMitsubishiComWrapper _plcWrapper;
        private int _logicalStationNumber = 1;
        private string _password = "";

        public MitsubishiFx3uDriver()
        {
            base.DriverType = DriverType.PLC;
        }

        public override void Initialize(IDriverModel model)
        {
            base.Initialize(model);
            _logicalStationNumber = int.Parse(model.Param("LogicalStationNumber").Value);
            _password = model.Param("Password").Value;

            // 使用封装后的COM包装器
            _plcWrapper = new MitsubishiFx3uComWrapper();
        }

        public override void Connect()
        {
            try
            {
                bool success = _plcWrapper.Connect(_logicalStationNumber, _password);
                if (success)
                {
                    Connected = true;
                    Log.LogInfo($"Mitsubishi FX3U connected successfully. Station: {_logicalStationNumber}");
                }
                else
                {
                    Connected = false;
                    Log.LogError($"Mitsubishi FX3U connection failed.");
                    throw new Exception($"Mitsubishi FX3U connection failed.");
                }
            }
            catch (Exception ex)
            {
                Connected = false;
                Log.LogError($"Mitsubishi FX3U connection error: {ex.Message}");
                throw ex;
            }
        }

        public override void Disconnect()
        {
            try
            {
                if (Connected)
                {
                    _plcWrapper.Disconnect();
                    Connected = false;
                    Log.LogInfo("Mitsubishi FX3U disconnected successfully.");
                }
            }
            catch (Exception ex)
            {
                Log.LogError($"Mitsubishi FX3U disconnection error: {ex.Message}");
            }
        }

        public override void Dispose()
        {
            try
            {
                _plcWrapper?.Dispose();
                _plcWrapper = null;
            }
            catch (Exception ex)
            {
                Log.LogError($"Mitsubishi FX3U dispose error: {ex.Message}");
            }
        }

        public override void EmcStop()
        {
            try
            {
                //_plcWrapper.SetCpuStatus(0); // STOP
                Log.LogInfo("Mitsubishi FX3U emergency stop executed.");
            }
            catch (Exception ex)
            {
                Log.LogError($"Mitsubishi FX3U emergency stop error: {ex.Message}");
            }
        }

        #region DriverHelps

        [DriverHandler("ReadDevice")]
        [Param("DeviceName", DataType.String, "D0", Description = "Device address to read")]
        public IDriverHandlerResult ReadDevice(ParamValue DeviceName)
        {
            try
            {
                string deviceName = DeviceName.Value;
                //Log.LogInfo($"读取PLC({DeviceName})");
                int value = _plcWrapper.ReadDevice(deviceName);
                //Log.LogInfo($"读取PLC({DeviceName})-》({value})");
                return new DriverHandlerResult(true, $"Read device {deviceName}: {value}", value);
            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"Read device error: {ex.Message}");
            }
        }

        [DriverHandler("WriteDevice")]
        [Param("DeviceName", DataType.String, "D0", Description = "Device address to write")]
        [Param("DValue", DataType.Int32, 1, Description = "Value to write")]
        public IDriverHandlerResult WriteDevice(ParamValue DeviceName, ParamValue DValue)
        {
            try
            {
                string deviceName = DeviceName.Value;
                int value = int.Parse(DValue.Value);
                _plcWrapper.WriteDevice(deviceName, value);
                Log.LogInfo($"写入PLC({DeviceName})-》({DValue})");

                return new DriverHandlerResult(true, $"Write device {deviceName}: {value}");
            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"Write device error: {ex.Message}");
            }
        }

        [DriverHandler("ReadDeviceBlock")]
        [Param("DeviceName", DataType.String, "D0", Description = "Start device address")]
        [Param("Size", DataType.Int32, 10, Description = "Number of devices to read")]
        public IDriverHandlerResult ReadDeviceBlock(ParamValue DeviceName, ParamValue Size)
        {
            try
            {
                string deviceName = DeviceName.Value;
                int size = int.Parse(Size.Value);
                int[] values = _plcWrapper.ReadDeviceBlock(deviceName, size);
                string valuesStr = string.Join(",", values);
                return new DriverHandlerResult(true, $"Read device block {deviceName}[{size}]: {valuesStr}", values);
            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"Read device block error: {ex.Message}");
            }
        }

        [DriverHandler("ReadDeviceString")]
        [Param("DeviceName", DataType.String, "R1000", Description = "Start device address")]
        [Param("CharCount", DataType.Int32, 10, Description = "Number of characters to read")]
        [Param("BytesPerChar", DataType.Int32, 1, Description = "Bytes per character (1 for ASCII, 2 for Unicode)")]
        [Param("TrimNull", DataType.Bool, true, Description = "Whether to trim null characters")]
        [Param("IsBigEndian", DataType.Bool, true, Description = "Whether the PLC uses Big-Endian byte order")]
        public IDriverHandlerResult ReadDeviceString(ParamValue DeviceName, ParamValue CharCount, ParamValue BytesPerChar, ParamValue TrimNull, ParamValue IsBigEndian)
        {
            try
            {
                string deviceName = DeviceName.Value;
                int charCount = int.Parse(CharCount.Value);
                int bytesPerChar = int.Parse(BytesPerChar.Value);
                bool trimNull = bool.Parse(TrimNull.Value);
                bool isBigEndian = bool.Parse(IsBigEndian.Value);

                // 计算需要读取的寄存器数量
                // 对于ASCII，每个寄存器包含2个字符；对于Unicode，每个寄存器包含1个字符
                int registerCount = bytesPerChar == 1 ?
                    (int)Math.Ceiling(charCount / 2.0) : // ASCII：每个寄存器2字符
                    charCount; // Unicode：每个寄存器1字符

                // 读取设备块数据
                int[] values = _plcWrapper.ReadDeviceBlock(deviceName, registerCount);

                string resultString;

                if (bytesPerChar == 2)
                {
                    // Unicode编码处理
                    byte[] bytes = new byte[charCount * 2];

                    for (int i = 0; i < charCount && i < values.Length; i++)
                    {
                        if (isBigEndian)
                        {
                            // 大端模式：高位字节在前
                            bytes[i * 2] = (byte)((values[i] >> 8) & 0xFF);     // 高字节
                            bytes[i * 2 + 1] = (byte)(values[i] & 0xFF);         // 低字节
                        }
                        else
                        {
                            // 小端模式：低位字节在前
                            bytes[i * 2] = (byte)(values[i] & 0xFF);             // 低字节
                            bytes[i * 2 + 1] = (byte)((values[i] >> 8) & 0xFF);  // 高字节
                        }
                    }

                    // 根据字节序选择合适的编码
                    if (isBigEndian)
                    {
                        // 大端Unicode
                        resultString = Encoding.BigEndianUnicode.GetString(bytes);
                    }
                    else
                    {
                        // 小端Unicode
                        resultString = Encoding.Unicode.GetString(bytes);
                    }
                }
                else
                {
                    // ASCII编码处理 - 考虑高低位
                    byte[] asciiBytes = new byte[charCount * 2]; // 分配足够空间

                    int byteIndex = 0;
                    for (int i = 0; i < values.Length && byteIndex < asciiBytes.Length; i++)
                    {
                        if (isBigEndian)
                        {
                            // 大端模式：先处理高字节，再处理低字节
                            if (byteIndex < asciiBytes.Length)
                                asciiBytes[byteIndex++] = (byte)((values[i] >> 8) & 0xFF); // 高字节
                            if (byteIndex < asciiBytes.Length)
                                asciiBytes[byteIndex++] = (byte)(values[i] & 0xFF);         // 低字节
                        }
                        else
                        {
                            // 小端模式：先处理低字节，再处理高字节
                            if (byteIndex < asciiBytes.Length)
                                asciiBytes[byteIndex++] = (byte)(values[i] & 0xFF);         // 低字节
                            if (byteIndex < asciiBytes.Length)
                                asciiBytes[byteIndex++] = (byte)((values[i] >> 8) & 0xFF); // 高字节
                        }
                    }

                    // 只取所需长度的字符
                    resultString = Encoding.ASCII.GetString(asciiBytes, 0, Math.Min(charCount, byteIndex));
                }

                // 去除空字符
                if (trimNull)
                {
                    resultString = resultString.TrimEnd('\0');
                    // 也去除字符串中间的空字符（如果有）
                    int nullIndex = resultString.IndexOf('\0');
                    if (nullIndex >= 0)
                    {
                        resultString = resultString.Substring(0, nullIndex);
                    }
                }

                return new DriverHandlerResult(true, $"Read string from {deviceName}[{charCount} chars]: \"{resultString}\"", resultString.Trim());
            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"Read device string error: {ex.Message}");
            }
        }

        [DriverHandler("WriteDeviceStringEx")]
        [Param("DeviceName", DataType.String, "R1000", Description = "Start device address")]
        [Param("StringValue", DataType.String, "EVT SB 123456788", Description = "String value to write")]
        [Param("EncodingType", DataType.String, "ASCII", Description = "Encoding type: ASCII, UTF8, Unicode, BigEndianUnicode")]
        [Param("MaxLength", DataType.Int32, 0, Description = "Maximum characters to write (0 for unlimited)")]
        [Param("PadWithNulls", DataType.Bool, false, Description = "Whether to pad remaining space with null characters")]
        [Param("IsBigEndian", DataType.Bool, true, Description = "Whether the PLC uses Big-Endian byte order")]
        public IDriverHandlerResult WriteDeviceStringEx(ParamValue DeviceName, ParamValue StringValue, ParamValue EncodingType, ParamValue MaxLength, ParamValue PadWithNulls, ParamValue IsBigEndian)
        {
            try
            {
                string deviceName = DeviceName.Value;
                string stringValue = StringValue.Value;
                string encodingType = EncodingType.Value.ToUpper();
                int maxLength = int.Parse(MaxLength.Value);
                bool padWithNulls = bool.Parse(PadWithNulls.Value);

                // 限制字符串长度
                if (maxLength > 0 && stringValue.Length > maxLength)
                {
                    stringValue = stringValue.Substring(0, maxLength);
                }

                // 根据编码类型确定字节序和编码
                Encoding encoding;
                bool isBigEndian = bool.Parse(IsBigEndian);
                int bytesPerChar;

                switch (encodingType)
                {
                    case "UTF8":
                        encoding = Encoding.UTF8;
                        bytesPerChar = 1; // 简化处理
                        break;
                    case "UNICODE":
                        encoding = Encoding.Unicode;
                        bytesPerChar = 2;
                        break;
                    case "BIGENDIANUNICODE":
                        encoding = Encoding.BigEndianUnicode;
                        bytesPerChar = 2;
                        break;
                    case "ASCII":
                    default:
                        encoding = Encoding.ASCII;
                        bytesPerChar = 1;
                        break;
                }

                // 转换为字节数组
                byte[] bytes = encoding.GetBytes(stringValue);

                // 如果需要填充空字符
                if (padWithNulls && maxLength > 0)
                {
                    int targetByteLength = maxLength * bytesPerChar;
                    if (bytes.Length < targetByteLength)
                    {
                        byte[] paddedBytes = new byte[targetByteLength];
                        Array.Copy(bytes, paddedBytes, bytes.Length);
                        // 剩余部分填充0
                        for (int i = bytes.Length; i < targetByteLength; i++)
                        {
                            paddedBytes[i] = 0;
                        }
                        bytes = paddedBytes;
                    }
                }

                // 计算寄存器数量
                int registerCount = bytesPerChar == 1 ?
                    (int)Math.Ceiling(bytes.Length / 2.0) : // ASCII：每寄存器2字节
                    (int)Math.Ceiling(bytes.Length / 2.0);  // Unicode：每寄存器2字节

                int[] registerValues = new int[registerCount];

                // 填充寄存器值
                for (int i = 0; i < registerCount; i++)
                {
                    int byteIndex = i * 2;
                    byte byte1 = byteIndex < bytes.Length ? bytes[byteIndex] : (byte)0;
                    byte byte2 = (byteIndex + 1) < bytes.Length ? bytes[byteIndex + 1] : (byte)0;

                    if (isBigEndian)
                    {
                        // 大端模式：先存储的字节在高位
                        registerValues[i] = (byte1 << 8) | byte2;
                    }
                    else
                    {
                        // 小端模式：先存储的字节在低位
                        registerValues[i] = (byte2 << 8) | byte1;
                    }
                }

                // 写入设备块数据
                _plcWrapper.WriteDeviceBlock(deviceName, registerValues);

                return new DriverHandlerResult(true, $"Write string to {deviceName}: \"{StringValue.Value}\" (Encoding: {encodingType}, Registers: {registerValues.Length})");
            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"Write device string error: {ex.Message}");
            }
        }
        [DriverHandler("WriteDeviceBlock")]
        [Param("DeviceName", DataType.String, "D0", Description = "Start device address")]
        [Param("Values", DataType.String, "0,1,2", Description = "Values to write (comma separated)")]
        public IDriverHandlerResult WriteDeviceBlock(ParamValue DeviceName, ParamValue Values)
        {
            try
            {
                string deviceName = DeviceName.Value;
                string valuesStr = Values.Value;
                int[] values = valuesStr.Split(',').Select(v => int.Parse(v.Trim())).ToArray();
                _plcWrapper.WriteDeviceBlock(deviceName, values);

                return new DriverHandlerResult(true, $"Write device block {deviceName}[{values.Length}]: {valuesStr}");
            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"Write device block error: {ex.Message}");
            }
        }

        [DriverHandler("ReadDeviceRandom")]
        [Param("DeviceNames", DataType.String, "D0,D1,D2", Description = "Device addresses to read (comma separated)")]
        public IDriverHandlerResult ReadDeviceRandom(ParamValue DeviceNames)
        {
            try
            {
                string deviceNamesStr = DeviceNames.Value;
                string[] deviceNames = deviceNamesStr.Split(',').Select(d => d.Trim()).ToArray();
                int[] values = _plcWrapper.ReadDeviceRandom(deviceNames);
                string valuesStr = string.Join(",", values);

                return new DriverHandlerResult(true, $"Read device random: {valuesStr}", valuesStr);
            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"Read device random error: {ex.Message}");
            }
        }

        [DriverHandler("GetCpuType")]
        public IDriverHandlerResult GetCpuType()
        {
            try
            {
                var cpu = _plcWrapper.GetCpuType();
                
                return new DriverHandlerResult(true, $"CPU Msg: {cpu}", cpu);
            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"Get CPU type error: {ex.Message}");
            }
        }

        [DriverHandler("SetCpuStatus")]
        [Param("Status", DataType.Int32, 0, Description = "CPU status (0:STOP, 1:RUN)")]
        public IDriverHandlerResult SetCpuStatus(ParamValue Status)
        {
            try
            {
                int status = int.Parse(Status.Value);
                bool success = _plcWrapper.SetCpuStatus(status);
                if (success)
                {
                    string statusText = status == 0 ? "STOP" : "RUN";
                    return new DriverHandlerResult(true, $"CPU status set to: {statusText}");
                }
                else
                {
                    return new DriverHandlerResult(false, "Set CPU status failed");
                }
            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"Set CPU status error: {ex.Message}");
            }
        }

        [DriverHandler("GetClockData")]
        public IDriverHandlerResult GetClockData()
        {
            try
            {
                var plcDateTime = _plcWrapper.GetClockData();
                string dateTimeStr = plcDateTime.ToString("yyyy-MM-dd HH:mm:ss");

                return new DriverHandlerResult(true, $"PLC Clock: {dateTimeStr}", dateTimeStr);
            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"Get clock data error: {ex.Message}");
            }
        }

        [DriverHandler("SetClockData")]
        public IDriverHandlerResult SetClockData()
        {
            try
            {
                var reslut = _plcWrapper.SetClockData();
                string dateTimeStr = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                return new DriverHandlerResult(true, $"PLC Set Clock: {dateTimeStr}:{reslut}");
            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"Get clock data error: {ex.Message}");
            }
        }



        [DriverHandler("WriteDobleDevice")]
        [Param("DeviceName", DataType.String, "D0", Description = "Device address to write")]
        [Param("DValue", DataType.Int32, 1, Description = "Value to write")]
        public IDriverHandlerResult WriteDobleDevice(ParamValue deviceName, ParamValue dValue)
        {
            if (deviceName?.Value == null)
                return new DriverHandlerResult(false, "Device name is null or empty");

            if (dValue?.Value == null)
                return new DriverHandlerResult(false, "Value is null or empty");

            try
            {
                // 解析设备地址
                string targetDevice = deviceName.Value.Trim();
                if (string.IsNullOrEmpty(targetDevice))
                    return new DriverHandlerResult(false, "Device name is empty");

                // 解析整数值
                if (!int.TryParse(dValue.Value, out int valueToWrite))
                    return new DriverHandlerResult(false, $"Invalid integer value: {dValue.Value}");

                // 将int拆分为高低位
                ushort lowWord = (ushort)(valueToWrite & 0xFFFF);
                ushort highWord = (ushort)((valueToWrite >> 16) & 0xFFFF);

                // 写入PLC - 假设需要连续写入两个16位寄存器
                _plcWrapper.WriteDevice(targetDevice, lowWord);

                // 计算下一个寄存器地址（如D0 -> D1）
                string nextDevice = GetNextDeviceAddress(targetDevice);
                _plcWrapper.WriteDevice(nextDevice, highWord);

                Log.LogInfo($"写入PLC成功 - 设备:{targetDevice}/{nextDevice} 值:{valueToWrite}(0x{valueToWrite:X8}) 低位:{lowWord}(0x{lowWord:X4}) 高位:{highWord}(0x{highWord:X4})");

                return new DriverHandlerResult(true, $"写入设备成功: {targetDevice}/{nextDevice} = {valueToWrite}");
            }
            catch (FormatException ex)
            {
                string errorMsg = $"数值格式错误: {dValue.Value} - {ex.Message}";
                Log.LogError(errorMsg);
                return new DriverHandlerResult(false, errorMsg);
            }
            catch (OverflowException ex)
            {
                string errorMsg = $"数值超出范围: {dValue.Value} - {ex.Message}";
                Log.LogError(errorMsg);
                return new DriverHandlerResult(false, errorMsg);
            }
            catch (Exception ex)
            {
                string errorMsg = $"写入设备时发生错误: {ex.Message}";
                Log.LogError(errorMsg);
                return new DriverHandlerResult(false, errorMsg);
            }
        }

        /// <summary>
        /// 获取下一个设备地址（如D0 -> D1）
        /// </summary>
        private string GetNextDeviceAddress(string currentAddress)
        {
            if (string.IsNullOrEmpty(currentAddress))
                throw new ArgumentException("设备地址不能为空", nameof(currentAddress));

            // 分离字母部分和数字部分
            int digitIndex = currentAddress.Length - 1;
            while (digitIndex >= 0 && char.IsDigit(currentAddress[digitIndex]))
            {
                digitIndex--;
            }

            if (digitIndex < 0)
                throw new ArgumentException($"无效的设备地址格式: {currentAddress}");

            string prefix = currentAddress.Substring(0, digitIndex + 1);
            string numberStr = currentAddress.Substring(digitIndex + 1);

            if (!int.TryParse(numberStr, out int number))
                throw new ArgumentException($"设备地址数字部分无效: {currentAddress}");

            return $"{prefix}{number + 1}";
        }
        #endregion
    }
}