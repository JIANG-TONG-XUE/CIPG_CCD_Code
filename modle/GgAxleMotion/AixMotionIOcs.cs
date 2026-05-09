using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.GgAxleMotion
{
    /// <summary>
    /// 运动控制卡MotionIO
    /// </summary>
    public class AixMotionIO
    {
        /// <summary>
        /// 伺服报警
        /// </summary>
        public bool ALM { set; get; }
        /// <summary>
        /// 正极限
        /// </summary>
        public bool PEL { set; get; }
        /// <summary>
        /// 负极限
        /// </summary>
        public bool MEL { set; get; }
        /// <summary>
        /// 原点
        /// </summary>
        public bool ORG { set; get; }
        /// <summary>
        /// 急停
        /// </summary>
        public bool EMG { set; get; }
        /// <summary>
        /// EZ信号
        /// </summary>
        public bool EZ { set; get; }
        /// <summary>
        /// 到位信号
        /// </summary>
        public bool INP { set; get; }
        /// <summary>
        /// 伺服使能信号
        /// </summary>
        public bool SVON { set; get; }
        /// <summary>
        /// 保留1
        /// </summary>
        public bool Received1 { set; get; }
        /// <summary>
        /// 保留2
        /// </summary>
        public bool Received2 { set; get; }
        /// <summary>
        /// 环限位
        /// </summary>
        public bool SCL { set; get; }
        /// <summary>
        /// 软正限位
        /// </summary>
        public bool SPEL { set; get; }
        /// <summary>
        /// 软负限位
        /// </summary>
        public bool SMEL { set; get; }
        /// <summary>
        /// 保留3
        /// </summary>
        public bool Received3 { set; get; }
    }
}
