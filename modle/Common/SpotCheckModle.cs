using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.Common {
    public class SpotCheckModle {
        public string ProductName { set; get; }
        public string CheckName { set; get; }
        public string CheckResult { set; get; }
        public DateTime CheckTime { set; get; }

        public SpotCheckModle(string productname,string checkname,string result, DateTime time) {
            
            this.ProductName = productname;
            this.CheckName = checkname;
            this.CheckResult = result;
            this.CheckTime = time;
        }
    }
}
