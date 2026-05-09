using EvtApp.Execption;
using EvtApp.Tools;
using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace EvtApp.Controller.Drivers {

    [Bean(Type = typeof(IDeviceDriver), Name = "HCPlcDriver", LifeTime = LifeTime.Transient)]
    [Param("Resource", DataType.String, "192.168.1.70:502")]
    [Param("Type", DataType.String, "H5U")]
    public class HCPlcDriver : DeviceDriver{

        private string Resource;
        private string Type;

        public HCPlcDriver() {
            base.DriverType = DriverType.PLC;
        }

        public override void Initialize(IDriverModel model) {
            base.Initialize(model);
            Resource = model.Param("Resource").Val<string>();
            Type = model.Param("Type").Val<string>();
        }
        public override void Connect() {
            
            try {

                var temp = Resource.Split(':');
                var ret = Init_ETH_String(temp[0], 0, int.Parse(temp[1]));
                if (!ret) {
                    MessageBox.Show("PLC连接失败，请检查网络和设备");
                    ErrHandle.SetErrStat(ErrorCode.PlcInitErr);
                    throw new Exception("PLC连接失败，请检查网络和设备");
                }

                Connected = true;
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                MessageBox.Show($"PLC连接失败，请检查配置和设备：{ex.Message}");
                Log.LogError($"HCPlcDriver Connect Error,{ex}");
                throw ex;
            }
        }
        public override void Disconnect() {
            try {
                
                Exit_ETH(0);
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                Log.LogError($"HCPlcDriver Disconnect Error,{ex}");
            }
        }
        public override void Dispose() {
            try {
                //Do Nothing
            } catch (Exception ex) {
                Log.LogError($"HCPlcDriver Dispose Error,{ex}");
            }
        }
        public override void EmcStop() {
            //Do Nothing
        }

        #region 汇川SDK
        [DllImport("StandardModbusApi.dll", EntryPoint = "Init_ETH_String", CallingConvention = CallingConvention.Cdecl)]
        public static extern bool Init_ETH_String(string sIpAddr, int nNetId = 0, int IpPort = 502);

        [DllImport("StandardModbusApi.dll", EntryPoint = "Exit_ETH", CallingConvention = CallingConvention.Cdecl)]
        public static extern bool Exit_ETH(int nNetId = 0);

        [DllImport("StandardModbusApi.dll", EntryPoint = "H3u_Write_Soft_Elem", CallingConvention = CallingConvention.Cdecl)]
        public static extern int H3u_Write_Soft_Elem(SoftElemType eType, int nStartAddr, int nCount, byte[] pValue, int nNetId = 0);

        [DllImport("StandardModbusApi.dll", EntryPoint = "H3u_Read_Soft_Elem", CallingConvention = CallingConvention.Cdecl)]
        public static extern int H3u_Read_Soft_Elem(SoftElemType eType, int nStartAddr, int nCount, byte[] pValue, int nNetId = 0);

        [System.Runtime.InteropServices.DllImport("StandardModbusApi.dll", EntryPoint = "H3u_Read_Soft_Elem_Float", CallingConvention = CallingConvention.Cdecl)]
        public static extern int H3u_Read_Soft_Elem_Float(SoftElemType eType, int nStartAddr, int nCount, float[] pValue, int nNetId = 0);

        [DllImport("StandardModbusApi.dll", EntryPoint = "H5u_Write_Soft_Elem", CallingConvention = CallingConvention.Cdecl)]
        public static extern int H5u_Write_Soft_Elem(SoftElemType eType, int nStartAddr, int nCount, byte[] pValue, int nNetId = 0);

        [DllImport("StandardModbusApi.dll", EntryPoint = "H5u_Read_Soft_Elem", CallingConvention = CallingConvention.Cdecl)]
        public static extern int H5u_Read_Soft_Elem(SoftElemType eType, int nStartAddr, int nCount, byte[] pValue, int nNetId = 0);

        [DllImport("StandardModbusApi.dll", EntryPoint = "H5u_Read_Soft_Elem_Float", CallingConvention = CallingConvention.Cdecl)]
        public static extern int H5u_Read_Soft_Elem_Float(SoftElemType eType, int nStartAddr, int nCount, float[] pValue, int nNetId = 0);

        [DllImport("StandardModbusApi.dll", EntryPoint = "Am600_Write_Soft_Elem", CallingConvention = CallingConvention.Cdecl)]
        public static extern int Am600_Write_Soft_Elem(SoftElemType eType, int nStartAddr, int nCount, byte[] pValue, int nNetId = 0);

        [DllImport("StandardModbusApi.dll", EntryPoint = "Am600_Read_Soft_Elem", CallingConvention = CallingConvention.Cdecl)]
        public static extern int Am600_Read_Soft_Elem(SoftElemType eType, int nStartAddr, int nCount, byte[] pValue, int nNetId = 0);
        #endregion

        private int ReverseBytes(int value) {
            
            byte[] bytes = BitConverter.GetBytes(value);
            Array.Reverse(bytes);
            return BitConverter.ToInt32(bytes, 0);
        }

        [DriverHandler("ReadBool")]
        [Param("Addr", DataType.Int32, 5100)]
        public IDriverHandlerResult ReadBool(ParamValue Addr) {
            try {
                
                var nRet = 0;
                byte[] Value = new byte[1];
                var ret = false;

                if (Type == "H3U") {

                    nRet = H3u_Read_Soft_Elem(
                        SoftElemType.REGI_H3U_M,
                        int.Parse(Addr.Value),
                        1, 
                        Value,
                        0);
                    if (nRet == 1) {
                        
                        ret = BitConverter.ToBoolean(Value, 0);
                        if (ret) {
                            Log.LogDebug($"读取PLC（{Addr}）：{ret}");
                        }

                        return new DriverHandlerResult(true, $"读取成功:{ret}", ret);
                    }
                } 
                else if (Type == "H5U") {
                    nRet = H5u_Read_Soft_Elem(
                        SoftElemType.REGI_H5U_M,
                        int.Parse(Addr.Value),
                        1,
                        Value,
                        0);
                    if (nRet == 1) {
                        
                        ret = BitConverter.ToBoolean(Value, 0);
                        if (ret) {
                            Log.LogDebug($"读取PLC（{Addr}）：{ret}");
                        }

                        return new DriverHandlerResult(true, $"读取成功:{ret}", ret);
                    }
                }

                return new DriverHandlerResult(false, "读取失败");
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("WriteBool")]
        [Param("Addr", DataType.Int32, 5100)]
        [Param("Value", DataType.String, "True")]
        public IDriverHandlerResult WriteBool(ParamValue Addr, ParamValue Value) {
            try {
                var nRet = 0;
                var ret = false;
                byte[] bytes = BitConverter.GetBytes(bool.Parse(Value.Value));

                if (Type == "H3U") {

                    nRet = H3u_Write_Soft_Elem(
                        SoftElemType.REGI_H3U_M,
                        int.Parse(Addr.Value),
                        bytes.Length,
                        bytes,
                        0);
                    if (nRet == 1) {

                        Log.LogDebug($"写入PLC（{Addr}）：{Value} 成功");

                        return new DriverHandlerResult(true, $"写入PLC（{Addr}）：{Value} 成功");
                    }
                }
                else if (Type == "H5U") {
                    
                    nRet = H5u_Write_Soft_Elem(
                    SoftElemType.REGI_H5U_M, 
                    int.Parse(Addr.Value),
                    bytes.Length,
                    bytes, 
                    0);
                    if (nRet == 1) {

                        ret = BitConverter.ToBoolean(bytes, 0);
                        if (ret) {
                            Log.LogDebug($"读取PLC（{Addr}）：{ret}");
                        }

                        return new DriverHandlerResult(true, $"写入成功:{ret}", ret);
                    }
                }

                return new DriverHandlerResult(false, "写入失败");
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("ReadString")]
        [Param("Addr", DataType.Int32, 602)]
        [Param("Count", DataType.Int32, 24)]
        public IDriverHandlerResult ReadString(ParamValue Addr,ParamValue Count) {
            try {
                
                byte[] pBuf = new byte[128];
                int nNetId = 0;
                string retmsg = "";
                var _counts = int.Parse(Count.Value);

                if (Type == "H3U") {

                    var nRet = H3u_Read_Soft_Elem(
                       SoftElemType.REGI_H3U_DW,
                       int.Parse(Addr.Value),
                       int.Parse(Count.Value),
                       pBuf,
                       nNetId);
                    if (nRet != 1) {
                        return new DriverHandlerResult(false, "读取失败");
                    }
                    string strData = "";

                    for (int i = 0; i < _counts; i++) {

                        byte[] databuf = new byte[2] { 0, 0 };
                        databuf[0] = pBuf[i * 2];
                        databuf[1] = pBuf[i * 2 + 1];
                        int iTemp = BitConverter.ToInt16(databuf, 0);
                        string sn = iTemp.ToString("X4");
                        strData = strData + sn;
                    }
                    
                    byte[] bb = UtilsTools.Hex2Bytes(strData, false);
                    ASCIIEncoding asciiEncoding = new ASCIIEncoding();
                    string strCharacter = asciiEncoding.GetString(bb).Replace("\0", "");
                    if (!string.IsNullOrEmpty(strCharacter)) {


                        if (strCharacter.Length >= 39) {
                            retmsg = strCharacter.Substring(0, 39);
                        } else {
                            retmsg = strCharacter;
                        }

                        return new DriverHandlerResult(true, $"读取成功:{retmsg}:{retmsg.Length}", retmsg);
                    }

                } 
                else if (Type == "H5U") {
                    
                    var nRet = H5u_Read_Soft_Elem(
                        SoftElemType.REGI_H5U_D, 
                        int.Parse(Addr.Value),
                        _counts, 
                        pBuf,
                        nNetId);
                    if (nRet != 1) {
                        new DriverHandlerResult(false, "读取失败");
                    }
                    string strData = "";

                    for (int i = 0; i < _counts; i++) {
                        byte[] databuf = new byte[2] { 0, 0 };
                        databuf[1] = pBuf[i * 2];
                        databuf[0] = pBuf[i * 2 + 1];
                        int iTemp = BitConverter.ToInt16(databuf, 0);
                        string sn = iTemp.ToString("X4");
                        strData = strData + sn;
                    }
                    
                    byte[] bb = UtilsTools.Hex2Bytes(strData, false);
                    ASCIIEncoding asciiEncoding = new ASCIIEncoding();
                    string strCharacter = asciiEncoding.GetString(bb).Replace("\0", "");
                    if (!string.IsNullOrEmpty(strCharacter)) {


                        if (strCharacter.Length >= 39) {
                            retmsg = strCharacter.Substring(0, 39);
                        } 
                        else {
                            retmsg = strCharacter;
                        }

                        return new DriverHandlerResult(true, $"读取成功:{retmsg}", retmsg);
                    }
                }

                return new DriverHandlerResult(false, "读取失败");
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("WriteInt")]
        [Param("Addr", DataType.Int32, 602)]
        [Param("Value", DataType.Int32, 24)]
        public IDriverHandlerResult WriteInt(ParamValue Addr, ParamValue Value) {
            try {

                bool isLittleEndian = BitConverter.IsLittleEndian;
                int nRet = 0;
                int ret = 0;
                byte[] bytes;
                int failTimes = 0;
                var addr = int.Parse(Addr);
                var value = int.Parse(Value.Value);

                do {

                    if (isLittleEndian) {
                        bytes = BitConverter.GetBytes(value);
                    } else {
                        bytes = BitConverter.GetBytes(ReverseBytes(value));
                    }

                    if (Type == "H5U") {
                        nRet = H5u_Write_Soft_Elem(
                           SoftElemType.REGI_H5U_D, addr,
                           bytes.Length, bytes, 0);
                    }
                    else {
                        nRet = H3u_Write_Soft_Elem(
                           SoftElemType.REGI_H3U_DW, addr,
                           bytes.Length, bytes, 0);
                    }

                    if (nRet != 1) { 
                        return new DriverHandlerResult(false, "读取失败");
                    }

                    var res = ReadInt(new ParamValue("Addr", addr));
                    if (res.Success) {
                        ret = (int)res.Obj;
                    }
                    failTimes++;

                    if (failTimes > 10) {

                        return new DriverHandlerResult(false, $"写入{addr}：{value}，实际{ret}; 读写不一致");
                    }

                    Thread.Sleep(10);
                }
                while (nRet != 1 || ret != value);

                return new DriverHandlerResult(true, $"写入{addr}：{value}; 读写一致");
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("ReadInt")]
        [Param("Addr", DataType.Int32, 602)]
        public IDriverHandlerResult ReadInt(ParamValue Addr) {

            try {

                var addr = int.Parse(Addr);
                byte[] Value = new byte[4];//缓冲区 
                int nRet = 0, ret = 0;

                if (Type == "H5U") {
                    nRet = H5u_Read_Soft_Elem(
                        SoftElemType.REGI_H5U_D, addr, 4, Value, 0);
                    if (nRet != 1) { 
                        return new DriverHandlerResult(false, $"H5u_Read_Soft_Elem 失败：{nRet}");
                    }
                }
                else if (Type == "H3U") {
                    nRet = H3u_Read_Soft_Elem(
                        SoftElemType.REGI_H3U_DW, addr, 4, Value, 0);
                    if (nRet != 1) {
                        return new DriverHandlerResult(false, $"H3u_Read_Soft_Elem 失败：{nRet}");
                    }
                }

                ret = BitConverter.ToInt32(Value, 0);

                return new DriverHandlerResult(true, $"H3u_Read_Soft_Elem Succeed：{ret}",ret);
            } 
            catch (Exception ex) { 

                return new DriverHandlerResult(false, $"H3u_Read_Soft_Elem 失败：{ex}");
            }
        }

        [DriverHandler("ReadFloat")]
        [Param("Addr", DataType.Int32, 602)]
        public IDriverHandlerResult ReadFloat(ParamValue Addr) {

            try {
                
                float[] Value = new float[2];//缓冲区 
                if (Type == "H5U") { 
                    
                    int nRet = H5u_Read_Soft_Elem_Float(
                    SoftElemType.REGI_H5U_D, int.Parse(Addr), 2, Value, 0);
                    if (nRet != 1) {
                        return new DriverHandlerResult(false, $"H5u_Read_Soft_Elem_Float 失败：{nRet}");
                    }
                } 
                else if (Type == "H3U") {

                    int nRet = H3u_Read_Soft_Elem_Float(
                    SoftElemType.REGI_H5U_D, int.Parse(Addr), 2, Value, 0);
                    if (nRet != 1) {
                        return new DriverHandlerResult(false, $"H3u_Read_Soft_Elem_Float 失败：{nRet}");
                    }
                }

                return new DriverHandlerResult(true, $"H5u_Read_Soft_Elem_Float成", Value[0]) ;

            } 
            catch (Exception ex) {

                return new DriverHandlerResult(false, $"ReadFloat 失败：{ex}");
            }
        }
    }
}
