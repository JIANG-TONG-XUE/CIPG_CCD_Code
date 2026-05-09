using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.Common {
    public class PsetParamModel {

        /// <summary>
        /// tight command
        ///
        /// 1 to torque; 7 to angle
        /// </summary>
        [DefaultValue(1)]
        public int Command { set; get; }

        /// <summary>
        /// max timeout count for tighting
        /// </summary>
        [DefaultValue(1000)]
        public int Timeout { set; get; }

        /// <summary>
        /// target torque value
        /// </summary>
        [DefaultValue(2f)]
        public float TorqueValue { set; get; }

        /// <summary>
        /// min limit of torque value
        /// </summary>
        [DefaultValue(0f)]
        public float TorqueMin { set; get; }

        /// <summary>
        /// max limit of torque value
        /// </summary>
        [DefaultValue(3f)]
        public float TorqueMax { set; get; }

        /// <summary>
        /// target angle value
        /// </summary>
        [DefaultValue(4f)]
        public float AngleValue { set; get; }

        /// <summary>
        /// min limit of angle value
        /// </summary>
        [DefaultValue(0f)]
        public float AngleMin { set; get; }

        /// <summary>
        /// max limit of angle value
        /// </summary>
        [DefaultValue(2f)]
        public float AngleMax { set; get; }

        /// <summary>
        /// speed of the rotate
        /// </summary>
        [DefaultValue(100f)]
        public float Speed { set; get; }

    }
}
