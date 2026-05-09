using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.AOI
{
    public class TestAOIDataModle
    {
        /// <summary>
        /// 数据类型
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// 产品SN
        /// </summary>
        public string SN { get; set; }
        /// <summary>
        /// 数据
        /// </summary>
        public string[] Datas { get; set; }

        public TestAOIDataModle(string type,string sn, string[] data) {

            this.Type = type;
            this.SN = sn;
            this.Datas = data;
        }
    }

    public class ResponseResult
    {
        /// <summary>
        /// 操作结果
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// 消息
        /// </summary>
        public string Message { get; set; }
    }
}
