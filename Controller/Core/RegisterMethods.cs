using Lib.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Register
{
    public class RegisterMethods {

        static LogMgr Log = new LogMgr(LogType.ReflexInit);
        static public IList<ProcessHandler> ProcessHandlers = new List<ProcessHandler>();
        static public IList<DriverHandler> DriverHandlers = new List<DriverHandler>();
        
        public static ProcessHandler CreateProcessHandler(string name, 
            IProcessController processController, MethodInfo handleMethod, string methodName,StationType stationType) {
            return new ProcessHandler(name, processController, methodName, handleMethod, stationType);
        }

        public static DriverHandler CreateDriverHandler(string name,
            IDeviceDriver driverController, MethodInfo handleMethod, string methodName) {
            return new DriverHandler(name, driverController, methodName, handleMethod);
        }

        public static IList<ProcessHandler> RegisterHandles() {

            try {

                Assembly assembly = Assembly.GetExecutingAssembly();
                foreach (Type handleClassType in assembly.GetTypes()) {

                    if (typeof(IProcessController).IsAssignableFrom(handleClassType) && !handleClassType.IsInterface) {
                        var controllerAttr = handleClassType.GetCustomAttribute<ProcessControllerAttribute>();
                        if (controllerAttr == null) {
                            continue;
                        }
                        var processController = (IProcessController)Activator.CreateInstance(handleClassType);
                        string @namespace = handleClassType.Name;
                        if (!string.IsNullOrEmpty(controllerAttr?.Name))
                            @namespace = controllerAttr.Name;

                        var typeAttr = handleClassType.GetCustomAttribute<StationTypeAttribute>();
                        var type = (typeAttr == null) ? StationType.Unknow : typeAttr.Type;

                        var handleMethods = handleClassType.GetMethods().Where(
                            m => m.GetCustomAttribute<ProcessHandlerAttribute>() != null);
                        foreach (var handleMethod in handleMethods) {
                            var methodAttr = handleMethod.GetCustomAttribute<ProcessHandlerAttribute>();
                            var processDefine = CreateProcessHandler(@namespace, processController, handleMethod, methodAttr?.Name ?? handleMethod.Name, type);

                            ProcessHandlers.Add(processDefine);
                        }
                    } 
                    else if (typeof(IProcessHandler).IsAssignableFrom(handleClassType)
                            && !handleClassType.IsInterface) {
                        var processHandler = (IProcessHandler)Activator.CreateInstance(handleClassType);
                        if (processHandler == null) {
                            continue;
                        }

                        var typeAttr = handleClassType.GetCustomAttribute<StationTypeAttribute>();
                        var type = (typeAttr == null) ? StationType.Unknow : typeAttr.Type;

                        var handlerAttr = handleClassType.GetCustomAttribute<ProcessHandlerAttribute>();
                        string handlerName = handleClassType.Name;
                        if (!string.IsNullOrEmpty(handlerAttr?.Name))
                            handlerName = handlerAttr.Name;

                        var handleMethod = handleClassType.GetMethod("Execute", new Type[] { typeof(IProcedureContext) });
                        if (handleMethod != null) {
                            var processDefine = CreateProcessHandler("Default", processHandler, handleMethod, handlerName, type);
                            ProcessHandlers.Add(processDefine);
                        }
                    }
                }

            } 
            catch (ReflectionTypeLoadException ex) {

                var msg = "";
                foreach (Exception innerEx in ex.LoaderExceptions) {
                    msg += innerEx.Message;
                }
                Log.LogInfo($"{ex.StackTrace};{msg}");
            }

            return ProcessHandlers;
        }

        /// <summary>
        /// 获取 Drivers 
        /// </summary>
        /// <returns></returns>
        public static IList<DriverHandler> RegisterDrivers() {
            
            try {
                Assembly assembly = Assembly.GetExecutingAssembly();
                foreach (Type driverClassType in assembly.GetTypes()) {
                    if (typeof(IDeviceDriver).IsAssignableFrom(driverClassType)
                        && !driverClassType.IsInterface) {

                        var controllerAttr = driverClassType.GetCustomAttribute<BeanAttribute>();
                        if (controllerAttr == null) {
                            continue;
                        }

                        var processController = (IDeviceDriver)Activator.CreateInstance(driverClassType);
                        string @namespace = driverClassType.Name;
                        if (!string.IsNullOrEmpty(controllerAttr?.Name))
                            @namespace = controllerAttr.Name;

                        var handleMethods = driverClassType.GetMethods().
                            Where(m => m.GetCustomAttribute<DriverHandlerAttribute>() != null);
                        foreach (var handleMethod in handleMethods) {
                            var methodAttr = handleMethod.GetCustomAttribute<DriverHandlerAttribute>();
                            var processDefine = CreateDriverHandler(
                                @namespace, processController, handleMethod,
                                methodAttr?.Identify ?? handleMethod.Name);

                            DriverHandlers.Add(processDefine);
                        }
                    } 
                    else if (typeof(IDeviceDriver).IsAssignableFrom(driverClassType)
                              && !driverClassType.IsInterface) {

                        var processHandler = (IDeviceDriver)Activator.CreateInstance(driverClassType);
                        if (processHandler == null) {
                            continue;
                        }
                        var handlerAttr = driverClassType.GetCustomAttribute<DriverHandlerAttribute>();
                        string handlerName = driverClassType.Name;
                        if (!string.IsNullOrEmpty(handlerAttr?.Identify))
                            handlerName = handlerAttr.Identify;

                        var handleMethod = driverClassType.GetMethod("Execute",
                            new Type[] { typeof(IProcedureContext) });
                        if (handleMethod != null) {
                            var processDefine = CreateDriverHandler("Default", processHandler,
                                handleMethod, handlerName);
                            DriverHandlers.Add(processDefine);
                        }
                    }
                }

            } catch (ReflectionTypeLoadException ex) {

                var msg = "";
                foreach (Exception innerEx in ex.LoaderExceptions) {
                    msg += innerEx.Message;
                }
                Log.LogInfo($"{ex.StackTrace};{msg}");
            }

            return DriverHandlers;
        }

        public static List<string> GetAllDeriverTypes() {

            List<string> Types = new List<string>();
            var deviceDriverTypes = Assembly.GetExecutingAssembly().GetTypes()
                .Where(t => t.IsSubclassOf(typeof(DeviceDriver)));

            foreach (var type in deviceDriverTypes) {
                var beanAttribute = type.GetCustomAttribute<BeanAttribute>();
                if (beanAttribute != null && beanAttribute.Type == typeof(IDeviceDriver)) {
                    
                    // 构造格式为 "程序集名；类名" 的字符串
                    string assemblyName = type.Assembly.GetName().Name; // 获取程序集的简单名称
                    string typeName = type.Name; // 获取类型的简单名称（不包括命名空间）
                    string assemblyAndTypeName = $"{assemblyName};{typeName}";

                    // 检查列表中是否已存在该字符串，如果不存在，则添加
                    if (!Types.Contains(assemblyAndTypeName)) {
                        Types.Add(assemblyAndTypeName);
                    }
                }
            }

            return Types;
        }     
        public static List<ParamModel> GetParameterInfo(string propertyName) {
            List<ParamModel> ret = new List<ParamModel>();

            try {
                var deviceDriverTypes = Assembly.GetExecutingAssembly()
                    .GetTypes()
                    .Where(t => t.IsSubclassOf(typeof(DeviceDriver)));

                // 遍历每个类型，找到匹配名称的类
                foreach (var type in deviceDriverTypes) {
                    var beanAttributes = type.GetCustomAttributes(typeof(BeanAttribute), false);

                    foreach (BeanAttribute beanAttribute in beanAttributes) {
                        if (beanAttribute.Name == propertyName) {

                            // 找到匹配的类，获取其属性
                            var paramAttributes = type.GetCustomAttributes(typeof(ParamAttribute), false);
                            foreach (ParamAttribute paramAttribute in paramAttributes) {

                                // 输出匹配的 Param 属性标记信息
                                ret.Add(new ParamModel(paramAttribute.Identify,
                                    paramAttribute.ValueType, paramAttribute.DefaultValue));
                            }
                        }
                    }
                }
            } catch (Exception ex) {
                MessageBox.Show($"获取出错：{ex}");
            }

            return ret;
        }
        public static List<ParamModel> GetProcessParams(string propertyName) {
            List<ParamModel> ret = new List<ParamModel>();

            try {
                var deviceDriverTypes = Assembly.GetExecutingAssembly()
                    .GetTypes()
                    .Where(t => t.GetInterfaces().Contains(typeof(IProcessController)));

                foreach (var type in deviceDriverTypes) {
                    var beanAttributes = type.GetCustomAttributes<BeanAttribute>();

                    foreach (var beanAttribute in beanAttributes) {
                        MethodInfo evtGetMoMethod = type.GetMethod(propertyName);
                        if (evtGetMoMethod != null) {
                            var paramAttributes = evtGetMoMethod.GetCustomAttributes<ParamAttribute>();

                            foreach (var paramAttribute in paramAttributes) {
                                ret.Add(new ParamModel(paramAttribute.Identify,
                                    paramAttribute.ValueType, paramAttribute.DefaultValue));
                            }
                        }
                    }
                }
            } catch (Exception ex) {
                MessageBox.Show($"获取出错：{ex}");
            }

            return ret;
        }
        public static List<ParamModel> GetDriverHandles(string propertyName) {
            List<ParamModel> ret = new List<ParamModel>();

            try {
                var deviceDriverTypes = Assembly.GetExecutingAssembly()
                    .GetTypes()
                    .Where(t => t.IsSubclassOf(typeof(DeviceDriver)));

                // 遍历每个类型，找到匹配名称的类
                foreach (var type in deviceDriverTypes) {
                    var beanAttributes = type.GetCustomAttributes<BeanAttribute>();

                    foreach (var beanAttribute in beanAttributes) {
                        MethodInfo evtGetMoMethod = type.GetMethod(propertyName);
                        if (evtGetMoMethod != null) {
                            var paramAttributes = evtGetMoMethod.GetCustomAttributes<ParamAttribute>();

                            foreach (var paramAttribute in paramAttributes) {
                                ret.Add(new ParamModel(paramAttribute.Identify,
                                    paramAttribute.ValueType, paramAttribute.DefaultValue));
                            }
                        }
                    }
                }
            } catch (Exception ex) {
                MessageBox.Show($"获取出错：{ex}");
            }

            return ret;
        }
    }
}
