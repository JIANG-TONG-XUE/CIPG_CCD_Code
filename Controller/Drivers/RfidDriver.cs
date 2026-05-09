using Sygole.HFReader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Drivers {

    [Bean(Type = typeof(IDeviceDriver), Name = "RfidDriver", LifeTime = LifeTime.Transient)]
    [Param("Port", DataType.String, "COM3", Description = "The Port of The RFID")]
    [Param("Baud", DataType.Int32, 115200, Description = "The Baud of The RFID")]
    [Param("ReaderID", DataType.String, "0", Description = "The Baud of The RFID")]
    public class RfidDriver : DeviceDriver {
        
        private const int MaxOperBytesCnt = 127;
        private byte ReaderID = 0x0;
        private string Port = "";
        private int Baud = 0;
        private HFReader reader = new HFReader();
        
        public RfidDriver() {
            
            base.DriverType = DriverType.RFID;
        }  
        
        public override void Initialize(IDriverModel model) {
            
            base.Initialize(model);
            Port = model.Param("Port").Val<string>();
            Baud = model.Param("Baud").Val<Int32>();
            ReaderID = byte.Parse(model.Param("ReaderID"));
        }
        public override void Connect() {
            try {
                do {
                    
                    Connected = reader.Connect(Port, Baud, ReaderID);
                    if (!Connected) {
                        DialogResult result = MessageBox.Show($"RFID连接失败,是否重新连接？取消结束！",
                            "提示", MessageBoxButtons.OKCancel);
                        if (result != DialogResult.OK) {
                            break;
                        }
                    }
                } while (!Connected);

            } catch (Exception ex) {
                Log.LogError($"RFID Connect Error,{ex}");
            }
        }
        public override void Disconnect() {
            try {
                if (Connected) {
                    reader.DisConnect();
                    Connected = false;
                }
            } catch (Exception ex) {
                Log.LogError($"RFID Disconnect Error,{ex}");
            }
        }
        public override void Dispose() {
            try {
                //Do Nothing
            } catch (Exception ex) {
                Log.LogError($"RFID Dispose Error,{ex}");
            }
        }
        public override void EmcStop() {
            //Do Nothing
        }
        
        #region DriverHelps
        [DriverHandler("ReadBoaradInfo")]
        [Param("BoardInfo", DataType.String, "00001;00000;00;V1.0-EVT-10.90.90.00000238L202208047;", Description = "BoardInfo")]
        public IDriverHandlerResult ReadBoaradInfo(ParamValue command) {
            
            try {

                var datas = new byte[MaxOperBytesCnt + 9];
                var cnt_red = 0;
                var readNumber = 122;

                while (cnt_red < readNumber) {
                    byte tmp = 0;
                    if (readNumber - cnt_red > MaxOperBytesCnt) {
                        tmp = (byte)MaxOperBytesCnt;
                    } else {
                        tmp = (byte)(readNumber - cnt_red);
                    }
                    
                    Status_enum status_Enum = reader.ReadBytes(ReaderID, (ushort)cnt_red, tmp, ref datas);
                    if (status_Enum == Status_enum.SUCCESS) {
                        cnt_red += tmp;
                    } else {
                        return new DriverHandlerResult(false, $"读取RFID错误：{status_Enum}");
                    }
                }

                var returnData = Encoding.ASCII.GetString(datas, 0, datas.Length);
                command.Val(returnData);

                return new DriverHandlerResult(true, returnData);
            } catch (Exception ex) {

                return new DriverHandlerResult(false, $"读取RFID，系统错误：{ex}");
            }
        }

        [DriverHandler("WriteBoardInfo")]
        [Param("BoardInfo", DataType.String, "00001;V1.0-EVT-10.90.90.00000238L202208047;", Description = "BoardInfo")]
        public IDriverHandlerResult WriteBoardInfo(ParamValue command) {
            try {
                
                byte[] datas = Encoding.ASCII.GetBytes(command.Value);
                var cnt_writen = 0;
                var Cnt = command.Value.Length;

                while (cnt_writen < Cnt) {
                    byte tmp = 0;
                    if (Cnt - cnt_writen > MaxOperBytesCnt) {
                        tmp = (byte)MaxOperBytesCnt;
                    } else {
                        tmp = (byte)(Cnt - cnt_writen);
                    }
                    
                    Status_enum status_Enum = reader.WriteBytes(ReaderID, (ushort)(cnt_writen),
                        tmp, datas, cnt_writen);
                    if (status_Enum == Status_enum.SUCCESS) {
                        cnt_writen += tmp;
                    } else {
                        return new DriverHandlerResult(false, $"写入失败:{status_Enum}");
                    }
                }

                return new DriverHandlerResult(true, $"RFID写入成功：{command.Value}");

            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"RFID写入失败，系统报错：{ex}");
            }
        }
        #endregion
    }
}
