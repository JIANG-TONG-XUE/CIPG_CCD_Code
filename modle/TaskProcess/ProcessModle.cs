using EvtApp.Controller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.TaskProcess {
    
    public class ProcessModle:MainCore {

        private int _nowstep = 0;
        private bool firstload = true;
        public static List<ProcessModle> Processes = new List<ProcessModle>();
        public string ProcessName { set; get; }
        public List<string> Steps { set; get; }
        
        public int CurrentStep {
            set {

                if (value == 0 && firstload) {
                    _nowstep = value;

                    var hook = CallBack("UpdateDgvProcess");
                    if (hook != null) {
                        hook.call(this);
                    }
                    firstload = false;
                }
                
                if (value != _nowstep) {

                    if (value >= Steps.Count) {
                        
                        _nowstep = 0;
                    } else {
                        _nowstep = value;
                        var hook = CallBack("UpdateDgvProcess");
                        if (hook != null) {
                            hook.call(this);
                        }
                    }
                }
            } 
            get => _nowstep;
        }

        public ProcessModle(string name, List<string> steps) {

            this.ProcessName = name;
            this.Steps = steps;
            Processes.Add(this);
        }
    }
}
