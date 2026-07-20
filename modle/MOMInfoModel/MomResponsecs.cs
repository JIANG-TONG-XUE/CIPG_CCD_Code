using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.MOMInfoModel
{
   public class MomResponsecs<T>
    {
        public string Code { get; set; }
        public string Msg { get; set; }

        public T Data { get; set; }

        public bool IsSuccess => Code == "200";
    }
}
