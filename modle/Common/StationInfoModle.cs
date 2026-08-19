using EvtApp.Common.Config;
using EvtApp.Controller;
using EvtApp.Controller.Drivers;
using EvtApp.UiModle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.Common {
    public class StationInfoModle {

        EvtDriver evtDriver = new EvtDriver();
        BasicModle config = new BasicModle();

        private static string _ip = "";
        private static int _finproducts = 0; 
        private static int _orderscounts = 0; 
        private static int _workstat = 0;
        private static int _taskid = 0;
        private static bool _alarm = false;
        private static string _worker = "20240712001";
        private static string _alarmcode = "";
        private static string _productname = "";

        //静态默认变量
        private static string _dfsn = "";
        private static string _dfosn = "";
        private static string _dfmo = "";
        private static string _dfcode = "";

        //流程非静态变量
        private string _sn = "";
        private string _osn = "";
        private string _mo = "Unknow";
        private string _code = "";

        private static string _unlocker = "20240712001";
        private int _getMateriangtype = 0;
        private int _getMateriangindex = 0;

        private static bool FirstInit = false;
        private static DateTime _starttime;
        private static bool _torquespotcheck = false;
        private static bool _cuttingmaterialsfin = true;
        private static bool _cuttingmaterials = false;
        private static bool _mescheck = false;
        private static int _Materiangindex = 0;
        private static int _FeedCutindex = 1;
        private static int _MeasurePoint = 1;
        private static string _waitwritesn = "";
        private static bool _productExit = false;
        private static string _fixturetoolsSn = "";
        private static bool _taskstop = false;
        private static bool _doorlock = false;
        private static int _unlockdoor = 0;
        private static bool _cuttingban = false;
        private static bool _robotmoveban = false;
        private static bool _needspotcheck = false;
        private static bool _backupconfig = false;
        private static bool _sn2outsn = false;

        public static Dictionary<string, string> IPS = new Dictionary<string, string>();

        public StationInfoModle() {

            if (!FirstInit) {

                _starttime = DateTime.Now;
                FirstInit = true;
            }
        }

        public bool ChangeToOutSN {

            set { 
            _sn2outsn = value;
            }
            get => _sn2outsn;
        }
        public bool NeedSoptCheck {

            set
            {
                _needspotcheck = value;
            }
            get => _needspotcheck;
        }
        public bool BackUpConfig {

            set {

                _backupconfig = value;
            }
            get => _backupconfig;
        }
        public bool TaskStop {
            set
            {
                _taskstop = value;
            }
            get => _doorlock;
        }
        public bool DoorUnlock {
            set
            {
                _doorlock = value;
            }
            get => _doorlock;
        }
        public int AskUnlockDoor {
            set
            {
                _unlockdoor = value;
            }
            get => _unlockdoor;
        }
        public bool TorqueSpotCheck {
            set {
                _torquespotcheck = value;
            }
            get => _torquespotcheck;
        }
        public string ProductName {
            set {
                _productname = value;
            }
            get => _productname;
        }
        public string Station { 
            get {
                return config.Station;
            }
        }
        public bool MesCheckIn {
            get=> bool.Parse(config.CheckIN);
        }
        public bool MesCheckOut {
            get => bool.Parse(config.CheckOUT);
        }
        public bool UseNewMes
        {
            get => bool.Parse(config.UseNewMes);
        }

        public bool UseDefaultStation {

            get {

                if (!string.IsNullOrEmpty(config.UseDefaultStation))
                    return  Boolean.Parse(config.UseDefaultStation);

                return false;
            }
        }
        public bool SpotCheck {
            set {
                _mescheck = value;
            }
            get => _mescheck;
        }
        public string IP {
            set {
                _ip = value;
            }
            get {
                return _ip;
            }
        }
        public string LastStation {
            get {
                return config.LastStion;
            }
        }
        public string NextStation { 
            get {
                return config.NextStation;
            } 
        }
        public string UnlockUser {
            get => _unlocker;
            set {
                
                if (value != _unlocker) {
                    _unlocker = value;
                }
            }
        }
        public string Worker {
            set {
                _worker = value;
            }
            get => _worker;
        }
        public int WorkStat {
            set {
                _workstat = value;
            }
            get {
                return _workstat;
            }
        }
        public int TaskId {
            set {
                _taskid = value;
            }
            get {
                return _taskid;
            }
        }
        public int WorkIngTimes { set; get; }
        public int FinishProducts {
            set {
                _finproducts = value;
            }
            get {
                return _finproducts;
            }
        }
        public int OrdersNum {
            set {
                _orderscounts = value;
            }
            get {
                return _orderscounts;
            }
        }
        public int ScrewNum { set; get; } = 1;
        public float ScrewHigh { set; get; }
        public string ProductSn {
            set {

                if (_sn != value) {
                    
                    _sn = value;
                    _dfsn = value;
                }
            }
            get {

                return string.IsNullOrEmpty(_sn)?_dfsn:_sn;
            }
        }
        public string OutSideProductSn {
            set {
                
                if (_osn != value) {
                    
                    _osn = value;
                    _dfsn = value;
                }
            }
            get {

                return string.IsNullOrEmpty(_osn) ? _dfosn : _osn;
            }
        }
        public string Mo {
            set {

                if(_mo != value)
                {

                    _mo = value;
                    _dfmo = value;
                }
            }
            get {

                return string.IsNullOrEmpty(_mo) ? _dfmo : _mo;
            }
        }
        public string ProductCode {
            get {

                if (string.IsNullOrEmpty(_code) && _sn.Length > 30) {
                    _code = _sn.Substring(11, 16);
                    _dfcode = _code;
                }
                
                if (_code.Length >= 18) {

                    _code = _code.Substring(9, 9);
                }

                return string.IsNullOrEmpty(_code) ? _dfcode : _code;
            }
            set {

                if (_code != value)
                {

                    _code = value;
                    _dfcode = value;
                }
            }
        }
        public bool IsAlarm { 
            set {
                _alarm = value;
            }
            get => _alarm;
        }
        public string AlarmCode {
            set {
                _alarmcode = value;
            }
            get => _alarmcode;
        }
        public bool CuttingMaterials {
            set {
                
                if (value && _cuttingmaterialsfin || !value) {
                                        
                    _cuttingmaterials = value;

                    if (value) {
                        _cuttingmaterialsfin = false;
                    }

                    
                }
               
            }
            get => _cuttingmaterials;
        }
        public bool CuttingMaterialsFin {
            set {
                _cuttingmaterialsfin = value;
            }
            get => _cuttingmaterialsfin;
        }
        public int GetMateriaNGType {
            set {
                _getMateriangtype = value;
            }
            get => _getMateriangtype;
        }
        public int GetMateriaNgIndex {
            set {
                _getMateriangindex = value;
            }
            get => _getMateriangindex;
        }
        public int MatriaIndex {

            get => _Materiangindex;
            set {
                _Materiangindex = value;
            }
        }
        public int FeedCutIndex {

            get => _FeedCutindex;
            set {
                _FeedCutindex = value;
            }
        }
        public int MeasurePoint {

            get => _MeasurePoint;
            set {
                _MeasurePoint = value;
            }
        }
        public DateTime StartWork {
            set {
                _starttime = value;
            }
            get => _starttime;
        }
        public string WaitWriteSN {
            set {

                _waitwritesn = value;
            }
            get => _waitwritesn;
        }
        public bool ProductExit {

            set {
                _productExit = value;
            }
            get => _productExit;
        }
        public string FixtureToolsSn {
            set {
                _fixturetoolsSn = value;
            }
            get => _fixturetoolsSn;
        }
        public bool BanCutting {

            set {

                _cuttingban = false;
            }
            get => _cuttingban;
        }
        public bool BanRobotMove
        {

            set
            {

                _robotmoveban = false;
            }
            get => _robotmoveban;
        }


    }
}
