using Lib.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using EvtApp.Controller.Register;
using EvtApp.Execption;
using EvtApp.UiModle;

namespace EvtApp.Controller
{
    public interface IDriverManager
    {
        IDeviceDriver Load(string metainfo);
        void Regist(params DriverModel[] models);
        void Unregist(params DriverModel[] models);
        bool Registed(DriverModel model);
        IDeviceDriver Driver(string driverName);
        DriverHandler DriverHandler(string handlerNamespace);
        IDriverHandlerResult Execute(string handlerNamespace, params ParamValue[] @params);

    }

    public class BaseDriverManager : IDriverManager
    {

        LogMgr logger = new LogMgr(LogType.Driver);
        public static IList<string> Metainfos = new List<string>();
        public static IDictionary<string, IDeviceDriver> DeviceDrivers = new Dictionary<string, IDeviceDriver>();
        public static IList<DriverHandler> DriverHandlers = new List<DriverHandler>();

        public virtual IDeviceDriver Load(string metainfo)
        {
            try {
                string[] items = metainfo.Split(';');
                if (items.Length != 2) {
                    throw new ArgumentException($"type {metainfo} is invalid");
                }

                string assemblyName = items[0];
                string typeName = items[1];
                string typeFullName = $"{typeName}, {assemblyName}";

                Assembly assembly = Assembly.Load(assemblyName);
                Type[] types = assembly.GetTypes();
                Type targetType = types.FirstOrDefault(t => t.Name == typeName);

                if (targetType != null) {
                    var driver = Activator.CreateInstance(targetType);
                    if (driver is IDeviceDriver deviceDriver) {
                        return deviceDriver;
                    } else {
                        throw new ArgumentException($"type {metainfo} is not subclass of {typeof(IDeviceDriver).FullName}");
                    }
                }
                
            } catch (Exception except) {

                throw new ArgumentException($"device driver {metainfo} create error : {except}");
            }

            return null;
        }
        public bool Registed(DriverModel model)
        {
            return DeviceDrivers.ContainsKey(model.Identify);
        }
        public void Regist(params DriverModel[] models)
        {
            ProductInfoModel Ui = new ProductInfoModel();

            foreach (var model in models)
            {
                try
                {
                    if (DeviceDrivers.ContainsKey(model.Identify))
                    {
                        var existedDeviceDriver = DeviceDrivers[model.Identify];
                        DeviceDrivers.Remove(model.Identify);
                        existedDeviceDriver.Dispose();

                        DeviceDrivers.Remove(model.Identify);
                        var tempList = DriverHandlers.Where(h => !h.DriverName.Equals(model.Identify));
                        DriverHandlers.Clear();
                        DriverHandlers.Adds(tempList);
                    }
                  
                    if (null == model.DeviceDriver)
                    {
                        model.DeviceDriver = Load(model.MetaInfo);
                    }

                    //Init

                    Ui.Step = $"初始化{model.Identify}";

                    model.DeviceDriver.Initialize(model);
                    var driverHandlers = new List<DriverHandler>();
                    var handlerMethods = model.DeviceDriver.GetType().GetMethods();
                    foreach (var handlerMethod in handlerMethods)
                    {
                        var handlerAttr = handlerMethod.GetCustomAttribute<DriverHandlerAttribute>();
                        if (null == handlerAttr)
                        {
                            continue;
                        }

                        if (string.IsNullOrEmpty(handlerAttr.Identify))
                        {
                            handlerAttr.Identify = handlerMethod.Name;
                        }

                        var driverHandler = new DriverHandler(model.Identify, 
                            model.DeviceDriver, handlerAttr.Identify, handlerMethod);
                        driverHandlers.Add(driverHandler);
                    }

                    if (driverHandlers.Count == 0)
                    {
                        throw new ArgumentException($"deivce driver {model.MetaInfo} has no handler");
                    }

                    DeviceDrivers.Add(model.Identify, model.DeviceDriver);
                    DriverHandlers.Adds(driverHandlers);

                    logger.LogInfo($"device driver {model.Identify} registed successfully");

                }
                catch (Exception except)
                {
                    MessageBox.Show($"Device driver {model.Identify} regist fail {except}");
                    logger.LogError($"device driver {model.Identify} regist fail {except}" );

                    return ;
                }
            }

            foreach (var model in models)
            {
                try
                {
                    model.DeviceDriver.Connect();
                    model.Status = DriverStatus.OK;
                    logger.LogInfo($"device driver {model.Identify} connected successfully");
                }
                catch (Exception except)
                {
                    MessageBox.Show($"{model.Identify}连接失败！！！\r\n 原因：{except}");
                    model.Status = DriverStatus.NG;
                    logger.LogError($"device driver {model.Identify} connect fail" +  except.ToString());
                    throw except;
                }

                
            }

            Ui.Step = "初始化完成";
        }
        public void Unregist(params DriverModel[] models)
        {
            if (models != null) {

                foreach (var model in models) {
                    try {
                        model.DeviceDriver?.Dispose();
                        if (DeviceDrivers.ContainsKey(model.Identify)) {
                            var deviceDriver = DeviceDrivers[model.Identify];
                            DeviceDrivers.Remove(model.Identify);
                            deviceDriver.Dispose();
                        }
                        model.DeviceDriver = null;
                        logger.LogDebug($"device driver {model.Identify} unregisted successfully");
                    } catch (Exception except) {
                        logger.LogError($"device driver {model.Identify} unregist fail" + except.ToString());
                    }
                }
            }
        }
        public void ReConnect(params DriverModel[] models) {
            foreach (var model in models) {
                try {
                    model.DeviceDriver?.Disconnect();
                    if (DeviceDrivers.ContainsKey(model.Identify)) {
                        var deviceDriver = DeviceDrivers[model.Identify];
                        DeviceDrivers.Remove(model.Identify);
                        deviceDriver.Connect();
                    }

                    logger.LogDebug($"device driver {model.Identify} ReConnect successfully");
                } catch (Exception except) {
                    logger.LogError($"device driver {model.Identify} ReConnect fail" + except.ToString());
                }
            }
        }
        public void DisConnect(params DriverModel[] models) {
            try {

                if (models?.Length > 0) {

                    foreach (var model in models) {

                        try {

                            if (model.DeviceDriver.Connected) {
                                model.DeviceDriver?.Disconnect();
                                logger.LogDebug($"device driver {model.Identify} DisConnect successfully");
                            }
                        } catch (Exception except) {
                            logger.LogError($"device driver {model.Identify} DisConnect fail" + except.ToString());
                        }
                    }
                }

            } catch (Exception ex) {
                logger.LogError($"DisConnecttfail" + ex.ToString());
            }
        }
        public IDeviceDriver Driver(string indentify)
        {
            try {

                return DeviceDrivers[indentify];
            } 
            catch (Exception ex) {

                ErrHandle.ReportWarn(ex,$"未查询到硬件:{indentify},检查配置是否异常！",false);
                return null;
            }
        }

        public IDeviceDriver DriverbyType(DriverType type)
        {
            try
            {
                foreach (var d in DeviceDrivers) {

                    if (d.Value.DriverType == type) {
                        return d.Value;
                    }
                }

                return null;
                
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public DriverHandler DriverHandler(string handlerNamespace)
        {
            return DriverHandlers.FirstOrDefault(h => h.Namespace == handlerNamespace);
        }
        public IDriverHandlerResult Execute(string handlerNamespace, params ParamValue[] @params)
        {
            try
            {
                var driverHandler = DriverHandler(handlerNamespace);
                if (null == driverHandler)
                {
                    MessageBox.Show($"driver handler {handlerNamespace} not configured");
                    return null;
                }
                return driverHandler.Execute(@params);
            }
            catch (Exception except)
            {
                return new DriverHandlerResult(false, except.Message);
            }
        }

    }
}
