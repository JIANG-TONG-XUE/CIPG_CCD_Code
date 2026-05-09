using EvtApp.Common;
using EvtApp.Controller;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.Product {
    public class ProductModle: MainCore {

        private static bool _iskey;
        private static string _stepname;
        private static Image _esop;
        private static Image _logo;

        private static string _ct;
        private static string _finnum;
        private static string _plannum;
        private static string _productin;
        private static string _productout;

        public Image Logo {
            set {
                _logo = value;
                CallHandle hook = CallBack("UpdateProductInfo");
                if (hook != null) {
                    hook.call(this);
                }
            }
            get {
                return _logo;
            }
        }
        public string ProductStep {
            set {
                _stepname = value;
                CallHandle hook = CallBack("UpdateProductInfo");
                if (hook != null) {
                    hook.call(this);
                }
            }
            get {
                return _stepname;
            }
        }
        public bool IsKeyProduct {
            set {
                _iskey = value;
                CallHandle hook = CallBack("UpdateProductInfo");
                if (hook != null) {
                    hook.call(this);
                }
            }
            get {
                return _iskey;
            }
        }
        public Image Esop {
            set {
                _esop = value;
                CallHandle hook = CallBack("UpdateEsop");
                if (hook != null) {
                    hook.call(this);
                }
            }
            get {
                return _esop;
            }
        }
        public string Ct {
            set {
                if (_ct != value) {
                    _ct = value;
                    CallHandle hook = CallBack("UpdateMoProcess");
                    if (hook != null) {
                        hook.call(this);
                    }
                }
            }
            get => _ct;
        }
        public string FinNum {
            set {
                if (_finnum != value) {
                    _finnum = value;
                    CallHandle hook = CallBack("UpdateMoProcess");
                    if (hook != null) {
                        hook.call(this);
                    }
                }
            }
            get => _finnum;
        }
        public string PlanNum {
            set {
                if (_plannum != value) {
                    _plannum = value;
                    CallHandle hook = CallBack("UpdateMoProcess");
                    if (hook != null) {
                        hook.call(this);
                    }
                }
            }
            get => _plannum;
        }
        public string ProductIN {
            set {
                if (_productin != value) {
                    _productin = value;
                    CallHandle hook = CallBack("UpdateMoProcess");
                    if (hook != null) {
                        hook.call(this);
                    }
                }
            }
            get => _productin;
        }
        public string ProductOut {
            set {
                if (_productout != value) {
                    _productout = value;
                    CallHandle hook = CallBack("UpdateMoProcess");
                    if (hook != null) {
                        hook.call(this);
                    }
                }
            }
            get => _productout;
        }
    }
}
