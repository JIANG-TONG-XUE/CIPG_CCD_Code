using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.MOMInfoModel
{
    /// <summary>
    /// 员工基本信息实体类
    /// </summary>
    public class EmployeeBaseInfo
    {
        /// <summary>
        /// 员工工号
        /// </summary>
        [JsonProperty("emp")]
        public string Emp { get; set; }

        /// <summary>
        /// 员工姓名
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        /// 员工英文名
        /// </summary>
        [JsonProperty("nameEng")]
        public string NameEng { get; set; }

        /// <summary>
        /// 部门名称
        /// </summary>
        [JsonProperty("deptName")]
        public string DeptName { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        [JsonProperty("phone")]
        public string Phone { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        [JsonProperty("emil")]
        public string Emil { get; set; }

        /// <summary>
        /// 照片路径
        /// </summary>
        [JsonProperty("photoPath")]
        public string PhotoPath { get; set; }
    }

    /// <summary>
    /// 员工完整信息实体类（包含基本信息+技能列表）
    /// </summary>
    public class EmployeeInfoData
    {
        /// <summary>
        /// 员工基本信息
        /// </summary>
        [JsonProperty("base")]
        public EmployeeBaseInfo Base { get; set; }

        /// <summary>
        /// 技能列表
        /// </summary>
        [JsonProperty("skill")]
        public List<string> Skill { get; set; }
    }

}
