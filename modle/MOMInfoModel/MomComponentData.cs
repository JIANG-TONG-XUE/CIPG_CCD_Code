using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.MOMInfoModel
{
    public class MomComponentData
    {
        public int currentPage { get; set; }
        public int pageRecord { get; set; }
        public int totalRecord { get; set; }
        public List<MomComponentItem> items { get; set; }
        public List<object> dynamicStatisticResult { get; set; }
        public int totalPage { get; set; }
        public bool lastPage { get; set; }
        public bool firstPage { get; set; }
        public int offset { get; set; }
    }

    public class MomComponentItem
    {
        public string createTime { get; set; }
        public int dataVersion { get; set; }
        public string editUser { get; set; }
        public string deptId { get; set; }
        public string dataAuth { get; set; }
        public string createUser { get; set; }
        public string id { get; set; }
        public List<string> proSn { get; set; } 
        public string groupCode { get; set; }
    }
}
