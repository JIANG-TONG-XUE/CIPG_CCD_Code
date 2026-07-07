using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.Vision {
    
    public class ImagesModle {

        public string Path { set; get; }
        public string ProductSn { set; get; }
        public string Code { set; get; }
        public string Station { set; get; }
        public string Time { set; get; }
        public int Type { set; get; }
        
    }

    public class ImagesModleOutFacSn
    {

        public string Path { set; get; }
        public string ProductSn { set; get; }
        public string OutFacSn { set; get; }
        public string Code { set; get; }
        public string Station { set; get; }
        public string Time { set; get; }
        public int Type { set; get; }

    }
}
