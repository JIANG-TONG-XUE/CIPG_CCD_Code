using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.PumpingModel
{
    /// <summary>
    /// 测试黑名单信息
    /// </summary>
    public class ModTestBlacklistInfo
    {
        /// <summary>
        /// GUID
        /// </summary>
        [JsonProperty("guid")]
        public string Guid { get; set; }

        /// <summary>
        /// 产品SN
        /// </summary>
        [JsonProperty("sn")]
        public string SN { get; set; }

        /// <summary>
        /// 测试工序
        /// </summary>
        [JsonProperty("process")]
        public string Process { get; set; }

        /// <summary>
        /// 禁止测试
        /// </summary>
        [JsonProperty("disableTest")]
        public bool DisableTest { get; set; }

        /// <summary>
        /// 禁止过站
        /// </summary>
        [JsonProperty("disableMes")]
        public bool DisableMes { get; set; }

        /// <summary>
        /// 生效时间
        /// </summary>
        [JsonProperty("effectTime")]
        public DateTime EffectTime { get; set; }

        /// <summary>
        /// 失效时间
        /// </summary>
        [JsonProperty("expiresTime")]
        public DateTime ExpiresTime { get; set; }

        /// <summary>
        /// 是否禁用规则(删除)
        /// </summary>
        [JsonProperty("isEnable")]
        public bool IsEnable { get; set; }

        /// <summary>
        /// 操作员
        /// </summary>
        [JsonProperty("operator")]
        public string Operator { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [JsonProperty("operateTime")]
        public DateTime OperateTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [JsonProperty("note")]
        public string Note { get; set; }
    }

    /// <summary>
    /// API响应结果
    /// </summary>
    public class ModResponseResult
    {
        [JsonProperty("data")]
        public ModTestBlacklistInfo Data { get; set; }

        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
