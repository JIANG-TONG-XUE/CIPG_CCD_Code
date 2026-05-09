using EvtApp.modle.IOModle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.RunAttitude {

    public class AttitudeCheckModle: IoManager {
        private static int _lastcmd = -1;
        private static int _nowcmd = -1;
        private static bool _robotfin = false;
        private static int _screwstat = 0;//0:无；1：运行中
        private static Dictionary<string, bool> _monitorIo;
        private static Dictionary<int, string> _nextcmd;

        private bool CheckCmd() {
            bool ret = true;
            if (_nextcmd!= null) {
                bool isSuccess = _nextcmd.TryGetValue(_lastcmd, out string value);
                if (isSuccess) {
                    var cmds = value.Split(',');
                    if (cmds.Length > 0) {
                        ret = cmds.Contains(_nowcmd.ToString()) ? true : false;
                    }
                }
            }

            return ret;
        }
        private bool ChecckIo() {
            return true;
        }

        public int RunCmd {
            set {
                _nowcmd = value;
            }
            get {
                return _nowcmd;
            }
        } 
        public bool MoveFin {
            set {
                if (value) {
                    _robotfin = value;
                    _lastcmd = _nowcmd;
                }
            }
            get {
                return _robotfin;
            }
        }
        public bool CanRun {
            get {
                bool ret = false;
                if (_screwstat == 0 //非锁附中
                    && _robotfin //机械臂运动结束
                    && CheckCmd() //判断当前程序是否符合配置的安全程序集合
                    && ChecckIo() // 判断关心IO是否点位异常
                    ) {
                    ret = true;
                }

                return ret;
            }
        }
        public Dictionary<string, bool> MonitorIo {
            set {
                _monitorIo = value;
            }
        }
        public Dictionary<int, string> Nextcmd {
            set {
                _nextcmd = value;
            }
            get {
                return _nextcmd;
            }
        }
    }
}
