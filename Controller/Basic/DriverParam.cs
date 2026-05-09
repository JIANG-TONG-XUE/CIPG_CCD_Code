using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller
{
    /// <summary>
    /// mark on process handler method to define which driver and resource used
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
    public class DeviceDriverAttribute : Attribute
    {

        /// <summary>
        /// classification of the driver
        /// </summary>
        public DriverType Type { private set; get; }

        public DeviceDriverAttribute(DriverType classify)
        {
            this.Type = classify;
        }
    }

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
    public class StationTypeAttribute : Attribute {

        /// <summary>
        /// classification of the driver
        /// </summary>
        public StationType Type { private set; get; }

        public StationTypeAttribute(StationType classify) {
            this.Type = classify;
        }
    }

    /// <summary>
    /// mark on driver handler
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
    public class DriverHandlerAttribute : Attribute
    {

        public string Identify { set; get; }

        public string Description { set; get; }

        public DriverHandlerAttribute(string identify, string description = "")
        {
            this.Identify = identify;
            this.Description = description;
        }

    }
}
