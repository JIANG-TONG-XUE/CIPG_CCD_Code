using EvtApp.Controller;
using EvtApp.Controller.Driver;
using EvtApp.Tools;
using Lib.Base;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.modle.IOModle {
    
    /// <summary>
    /// IO 管理接口
    /// </summary>
    public interface IosManager {
        void GetINput();
        void GetOutput();
        bool GetInputStat(string Name);
        bool GetOutStat(string Name);
        void SetOutput(string Name, bool Stat);
    }

    /// <summary>
    /// IO 功能实现
    /// </summary>
    public class IoManager : MainCore, IosManager{
        
        private static LogMgr Log = new LogMgr(LogType.IOModule);
        public static string Board = "";
        private static bool init = false;
        private static IoControl driver;
        public static List<IoModle> Ios = new List<IoModle>();
        public static Dictionary<string, string> IOMuex = new Dictionary<string, string>();

        public void GetINput() {
            
            if (driver != null ) {

                if (driver.IoBoard == 0) {

                    for (short i = 0; i < driver.Mods; i++) {
                        ushort data = 0;
                        var Input = new ParamValue("Input", data);
                        var ret = driver.GetIoInStats(
                            new ParamValue("Mod", i),
                            Input
                            );

                        data = Input.Val<ushort>();

                        if (!ret.Success) {
                            Log.LogError($"获取输入{i}失败 ----》{ret.Message}");
                        } else {
                            for (ushort j = 0; j < Ios.Count; j++) {
                                if (!Ios[j].IsOutput && Ios[j].Mod == i) {
                                    Ios[j].Stat = (1 << Ios[j].Index & data) > 0 ? true : false;
                                    //Log.LogDebug($"获取输入{Ios[j].Desc}成功 ----》{Ios[j].Stat}; Data:{data}");
                                }
                            }
                        }
                    }
                } else if (driver.IoBoard == 1) {
                    GetOutput();//控汇输入输出一起获取
                }
            }        
        }
        public void GetOutput() {

            if (driver != null) {

                if (driver.IoBoard == 0) {
                    for (short i = 0; i < driver.Mods; i++) {
                        ushort data = 0;
                        var Output = new ParamValue("Output", data);
                        var ret = driver.GetIoOutStats(
                            new ParamValue("Mod", i),
                            Output
                            );

                        data = Output.Val<ushort>();

                        if (!ret.Success) {
                            Log.LogError($"获取输出{i}失败 ----》{ret.Message}");
                        } else {
                            for (ushort j = 0; j < Ios.Count; j++) {
                                if (Ios[j].IsOutput && Ios[j].Mod == i) {
                                    Ios[j].Stat = (1 << Ios[j].Index & data) > 0 ? true : false;
                                    //Log.LogDebug($"获取输出{Ios[j].Desc}成功 ----》{Ios[j].Stat}; Data:{data}");
                                }
                            }
                        }

                    }
                } 
                else if (driver.IoBoard == 1) {
                    
                    UInt32 Indata = 0;
                    UInt32 Outdata = 0;

                    var IoInPut = new ParamValue("IoInPut", Indata);
                    var IoOutPut = new ParamValue("IoOutPut", Outdata);

                    var ret = driver.GetIoStats(IoInPut, IoOutPut);
                    if (!ret.Success) {
                        Log.LogError($"获取输入输出失败 ----》{ret.Message}");
                    } else {
                        
                        Outdata = IoOutPut.Val<UInt32>();
                        Indata = IoInPut.Val<UInt32>();

                        Log.LogDebug($"获取输出 ----》{Outdata}");

                        for (ushort j = 0; j < Ios.Count; j++) {
                            
                            if (Ios[j].IsOutput && Ios[j].Mod == 3) {
                                Ios[j].Stat = (1 << Ios[j].Index & Outdata) > 0 ? true : false;
                            }

                            if (!Ios[j].IsOutput && Ios[j].Mod == 3) {
                                Ios[j].Stat = (1 << Ios[j].Index & Indata) > 0 ? true : false;
                            }
                        }
                    }
                }
            }         
        }

        public bool GetOutStat(string Name) {
            
            bool ret = false;

            //刷新全部IO
            GetOutput();

            //返回目标IO
            for (int i = 0; i < Ios.Count; i++) {
                
                if (Ios[i].Name == Name) {
                    ret = Ios[i].Stat;
                    break;
                }

                if (i == Ios.Count - 1) {
                    MessageBox.Show($"输出{Name}暂未设置");
                    Log.LogError($"输出{Name}暂未设置");
                }
            }

            return ret;
        }
        public bool GetInputStat(string Name) {
            
            bool ret = false;

            //刷新全部IO
            GetINput();

            //返回目标IO
            for (int i = 0; i < Ios.Count; i++) {
                if (Ios[i].Name == Name) {
                    ret = Ios[i].Stat;
                    break;
                }

                if (i == Ios.Count - 1) {
                    MessageBox.Show($"输入{Name}暂未设置");
                    Log.LogError($"输入{Name}暂未设置");
                }
            }

            return ret;
        }
        public void SetOutput(string Name, bool Stat) {

            try {
                
                for (int i = 0; i < Ios.Count; i++) {

                    if (Ios[i].Name == Name && driver != null) {

                        if (Ios[i].IsOutput) {

                            var failtimes = 0;
                            do {

                                Ios[i].Stat = Stat;
                                var ret = driver.SetOutput(
                                new ParamValue("Mod", Ios[i].Mod),
                                new ParamValue("Index", Ios[i].Index),
                                new ParamValue("Stat", Ios[i].Stat)
                                );

                                UtilsTools.Delay(100);

                                var res = GetOutStat(Name);
                                if (ret.Success && res == Stat) {
                                    break;
                                }

                                if (failtimes++ > 50) {

                                    //MessageBox.Show($"IO {Name} 设置异常");
                                    UtilsTools.Delay(200);
                                }

                                if (failtimes++ > 100)
                                {

                                    break;
                                }

                            } while (true);

                            if (IOMuex.ContainsKey(Name) && Stat) {
                                SetOutput(IOMuex[Name],false);
                            }

                        } 
                        else {
                            MessageBox.Show($"输入端{Ios[i].Name}暂时无法设置");
                            Log.LogError($"输入端{Ios[i].Name}暂时无法设置");
                        }
                    }
                }
            } 
            catch (Exception er) {

                Log.LogError($"设置输出报错：{er.StackTrace};{er.Message}");
                MessageBox.Show($"设置输出报错：{er.StackTrace};{er.Message}");
            }
        }
        public IoManager(string io = "") {

            if (!init) {
                
                //从数据库中读取IO配置加载到 Ios
                var tools = new UtilsTools();
                var database = tools.GetDatabaseDriver();
                var IoMsg = new ParamValue("IoMsg", "  ");

                try {
                    if (database != null) {
                        database.GetIOConfig(
                            IoMsg,
                            new ParamValue("IOName", "  "),
                            new ParamValue("Mod", -1),
                            new ParamValue("IsOutput", 0)
                            );
                    }

                    if (!string.IsNullOrEmpty(IoMsg)) {
                        Ios.Clear();

                        var _ios = JsonConvert.DeserializeObject<List<IoModle>>(IoMsg);
                        if (_ios != null) {
                            for (int i = 0; i < _ios.Count; i++) {
                                Ios.Add(_ios[i]);
                                Board = _ios[i].IoBoard;
                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(Board) ) {
                        
                        if (Driver(Board) != null) {
                            
                            driver = Driver(Board) as IoControl;

                        }
                        else
                        {
                            driver = DriverbyType(DriverType.IoBoard) as IoControl;
                        }
                    }
                } catch (Exception ex) {
                    MessageBox.Show($"IO信息加载失败，请退出{ex}");
                }

                init = true;
            }
        }

        public void ReloadDriver() {

            driver = DriverbyType(DriverType.IoBoard) as IoControl;
        }
   
    }
}
