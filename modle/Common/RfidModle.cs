using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.Common {
    /// <summary>
    /// RFID Modle
    /// </summary>
    public class RfidModle {

        private static string _board = "00001";
        private static string _sn = "V2.7-EVT-10.80.10.000001287202311260163";
        private static int _workcounts = 0;
        private static string _workmodle = "00";
        private static string _stationenable = "1111111111111111111111111111111111111111";       
        private static string _faultcode = "00000";
        private static string _productmodel {
            get {
                if (_sn.Length > 18) {
                    return _sn.Substring(9, 18);
                } else {
                    return "Unknow Product";
                }
            }
        }
        private static string _checktype = "0";

        private static string _boardinfo {
            set {

                try {
                    
                    var str = value.Split(';');

                    _board = str[0];
                    _sn = str[1];
                    _workcounts = int.Parse(str[2]);
                    _workmodle = str[3];
                    _stationenable = str[4];
                    _faultcode = str[5];
                    _checktype = str[7];
                } 
                catch (Exception) {

                }
            }
            
            get {    

                return $"{_board};{_sn};{_workcounts};{_workmodle};{_stationenable};{_faultcode};{_productmodel};{_checktype};";
            }
        }
        public string BoardID { 
            set {
                _board = value;
            }
            get {
                return _board;
            }
        }
        public string SN {
            set {
                _sn = value;
            }

            get {
                return _sn;
            }
        }
        public string WorkCount { 
            set {
                _workcounts = int.Parse(value);
            }
            get {
                return _workcounts.ToString();
            }
        }
        public string WorkModel {
            set {
                _workmodle = value;
            }
            get {
                return _workmodle;
            }
        }
        public string StationEnable {
            set {
                _stationenable = value;
            }
            get {
                return _stationenable;
            }
        }
        public string FaultCode {
            set {
                _faultcode = value;
            }
            get {
                return _faultcode;
            }
        }
        public string ProductModel { 
            get {
                return _productmodel;
            }
        }
        public string CheckType { 
            set {
                _checktype = value;
            }
            get {
                return _checktype;
            }
        }        
        public string BoardInfo {
            set {

                _boardinfo = value;
            }
            get {
                return _boardinfo;
            } 
        }
    }
}
