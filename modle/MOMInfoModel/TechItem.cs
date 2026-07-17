using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.MOMInfoModel
{
    /// <summary>
    /// 工艺参数实体类
    /// </summary>
    public class TechItem
    {
        /// <summary>
        /// 参数名
        /// </summary>
        [JsonProperty("item")]
        public string Item { get; set; }

        /// <summary>
        /// 参数说明
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        /// 参数值
        /// </summary>
        [JsonProperty("value")]
        public string Value { get; set; }

        /// <summary>
        /// 上限值
        /// </summary>
        [JsonProperty("maxValue")]
        public string MaxValue { get; set; }

        /// <summary>
        /// 下限值
        /// </summary>
        [JsonProperty("minValue")]
        public string MinValue { get; set; }

        /// <summary>
        /// 参数结果（OK/NG）
        /// </summary>
        [JsonProperty("result")]
        public string Result { get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        [JsonProperty("unit")]
        public string Unit { get; set; }

        /// <summary>
        /// 点位
        /// </summary>
        [JsonProperty("point")]
        public string Point { get; set; }

        /// <summary>
        /// 扩展字段1
        /// </summary>
        [JsonProperty("attr1")]
        public string Attr1 { get; set; }

        /// <summary>
        /// 扩展字段2
        /// </summary>
        [JsonProperty("attr2")]
        public string Attr2 { get; set; }

        /// <summary>
        /// 扩展字段3
        /// </summary>
        [JsonProperty("attr3")]
        public string Attr3 { get; set; }

        /// <summary>
        /// 扩展字段4
        /// </summary>
        [JsonProperty("attr4")]
        public string Attr4 { get; set; }

        /// <summary>
        /// 扩展字段5
        /// </summary>
        [JsonProperty("attr5")]
        public string Attr5 { get; set; }
    }
}
