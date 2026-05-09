using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller
{
    /// <summary>
    /// mark the class is process controller
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    public class ProcessControllerAttribute : Attribute
    {

        public string Name { set; get; }

        public string Description { set; get; }

        public ProcessControllerAttribute() { }

        public ProcessControllerAttribute(string name, string desc = "")
        {
            this.Name = name;
            this.Description = desc;
        }
    }
}
