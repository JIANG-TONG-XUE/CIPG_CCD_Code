using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.ScrewData {
    public class OpReturnData {

        public string Tools { get; set; }
        public string Torque { get; set; }
        public string Angle { get; set; }
        public string Result { get; set; }
        public string TorqueMax { get; set; }
        public string TorqueMin { get; set; }
        public string TargetTorque { get; set; }
        public string AngleMax { get; set; }
        public string AngleMin { get; set; }
        public string AngleTarget { get; set; }
        public string RunDownAngle { get; set; }
        public string RunDownAngleMin { get; set; }
        public string RunDownAngleMax { get; set; }
        public string PestStr { get; set; }

        public string Num { get; set; }

        public string Station { get; set; }
        public string Mo{ get; set; }
        public string Worker { set; get; } = "202102006";
        public string ProductSn { get; set; }
        public string High { get; set; } = "0";

        public string Time;

        public OpReturnData() {

            Time = DateTime.Now.ToString();
        }
    }
}
