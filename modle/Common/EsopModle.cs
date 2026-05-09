using EvtApp.Controller;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.Common {
    public class EsopModle {

        private string esoppath = "";

        public string EsopPath { 
            
            set {
                if (value != esoppath) {

                    esoppath = value;
                    MainCore mainCore = new MainCore();
                    var hook = mainCore.CallBack("LoadEsop");
                    if (hook != null) {
                        hook.call(JsonConvert.SerializeObject(this));
                    }
                }
            }
            get => esoppath;
        }
    }
}
