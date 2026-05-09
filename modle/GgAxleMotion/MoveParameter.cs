using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.GgAxleMotion
{
    /// <summary>
    /// 运动控制卡轴移动参数
    /// </summary>
    public class MoveParameter
    {
        /// <summary>
        /// 起始速度
        /// </summary>
        public int MoveVS { set; get; }
        /// <summary>
        /// 最大速度
        /// </summary>
        public int MoveVM { set; get; }
        /// <summary>
        /// 加速度
        /// </summary>
        public int MoveAcc { set; get; }
        /// <summary>
        /// 减速度
        /// </summary>
        public int MoveDec { set; get; }
    }
}
