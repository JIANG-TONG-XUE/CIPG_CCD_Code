using EvtApp.Tools;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller.Bus {
    
    public class ModbusRtuRequest : IRpcRequest {

        public bool IsCrcCheck { set; get; }

        public bool Success { set; get; } = false;

        public string Message { set; get; }

        public byte[] Response { set; get; }


        public virtual byte[] Bytes => throw new NotImplementedException();

        public virtual int ByteCount => throw new NotImplementedException();

        protected char AreaCode { private set; get; }


        protected byte[] Head = new byte[] {
            0x00, // UnitCode
            0x00, // FuncCode
            0x00, // Address
            0x00,
            0x00,// Register Count
            0x00
        };

        public byte UnitCode {
            get => Head[0];
            set => Head[0] = value;
        }

        public byte FuncCode {
            get => Head[1];
            protected set => Head[1] = value;
        }

        public ushort Address {
            get { return BitConverter.ToUInt16(new[] { Head[3], Head[2] }, 0); }
            private set {
                Head[2] = (byte)((value >> 8) & 0xFF);
                Head[3] = (byte)(value & 0xFF);
            }
        }

        /// <summary>
        /// if coil or discard data, DataCount is size of data
        /// if data block, DataCount is WordCount
        /// </summary>
        public ushort RegisterCount {
            get { return BitConverter.ToUInt16(new[] { Head[5], Head[4] }, 0); }
            protected set {
                Head[4] = (byte)((value >> 8) & 0xFF);
                Head[5] = (byte)(value & 0xFF);
            }
        }

        public ModbusRtuRequest(string address) {
            AreaCode = address[0];
            Address = ushort.Parse(address.Substring(1));
        }

    }
    public class ModbusRtuWriteRequest : ModbusRtuRequest {
        private byte[] data;

        public override int ByteCount {
            get {

                var count = Head.Length + this.data.Length;
                if (FuncCode == 16) {
                    count += 1;
                } else if (FuncCode == 5 || FuncCode == 6) {
                    count -= 2;
                }
                return count;
            }
        }

        public override byte[] Bytes => BytesCommand();

        public ModbusRtuWriteRequest(string address, byte[] data, bool isBit = false) : base(address) {
            this.data = data;
            this.RegisterCount = isBit ? (ushort)(data.Length * 8) : (ushort)(data.Length / 2);
            this.FuncCode = ParserFunCode();
        }

        private byte ParserFunCode() {
            
            switch (base.AreaCode) {
                case 'C': // Coil
                    return RegisterCount == 1 ? (byte)5 : (byte)15;
                case 'H': // Holder registers
                    return (byte)16;
                case 'I': //Write Hoder Data Register
                    return (byte)6;
                default:
                    throw new ArgumentException("not supported");
            }
        }

        private byte[] BytesCommand() {
            
            using (var package = new MemoryStream(ByteCount)) {
                
                if (FuncCode == 5 || FuncCode == 6) {
                    package.Write(Head, 0, Head.Length - 2);
                }
                else {
                    package.Write(Head, 0, Head.Length);
                }
                
                if (FuncCode == 16) {
                    package.WriteByte((byte)data.Length);
                }
                
                package.Write(data, 0, data.Length);

                return UtilsTools.GetCRC16(package.ToArray());
            }
        }
    }
    public class ModbusRtuClient: RpcSerialClient {

        protected override bool Available => device.BytesToRead > 3;

        public byte UnitCode { set; get; }

        public ModbusRtuClient(string resource, int timeout = 1500) {
            var args = resource.Split(':');
            if (args.Length < 1) {
                throw new ArgumentException($"resource is not valid" +
                    $"(ex => COM1[:9600][:8][:One][:None][:utf-8])");
            }

            this.Port = args[0];
            this.BaudRate = args.Length > 1 ? int.Parse(args[1]) : 9600;
            this.UnitCode = args.Length > 2 ? byte.Parse(args[2]) : (byte)1;
            this.DataBits = args.Length > 3 ? int.Parse(args[3]) : 8;
            Enum.TryParse(args.Length > 4 ? args[4] : "One", out StopBits stopBits);
            this.StopBits = stopBits;
            Enum.TryParse(args.Length > 5 ? args[5] : "None", out Parity parity);
            this.Parity = parity;
            this.Encode = Encoding.GetEncoding(args.Length > 6 ? args[6] : "utf-8");

            this.Timeout = timeout;
        }

        public ModbusRtuClient(string port, int baudrate = 9600, 
            int unitCode = 1, int databits = 8, StopBits stopBits = StopBits.One, 
            Parity parity = Parity.None, string encode = "utf-8", int timeout = 1500) {
            
            this.Port = port;
            this.BaudRate = baudrate;
            this.UnitCode = (byte)unitCode;
            this.DataBits = databits;
            this.StopBits = stopBits;
            this.Parity = parity;
            this.Encode = Encoding.GetEncoding(encode);
            this.Timeout = timeout;
        }


        protected override IRpcRequest DoRead(IPlcChannel channel) {
            
            var request = new ModbusRtuReadRequest(channel.Mapping, channel.WordCount) {
                UnitCode = UnitCode
            };
            var response = SendRequest(request);
            channel.Load(response.Bytes);
            request.Message = $"{channel.Mapping}:{ channel.Value}";
            return request;
        }

        protected override IRpcRequest DoWrite(IPlcChannel channel) {
            
            var request = new ModbusRtuWriteRequest(channel.Mapping, channel.Bytes, channel.IsBit) {
                UnitCode = UnitCode
            };
            SendRequest(request);
            request.Message = $"{channel.Mapping}:{ channel.Value}";
            return request;
        }

        protected override IRpcRequest DoRead(params IPlcChannel[] channels) {
            IRpcRequest request = null;
            
            foreach (IPlcChannel channel in channels) {
                request = new ModbusRtuReadRequest(channel.Mapping, channel.WordCount) {
                    UnitCode = UnitCode
                };
                var response = SendRequest(request);
                channel.Load(response.Bytes);
            }
            request.Message = string.Join(";", channels.Select(c => $"{c.Mapping}:{c.Value}"));
            return request;
        }

        protected override IRpcRequest DoWrite(params IPlcChannel[] channels) {
            IRpcRequest request = null;
            foreach (IPlcChannel channel in channels) {
                request = new ModbusRtuWriteRequest(channel.Mapping, channel.Bytes, channel.IsBit) {
                    UnitCode = UnitCode
                };
                SendRequest(request);
            }
            request.Message = string.Join(";", channels.Select(c => $"{c.Mapping}:{c.Value}"));
            return request;
        }

        protected override IRpcResponse ReadResponse(IRpcRequest plcRequest) {
            
            ModbusRtuRequest request = (ModbusRtuRequest)plcRequest;
            request.UnitCode = this.UnitCode;
            byte[] header = new byte[3];
            var readSize = device.Read(header, 0, header.Length);

            if (header[0] == 0x3f && header[1] == 0x3f && header[2] == 0x3f) {
                readSize = device.Read(header, 0, header.Length);
            }

            if (readSize < header.Length) {
                request.Message = $"response Header read fail, expected {header.Length}, actual {readSize}";
                throw new Exception(request.Message);
            }
            request.Response = header;

            Task.Delay(50).Wait();

            int length;
            byte[] buffer;
            if (plcRequest is ModbusRtuReadRequest) {
                length = header[2] + 2;
                buffer = new byte[length];
                readSize += device.Read(buffer, 0, buffer.Length);
            } else {
                length = plcRequest.ByteCount + 2 - 3;
                buffer = new byte[length];
                readSize += device.Read(buffer, 0, buffer.Length);
            }

            if (readSize < header.Length) {
                request.Message = $"response Header read fail, expected {header.Length}, actual {readSize}";
                throw new Exception(request.Message);
            }
            request.Response = header.Concat(buffer).ToArray();

            if (!UtilsTools.CheckCRC16(request.Response)) {
                throw new Exception("crc check fail");
            }

            request.Success = true;
            var response = new ModbusRtuResponse(request.Response.Take(readSize - 2).ToArray());
            if (response.FunCode > 0x80)
                throw new Exception($"requst fail, expected {request.FuncCode}, actual {response.FunCode}");

            return response;
        }
    }
    public class ModbusRtuReadRequest : ModbusRtuRequest {

        public override int ByteCount => Head.Length;
        public override byte[] Bytes => BytesCommand();

        public ModbusRtuReadRequest(string address, int count = 1) : base(address) {
            this.FuncCode = ParserFunCode();
            this.RegisterCount = (ushort)count;
        }
        private byte ParserFunCode() {

            switch (base.AreaCode) {
                
                case 'C': // Coil
                    return (byte)1;
                case 'D': // Discard
                    return (byte)2;
                case 'H': // Hoder Data Register
                    return (byte)3;
                case 'W': // Input Data Resister
                    return (byte)4;

                default:
                    throw new ArgumentException("not supported");
            }
        }
        private byte[] BytesCommand() {
            return UtilsTools.GetCRC16(base.Head);
        }
    }
}
