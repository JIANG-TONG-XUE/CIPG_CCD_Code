using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.MOMInfoModel
{
    /// <summary>
    /// 工装治具条码信息实体类
    /// </summary>
    public class FixSnInfo
    {
        /// <summary>
        /// 顺序号
        /// </summary>
        [JsonProperty("seq")]
        public string Seq { get; set; }

        /// <summary>
        /// 产品SN
        /// </summary>
        [JsonProperty("proSn")]
        public string ProSn { get; set; }
    }

}
