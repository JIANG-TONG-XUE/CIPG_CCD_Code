using EvtApp.Common;
using EvtApp.Controller.Drivers;
using EvtApp.Controller.Register;
using EvtApp.modle.Common;
using EvtApp.Tools;
using EvtApp.UiModle;
using Lib.Base;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller {
    public interface UModleDriver {
        CallHandle CallBack(string cmd, ParamValue[] @params);
        void Register(string cmd, CallBack call, object obj);
    }

    public class MainCore : BaseDriverManager, UModleDriver {

        private static LogMgr Log = new LogMgr(LogType.MainCore);
        private static List<CallHandle> calls = new List<CallHandle>();
        private static bool MainInit = false;
        private static bool PreInit = false;
        private static string Code = "";
        private DriverModel[] modles;
        private UtilsTools tools = new UtilsTools();
        public static List<DriverModel> drivers = new List<DriverModel>();
        public static List<ProcedureContext> contexts = new List<ProcedureContext>();
        public static PictureBox MainPicture;
        public static Dictionary<string, string> InitDrivices = new Dictionary<string, string>();

        class Buttonexchangecon {
            public int stat = 0;
            public string code = "";
        }

        #region 内部
        private void InitDrivers() {

            
            if (!MainInit) {

                // Step1:Get Drivers From DataBase
                drivers = tools.GetDevs();

                //Step2:Regist Drivers To DataBase
                modles = drivers.ToArray();
                base.Regist(modles);

                //Step3:Registr Process
                for (int i = 0; i < modles.Length; i++) {

                    if (modles[i].Status != DriverStatus.OK) {

                        MessageBox.Show($"初始化{modles[i].Identify}失败,请检查硬件配置！否则无法正常作业！！！");
                    }
                }

                MainInit = true;
            }

        }
        private void LoadProcess(string ProductName) {

            try {
                var stationinfo = new StationInfoModle();
                contexts.Clear();

                if (contexts.Count > 0) {
                    return;
                }

                var lists = tools.GetProductProcessNames(ProductName);
                if (lists != null) {

                    for (int i = 0; i < lists.Count; i++) {

                        if (lists[i] != "Null") {

                            var process = new ProcedureContext();
                            var steps = tools.GetProcess(lists[i]);
                            process.Procedure = new ProcedureModel();
                            process.Name = lists[i];

                            for (var j = 0; j < steps.Count; j++) {

                                process.Procedure.Identify = steps[j].Identify;
                                process.Procedure.Processes.Add(steps[j]);
                            }

                            contexts.Add(process);
                        }
                    }
                } else {
                    MessageBox.Show("未配置");
                }

                stationinfo.ProductName = ProductName;
            }
            catch (Exception ex) {
                MessageBox.Show($"加载流程失败：{ex}");
            }
        }
        #endregion


        public DriverModel GetDriver(string driver, string classname, DriverType type) {

            var Driver = new DriverModel(driver, classname, type);
            try
            {
                var temp = classname.Split(';');
                var lists = RegisterMethods.GetParameterInfo(temp[1].Trim());
                for (int i = 0; i < lists.Count; i++)
                {

                    Driver.Params.Add(lists[i]);
                }
            }
            catch (Exception ex) {
                MessageBox.Show($"{ex}");
            }

            return Driver;
        }

        public bool HmInitDrivers(List<DriverModel> _drivers)
        {

            try
            {
                if (!MainInit)
                {

                    InitDrivices.Clear();

                    if (_drivers == null ) {

                        return false;
                    }

                    if (_drivers.Count == 0) {

                        MessageBox.Show("注意：初始化硬件个数为 0");

                        return true;
                    }

                    // Step1:Get Drivers From DataBase
                    drivers = _drivers;

                    //Step2:Regist Drivers To DataBase
                    modles = drivers.ToArray();

                    base.Unregist(modles);
                    base.Regist(modles);

                    //Step3:Registr Process
                    for (int i = 0; i < modles.Length; i++)
                    {

                        if (modles[i].Status != DriverStatus.OK)
                        {
                            MessageBox.Show($"初始化{modles[i].Identify}失败,请检查硬件配置！否则无法正常作业！！！");
                        }

                        InitDrivices.Add(modles[i].Identify, modles[i].MetaInfo);
                    }

                    MainInit = true;
                }
            }
            catch (Exception ex) {

                MessageBox.Show($"初始化异常{ex}");
            }

            return MainInit;
        }

        public void Init(bool IsTask = false) {
            
            if (IsTask) {
                
                Thread thread = new Thread(InitDrivers);
                thread.Start();
            } else {
                InitDrivers();
            }
        }

        public void SatrtProcess() {

            ProductInfoModel Ui = new ProductInfoModel();
            var tool = new UtilsTools();

            for (int i = 0; i < contexts.Count; i++) {
                
                if (contexts[i].RunStat) {
                    continue;
                }

                contexts[i].StartTask();
                contexts[i].RunStat = true;
                Ui.Step = $"{Code}";
            }

            tools.SetAlarm(true, false, false, false);

        }
        public void StopSys() {
            
            for (int i = 0; i < contexts.Count; i++) {
                contexts[i].StopTask();
            }
        }
        public void ExitSys() {

            for (int i = 0; i < contexts.Count; i++) {
                contexts[i].StopTask();
            }

            base.DisConnect(modles);
            base.Unregist(modles);
        }
        public void ResetProcess() {

            if (!string.IsNullOrEmpty(Code)) {

                LoadProcess(Code);
            }
        }
        public bool SetPicture(object obj) {
            try {
                
                MainPicture = (PictureBox)obj;
                return true;
            } catch (Exception ex) {

                MessageBox.Show($"初始化失败：{ex}");
                return false;
            }
        }
        public bool Control(object obj) {
            try {

                var be = JsonConvert.DeserializeObject<Buttonexchangecon>((string)obj);
                var code = be.code;

                Code = code;

                switch (be.stat) {
                    
                    case 1:
                        ResetProcess();
                        Init();
                        UtilsTools.SetReset();
                        break;
                    case 2:
                        SatrtProcess();
                        break;
                    case 3:
                        StopSys();
                        break;
                    case 4:
                        ExitSys();
                        break;

                    default:
                        break;
                
                }

                return true;
            } catch (Exception ex) {
                
                MessageBox.Show($"初始化失败：{ex}");
                return false;
            }

        }


        public MainCore() {
            
            if (!PreInit) {

                PreInit = true;

                //Register All Funcs
                RegisterMethods.RegisterHandles();
                RegisterMethods.RegisterDrivers();

                //Register Controller
                Register("AppControl", Control);
                Register("SetMainPicture", SetPicture);
            }
        }

        #region Register And Get Calls
        public CallHandle CallBack(string cmd, ParamValue[] @params = null) {
            
            //优先从注册中找方法
            for (int i = 0; i < calls.Count; i++) {
                if (calls[i].cmd == cmd) {
                    return calls[i];
                }
            }

            //从驱动中找方法
            for (int i= 0; i < RegisterMethods.DriverHandlers.Count; i++) {
                if (RegisterMethods.DriverHandlers[i].HandlerName == cmd) {
                    RegisterMethods.DriverHandlers[i].Handler.Invoke(
                        RegisterMethods.DriverHandlers[i].Driver,
                        @params);
                }
            }

            return null;
        }
        
        public void Register(string cmd, CallBack call, object obj = null) {
            calls.Add(new CallHandle(cmd, call, obj));
        }
        #endregion
    }

}
