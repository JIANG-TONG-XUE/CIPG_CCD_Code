using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.Common {

    public class ProductInfoModle {

        public int FinishCount { set; get; } = 0;
        public string MoFinStat { set; get; } = "Unknow";

        public double WorkTime { set; get; } = 0;
        public double CtTime { set; get; } = 0;
    }
    public class ProductFinInfos {
        public string SN { set; get; }
        public string ProductCode { set; get; }
        public string StartTime { set; get; }
        public string EndTime { set; get; }

        public double WorkTimes { set; get; }

        public ProductFinInfos(string sn,string code,string start,string end, double time) {

            this.SN = sn;
            this.ProductCode = code;
            this.StartTime = start;
            this.EndTime = end;
            this.WorkTimes = time;
        }
    }
    public class StationStatModle {

        private DateTime _startWork;
        private DateTime _finishWork;
        private string _productsn;
        private bool _finstat = false;
        private bool _send = false;

        public string ProductSn {
            set {

                if (value!=_productsn) {

                    _startWork = DateTime.Now;
                    _productsn = value;
                    _send = false;
                }
            }
            get => _productsn;
        }
        public double WorkTime {

            get{
                return (DateTime.Now - _startWork).TotalSeconds;            
            } 
        }
        public bool WorkFinsh { 
            set {
                _finishWork = DateTime.Now;
                _finstat = true;
            }
            get => _finstat;
        }

        public bool IsSend {
            set {
                _send = value;
            }
            get => _send;
        }
    }
}
