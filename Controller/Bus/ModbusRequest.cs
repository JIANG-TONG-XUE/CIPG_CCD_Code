using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller.Bus {

    public abstract class ModbusTcpRquest : IRpcRequest {

        public bool Success { set; get; } = false;
        public string Message { set; get; }
        public byte[] Response { set; get; }
        public virtual byte[] Bytes => throw new NotImplementedException();
        public virtual int ByteCount => throw new NotImplementedException();
        protected char AreaCode { private set; get; }

        protected byte[] Head = new byte[] {
            
            0x19, 
            0xB2,
            0x00, 
            0x00, 
            0x00, //addr
            0x00,//code
            0x00,//Addr high
            0x00,//Addr low
            0x00,//count high
            0x00,//count low
            0x00, //crc
            0x00, //crc
        };

        protected ushort GetCheckHead(byte funCode) {
            var random = new Random(DateTime.Now.Millisecond + funCode);
            return BitConverter.ToUInt16(new byte[] { (byte)random.Next(255), (byte)random.Next(255) }, 0);
        }

        public ushort TransCode {
            get { return BitConverter.ToUInt16(new[] { Head[1], Head[0] }, 0); }
            set {
                Head[0] = (byte)((value >> 8) & 0xFF);
                Head[1] = (byte)(value & 0xFF);
            }
        }

        public ushort Protocol {
            get { return BitConverter.ToUInt16(new[] { Head[3], Head[2] }, 0); }
            set {
                Head[2] = (byte)((value >> 8) & 0xFF);
                Head[3] = (byte)(value & 0xFF);
            }
        }

        public ushort Length {
            get { return BitConverter.ToUInt16(new[] { Head[5], Head[4] }, 0); }
            set {
                Head[4] = (byte)((value >> 8) & 0xFF);
                Head[5] = (byte)(value & 0xFF);
            }
        }

        public byte UnitCode {
            get => Head[6];
            set => Head[6] = value;
        }

        public byte FunCode {
            get => Head[7];
            set => Head[7] = value;
        }

        public ushort Address {
            get { return BitConverter.ToUInt16(new[] { Head[9], Head[8] }, 0); }
            private set {
                Head[8] = (byte)((value >> 8) & 0xFF);
                Head[9] = (byte)(value & 0xFF);
            }
        }

        public ushort RegisterCount {
            get { return BitConverter.ToUInt16(new[] { Head[11], Head[10] }, 0); }
            set {
                Head[10] = (byte)((value >> 8) & 0xFF);
                Head[11] = (byte)(value & 0xFF);
            }
        }

        public ModbusTcpRquest(string address) {
            AreaCode = address[0];
            Address = ushort.Parse(address.Substring(1));
        }
    }
    public class ModbusTcpReadRequest : ModbusTcpRquest {

        public override int ByteCount => 12;

        public override byte[] Bytes => base.Head;

        public ModbusTcpReadRequest(string address, int count) : base(address) {
            this.Length = 6;
            this.RegisterCount = (ushort)count;
            this.FunCode = ParserFunCode();
            this.TransCode = this.GetCheckHead(this.FunCode);
        }

        public ModbusTcpReadRequest(string address,byte Code, int count = 1) : base(address) {
            this.Length = 6;
            this.RegisterCount = (ushort)count;
            this.FunCode = Code;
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
                case 'A': // Input Datas Resister
                    return (byte)0x10;
                default:
                    throw new ArgumentException("not supported");
            }
        }

    }
    public class ModbusTcpWriteRequest : ModbusTcpRquest {

        private byte[] data;

        public override int ByteCount {
            get {
                var count = Head.Length + this.data.Length;
                if (FunCode == 16) {
                    count += 1;
                } else if (FunCode == 5) {
                    count -= 2;
                }
                return count;
            }
        }

        public override byte[] Bytes => BytesCommand();

        public ModbusTcpWriteRequest(string address, byte[] data, bool isBit = false) : base(address) {
            this.data = data;
            this.RegisterCount = isBit ? (ushort)(data.Length * 8) : (ushort)(data.Length / 2);
            this.FunCode = ParserFunCode();
            this.Length = (ushort)(ByteCount - 6);
            this.TransCode = this.GetCheckHead(this.FunCode);
        }

        public ModbusTcpWriteRequest(string address, byte Code, byte[] data, bool isBit = false) : base(address) {
            this.data = data;
            this.RegisterCount = isBit ? (ushort)(data.Length * 8) : (ushort)(data.Length / 2);
            this.FunCode = Code;
            this.Length = (ushort)(ByteCount - 6);
            this.TransCode = this.GetCheckHead(this.FunCode);
        }

        private byte ParserFunCode() {
            switch (base.AreaCode) {
                case 'C': // Coil
                    return RegisterCount == 1 ? (byte)5 : (byte)15;
                case 'H': // Holder register
                    return (byte)16;
                default:
                    throw new ArgumentException("not supported");
            }
        }

        private byte[] BytesCommand() {
            using (var package = new MemoryStream(ByteCount)) {
                if (FunCode == 5) {
                    package.Write(Head, 0, Head.Length - 2);
                } else {
                    package.Write(Head, 0, Head.Length);
                }
                if (FunCode == 16) {
                    package.WriteByte((byte)data.Length);
                }
                package.Write(data, 0, data.Length);

                return package.ToArray();
            }
        }
    }
    public class ModbusTcpResponse : IRpcResponse {
        public byte[] Bytes { private set; get; }

        public int ByteCount => Bytes?.Length ?? 0;

        public ushort TransCode {
            get { return BitConverter.ToUInt16(new[] { Bytes[1], Bytes[0] }, 0); }
        }

        public byte UnitCode => Bytes[6];

        public byte FunCode {
            get => Bytes[7];
        }

        public int ErrorCode {
            get => Bytes[8];
        }

        public ModbusTcpResponse(byte[] bytes) {
            this.Bytes = bytes;
        }

    }
}
