using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller.Bus {

    public interface IPlcChannel {
        /// <summary>
        /// channel identification
        /// </summary>
        string Identify { set; get; }

        /// <summary>
        /// start address of the data to be write or read in plc
        /// </summary>
        string Mapping { get; }

        /// <summary>
        /// bytes arrange type in plc
        /// </summary>
        bool LittleEndian { get; }

        /// <summary>
        /// the type of data in plc
        /// </summary>
        DataType DataType { get; }

        /// <summary>
        /// the byte size of the data type
        /// </summary>
        int TypeSize { get; }

        /// <summary>
        /// size of data to read or write
        /// </summary>
        int Length { get; }

        /// <summary>
        /// is data type bool
        /// </summary>
        bool IsBit { get; }

        /// <summary>
        /// data bytes
        /// </summary>
        byte[] Bytes { get; }

        /// <summary>
        /// 8 bits, Bytes.Length
        /// </summary>
        int ByteCount { get; }

        /// <summary>
        /// 16 bits, WordCount = ByteCount / 2
        /// </summary>
        int WordCount { get; }

        /// <summary>
        /// value as string
        /// </summary>
        string Value { set; get; }

        /// <summary>
        /// load bytes from plc
        /// </summary>
        /// <param name="bytes"></param>
        void Load(byte[] bytes);

        /// <summary>
        /// get the data from plc
        /// 
        /// if read channel, must load before get data
        /// </summary>
        /// <typeparam name="D"></typeparam>
        /// <returns></returns>
        D Val<D>();

        /// <summary>
        /// get the indexed data from plc
        /// 
        /// if read channel, must load before get data
        /// </summary>
        /// <typeparam name="D"></typeparam>
        /// <param name="index"></param>
        /// <returns></returns>
        D Val<D>(int index);

        /// <summary>
        /// get the datas from plc
        /// 
        /// if read channel, must load before get datas
        /// </summary>
        /// <typeparam name="D"></typeparam>
        /// <returns></returns>
        D[] Vals<D>();

        /// <summary>
        /// set the data of plc
        /// </summary>
        /// <typeparam name="D"></typeparam>
        /// <param name="values"></param>
        void Val(params object[] values);

    }
    public class PlcChannel : ParamValue, IPlcChannel {

        #region bytes data
        private int _count = 0;
        public bool LittleEndian { private set; get; }

        [JsonIgnore]
        public byte[] Bytes { private set; get; }

        [JsonIgnore]
        public bool IsBit => DataType == DataType.Bool;

        [JsonIgnore]
        public int ByteCount => Length * TypeSize;

        [JsonIgnore]
        public int WordCount => (_count > 0)?_count: (ByteCount % 2 == 0 ? ByteCount / 2 : ByteCount / 2 + 1);

        #endregion

        #region construactors

        public PlcChannel(string address, string stringVal, DataType type, bool isLittleEndian = false)
            : base(address, rawVal: stringVal, type, address) {
            this.LittleEndian = isLittleEndian;
            this.Bytes = ValuesToBytes();
        }

        public PlcChannel(string address, object realVal, bool isLittleEndian = false)
           : base(address, realVal: realVal, address) {
            this.LittleEndian = isLittleEndian;
            this.Bytes = ValuesToBytes();
        }

        public PlcChannel(string address, object[] realVals, bool isLittleEndian = false)
           : base(address, realVals: realVals, address) {
            this.LittleEndian = isLittleEndian;
            this.Bytes = ValuesToBytes();
        }

        public PlcChannel(ParamValue value, bool isLittleEndian = false)
            : base(value.Identify, value.Value, value.DataType, value.Mapping) {
            this.LittleEndian = isLittleEndian;
            this.Bytes = ValuesToBytes();
        }


        #endregion

        #region value access

        public void Load(byte[] bytes) {
            AssertBytesSize(bytes);

            byte[] buffer = new byte[ByteCount];
            Array.Copy(bytes, bytes.Length - ByteCount, buffer, 0, ByteCount);
            buffer = EndianFormat(buffer);

            if (null != this.Bytes && Enumerable.SequenceEqual(this.Bytes, buffer))
                return;

            this.Bytes = buffer;
            var objVals = new object[Length];
            for (int i = 0; i < Length; i++) {
                int startIndex = i * TypeSize;
                object val = BytesToValue(this.DataType, this.Bytes, startIndex);
                objVals[i] = val;
            }

            base.Val(objVals);
        }

        #endregion

        #region extends private method

        private void AssertBytesSize(byte[] bytes) {
            int byteLen = bytes?.Length ?? 0;
            if (byteLen < ByteCount)
                throw new ArgumentException($"bytes size not enough, expected {ByteCount}, actual {byteLen}");
        }

        private byte[] EndianFormat(byte[] bytes) {
            if (BitConverter.IsLittleEndian == LittleEndian) {
                return bytes;
            } else {
                byte[] format = new byte[bytes.Length];
                if (bytes.Length % 2 != 0) {
                    for (int i = 0; i < bytes.Length - 1;) {
                        format[i] = bytes[i + 1];
                        format[i + 1] = bytes[i];
                        i += 2;
                    }
                    format[bytes.Length - 1] = bytes[bytes.Length - 1];
                } else {
                    for (int i = 0; i < bytes.Length;) {
                        format[i] = bytes[i + 1];
                        format[i + 1] = bytes[i];
                        i += 2;
                    }
                }

                return format;
            }
        }

        private byte[] ValuesToBytes() {
            using (var package = new MemoryStream(ByteCount)) {
                switch (this.DataType) {
                    case DataType.Bool:
                        foreach (bool val in Vals<bool>()) {
                            byte[] bytes = BitConverter.GetBytes(val);
                            package.Write(EndianFormat(bytes), 0, bytes.Length);
                        }
                        break;
                    case DataType.Byte:
                        package.Write(Vals<byte>(), 0, Length);
                        break;
                    case DataType.Int16:
                        foreach (short val in Vals<short>()) {
                            byte[] bytes = BitConverter.GetBytes(val);
                            package.Write(EndianFormat(bytes), 0, bytes.Length);
                        }
                        break;
                    case DataType.UInt16:
                        foreach (ushort val in Vals<ushort>()) {
                            byte[] bytes = BitConverter.GetBytes(val);
                            package.Write(EndianFormat(bytes), 0, bytes.Length);
                        }
                        break;
                    case DataType.Int32:
                        foreach (int val in Vals<int>()) {
                            byte[] bytes = BitConverter.GetBytes(val);
                            package.Write(EndianFormat(bytes), 0, bytes.Length);
                        }
                        break;
                    case DataType.UInt32:
                        foreach (uint val in Vals<uint>()) {
                            byte[] bytes = BitConverter.GetBytes(val);
                            package.Write(EndianFormat(bytes), 0, bytes.Length);
                        }
                        break;
                    case DataType.Int64:
                        foreach (long val in Vals<long>()) {
                            byte[] bytes = BitConverter.GetBytes(val);
                            package.Write(EndianFormat(bytes), 0, bytes.Length);
                        }
                        break;
                    case DataType.UInt64:
                        foreach (ulong val in Vals<ulong>()) {
                            byte[] bytes = BitConverter.GetBytes(val);
                            package.Write(EndianFormat(bytes), 0, bytes.Length);
                        }
                        break;
                    case DataType.Single:
                        foreach (float val in Vals<float>()) {
                            byte[] bytes = BitConverter.GetBytes(val);
                            package.Write(EndianFormat(bytes), 0, bytes.Length);
                        }
                        break;
                    case DataType.Double:
                        foreach (double val in Vals<double>()) {
                            byte[] bytes = BitConverter.GetBytes(val);
                            package.Write(EndianFormat(bytes), 0, bytes.Length);
                        }
                        break;
                    case DataType.String:
                        foreach (string val in Vals<string>()) {
                            byte[] bytes = new byte[TypeSize];
                            byte[] dataBytes = Encoding.UTF8.GetBytes(val);
                            Array.Copy(dataBytes, bytes, dataBytes.Length);
                            package.Write(EndianFormat(bytes), 0, bytes.Length);
                        }
                        break;
                }

                return package.ToArray();
            }
        }

        private object BytesToValue(DataType type, byte[] bytes, int startIndex) {
            switch (type) {
                case DataType.Bool:
                    return BitConverter.ToBoolean(this.Bytes, startIndex);
                case DataType.Byte:
                    return bytes[startIndex];
                case DataType.Int16:
                    return BitConverter.ToInt16(this.Bytes, startIndex);
                case DataType.UInt16:
                    return BitConverter.ToUInt16(this.Bytes, startIndex);
                case DataType.Int32:
                    return BitConverter.ToInt32(this.Bytes, startIndex);
                case DataType.UInt32:
                    return BitConverter.ToUInt32(this.Bytes, startIndex);
                case DataType.Int64:
                    return BitConverter.ToInt64(this.Bytes, startIndex);
                case DataType.UInt64:
                    return BitConverter.ToUInt64(this.Bytes, startIndex);
                case DataType.Single:
                    return BitConverter.ToSingle(this.Bytes, startIndex);
                case DataType.Double:
                    return BitConverter.ToDouble(this.Bytes, startIndex);
                case DataType.String:
                    return Encoding.ASCII.GetString(this.Bytes, startIndex, TypeSize).Trim('\0', ' ');
                default:
                    throw new ArgumentException($"type {type} not supported");
            }
        }

        #endregion

    }
}
