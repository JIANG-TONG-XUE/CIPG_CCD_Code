using Lib.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Tools
{
    public class ModbusPacket
    {
        private static byte[] Modbus10(int slave, ushort offset, ushort longCount,byte[] data,int code)
        {
            List<byte> message = new List<byte>{
                (byte)slave,                  // Slave Addr
                (byte)code,                   // CDE: Function code (16)
                (byte)((offset >> 8) & 0xFF), // OFFSET High Byte
                (byte)(offset & 0xFF),        // OFFSET Low Byte
                (byte)(longCount >> 8),       // LONG High Byte
                (byte)longCount,              // LONG Low Byte
                (byte)data.Length
            };
            
            if(data.Length > 0)
                message.AddRange(data);
            
            return CalculateCRC(message.ToArray());
        }
        private static byte[] Modbus03(int slave, ushort offset, ushort longCount, byte[] data, int code)
        {
            List<byte> message = new List<byte>{
                (byte)slave,                  // Slave Addr
                (byte)code,                   // CDE: Function code (16)
                (byte)((offset >> 8) & 0xFF), // OFFSET High Byte
                (byte)(offset & 0xFF),        // OFFSET Low Byte
                (byte)(longCount >> 8),       // LONG High Byte
                (byte)longCount,              // LONG Low Byte
            };

            if (data.Length >= 1) {
                if (data.Length> 1 || data.Length == 1 && data[0] != 0) {
                    message.AddRange(data);
                }
            }

            return CalculateCRC(message.ToArray());
        }
        private static byte[] Modbus05(int slave, ushort offset, ushort Count = 0xff, int code = 0x5)
        {
            List<byte> message = new List<byte>{
                (byte)slave,                  // Slave Addr
                (byte)code,                   // CDE: Function code (16)
                (byte)((offset >> 8) & 0xFF), // OFFSET High Byte
                (byte)(offset & 0xFF),        // OFFSET Low Byte
                (byte)((Count >> 8) & 0xFF),       // LONG High Byte
                (byte)(Count & 0xFF),              // LONG Low Byte
            };

            return CalculateCRC(message.ToArray());
        }

        public static byte[] GetQuestionPacket(
            int slave,ushort offset, ushort Count, 
            byte[] data,int code)
        {
            byte[] ret;
            switch (code) {
                case 0x03:
                    ret = Modbus03(slave,offset, Count, data, code);
                    break;
                case 0x05:
                    ret = Modbus05(slave, offset, Count,code);
                    break;
                case 0x10:
                    ret = Modbus10(slave, offset, Count, data, code);
                    break;
                default:
                    ret = null;
                    break;
            }

            return ret;
        }

        private static byte[] CalculateCRC(byte[] value, ushort poly = 0xA001, ushort crcInit = 0xFFFF)
        {
            if (value == null || !value.Any())
                throw new ArgumentException("value can't be null or empty");

            ushort crc = crcInit;
            for (int i = 0; i < value.Length; i++)
            {
                crc = (ushort)(crc ^ (value[i]));
                for (int j = 0; j < 8; j++)
                {
                    crc = (crc & 1) != 0 ? (ushort)((crc >> 1) ^ poly) : (ushort)(crc >> 1);
                }
            }
            byte hi = (byte)((crc & 0xFF00) >> 8);
            byte lo = (byte)(crc & 0x00FF);

            byte[] buffer = new byte[value.Length + 2];
            value.CopyTo(buffer, 0);
            buffer[buffer.Length - 1] = hi;
            buffer[buffer.Length - 2] = lo;
            
            return buffer;
        }
    }
}
