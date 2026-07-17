using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.MOMInfoModel
{
   public class MomResponsecs
    {
        public string Code { get; set; }
        public string Msg { get; set; }

        // 定义为 object，需要时再解析
        public object Data { get; set; }

        public bool IsSuccess => Code == "200";
    }
}
