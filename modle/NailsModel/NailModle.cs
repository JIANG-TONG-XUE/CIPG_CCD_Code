using EvtApp.modle.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.NailsModel {
    public class NailModle {
        private static int _sendstat = 0;//-1：出钉异常；1：吹钉；2：吹钉完成
        private static string _waitsignal;//等待信号
        private static bool _alarm;//报警状态
        private static bool _nailisok = false;

        public bool Stat => (_sendstat == 2);


        /// <summary>
        /// -1：出钉异常；1：吹钉；2：吹钉完成
        /// </summary>
        public int SendStat {
            set {
                _sendstat = value;
                _alarm = false;
            }
            get {
                return _sendstat;
            }
        }
        public string Signal {
            set {
                _waitsignal = value;
            }
            get {
                return _waitsignal;
            }
        }
        public bool NailIsOk {
            set {
                _nailisok = value;
            }
            get {
                return _nailisok;
            }
        }
        public bool NailAlarm {
            set {
                _alarm = value;
                if (value) {
                    StationInfoModle modle = new StationInfoModle();
                    modle.AlarmCode = "36136210003";
                    modle.IsAlarm = true;
                }
            }
            get {
                return _alarm;
            }
        }
    }
}
