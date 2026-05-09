using EvtApp.Common;
using EvtApp.Common.Config;
using EvtApp.UiModle;
using Lib.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Config
{
    public class CfgHandle 
    {
        static LogMgr log = new LogMgr(LogType.Config);
        static public StationsType type;
        

        public static bool write(object obj)
        {
            bool ret = false;
            try
            {
                writedata(obj);
                log.LogInfo("配置参数写入成功一次");
                ret = true;
            }
            catch (Exception er)
            {
                log.LogError("配置参数写入失败：" + er);
            }

            return ret;
        }
        public static void writedata(object obj)
        {
            try
            {
                foreach (var field in obj.GetType().GetFields())
                {
                    var value = field.GetValue(obj);
                    var name = field.Name;
                    if (value!=null)
                    {
                        if (typeof(string) == value.GetType())
                        {
                            ConfigHelps.StrWrite(name.ToString(), value.ToString());
                        }
                        else if(typeof(bool) == value.GetType())
                        {
                            ConfigHelps.BoolWrite(name.ToString(), (bool)value) ;
                        }
                    }
                }
            }
            catch (Exception er)
            {
                log.LogError("配置参数写入失败：" + er);
            }
        }
    }

}
