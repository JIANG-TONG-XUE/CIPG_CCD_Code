using Lib.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Config
{
    public class IniFile
    {
        public string path; 

        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section, string key,string 
            val, string filePath);
        
        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key,
            string def,StringBuilder retVal, int size, string filePath);

        public IniFile(string INIPath)
        {
            path = INIPath;
        }

        public void IniWriteValue(string Section, string Key, string Value)
        {
            WritePrivateProfileString(Section, Key, Value, this.path);
        }

        public string IniReadValue(string Section, string Key)
        {
            StringBuilder temp = new StringBuilder(255);
            int i = GetPrivateProfileString(Section, Key, "", temp, 255, this.path);
            return temp.ToString();
        }
    }

    public class ConfigHelps
    {
        public static string CfgIniPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "SysCfgIni.ini");
        
        static IniFile ini = new IniFile(CfgIniPath);
        static LogMgr log = new LogMgr(LogType.Config);

        public static bool StrWrite(string key,string value)
        {
            bool ret = false;
            try
            {
                CreatFile();
                ini.IniWriteValue("STRING", key, value);
                //log.LogInfo("写入配置：" + key + " --- " + value );
                ret = true;
            }
            catch (Exception ex)
            {
                log.LogError("写入配置失败：" + key + " --- " + value + "。原因：" + ex.ToString());
            }
            
            return ret;
        }
        public static bool BoolWrite(string key, bool value)
        {
            bool ret = false;
            try
            {
                CreatFile();
                ini.IniWriteValue("BOOL", key, value.ToString());
                //log.LogInfo("写入配置：" + key + " --- " + value);
                ret = true;
            }
            catch (Exception ex)
            {
                log.LogError("写入配置失败：" + key + " --- " + value.ToString() + "。原因：" + ex.ToString());
            }
            return ret;
        }
        public static bool ReadStr(string key, ref string value)
        {
            bool ret = false;
            try
            {
                CreatFile();
                value = ini.IniReadValue("STRING",key);
                ret = true;
               // log.LogInfo("读取配置：" + key + " --- " + "[String]:" + value);
            }
            catch (Exception ex)
            {
                log.LogError("读取配置失败：" + key + "。原因：" + ex.ToString());
            }
            return ret;
        }
        public static bool ReadBool(string key, ref bool value)
        {
            bool ret = false;
            try
            {
                CreatFile();

                string str = ini.IniReadValue("BOOL", key);
                //log.LogInfo("读取配置：" + key + " --- " + "[String]:" + str);
                if (!string.IsNullOrEmpty(str))
                {
                    value = Convert.ToBoolean(str);
                    ret = true;
                   // log.LogInfo("读取配置：" + key + " --- " + value);
                }    
            }
            catch (Exception ex)
            {
                log.LogError("读取配置失败：" + key + "。原因：" + ex.ToString());
            }
            return ret;
        }

        private static void CreatFile()
        {
            if (!File.Exists(CfgIniPath))
            {
                File.Create(CfgIniPath);
            }
        }
    }
}
