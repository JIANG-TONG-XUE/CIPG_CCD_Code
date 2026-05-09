using EvtApp.Config;
using EvtApp.Ui.SysConfig;
using Lib.Base;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp
{
    public enum WarnCode
    {
        //Device or Flow Path Err
        Devices_NO_Config = -1,
        Devices_Open_Failed = -2,

        //Soft Err
        Parameter_Input_Error = -100,
        Array_Bounds_Errors = -101,
        Interface_Run_Err = -102,
        Interface_Timeout = -103,
        Init_Error = -104,
        Task_Or_Thread_Anomaly = -105,

        //DataBase Err
        DataBase_Sql_Err = -120,

        //Device Connect Err
        Device_Init_Fail = -200,
        Bus_Response_Timeout = -201,
        Not_FindDevOr_DevUnEnable = -202,
        Device_GetFailed = -203,
        Device_RunCmd_Failed = -204,
        Device_IO_Run_Anomaly = -205,
        Device_Modify_Cfg = -206,

        //System Err
        Memory_Exception = -300,
        CPU_Utilization_Abnormal =-301,
        IO_ReadWrite_Timeout = -302,
        
        //Net Err
        Mes_Network_Anomaly = -303,
        We_Network_Anomaly = -304,
        Sync_Upload_Anomaly = -305,
        Async_Upload_Anomaly = -306,
    }
    public enum ExCode
    {
        ConfigurationEx,
        NotConfig,
        NotInit,
        DevicesEx,
        CoreEx,        
        StateMachineEx,
        ProcessEx,
        DataBaseEx,
        ToolsEx, 
        TimerEx,       
        MesEx,
        WeServerEx,
        NetEx,
        UIEx,
    }

    public class HandleInfo
    {
        public DateTime T;
        public ExCode Code;
        public WarnCode Warn;
        public string Ex;
        public string Suggest
        {
            get 
            {
                string msg = "未知错误";
                switch (Warn)
                {
                    case WarnCode.Mes_Network_Anomaly:
                        msg = "确认网络，如有疑问请联系信息部同事，" +
                            "信息部将竭诚为您服务！！！";
                        break;
                    case WarnCode.We_Network_Anomaly:
                        msg = "数字化车间接口异常，请联系软件开发工程师，谢谢";
                        break;
                    case WarnCode.Async_Upload_Anomaly:
                        msg = "后台上传失败，当前不影响作业，需后阶段进行分析";
                        break;
                    default:
                        break;
                }

                return msg;
            }
        }
        public HandleInfo(ExCode code, WarnCode warn,string ex)
        {
            Code = code;
            Warn = warn;
            Ex = ex;
            T = DateTime.Now;
        }
    }

    public class ExHandle
    {
        LogMgr log = new LogMgr(LogType.CatchError);
        public int MaxNums = 200;
        public static List<HandleInfo> msg = new List<HandleInfo>();
        
        public ExHandle(ExCode code,WarnCode warn ,string details)
        {
            HandleInfo info = new HandleInfo(code,warn,details);
            lock (msg)
            {
                if (msg.Count > MaxNums)
                {
                    msg.RemoveAt(0);
                }

                for (int i=0; i< msg.Count; i++)
                {
                    if (Equals(details,msg[i].Ex))
                    {
                        msg[i] = info;
                        return;
                    }
                }

                log.LogError(info.Code.ToString() + "(" + info.Code.ToString()+"):" + info.Ex);
                msg.Add(info);
            }
        }
    }
}
