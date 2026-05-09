using EvtApp.Common;
using EvtApp.Controller;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.UiModle.SysConfig {
    public class ProcessModle:MainCore {

        private static string _processname = "";
        private static string _step = "";
        private static string _productcode = "";
        private static string _handle = "";
        private static string _params = "";
        private static string _productname = "";
        private static string _deletedev = "";
        private static string _desc = "";
        private static int _stepindex = 0;

        public int InsertStepsIndex {
            set {
                
                if (!string.IsNullOrEmpty(_processname)) {
                    
                    ParamValue[] pa = {
                        new ParamValue("Table", _processname),
                        new ParamValue("StepIndex", value),
                    };
                    CallBack("UpdateSteps", pa);
                }
            }
        }
        public string DeleteStpes {
            set {

                if (!string.IsNullOrEmpty(_processname)) {
                    ParamValue[] pa = {
                        new ParamValue("ProcessName", _processname),
                        new ParamValue("Steps", value),
                    };
                    CallBack("DeleteSteps", pa);
                }
            }
            get {
                return _deletedev;
            }
        }
        public string SelectProcessName {
            set {
                if (_processname != value) {
                    _processname = value;
                }
            }
            get {
                return _processname;
            }
        }
        public string SelectProductCode {
            set {
                if (!string.IsNullOrEmpty(value)) {
                    _productcode = value;
                    var ProductName = new ParamValue("ProductName", "NULL");
                    ParamValue[] pa = {
                        new ParamValue("ProductCode", _productcode),
                        ProductName
                    };
                    CallBack("LoadProductName", pa);

                    if ("NULL" != ProductName) {
                        _productname = ProductName;
                    }
                }
            }
            get {
                return _productcode;
            }
        }
        public string SelectStep {
            set {
                if (!string.IsNullOrEmpty(value) && value != _step) {
                    _step = value;
                    var Params = new ParamValue("Params", "NULL");
                    var Handle = new ParamValue("Handle", "NULL");
                    var Describe = new ParamValue("Desc", "NULL");

                    ParamValue[] pa = {
                        new ParamValue("Process", _processname),
                        new ParamValue("Steps", _step),
                        Handle,
                        Describe,
                        Params
                    };
                    CallBack("LoadParams", pa);

                    _desc = Describe;
                    _handle = Handle;
                    _params = Params;
                }
            }
            get {
                return _step;
            }
        }
        public string SelectHandles {
            set {
                _handle = value;
            }
            get {
                return _handle;
            }
        }
        public string Params {
            set {
                _params = value;
            }
            get {
                return _params;
            }
        }
        public string ProductName {
            set {
                if (!string.IsNullOrEmpty(value)) {
                    _productname = value;
                }
            }
            get {
                return _productname;
            }
        }
        public int StepIndex {
            set {
                _stepindex = value;
            }
            get {
                return _stepindex;
            }
        }
        public List<string> Process {
            get {
                try {
                    var Process = new ParamValue("Process", " ");
                    ParamValue[] pa = {
                        new ParamValue("ProductName", _productname),
                        Process
                    };
                    CallBack("LoadProcess", pa);

                    var lists = JsonConvert.DeserializeObject<List<string>>(Process);
                    return lists;

                } catch (Exception) {

                    return null;
                }
            }
        }
        public List<string> Steps {
            get {
                try {
                    var stpes = new ParamValue("Steps", " ");
                    ParamValue[] pa = {
                        new ParamValue("Process", _processname),
                        stpes
                    };
                    CallBack("LoadSteps", pa);

                    var lists = JsonConvert.DeserializeObject<List<string>>(stpes);
                    return lists;

                } catch (Exception) {

                    return null;
                }
            }
        }
        public List<string> ProductCodes {
            get {
                try {
                    var Products = new ParamValue("ProductCode", "Null");
                    ParamValue[] pa = {
                        Products
                    };
                    CallBack("LoadProductCode", pa);

                    var lists = JsonConvert.DeserializeObject<List<string>>(Products);
                    return lists;

                } catch (Exception) {

                    return null;
                }
            }
        }

        public string Desc {
            get => _desc;
            set {
                _desc = value;
            }
        }
        public bool BtSave {
            set {
                if (value) {
                    ParamValue[] pa = {
                        new ParamValue("ProductName", _productname),
                        new ParamValue("ProcessName", _processname),
                        new ParamValue("Steps", _step),
                        new ParamValue("StepIndex", _stepindex),
                        new ParamValue("Desc", _desc),
                        new ParamValue("Handle", _handle),
                        new ParamValue("Params", _params),
                    };
                    CallBack("UpdateProcessConfig", pa);
                }
            }
        }
        public bool BtDelete {
            set {
                if (value) {
                    ParamValue[] pa = {
                        new ParamValue("ProductCode", _productcode),
                    };
                    CallBack("DeleteProduct", pa);
                }
            }
        }
        public bool BtCommit {
            set {
                if (value) {

                    ParamValue[] pa = {
                        new ParamValue("ProductCode", _productcode),
                        new ParamValue("ProductName", _productname),
                    };
                    CallBack("BindProductInfo", pa);
                }
            }
        }

        public string CopyProductName { set; get; }
        public bool CopyProductProcess {
            set {

                if (value) {

                    ParamValue[] pa = {
                        new ParamValue("ProductCode", _productcode),
                        new ParamValue("ProductName", _productname),
                    };
                    CallBack("BindProductInfo", pa);
                }
            }
        }
    }
}
