using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Common
{
    public delegate DevErrCode DeviceInit(object Param);
    public delegate void DeviceClose();
    public delegate bool DeviceHandle(object Param,ref object output);


    public class DevHelp
    {
        public string Dev;
        public string HandleName;
        public DeviceHandle Handle;
        public object obj;

        public DevHelp(string _dev,string _name, 
            DeviceHandle _handle,object _obj)
        {
            if (!string.IsNullOrEmpty(_name))
            {
                this.Dev = _dev;
                this.HandleName = _name;
                this.Handle = _handle;
                this.obj = _obj;

            }
        }
    }

    public class Dev
    {
        public DevsType DevsType;
        public string DevName;
        public DeviceInit Init;
        public DeviceClose Close;
        public object Param;
        public bool Stat = false;

        public Dev( DevsType _type,string _name, 
            DeviceInit _init,DeviceClose _close, object _param)
        {
            this.DevsType = _type;
            this.DevName = _name;
            this.Init = _init;
            this.Close = _close;
            this.Param = _param;
            
        }
    }

    public enum DevErrCode
    { 
        SUCCESS = 0,
        NOCONfIG = -1,
        FAILED = -2,
    }
    
    public enum DevsType
    { 
        Deipai = 1,
        Cognex = 2,
        Fanuc = 3,
        GlinkIo = 4,
        KhIo = 5,
        AteqF6 = 6
    }
}
