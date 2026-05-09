using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.Common
{
    public class PumpingAirModle
    {
        private static string _pressureMax = "";
        private static string _pressureMin = "";
        private static string _keepTime = "";
        private static string _crrentPressure = "";

        public string PressureMax { 
            set {
                _pressureMax = value;
            }
            get => _pressureMax;
        }
        public string PressureMin
        {
            set
            {
                _pressureMin = value;
            }
            get => _pressureMin;
        }
        public string KeepTime {
            set
            {
                _keepTime = value;
            }
            get => _keepTime;
        }
        public string CurrentPressure {
            set
            {
                _crrentPressure = value;
            }
            get => _crrentPressure;
        }
    }
}
