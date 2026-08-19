using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.MOMInfoModel
{
    /// <summary>
    /// 产品出站绑定响应数据
    /// </summary>
    public class ProOutBindData
    {
        [JsonProperty("snList")]
        public List<ProOutBindItem> SnList { get; set; }
    }
    public class ProOutBindItem
    {
        /// <summary>
        /// 产品SN
        /// </summary>
        [JsonProperty("proSn")]
        public string ProSn { get; set; }

        /// <summary>
        /// 出厂条码
        /// </summary>
        [JsonProperty("outSn")]
        public string OutSn { get; set; }

        /// <summary>
        /// 绑定时间
        /// </summary>
        [JsonProperty("bingTime")]
        public string BingTime { get; set; }

        /// <summary>
        /// 序号
        /// </summary>
        [JsonProperty("sn")]
        public string Sn { get; set; }
    }
}
