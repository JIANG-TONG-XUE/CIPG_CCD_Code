using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Tools {
    public enum SECONDEEVERY {
        FAMIO_DELAYOFF_0_1 = 0x12,  //0.1s  //for iolb_write_delayOff  secondevery
        FAMIO_DELAYOFF_0_5 = 0x13,  //0.5s  //for iolb_write_delayOff  secondevery
        FAMIO_DELAYOFF_1_0 = 0x14,  //1.0s  //for iolb_write_delayOff  secondevery
    }
    public enum IOLBERROR {
        FAMIO_ERROR_SUCCESS = 0,  // 成功
        FAMIO_ERROR_OVERMAXBORADNUM = -1, // comno 的值超出最大board数 0≤comno≤15
        FAMIO_ERROR_INITFAILED = -2, // board打开失败 // 串口不存在
        FAMIO_ERROR_WRONGBOARD = -3, // board打开失败 // 板卡异常:次品卡或者非该软件专用卡
        FAMIO_ERROR_BOARDNOTOPEN = -4, // board没有打开,即没有调用iolb_board_open函数
        FAMIO_ERROR_WRONGPARAM_DELAYOFF = -5, // iolb_write_delayOff() 中的secondevery 参数不正确
        FAMIO_ERROR_BOARDOPEN_REDEFINE = -6, // iolb_board_open()中comno已经被使用了

        FAMIO_ERROR_PULSERCREATEFAIL = -13, // 脉冲发生器创建失败
        FAMIO_ERROR_PULSERINVALID = -14, // 脉冲发生器未创建

        FAMIO_ERROR_WAITTIMEOUT = -15, // iolb_board_waitportevent 操作超时
        FAMIO_ERROR_WRONGBITNUM = -16, // bitno 错误
        FAMIO_ERROR_MAXPULSER = -17, // 脉冲发生器数量超过最大数量（8个）
    };//板卡的错误类型

    //定义回调函数  委托
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    public delegate void FAM_IO_CALLBACK(IntPtr p,              // 用户指针
                                        ushort comno,           // 串口/卡号
                                        ushort group,           // I/O端的组号，每一组里面有32个端口
                                        UInt32 inputstatus,     // 当前输入端状态
                                        UInt32 outputstatus,        // 当前输出端状态
                                        UInt32 inputstatus_last,    // 上次输入端状态
                                        UInt32 outputstatus_last,   // 上次输出端状态
                                        Byte framenum);         // 帧号

    public class FAMIO {
        //////////////////////////////////////////////////////////////////////////
        //ISIOBITCHG_021:指定端口状态发生改变，且是从0变1。
        //ISIOBITCHG_120:指定端口状态发生改变，且是从1变0。
        //ISIOBITCHG:指定端口状态发生改变。
        public static bool ISIOBITCHG_021(UInt32 status, UInt32 status_last, int bit) { return (0x01 & ((status & (status ^ status_last)) >> bit)) == 0x01; }
        public static bool ISIOBITCHG_120(UInt32 status, UInt32 status_last, int bit) { return (0x01 & ((status_last & (status ^ status_last)) >> bit)) == 0x01; }
        public static bool ISIOBITCHG(UInt32 status, UInt32 status_last, int bit) { return (0x01 & ((status ^ status_last) >> bit)) == 0x01; }
        public static bool GETIOBITVAL(UInt32 status, int bit) { return (0x01 & ((status) >> bit)) == 0x01; }
        public static UInt32 SETIOBITVAL(UInt32 status, int bit, bool bVal) { return (bVal ? (status | (1U << bit)) : (status & (~(1U << bit)))); }

        public static bool ISIOPORTCHG(UInt32 status, UInt32 status_last) { return (status != status_last); }
        //////////////////////////////////////////////////////////////////////////



        //////////////////////////////////////////////////////////////////////////
        //输出端的1代表ON(闭合),输入端的1代表有信号								//
        //COM口编号数最大为16 即0≤comno≤15									    //
        //////////////////////////////////////////////////////////////////////////

        //////////////////////////////////////////////////////////////////////////
        ///////////////////////////初始化函数/////////////////////////////////////
        [DllImport("FAMIO.dll")]
        public static extern IOLBERROR iolb_board_getlasterror(ushort comno);
        [DllImport("FAMIO.dll")]
        public static extern IOLBERROR iolb_board_open(string comport, ushort comno);
        [DllImport("FAMIO.dll")]
        public static extern IOLBERROR iolb_board_close(ushort comno);

        ///////////////////////////操作函数///////////////////////////////////////
        [DllImport("FAMIO.dll")]
        public static extern UInt32 iolb_read_inport(ushort comno, ushort group);
        [DllImport("FAMIO.dll")]
        public static extern UInt32 iolb_read_outport(ushort comno, ushort group);
        [DllImport("FAMIO.dll")]
        public static extern UInt32 iolb_read_inport_last(ushort comno, ushort group);
        [DllImport("FAMIO.dll")]
        public static extern UInt32 iolb_read_outport_last(ushort comno, ushort group);
        [DllImport("FAMIO.dll")]
        public static extern IOLBERROR iolb_write_outport(ushort comno, UInt32 outputlogic, ushort group);
        [DllImport("FAMIO.dll")]
        public static extern UInt32 iolb_read_inbit(ushort comno, UInt32 bitno);
        [DllImport("FAMIO.dll")]
        public static extern UInt32 iolb_read_outbit(ushort comno, UInt32 bitno);
        [DllImport("FAMIO.dll")]
        public static extern int iolb_read_inbit_last(ushort comno, UInt32 bitno);
        [DllImport("FAMIO.dll")]
        public static extern int iolb_read_outbit_last(ushort comno, UInt32 bitno);
        [DllImport("FAMIO.dll")]
        public static extern IOLBERROR iolb_write_outbit(ushort comno, UInt32 bitno, UInt32 logic);
        [DllImport("FAMIO.dll")]
        public static extern IOLBERROR iolb_write_delayOff(ushort comno, SECONDEEVERY secondevery, Byte secondmulty);

        ///////////////////////////设置函数///////////////////////////////////////
        [DllImport("FAMIO.dll")]
        public static extern IOLBERROR iolb_board_setcallback(ushort comno, FAM_IO_CALLBACK callbackfunstatus, IntPtr p);
        [DllImport("FAMIO.dll")]
        public static extern IOLBERROR iolb_board_setlogic(ushort comno, ushort group, UInt32 input_logic, UInt32 output_logic);
        [DllImport("FAMIO.dll")]
        public static extern IOLBERROR iolb_board_getlogic(ushort comno, ushort group, out UInt32 input_logic, out UInt32 output_logic);

        ///////////////////////////等待函数///////////////////////////////////////
        [DllImport("FAMIO.dll")]
        public static extern IOLBERROR iolb_board_waitportevent(ushort comno, UInt32 dwWaitTime);

        ////////////////////////////获取卡信息////////////////////////////////////
        //0x01：4进4出   0x02：5进4出     0x03：5进5出     0x04：5进6出    0x05：8进8出    0x06：31进28出
        [DllImport("FAMIO.dll")]
        public static extern IOLBERROR iolb_board_getboardinfo(ushort comno, out Byte version, out Byte cardtype);

        ////////////////////////////脉冲发生器//////////////////////////////////////////////
        // 脉冲发生器个数最大为8个
        [DllImport("FAMIO.dll")]
        public static extern IOLBERROR iolb_board_pulser_create(ushort comno, UInt32 bitno);
        [DllImport("FAMIO.dll")]
        public static extern IOLBERROR iolb_board_pulser_destory(ushort comno, UInt32 bitno);
        [DllImport("FAMIO.dll")]
        public static extern IOLBERROR iolb_board_pulser_terminate(ushort comno, UInt32 bitno);
        [DllImport("FAMIO.dll")]
        public static extern IOLBERROR iolb_board_pulser_pulse(ushort comno,
                                                            UInt32 bitno,
                                                            bool bPositive,         //true:正向脉冲。 false:负向脉冲
                                                            UInt32 dwCount,         //脉冲个数
                                                            UInt32 dwTimePositive,  //正向脉冲的持续时间(详见文档)
                                                            UInt32 dwTimeNegative,  //负向脉冲的持续时间(详见文档)
                                                            UInt32 dwTimeFirst);      //第一次脉冲的前奏时间(详见文档)
    }
}
