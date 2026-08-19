using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.MOMInfoModel
{
    /// <summary>
    /// 登录响应实体类
    /// </summary>
    public class LoginItem
    {
        /// <summary>
        /// 访问令牌
        /// </summary>
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        /// <summary>
        /// 令牌类型
        /// </summary>
        [JsonProperty("token_type")]
        public string TokenType { get; set; }

        /// <summary>
        /// 刷新令牌
        /// </summary>
        [JsonProperty("refresh_token")]
        public string RefreshToken { get; set; }

        /// <summary>
        /// 过期时间（秒）
        /// </summary>
        [JsonProperty("expires_in")]
        public int ExpiresIn { get; set; }

        /// <summary>
        /// 授权范围
        /// </summary>
        [JsonProperty("scope")]
        public string Scope { get; set; }

        /// <summary>
        /// 授权类型
        /// </summary>
        [JsonProperty("grant_type")]
        public string GrantType { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        [JsonProperty("user_id")]
        public string UserId { get; set; }

        /// <summary>
        /// 数据权限
        /// </summary>
        [JsonProperty("data_auth")]
        public string DataAuth { get; set; }

        /// <summary>
        /// 区域设置
        /// </summary>
        [JsonProperty("locale")]
        public string Locale { get; set; }

        /// <summary>
        /// 登录类型
        /// </summary>
        [JsonProperty("login_type")]
        public string LoginType { get; set; }

        /// <summary>
        /// 部门ID
        /// </summary>
        [JsonProperty("dept_id")]
        public string DeptId { get; set; }

        /// <summary>
        /// 登录名
        /// </summary>
        [JsonProperty("login_name")]
        public string LoginName { get; set; }

        /// <summary>
        /// 人员姓名
        /// </summary>
        [JsonProperty("person_name")]
        public string PersonName { get; set; }
    }
}
