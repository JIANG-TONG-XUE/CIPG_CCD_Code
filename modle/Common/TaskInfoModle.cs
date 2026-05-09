using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.Common {
    
    public class TaskInfoModle {

        public string ProductSN { set; get; }
        public int TaskId { set; get; }
        public string TaskName { set; get; }
        public string TaskParams { set; get; }
        public int TaskFin { set; get; }
        public int TaskAgain { set; get; }
        public int TaskParamsRefresh { set; get; }

        public TaskInfoModle(string sn,int id,string name,string pa,int fin,int again,int refreshparms) {

            this.ProductSN = sn;
            this.TaskId = id;
            this.TaskName = name;
            this.TaskParams = pa;
            this.TaskFin = fin;
            this.TaskAgain = again;
            this.TaskParamsRefresh = refreshparms;
        }
    }
}
