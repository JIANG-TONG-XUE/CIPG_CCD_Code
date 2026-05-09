using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle {
    public class RobotOffsetModle {

        private DateTime _fresh;
        private static double _xoffset = 0;
        private static double _yoffset = 0;
        private static double _aoffset = 0;

        public bool Trust => ((DateTime.Now - _fresh).TotalMilliseconds < 10000);
        public double XOffset {
            set {

                _xoffset = Math.Round(value, 3);
                _fresh = DateTime.Now;
            }
            get => _xoffset;
        }
        public double YOffset {
            set {
                _yoffset = Math.Round(value, 3);
                _fresh = DateTime.Now;
            }
            get => _yoffset;
        }
        public double AOffset {
            set {
                _aoffset = Math.Round(value, 3);
                _fresh = DateTime.Now;
            }
            get => _aoffset;
        }

    }
}
