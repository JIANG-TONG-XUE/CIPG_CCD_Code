using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.Vision {

    public class SenseModle {
        public string SN { set; get; }
        public string Station { set; get; }
        public int Step { set; get; }
        public string SavePath { set; get; }

        public SenseModle(string sn, string station, int step, string savepath = @"E:\\Temp") {

            this.SN = sn;
            this.Station = station;
            this.Step = step;
            this.SavePath = savepath;
        }
    }
    public class HalconImageModle { 
        public string Name { set; get; }
        public string Bytes { set; get; }
    }
    public class HalconRequest{

        public int Code { set; get; }
        public string SN { set; get; }
        public int Step { set; get; }
        public string Station { set; get; }
        public List<HalconImageModle> Images { set; get; }

        public HalconRequest(string station, string sn) {
            this.Station = station;
            this.SN = sn;
            this.Code = 1;
        }

        public HalconRequest(string station,string sn,int step) {
            this.Station = station;
            this.SN = sn;
            this.Step = step;
            this.Code = 2;
        }
    }
}
