using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.Common {
    
    public class FeederStatModle {

        bool _cutstat = false;
        public int FeederId { set; get; }
        public int FeederCount { set; get; }
        public bool Cutting { set; get;}
        public object ReadyStat { set; get; }
        public int CuttingFailTimes { set; get; }
        public DateTime CutFinTime { set; get; }
        public int UseCount { set; get; }
        public string TrayId { set; get; }

        public FeederStatModle(int id,int count,object obj) {

            this.Cutting = false;
            this.FeederId = id;
            this.FeederCount = count;
            this.ReadyStat = obj;
            this.CuttingFailTimes = 0;
            this.UseCount = count;
            this.CutFinTime = DateTime.Now;
            this.TrayId = "";
        }
    }
}
