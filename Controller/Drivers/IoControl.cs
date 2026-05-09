using EvtApp.Execption;
using EvtApp.Tools;
using GTN;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Driver
{
    [Bean(Type = typeof(IDeviceDriver), Name = "IoControl", LifeTime = LifeTime.Transient)]
    [Param("IoBoard", DataType.Int16, 0, Description = "0:Glink;1:KH")]
    [Param("Port", DataType.String, "COM10", Description = "KHIO Com Port")]
    [Param("Mods", DataType.Int16, 5, Description = "The Modules of The Io")]
    public class IoControl : DeviceDriver
    {
        #region Variables
        public string Port;
        public int Mods = 0;
        /// <summary>
        /// 0:Glink;1:KH
        /// </summary>
        public int IoBoard = -1;
        
        private List<UInt32> Input = new List<UInt32>();
        private List<UInt32> Output = new List<UInt32>();
        private static UInt32 OutputSet = 0;
        #endregion

        #region External Api
        [DllImport("gts.dll")]
        private static extern short GT_GLinkInit(short cardNum = 0);
        [DllImport("gts.dll")]
        private static extern short GT_GetGLinkDi(short slaveno, ushort offset, out ushort pData, int bytelength);
        [DllImport("gts.dll")]
        private static extern short GT_GetGLinkDo(short slaveno, ushort offset, ref ushort pData, int bytelength);
        [DllImport("gts.dll")]
        private static extern short GT_SetGLinkDo(short slaveno, ushort offset, ref ushort pData, int bytelength);
        #endregion

        #region Drivers Init
        public IoControl(){
            base.DriverType = DriverType.IoBoard;
        }

        public override void Initialize(IDriverModel model){
            base.Initialize(model);
            Port = model.Param("Port").Val<string>();
            Mods = model.Param("Mods").Val<Int16>();
            IoBoard = model.Param("IoBoard").Val<Int16>();
        }
        public override void Connect(){
            try{
                if (IoBoard == 0) {

                    GlinkCon();
                } 
                else if(IoBoard == 1) {

                    do {
                        IOLBERROR ero = FAMIO.iolb_board_open(Port, 3);

                        if (ero != IOLBERROR.FAMIO_ERROR_SUCCESS) {

                            DialogResult result = MessageBox.Show($"打开板卡失败：{ero},是否重新连接？取消结束！",
                                "提示", MessageBoxButtons.OKCancel);
                            if (result != DialogResult.OK) {
                                throw new Exception($"打开板卡失败：{ero}");
                            }

                        } else {
                            break;
                        }
                    } while (true);
                   

                    for (int i = 0; i < 32; i++) {

                        FAMIO.iolb_write_outbit(3, (uint)i, Convert.ToUInt32(false));
                    }
                }
            }
            catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                Log.LogError($"GlinkIoControl Connect Error,{ex}");
                throw ex;
            }
        }
        public override void Disconnect() {
            
            try {

                if (IoBoard == 1) {

                    for (int i = 0; i < 32; i++) {

                        FAMIO.iolb_write_outbit(3, (uint)i, Convert.ToUInt32(false));
                    }
                } else {

                    ushort data = 0;
                    for (short mod = 0; mod < Mods; mod++) {

                        GT_SetGLinkDo(mod, 0, ref data, 2);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.LogError($"GlinkIoControl Disconnect Error,{ex}");
            }
        }        
        public override void Dispose() {
            try {
                //Do Nothing
            }
            catch (Exception ex) {
                Log.LogError($"GlinkIoControl Dispose Error,{ex}");
            }
        }
        public override void EmcStop() {
            //Do Nothing
        }
        #endregion

        #region Private Helps
        private void GlinkCon() {
            
            var opened = -1;
            var inited = -1;
            var fails = 0;

            do {
                var msg = "";

                if (opened != 0) {
                    opened = mc.GtnSingleOpen(5, 1);
                    msg += "打开板卡失败！";
                }

                if (opened == 0 && inited != 0) {
                    inited = GT_GLinkInit();
                    msg += "初始化板卡失败！";
                }

                Log.LogInfo($"GlinkIo Open opened：{opened}，inited：{inited}");

                if (fails++ > 2 && (opened != 0 || inited != 0)) {
                    DialogResult result = MessageBox.Show($"IO卡：{msg},是否重新连接？取消结束！",
                        "提示", MessageBoxButtons.OKCancel);
                    if (result != DialogResult.OK) {
                        break;
                    }
                }

                Task.Delay(200).Wait();
            }
            while (opened != 0 || inited != 0);
        }
        private void OnCALLBACK(IntPtr p,				// 用户指针
                                ushort comno,			// 串口/卡号
                                ushort group,			// I/O端的组号，每一组里面有32个端口
                                UInt32 inputstatus,		// 当前输入端状态
                                UInt32 outputstatus,		// 当前输出端状态
                                UInt32 inputstatus_last,	// 上次输入端状态
                                UInt32 outputstatus_last,	// 上次输出端状态
                                Byte framenum)			// 帧号

        {
            //这里使用委托
            try {
                
                if (FAMIO.ISIOPORTCHG(inputstatus, inputstatus_last))
                {
                    Input.Add(inputstatus);
                    Log.LogDebug($"输入发生变化，{inputstatus_last}-》{inputstatus}");
                }

                if (FAMIO.ISIOPORTCHG(outputstatus, outputstatus_last))
                {
                    Output.Add(outputstatus);
                    OutputSet = outputstatus;
                    Log.LogDebug($"输出发生变化，{outputstatus_last}-》{outputstatus}");
                }

            } catch (Exception ex) {
                MessageBox.Show(ex.ToString());
            }

        }
        #endregion

        #region Glink Drivers Help
        [DriverHandler("SetOutput")]
        [Param("Mod", DataType.Int16, 1, Description = "The Mod of Io")]
        [Param("Index", DataType.Int32, 1, "The OutPut Stat")]
        [Param("Stat", DataType.Bool, false, "The OutPut Stat")]
        public IDriverHandlerResult SetOutput(ParamValue Mod, ParamValue Index, ParamValue Stat)
        {
            try
            {
                short mod = Mod.Val<short>();
                var index = Index.Val<int>();
                var stat = Stat.Val<bool>();

                //Glink-Io
                if (IoBoard == 0) {

                    ushort data = 0;
                    GT_GetGLinkDo(mod, 0, ref data, 2);

                    int value = data;
                    if (stat) {
                        value |= (1 << index);
                    } else {
                        value &= ~(1 << index);
                    }

                    data = (ushort)value;

                    var result = GT_SetGLinkDo(mod, 0, ref data, 2);

                    //Log.LogDebug($"设置输出:{mod}; 数据：{data};返回：{result}");
                } 
                else if (IoBoard == 1) {

                    if (stat) {
                        OutputSet |= (UInt32)(1 << index);
                    } else {
                        OutputSet &= (UInt32)~(1 << index);
                    }

                    for (int i = 0; i < 32; i++) {

                        var value = (OutputSet & (UInt32)(1 << i)) > 0 ? true : false;
                        IOLBERROR ero = FAMIO.iolb_write_outbit(3, (uint)i, Convert.ToUInt32(value));
                    }
                }

                return new DriverHandlerResult(true, "Success");
            }
            catch (Exception ex)
            {
                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("GetIoInStats")]
        [Param("Mod", DataType.Int16, 1, Description = "The Mod of Io")]
        [Param("InPut", DataType.UInt16, 1, Description = "The Input of Io")]
        public IDriverHandlerResult GetIoInStats(ParamValue Mod, ParamValue InPut)
        {
            try{
                //Glink-Io
                if (IoBoard == 0) {

                    var mod = Mod.Val<short>();
                    ushort data = 0;
                    GT_GetGLinkDi(mod, 0, out data, 2);
                    InPut.Val(data);
                } 

                return new DriverHandlerResult(true, "Success");
            }
            catch (Exception ex){
                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("GetIoOutStats")]
        [Param("Mod", DataType.UInt16, 1, Description = "The Mod of Io")]
        [Param("OutPut", DataType.UInt16, 1, Description = "The OutPut of Io")]
        public IDriverHandlerResult GetIoOutStats(ParamValue Mod, ParamValue OutPut) {
            try
            {
                //Glink-Io
                if (IoBoard == 0) {

                    var mod = Mod.Val<short>();
                    ushort data = 0;
                    GT_GetGLinkDo(mod, 0, ref data, 2);
                    OutPut.Val(data);
                }

                return new DriverHandlerResult(true, "Success");
            }
            catch (Exception ex)
            {
                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }
        #endregion

        #region KHIO Drivers Help
        [DriverHandler("GetIoStats")]
        [Param("IoInPut", DataType.UInt32, 0, Description = "The InPut of Io")]
        [Param("IoOutPut", DataType.UInt32, 0, Description = "The OutPut of Io")]
        public IDriverHandlerResult GetIoStats(ParamValue IoInPut, ParamValue IoOutPut) {
            try {

                if (IoBoard == 1) {

                    UInt32 data1 = FAMIO.iolb_read_inport(3, 0);
                    UInt32 data2 = FAMIO.iolb_read_outport(3, 0);

                    IoInPut.Val(data1);
                    IoOutPut.Val(data2);

                    return new DriverHandlerResult(true, $"Get Success,Input:{data1};Output:{data2}");
                }

                return new DriverHandlerResult(false, "Failed");
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }
        #endregion
    }

}
