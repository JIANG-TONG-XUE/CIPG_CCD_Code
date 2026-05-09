using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.Atfeq {
    public class TestItemModel  {

        [DefaultValue("Test1")]
        public string ItemName { set; get; }

        [DefaultValue("OK")]
        public string Result { set; get; }

        [DefaultValue("1.0")]
        public string Value { set; get; }

        [DefaultValue("Par")]
        public string Unit { set; get; }

        [DefaultValue("0.8")]
        public string LimitMin { set; get; }

        [DefaultValue("1.2")]
        public string LimitMax { set; get; }

        [DefaultValue("20221211111111")]
        public string DateTime { set; get; }
    }


    public class AtfeqParamsModle
    {
        /// <summary>
        /// 充气气压设定值
        /// </summary>
        public float PressureValue { set; get; }
        /// <summary>
        /// 充气气压上限
        /// </summary>
        public float PressureMax { set; get; }
        /// <summary>
        /// 充气气压下限
        /// </summary>
        public float PressureMin { set; get; }
        /// <summary>
        /// 充气气压单位
        /// </summary>
        public string PressureUnit { set; get; }
        /// <summary>
        /// 泄漏量上限
        /// </summary>
        public float LeakValue { set; get; }
        /// <summary>
        /// 泄漏量负值
        /// </summary>
        public float RefLeakValue { set; get; }
        /// <summary>
        /// 泄漏量单位
        /// </summary>
        public string LeakUnit { set; get; }

        /// <summary>
        /// 充气时间
        /// </summary>
        public float FillTime { set; get; }
        /// <summary>
        /// 保持时间
        /// </summary>
        public float HoldTime { set; get; }
        /// <summary>
        /// 测试时间
        /// </summary>
        public float TestTime { set; get; }
        /// <summary>
        /// 放气时间
        /// </summary>
        public float DumpTime { set; get; }
        /// <summary>
        /// 点检气密程序
        /// </summary>
        public string SoptCheckProgram { set; get; }
        /// <summary>
        /// 容积
        /// </summary>
        public float Size { set; get; }

        public AtfeqParamsModle() {

            PressureUnit = "kpa";
            LeakUnit = "pa";

            PressureValue = 12;
            PressureMax = 11;
            PressureMin = 10;

            LeakValue = 111;
            RefLeakValue = 111;

            FillTime = 3600;
            HoldTime = 3600;
            TestTime = 3600;
            DumpTime = 2;

            SoptCheckProgram = "";
        }
    }
}
