using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Common
{
    public delegate bool CallBack(object obj);
    public enum StationsType
    {
        Unknow = 0,
        LableStation = 1,
        AOI = 2,
        A02Plc = 3,
        RobotInstall = 4,
        EMIMb = 5,
        MultiaxisScrew = 6,
        HumanStation = 7,
        CoverPlateStation = 8,
        PumpingStation = 9,
        LeakTest =10,
        SmtStation = 11,
        CCD = 12
    }
    public class CallHandle
    {
        public string cmd;
        public CallBack call;
        public object obj;

        public CallHandle(string name,CallBack hook, object o) {
            
            cmd = name;
            call = hook;
            obj = o;
        }

        public CallHandle() { 
        
        }
    }
}
