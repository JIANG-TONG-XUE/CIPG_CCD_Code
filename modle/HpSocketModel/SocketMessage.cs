using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace EvtApp.modle.HpSocketModel {

    public class DefineData {

        public const int FileNameLenth = 512;
        public const int MsgLenth = 1024 * 2;
        public const int ExtrastringLenth = 512;
    }
    public enum HpMessageType {

        Ack = 0,
        FileTransfer = 1,
        Message = 2,
        Control = 3,
        SendSense = 200,
        ReplySense = 201,
    }

    public class HpHeader {

        public static byte[] PackHeaderFlag { get; set; } = Encoding.ASCII.GetBytes("PACKFLAG");
        public HpMessageType MessageType { get; set; }
        public long Id { get; set; }
        public long Guid { get; set; }
        public int FragIndex { get; set; }
        public int Frags { get; set; }
        public int DataLength { get; set; }
        public byte[] Data { get; set; } = new byte[DefineData.MsgLenth];
        public string FileName { get; set; } = "---";
        public string Extrastring { get; set; } = "---";
        public static int HeadSize { get; set; } =
            
            sizeof(int)
            + sizeof(long)
            + sizeof(long)
            + sizeof(int)
            + sizeof(int)
            + sizeof(int)
            + sizeof(int)
            + DefineData.FileNameLenth
            + DefineData.MsgLenth
            + PackHeaderFlag.Length
            + DefineData.ExtrastringLenth;

        public byte[] ToByteArray() {

            byte[] byteArray = new byte[HeadSize];
            int offset = 0;

            byte[] fileNameBytes = Encoding.ASCII.GetBytes(FileName);
            byte[] tempArray = new byte[DefineData.FileNameLenth];
            Array.Copy(fileNameBytes, 0, tempArray, 0, Math.Min(fileNameBytes.Length, DefineData.FileNameLenth));
            byte[] tempArray1 = new byte[DefineData.MsgLenth];
            Array.Copy(Data, 0, tempArray1, 0, Math.Min(Data.Length, DefineData.MsgLenth));

            for (int i = fileNameBytes.Length; i < DefineData.FileNameLenth; i++) {
                tempArray[i] = 0;
            }
            for (int i = Data.Length; i < DefineData.MsgLenth; i++) {
                tempArray1[i] = 0;
            }

            Array.Copy(BitConverter.GetBytes((int)MessageType), 0, byteArray, offset, sizeof(int));
            offset += sizeof(int);
            Array.Copy(BitConverter.GetBytes(Id), 0, byteArray, offset, sizeof(long));
            offset += sizeof(long);
            Array.Copy(BitConverter.GetBytes(Guid), 0, byteArray, offset, sizeof(long));
            offset += sizeof(long);
            Array.Copy(BitConverter.GetBytes(FragIndex), 0, byteArray, offset, sizeof(int));
            offset += sizeof(int);
            Array.Copy(BitConverter.GetBytes(Frags), 0, byteArray, offset, sizeof(int));
            offset += sizeof(int);
            Array.Copy(BitConverter.GetBytes(DataLength), 0, byteArray, offset, sizeof(int));
            offset += sizeof(int);
            Array.Copy(tempArray1, 0, byteArray, offset, DefineData.MsgLenth);
            offset += DefineData.MsgLenth;
            Array.Copy(tempArray, 0, byteArray, offset, DefineData.FileNameLenth);
            offset += DefineData.FileNameLenth;
            Array.Copy(PackHeaderFlag, 0, byteArray, offset, PackHeaderFlag.Length);
            offset += PackHeaderFlag.Length;
            Array.Copy(Encoding.ASCII.GetBytes(Extrastring), 0, byteArray, offset, Encoding.ASCII.GetBytes(Extrastring).Length);

            return byteArray;
        }
        public void FromByteArray(byte[] byteArray) {
            int offset = 0;

            try {

                MessageType = (HpMessageType)BitConverter.ToInt32(byteArray, offset);
                offset += sizeof(int);
                Id = BitConverter.ToInt64(byteArray, offset);
                offset += sizeof(long);
                Guid = BitConverter.ToInt64(byteArray, offset);
                offset += sizeof(long);
                FragIndex = BitConverter.ToInt32(byteArray, offset);
                offset += sizeof(int);
                Frags = BitConverter.ToInt32(byteArray, offset);
                offset += sizeof(int);
                DataLength = BitConverter.ToInt32(byteArray, offset);
                offset += sizeof(int);

                byte[] msgLengthBytes = new byte[DefineData.MsgLenth];
                Array.Copy(byteArray, offset, msgLengthBytes, 0, DefineData.MsgLenth);
                Data = msgLengthBytes;
                offset += DefineData.MsgLenth;

                byte[] fileLengthBytes = new byte[DefineData.FileNameLenth];
                Array.Copy(byteArray, offset, fileLengthBytes, 0, DefineData.FileNameLenth);
                int fileLength = Array.FindLastIndex(fileLengthBytes, b => b != 0) + 1;
                byte[] fileData = new byte[fileLength];
                Array.Copy(fileLengthBytes, fileData, fileLength);
                FileName = Encoding.ASCII.GetString(fileData);
                offset += DefineData.FileNameLenth;

                PackHeaderFlag = new byte["PACKFLAG".Length]; // 从字节数组中读取包头标识字段
                Array.Copy(byteArray, offset, PackHeaderFlag, 0, "PACKFLAG".Length);
                offset += PackHeaderFlag.Length;

                var temp = new byte[DefineData.ExtrastringLenth];
                Array.Copy(byteArray, offset, temp, 0, temp.Length);

                int actualLength = Array.FindLastIndex(temp, b => b != 0) + 1;
                byte[] trimmedData = new byte[actualLength];
                Array.Copy(temp, trimmedData, actualLength);

                Extrastring = Encoding.ASCII.GetString(trimmedData).Trim();

            } catch (Exception ex) {

                throw ex;
            }
        }
        public string GetDataJson() {

            int endIndex = Array.FindLastIndex(Data, b => b != 0);
            byte[] filteredArray = Data.Take(endIndex + 1).ToArray();

            return JsonConvert.SerializeObject(filteredArray);
        }

        public HpHeader(HpMessageType type = HpMessageType.Message, long id = 0) {
            this.MessageType = type;
            this.Id = id;
        }
    }
}
