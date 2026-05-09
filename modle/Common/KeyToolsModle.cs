using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.Common
{
    public class KeyToolsModle
    {
        public string KeyToolsCode { set; get; }
        public string KeyToolsDesc { set; get; }
        public int KeyToolsUseTimes { set; get; }
        public DateTime LastUseTime { set; get; }

        public int OneProductUseTimes { set; get; }
    }
}
