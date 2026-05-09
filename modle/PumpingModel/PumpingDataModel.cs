using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.PumpingModel
{
    public class PumpingDataModel
    {
        public string PressureMax { set; get; }
        public string PressureMin { set; get; }
        public string KeepPressureMax { set; get; }
        public string KeepPressureMin { set; get; }
        public string KeepTime { set; get; }
        public string PressureAdvance { set; get; }

        public PumpingDataModel() {

            PressureMax = "-85";
            PressureMin = "-95";
            KeepPressureMax = "-87";
            KeepPressureMin = "-93";
            KeepTime = "60";
            PressureAdvance = "1";
        }
    }
}
