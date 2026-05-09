using EvtApp.Common;
using EvtApp.Controller;
using EvtApp.Controller.Drivers;
using EvtApp.Tools;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.ScrewData {

    public struct ScrewDatasModle {

        public int Pest { set; get; }

        public double TorqueMax { set; get; }
        public double TorqueMin { set; get; }
        public double Torque { set; get; }

        public double AngleMax { set; get; }
        public double AngleMin { set; get; }
        public double Angle { set; get; }

        public double HighMax { set; get; }
        public double HighMin { set; get; }
        public double High { set; get; }

        public string Result { set; get; }
    }
    public class ScrewsInfoModle {

        private string _imagepath;

        public int Num { set; get; }
        public string ScrewGiudeImagePath {
            set {

                if (!string.IsNullOrEmpty(value)) {                  
                    _imagepath = value;
                }
            }
            get => _imagepath;
        }
        public int GuideX { set; get; }
        public int GuideY { set; get; }
        public Color SelectColor { set; get; }
        public bool Refresh {
            set {

                var mainCore = new MainCore();
                var hook = mainCore.CallBack("LoadScrewGuideImage");
                if (hook != null) {
                    hook.call(JsonConvert.SerializeObject(this));
                }
            }
        }
        public ScrewDatasModle screwDatas = new ScrewDatasModle();
    }

    public class At12ScrewDataModle{

        public string Time { set; get; }
        public string Num { set; get; }
        public string Result { set; get; }
        public string High { set; get; }
        public string PestStr { get; set; }
        public string Torque { get; set; }
        public string Angle { get; set; }
        public string TorqueMax { get; set; }
        public string TorqueMin { get; set; }
        public string TargetTorque { get; set; }
        public string AngleMax { get; set; }
        public string AngleMin { get; set; }
        public string AngleTarget { get; set; }
        public string RunDownAngle { get; set; }
        public string RunDownAngleMin { get; set; }
        public string RunDownAngleMax { get; set; }
        public string RunDownTorque { get; set; }
        public string RunDownTorqueMin { get; set; }
        public string RunDownTorqueMax { get; set; }

        public string ScrewIp { set; get; }
        public string SN { set; get; }
        public int LineNum { set; get; }
        public string Url { set; get; }
        public string CurveUrl { set; get; }
        public string Station { set; get; }

        public string Mo { set; get; }

        public bool CurveUploadStat { set; get; }
        public bool DataUploadStat { set; get; }

    }
}
