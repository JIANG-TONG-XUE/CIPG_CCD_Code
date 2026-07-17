using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.MOMInfoModel
{
    /// <summary>
    /// 测试条码信息实体类
    /// </summary>
    public class TestSnInfo
    {
        /// <summary>
        /// 产品SN
        /// </summary>
        [JsonProperty("proSn")]
        public string ProSn { get; set; }

        /// <summary>
        /// 测试时间
        /// </summary>
        [JsonProperty("testTime")]
        public string TestTime { get; set; }

        /// <summary>
        /// 测试人
        /// </summary>
        [JsonProperty("testUser")]
        public string TestUser { get; set; }

        /// <summary>
        /// 测试总结果（OK/NG）
        /// </summary>
        [JsonProperty("result")]
        public string Result { get; set; }

        /// <summary>
        /// 一次测试结果（支持复判的设备需要上传）
        /// </summary>
        [JsonProperty("firstResult")]
        public string FirstResult { get; set; }

        /// <summary>
        /// 测试总点数
        /// </summary>
        [JsonProperty("totalPointNum")]
        public string TotalPointNum { get; set; }

        /// <summary>
        /// 不良总点数
        /// </summary>
        [JsonProperty("errorPointNum")]
        public string ErrorPointNum { get; set; }

        /// <summary>
        /// 文件列表（产品SN所关联的文件图片）
        /// </summary>
        [JsonProperty("fileList")]
        public List<string> FileList { get; set; }

        /// <summary>
        /// 测试参数列表
        /// </summary>
        [JsonProperty("itemList")]
        public List<TestItem> ItemList { get; set; }

        /// <summary>
        /// 额外数据列表
        /// </summary>
        [JsonProperty("extraList")]
        public List<ExtraInfo> ExtraList { get; set; }
    }

    /// <summary>
    /// 测试参数实体类
    /// </summary>
    public class TestItem
    {
        /// <summary>
        /// 测试项目顺序号
        /// </summary>
        [JsonProperty("id")]
        public string Id { get; set; }

        /// <summary>
        /// 测试项目
        /// </summary>
        [JsonProperty("item")]
        public string Item { get; set; }

        /// <summary>
        /// 测试项目说明
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        /// 测试值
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
        /// 测试结果（OK/NG）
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
        /// 不良代码（设备暂时不传，MOM取默认）
        /// </summary>
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        /// <summary>
        /// 不良名称
        /// </summary>
        [JsonProperty("errorName")]
        public string ErrorName { get; set; }

        /// <summary>
        /// 测试时间
        /// </summary>
        [JsonProperty("itemTestTime")]
        public string ItemTestTime { get; set; }

        /// <summary>
        /// 测试人
        /// </summary>
        [JsonProperty("itemTestUser")]
        public string ItemTestUser { get; set; }

        /// <summary>
        /// 工序间差异上限值（BMW设备使用）
        /// </summary>
        [JsonProperty("groupMaxValue")]
        public string GroupMaxValue { get; set; }

        /// <summary>
        /// 工序间差异下限值（BMW设备使用）
        /// </summary>
        [JsonProperty("groupMinValue")]
        public string GroupMinValue { get; set; }

        /// <summary>
        /// 文件路径/文件对象key
        /// </summary>
        [JsonProperty("path")]
        public string Path { get; set; }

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

    /// <summary>
    /// 额外数据实体类
    /// </summary>
    public class ExtraInfo
    {
        /// <summary>
        /// 模板步骤
        /// </summary>
        [JsonProperty("step")]
        public string Step { get; set; }

        /// <summary>
        /// 模板序号
        /// </summary>
        [JsonProperty("seq")]
        public string Seq { get; set; }

        /// <summary>
        /// 数据名称
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        /// 字符串数据
        /// </summary>
        [JsonProperty("strData")]
        public string StrData { get; set; }
    }
}
