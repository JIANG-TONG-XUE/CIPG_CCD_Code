using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace EvtApp.Controller
{
    public interface IDriverHandlerResult
    {

        bool Success { get; }

        string Message { get; }
        object Obj { get; }
    }

    public class DriverHandlerResult : IDriverHandlerResult
    {

        public bool Success { get; }
        public object Obj { get; }
        public string Message { get; }

        public DriverHandlerResult(bool result, string message = "", object obj = null)
        {
            this.Success = result;
            this.Message = message;
            this.Obj = obj;
        }

        public static implicit operator bool(DriverHandlerResult result)
        {
            return result.Success;
        }
    }

    public class DriverHandler
    {
        
        public string DriverName { set; get; }

        public string HandlerName { set; get; }

        public string Namespace => $"{DriverName}.{HandlerName}";

        public IDeviceDriver Driver { set; get; }

        public MethodInfo Handler { set; get; }


        public DriverHandler(string driverName, IDeviceDriver driver, 
            string handlerName, MethodInfo handler)
        {
            this.DriverName = driverName;
            this.Driver = driver;
            this.HandlerName = handlerName;
            this.Handler = handler;
        }

        public IDriverHandlerResult Execute(params ParamValue[] @params)
        {
            try
            {
                return (IDriverHandlerResult)Handler.Invoke(Driver, @params);
            }
            catch (Exception except)
            {
                return new DriverHandlerResult(false, except.Message);
            }
        }
    }
}