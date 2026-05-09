using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.modle.IOModle
{
    public class BaseAlIn:IoManager
    {

        #region 通用公共输入

        /// <summary>
        /// 启动按钮
        /// </summary>
        [Description("启动按钮")]
        public bool STASRT
        {

            get => GetInputStat(nameof(STASRT));
        }
        /// <summary>
        /// 停止按钮
        /// </summary>
        [Description("停止按钮")]
        public bool STOP
        {

            get => GetInputStat(nameof(STOP));
        }
        /// <summary>
        /// 复位按钮
        /// </summary>
        [Description("复位按钮")]
        public bool RESET
        {

            get => GetInputStat(nameof(RESET));
        }
        /// <summary>
        /// 急停
        /// </summary>
        [Description("急停")]
        public bool EMG
        {

            get => GetInputStat(nameof(EMG));
        }
        /// <summary>
        /// AUTOSTATE
        /// </summary>
        [Description("自动状态")]
        public bool AUTOSTATE
        {

            get => GetInputStat(nameof(AUTOSTATE));
        }

        /// <summary>
        /// 手动状态
        /// </summary>
        [Description("手动状态")]
        public bool NOAUTOSTATE
        {

            get => GetInputStat(nameof(NOAUTOSTATE));
        }
        /// <summary>
        /// 安全门
        /// </summary>
        [Description("安全门")]
        public bool DOOR
        {

            get => GetInputStat(nameof(DOOR));
        }

        #endregion

        #region ST3的10个输入

        /// <summary>
        /// ST3上层换向1反射1
        /// </summary>
        [Description("ST3上层换向1反射1")]
        public bool ST3UPC1R1
        {

            get => GetInputStat(nameof(ST3UPC1R1));
        }
        /// <summary>
        /// ST3上层换向1反射2
        /// </summary>
        [Description("ST3上层换向1反射2")]
        public bool ST3UPC1R2
        {

            get => GetInputStat(nameof(ST3UPC1R2));
        }
        /// <summary>
        /// ST3下层反射1
        /// </summary>
        [Description("ST3下层反射1")]
        public bool ST3LOWR1
        {

            get => GetInputStat(nameof(ST3LOWR1));
        }
        /// <summary>
        /// ST3下层反射2
        /// </summary>
        [Description("ST3下层反射2")]
        public bool ST3LOWR2
        {

            get => GetInputStat(nameof(ST3LOWR2));
        }

        /// <summary>
        /// 上层顶升1气缸伸
        /// </summary>
        [Description("上层顶升1气缸伸")]
        public bool UPHIGH1L
        {

            get => GetInputStat(nameof(UPHIGH1L));
        }
        /// <summary>
        /// 上层顶升1气缸缩
        /// </summary>
        [Description("上层顶升1气缸缩")]
        public bool UPHIGH1S
        {

            get => GetInputStat(nameof(UPHIGH1S));
        }

        /// <summary>
        /// 上层顶升2气缸伸
        /// </summary>
        [Description("上层顶升2气缸伸")]
        public bool UPHIGH2L
        {

            get => GetInputStat(nameof(UPHIGH2L));
        }
        /// <summary>
        /// 上层顶升2气缸缩
        /// </summary>
        [Description("上层顶升2气缸缩")]
        public bool UPHIGH2S
        {

            get => GetInputStat(nameof(UPHIGH2S));
        }

        /// <summary>
        /// ST3上层换向2反射1
        /// </summary>
        [Description("ST3上层换向2反射1")]
        public bool ST3UPC2R1
        {

            get => GetInputStat(nameof(ST3UPC2R1));
        }
        /// <summary>
        /// ST3上层换向2反射2
        /// </summary>
        [Description("ST3上层换向1反射2")]
        public bool ST3UPC2R2
        {

            get => GetInputStat(nameof(ST3UPC2R2));
        }
        #endregion

        #region 测试1   1+14+3

        /// <summary>
        /// 测试1反射
        /// </summary>
        [Description("测试1反射")]
        public bool TEST1R
        {

            get => GetInputStat(nameof(TEST1R));
        }
      
        /// <summary>
        /// 测试1升降气缸伸
        /// </summary>
        [Description("测试1升降气缸伸")]
        public bool TEST1ULL
        {

            get => GetInputStat(nameof(TEST1ULL));
        }
        /// <summary>
        /// 测试1升降气缸缩
        /// </summary>
        [Description("测试1升降气缸缩")]
        public bool TEST1ULS
        {

            get => GetInputStat(nameof(TEST1ULS));
        }
        /// <summary>
        /// 测试1夹紧1气缸伸
        /// </summary>
        [Description("测试1夹紧1气缸伸")]
        public bool TEST1CLAMP1L
        {

            get => GetInputStat(nameof(TEST1CLAMP1L));
        }
        /// <summary>
        /// 测试1夹紧1气缸缩
        /// </summary>
        [Description("测试1夹紧1气缸缩")]
        public bool TEST1CLAMP1S
        {

            get => GetInputStat(nameof(TEST1CLAMP1S));
        }
        /// <summary>
        /// 测试1夹紧2气缸伸
        /// </summary>
        [Description("测试1夹紧2气缸伸")]
        public bool TEST1CLAMP2L
        {

            get => GetInputStat(nameof(TEST1CLAMP2L));
        }
        /// <summary>
        /// 测试1夹紧1气缸缩
        /// </summary>
        [Description("测试1夹紧1气缸缩")]
        public bool TEST1CLAMP2S
        {

            get => GetInputStat(nameof(TEST1CLAMP2S));
        }


        /// <summary>
        /// 测试1加热升降气缸伸
        /// </summary>
        [Description("测试1加热升降气缸伸")]
        public bool TEST1HOTULL
        {

            get => GetInputStat(nameof(TEST1HOTULL));
        }
        /// <summary>
        /// 测试1加热升降气缸缩
        /// </summary>
        [Description("测试1加热升降气缸缩")]
        public bool TEST1HOTULS
        {

            get => GetInputStat(nameof(TEST1HOTULS));
        }


        /// <summary>
        /// 测试1定位顶升气缸伸
        /// </summary>
        [Description("测试1定位顶升气缸伸")]
        public bool TEST1SHIGHL
        {

            get => GetInputStat(nameof(TEST1SHIGHL));
        }
        /// <summary>
        /// 测试1定位顶升气缸缩
        /// </summary>
        [Description("测试1定位顶升气缸缩")]
        public bool TEST1SHIGHS
        {

            get => GetInputStat(nameof(TEST1SHIGHS));
        }


        /// <summary>
        /// 测试1阻挡气缸伸
        /// </summary>
        [Description("测试1阻挡气缸伸")]
        public bool TEST1BL
        {

            get => GetInputStat(nameof(TEST1BL));
        }
        /// <summary>
        /// 测试1阻挡气缸缩
        /// </summary>
        [Description("测试1阻挡气缸缩")]
        public bool TEST1BS
        {

            get => GetInputStat(nameof(TEST1BS));
        }
        /// <summary>
        /// 测试1顶升气缸伸
        /// </summary>
        [Description("测试1顶升气缸伸")]
        public bool TEST1HIGHL
        {

            get => GetInputStat(nameof(TEST1HIGHL));
        }

        /// <summary>
        /// 测试1顶升气缸缩
        /// </summary>
        [Description("测试1顶升气缸缩")]
        public bool TEST1HIGHS
        {

            get => GetInputStat(nameof(TEST1HIGHS));
        }

        /// <summary>
        /// 测试1工装温度报警
        /// </summary>
        [Description("测试1工装温度报警")]
        public bool TEST1WTALARM
        {

            get => GetInputStat(nameof(TEST1WTALARM));
        }

        /// <summary>
        /// 测试1夹紧1温度报警
        /// </summary>
        [Description("测试1夹紧1温度报警")]
        public bool TEST1CLAPM1TALARM
        {

            get => GetInputStat(nameof(TEST1CLAPM1TALARM));
        }

        /// <summary>
        /// 测试1夹紧2温度报警
        /// </summary>
        [Description("测试1夹紧2温度报警")]
        public bool TEST1CLAPM2TALARM
        {

            get => GetInputStat(nameof(TEST1CLAPM2TALARM));
        }



        #endregion

        #region 测试2   1+14+3

        /// <summary>
        /// 测试2反射
        /// </summary>
        [Description("测试2反射")]
        public bool TEST2R
        {

            get => GetInputStat(nameof(TEST2R));
        }

        /// <summary>
        /// 测试2升降气缸伸
        /// </summary>
        [Description("测试2升降气缸伸")]
        public bool TEST2ULL
        {

            get => GetInputStat(nameof(TEST2ULL));
        }
        /// <summary>
        /// 测试2升降气缸缩
        /// </summary>
        [Description("测试2升降气缸缩")]
        public bool TEST2ULS
        {

            get => GetInputStat(nameof(TEST2ULS));
        }
        /// <summary>
        /// 测试2夹紧1气缸伸
        /// </summary>
        [Description("测试2夹紧1气缸伸")]
        public bool TEST2CLAMP1L
        {

            get => GetInputStat(nameof(TEST2CLAMP1L));
        }
        /// <summary>
        /// 测试2夹紧1气缸缩
        /// </summary>
        [Description("测试1夹紧1气缸缩")]
        public bool TEST2CLAMP1S
        {

            get => GetInputStat(nameof(TEST2CLAMP1S));
        }
        /// <summary>
        /// 测试2夹紧2气缸伸
        /// </summary>
        [Description("测试2夹紧2气缸伸")]
        public bool TEST2CLAMP2L
        {

            get => GetInputStat(nameof(TEST2CLAMP2L));
        }
        /// <summary>
        /// 测试2夹紧1气缸缩
        /// </summary>
        [Description("测试2夹紧1气缸缩")]
        public bool TEST2CLAMP2S
        {

            get => GetInputStat(nameof(TEST2CLAMP2S));
        }


        /// <summary>
        /// 测试2加热升降气缸伸
        /// </summary>
        [Description("测试2加热升降气缸伸")]
        public bool TEST2HOTULL
        {

            get => GetInputStat(nameof(TEST2HOTULL));
        }
        /// <summary>
        /// 测试2加热升降气缸缩
        /// </summary>
        [Description("测试2加热升降气缸缩")]
        public bool TEST2HOTULS
        {

            get => GetInputStat(nameof(TEST2HOTULS));
        }


        /// <summary>
        /// 测试2定位顶升气缸伸
        /// </summary>
        [Description("测试2定位顶升气缸伸")]
        public bool TEST2SHIGHL
        {

            get => GetInputStat(nameof(TEST2SHIGHL));
        }
        /// <summary>
        /// 测试2定位顶升气缸缩
        /// </summary>
        [Description("测试2定位顶升气缸缩")]
        public bool TEST2SHIGHS
        {

            get => GetInputStat(nameof(TEST2SHIGHS));
        }


        /// <summary>
        /// 测试2阻挡气缸伸
        /// </summary>
        [Description("测试2阻挡气缸伸")]
        public bool TEST2BL
        {

            get => GetInputStat(nameof(TEST2BL));
        }
        /// <summary>
        /// 测试2阻挡气缸缩
        /// </summary>
        [Description("测试2阻挡气缸缩")]
        public bool TEST2BS
        {

            get => GetInputStat(nameof(TEST2BS));
        }
        /// <summary>
        /// 测试2顶升气缸伸
        /// </summary>
        [Description("测试2顶升气缸伸")]
        public bool TEST2HIGHL
        {

            get => GetInputStat(nameof(TEST2HIGHL));
        }

        /// <summary>
        /// 测试2顶升气缸缩
        /// </summary>
        [Description("测试2顶升气缸缩")]
        public bool TEST2HIGHS
        {

            get => GetInputStat(nameof(TEST2HIGHS));
        }

        /// <summary>
        /// 测试2工装温度报警
        /// </summary>
        [Description("测试2工装温度报警")]
        public bool TEST2WTALARM
        {

            get => GetInputStat(nameof(TEST2WTALARM));
        }

        /// <summary>
        /// 测试2夹紧1温度报警
        /// </summary>
        [Description("测试2夹紧1温度报警")]
        public bool TEST2CLAPM1TALARM
        {

            get => GetInputStat(nameof(TEST2CLAPM1TALARM));
        }

        /// <summary>
        /// 测试2夹紧2温度报警
        /// </summary>
        [Description("测试2夹紧2温度报警")]
        public bool TEST2CLAPM2TALARM
        {

            get => GetInputStat(nameof(TEST2CLAPM2TALARM));
        }



        #endregion

        #region 测试3   1+14+3

        /// <summary>
        /// 测试3反射
        /// </summary>
        [Description("测试3反射")]
        public bool TEST3R
        {

            get => GetInputStat(nameof(TEST3R));
        }

        /// <summary>
        /// 测试3升降气缸伸
        /// </summary>
        [Description("测试3升降气缸伸")]
        public bool TEST3ULL
        {

            get => GetInputStat(nameof(TEST3ULL));
        }
        /// <summary>
        /// 测试3升降气缸缩
        /// </summary>
        [Description("测试3升降气缸缩")]
        public bool TEST3ULS
        {

            get => GetInputStat(nameof(TEST3ULS));
        }
        /// <summary>
        /// 测试3夹紧1气缸伸
        /// </summary>
        [Description("测试3夹紧1气缸伸")]
        public bool TEST3CLAMP1L
        {

            get => GetInputStat(nameof(TEST3CLAMP1L));
        }
        /// <summary>
        /// 测试3夹紧1气缸缩
        /// </summary>
        [Description("测试3夹紧1气缸缩")]
        public bool TEST3CLAMP1S
        {

            get => GetInputStat(nameof(TEST3CLAMP1S));
        }
        /// <summary>
        /// 测试3夹紧2气缸伸
        /// </summary>
        [Description("测试3夹紧2气缸伸")]
        public bool TEST3CLAMP2L
        {

            get => GetInputStat(nameof(TEST3CLAMP2L));
        }
        /// <summary>
        /// 测试3夹紧1气缸缩
        /// </summary>
        [Description("测试3夹紧1气缸缩")]
        public bool TEST3CLAMP2S
        {

            get => GetInputStat(nameof(TEST3CLAMP2S));
        }


        /// <summary>
        /// 测试3加热升降气缸伸
        /// </summary>
        [Description("测试3加热升降气缸伸")]
        public bool TEST3HOTULL
        {

            get => GetInputStat(nameof(TEST3HOTULL));
        }
        /// <summary>
        /// 测试3加热升降气缸缩
        /// </summary>
        [Description("测试3加热升降气缸缩")]
        public bool TEST3HOTULS
        {

            get => GetInputStat(nameof(TEST3HOTULS));
        }


        /// <summary>
        /// 测试3定位顶升气缸伸
        /// </summary>
        [Description("测试3定位顶升气缸伸")]
        public bool TEST3SHIGHL
        {

            get => GetInputStat(nameof(TEST3SHIGHL));
        }
        /// <summary>
        /// 测试3定位顶升气缸缩
        /// </summary>
        [Description("测试3定位顶升气缸缩")]
        public bool TEST3SHIGHS
        {

            get => GetInputStat(nameof(TEST3SHIGHS));
        }


        /// <summary>
        /// 测试3阻挡气缸伸
        /// </summary>
        [Description("测试3阻挡气缸伸")]
        public bool TEST3BL
        {

            get => GetInputStat(nameof(TEST3BL));
        }
        /// <summary>
        /// 测试3阻挡气缸缩
        /// </summary>
        [Description("测试3阻挡气缸缩")]
        public bool TEST3BS
        {

            get => GetInputStat(nameof(TEST3BS));
        }
        /// <summary>
        /// 测试3顶升气缸伸
        /// </summary>
        [Description("测试3顶升气缸伸")]
        public bool TEST3HIGHL
        {

            get => GetInputStat(nameof(TEST3HIGHL));
        }

        /// <summary>
        /// 测试3顶升气缸缩
        /// </summary>
        [Description("测试3顶升气缸缩")]
        public bool TEST3HIGHS
        {

            get => GetInputStat(nameof(TEST3HIGHS));
        }

        /// <summary>
        /// 测试3工装温度报警
        /// </summary>
        [Description("测试3工装温度报警")]
        public bool TEST3WTALARM
        {

            get => GetInputStat(nameof(TEST3WTALARM));
        }

        /// <summary>
        /// 测试3夹紧1温度报警
        /// </summary>
        [Description("测试3夹紧1温度报警")]
        public bool TEST3CLAPM1TALARM
        {

            get => GetInputStat(nameof(TEST3CLAPM1TALARM));
        }

        /// <summary>
        /// 测试3夹紧2温度报警
        /// </summary>
        [Description("测试3夹紧2温度报警")]
        public bool TEST3CLAPM2TALARM
        {

            get => GetInputStat(nameof(TEST3CLAPM2TALARM));
        }



        #endregion

        #region 测试4   1+14+3

        /// <summary>
        /// 测试4反射
        /// </summary>
        [Description("测试4反射")]
        public bool TEST4R
        {

            get => GetInputStat(nameof(TEST4R));
        }

        /// <summary>
        /// 测试4升降气缸伸
        /// </summary>
        [Description("测试4升降气缸伸")]
        public bool TEST4ULL
        {

            get => GetInputStat(nameof(TEST4ULL));
        }
        /// <summary>
        /// 测试4升降气缸缩
        /// </summary>
        [Description("测试4升降气缸缩")]
        public bool TEST4ULS
        {

            get => GetInputStat(nameof(TEST4ULS));
        }
        /// <summary>
        /// 测试4夹紧1气缸伸
        /// </summary>
        [Description("测试4夹紧1气缸伸")]
        public bool TEST4CLAMP1L
        {

            get => GetInputStat(nameof(TEST1CLAMP1L));
        }
        /// <summary>
        /// 测试4夹紧1气缸缩
        /// </summary>
        [Description("测试4夹紧1气缸缩")]
        public bool TEST4CLAMP1S
        {

            get => GetInputStat(nameof(TEST4CLAMP1S));
        }
        /// <summary>
        /// 测试4夹紧2气缸伸
        /// </summary>
        [Description("测试4夹紧2气缸伸")]
        public bool TEST4CLAMP2L
        {

            get => GetInputStat(nameof(TEST4CLAMP2L));
        }
        /// <summary>
        /// 测试4夹紧1气缸缩
        /// </summary>
        [Description("测试4夹紧1气缸缩")]
        public bool TEST4CLAMP2S
        {

            get => GetInputStat(nameof(TEST4CLAMP2S));
        }


        /// <summary>
        /// 测试4加热升降气缸伸
        /// </summary>
        [Description("测试4加热升降气缸伸")]
        public bool TEST4HOTULL
        {

            get => GetInputStat(nameof(TEST4HOTULL));
        }
        /// <summary>
        /// 测试4加热升降气缸缩
        /// </summary>
        [Description("测试4加热升降气缸缩")]
        public bool TEST4HOTULS
        {

            get => GetInputStat(nameof(TEST4HOTULS));
        }


        /// <summary>
        /// 测试4定位顶升气缸伸
        /// </summary>
        [Description("测试4定位顶升气缸伸")]
        public bool TEST4SHIGHL
        {

            get => GetInputStat(nameof(TEST4SHIGHL));
        }
        /// <summary>
        /// 测试4定位顶升气缸缩
        /// </summary>
        [Description("测试4定位顶升气缸缩")]
        public bool TEST4SHIGHS
        {

            get => GetInputStat(nameof(TEST4SHIGHS));
        }


        /// <summary>
        /// 测试4阻挡气缸伸
        /// </summary>
        [Description("测试4阻挡气缸伸")]
        public bool TEST4BL
        {

            get => GetInputStat(nameof(TEST4BL));
        }
        /// <summary>
        /// 测试4阻挡气缸缩
        /// </summary>
        [Description("测试4阻挡气缸缩")]
        public bool TEST4BS
        {

            get => GetInputStat(nameof(TEST4BS));
        }
        /// <summary>
        /// 测试4顶升气缸伸
        /// </summary>
        [Description("测试4顶升气缸伸")]
        public bool TEST4HIGHL
        {

            get => GetInputStat(nameof(TEST4HIGHL));
        }

        /// <summary>
        /// 测试4顶升气缸缩
        /// </summary>
        [Description("测试4顶升气缸缩")]
        public bool TEST4HIGHS
        {

            get => GetInputStat(nameof(TEST4HIGHS));
        }

        /// <summary>
        /// 测试4工装温度报警
        /// </summary>
        [Description("测试4工装温度报警")]
        public bool TEST4WTALARM
        {

            get => GetInputStat(nameof(TEST4WTALARM));
        }

        /// <summary>
        /// 测试4夹紧1温度报警
        /// </summary>
        [Description("测试4夹紧1温度报警")]
        public bool TEST4CLAPM1TALARM
        {

            get => GetInputStat(nameof(TEST4CLAPM1TALARM));
        }

        /// <summary>
        /// 测试4夹紧2温度报警
        /// </summary>
        [Description("测试4夹紧2温度报警")]
        public bool TEST4CLAPM2TALARM
        {

            get => GetInputStat(nameof(TEST4CLAPM2TALARM));
        }



        #endregion

    }
    public class BaseAlOut : IoManager
    {

        #region 通用公共输出

        /// <summary>
        /// 红灯
        /// </summary>
        [Description("红灯")]
        public bool RED
        {
            set => SetOutput(nameof(RED), value);
            get => GetOutStat(nameof(RED));
        }
        /// <summary>
        /// 绿灯
        /// </summary>
        [Description("绿灯")]
        public bool GREEN
        {
            set => SetOutput(nameof(GREEN), value);
            get => GetOutStat(nameof(GREEN));
        }
        /// <summary>
        /// 黄灯
        /// </summary>
        [Description("黄灯")]
        public bool YELLOW
        {
            set => SetOutput(nameof(YELLOW), value);
            get => GetOutStat(nameof(YELLOW));
        }
        /// <summary>
        /// 灯塔蜂鸣器
        /// </summary>
        [Description("灯塔蜂鸣器")]
        public bool TowerBuzzer
        {
            set => SetOutput(nameof(TowerBuzzer), value);
            get => GetOutStat(nameof(TowerBuzzer));
        }

        /// <summary>
        /// 启动按钮灯
        /// </summary>
        [Description("启动按钮灯")]
        public bool STARTLAMP
        {
            set => SetOutput(nameof(STARTLAMP), value);
            get => GetOutStat(nameof(STARTLAMP));
        }
        /// <summary>
        /// 停止按钮灯
        /// </summary>
        [Description("停止按钮灯")]
        public bool STOPLAMP
        {
            set => SetOutput(nameof(STOPLAMP), value);
            get => GetOutStat(nameof(STOPLAMP));
        }
        /// <summary>
        /// 复位按钮灯
        /// </summary>
        [Description("复位按钮灯")]
        public bool RESETLAMP
        {
            set => SetOutput(nameof(RESETLAMP), value);
            get => GetOutStat(nameof(RESETLAMP));
        }
        /// <summary>
        /// 照明灯
        /// </summary>
        [Description("照明灯")]
        public bool LAMP
        {
            set => SetOutput(nameof(LAMP), value);
            get => GetOutStat(nameof(LAMP));
        }

        /// <summary>
        /// 上层倍速链
        /// </summary>
        [Description("上层倍速链")]
        public bool UPRUN
        {
            set => SetOutput(nameof(UPRUN), value);
            get => GetOutStat(nameof(UPRUN));
        }
        /// <summary>
        /// 下层倍速链
        /// </summary>
        [Description("下层倍速链")]
        public bool LOWRUN
        {
            set => SetOutput(nameof(LOWRUN), value);
            get => GetOutStat(nameof(LOWRUN));
        }
        #endregion

        #region ST3的11个输出
        /// <summary>
        /// 顶升换向1正转
        /// </summary>
        [Description("顶升换向1正转")]
        public bool HIGHC1C
        {
            set => SetOutput(nameof(HIGHC1C), value);
            get => GetOutStat(nameof(HIGHC1C));
        }

        /// <summary>
        /// 顶升换向1反转
        /// </summary>
        [Description("顶升换向1反转")]
        public bool HIGHC1W
        {
            set => SetOutput(nameof(HIGHC1W), value);
            get => GetOutStat(nameof(HIGHC1W));
        }
        /// <summary>
        /// 上层阻挡气缸1
        /// </summary>
        [Description("上层阻挡气缸1")]
        public bool UPB1
        {
            set => SetOutput(nameof(UPB1), value);
            get => GetOutStat(nameof(UPB1));
        }
        /// <summary>
        /// 上层阻挡气缸2
        /// </summary>
        [Description("上层阻挡气缸2")]
        public bool UPB2
        {
            set => SetOutput(nameof(UPB2), value);
            get => GetOutStat(nameof(UPB2));
        }
        /// <summary>
        /// 上层顶升1气缸
        /// </summary>
        [Description("上层顶升1气缸")]
        public bool UPHIGH1
        {
            set => SetOutput(nameof(UPHIGH1), value);
            get => GetOutStat(nameof(UPHIGH1));
        }
        /// <summary>
        /// 下层阻挡1
        /// </summary>
        [Description("下层阻挡1")]
        public bool LOWB1
        {
            set => SetOutput(nameof(LOWB1), value);
            get => GetOutStat(nameof(LOWB1));
        }
        /// <summary>
        /// 下层阻挡2
        /// </summary>
        [Description("下层阻挡2")]
        public bool LOWB2
        {
            set => SetOutput(nameof(LOWB2), value);
            get => GetOutStat(nameof(LOWB2));
        }
        /// <summary>
        /// 顶升换向2正转
        /// </summary>
        [Description("顶升换向2正转")]
        public bool HIGHC2C
        {
            set => SetOutput(nameof(HIGHC2C), value);
            get => GetOutStat(nameof(HIGHC2C));
        }

        /// <summary>
        /// 顶升换向2反转
        /// </summary>
        [Description("顶升换向2反转")]
        public bool HIGHC2W
        {
            set => SetOutput(nameof(HIGHC2W), value);
            get => GetOutStat(nameof(HIGHC2W));
        }
        /// <summary>
        /// 上层顶升2气缸
        /// </summary>
        [Description("上层顶升2气缸")]
        public bool UPHIGH2
        {
            set => SetOutput(nameof(UPHIGH2), value);
            get => GetOutStat(nameof(UPHIGH2));
        }
        /// <summary>
        /// 上层阻挡2气缸
        /// </summary>
        [Description("上层阻挡2气缸")]
        public bool UPB22
        {
            set => SetOutput(nameof(UPB22), value);
            get => GetOutStat(nameof(UPB22));
        }

        #endregion

        #region 测试1    2+3+8

        /// <summary>
        /// 测试1输出正转
        /// </summary>
        [Description("测试1输出正转")]
        public bool TEST1C
        {
            set => SetOutput(nameof(TEST1C), value);
            get => GetOutStat(nameof(TEST1C));
        }

        /// <summary>
        /// 测试1输出反转
        /// </summary>
        [Description("测试1输出反转")]
        public bool TEST1W
        {
            set => SetOutput(nameof(TEST1W), value);
            get => GetOutStat(nameof(TEST1W));
        }


        /// <summary>
        /// 测试1工装加热
        /// </summary>
        [Description("测试1工装加热")]
        public bool TEST1WHOT
        {
            set => SetOutput(nameof(TEST1WHOT), value);
            get => GetOutStat(nameof(TEST1WHOT));
        }
        /// <summary>
        /// 测试1夹紧1加热
        /// </summary>
        [Description("测试1夹紧1加热")]
        public bool TEST1CLAMP1HOT
        {
            set => SetOutput(nameof(TEST1CLAMP1HOT), value);
            get => GetOutStat(nameof(TEST1CLAMP1HOT));
        }
        /// <summary>
        /// 测试1夹紧2加热
        /// </summary>
        [Description("测试1夹紧2加热")]
        public bool TEST1CLAMP2HOT
        {
            set => SetOutput(nameof(TEST1CLAMP2HOT), value);
            get => GetOutStat(nameof(TEST1CLAMP2HOT));
        }


        /// <summary>
        /// 测试1升降气缸1
        /// </summary>
        [Description("测试1升降气缸1")]
        public bool TEST1UL1
        {
            set => SetOutput(nameof(TEST1UL1), value);
            get => GetOutStat(nameof(TEST1UL1));
        }

        /// <summary>
        /// 测试1升降气缸2
        /// </summary>
        [Description("测试1升降气缸2")]
        public bool TEST1UL2
        {
            set => SetOutput(nameof(TEST1UL2), value);
            get => GetOutStat(nameof(TEST1UL2));
        }
        /// <summary>
        /// 测试1夹紧1气缸
        /// </summary>
        [Description("测试1夹紧1气缸")]
        public bool TEST1CLAMP1
        {
            set => SetOutput(nameof(TEST1CLAMP1), value);
            get => GetOutStat(nameof(TEST1CLAMP1));
        }
        /// <summary>
        /// 测试1夹紧2气缸
        /// </summary>
        [Description("测试1夹紧2气缸")]
        public bool TEST1CLAMP2
        {
            set => SetOutput(nameof(TEST1CLAMP2), value);
            get => GetOutStat(nameof(TEST1CLAMP2));
        }
        /// <summary>
        /// 测试1加热升降气缸
        /// </summary>
        [Description("测试1加热升降气缸")]
        public bool TEST1HOTUL
        {
            set => SetOutput(nameof(TEST1HOTUL), value);
            get => GetOutStat(nameof(TEST1HOTUL));
        }
        /// <summary>
        /// 测试1定位顶升气缸
        /// </summary>
        [Description("测试1定位顶升气缸")]
        public bool TEST1SUP
        {
            set => SetOutput(nameof(TEST1SUP), value);
            get => GetOutStat(nameof(TEST1SUP));
        }
        /// <summary>
        /// 测试1阻挡气缸1
        /// </summary>
        [Description("测试1阻挡气缸1")]
        public bool TEST1B1
        {
            set => SetOutput(nameof(TEST1B1), value);
            get => GetOutStat(nameof(TEST1B1));
        }
        /// <summary>
        /// 测试1阻挡气缸2
        /// </summary>
        [Description("测试1阻挡气缸2")]
        public bool TEST1B2
        {
            set => SetOutput(nameof(TEST1B2), value);
            get => GetOutStat(nameof(TEST1B2));
        }

        #endregion

        #region 测试2    2+3+8

        /// <summary>
        /// 测试2输出正转
        /// </summary>
        [Description("测试2输出正转")]
        public bool TEST2C
        {
            set => SetOutput(nameof(TEST2C), value);
            get => GetOutStat(nameof(TEST2C));
        }

        /// <summary>
        /// 测试2输出反转
        /// </summary>
        [Description("测试2输出反转")]
        public bool TEST2W
        {
            set => SetOutput(nameof(TEST2W), value);
            get => GetOutStat(nameof(TEST2W));
        }


        /// <summary>
        /// 测试2工装加热
        /// </summary>
        [Description("测试2工装加热")]
        public bool TEST2WHOT
        {
            set => SetOutput(nameof(TEST2WHOT), value);
            get => GetOutStat(nameof(TEST2WHOT));
        }
        /// <summary>
        /// 测试2夹紧1加热
        /// </summary>
        [Description("测试2夹紧1加热")]
        public bool TEST2CLAMP1HOT
        {
            set => SetOutput(nameof(TEST2CLAMP1HOT), value);
            get => GetOutStat(nameof(TEST2CLAMP1HOT));
        }
        /// <summary>
        /// 测试2夹紧2加热
        /// </summary>
        [Description("测试2夹紧2加热")]
        public bool TEST2CLAMP2HOT
        {
            set => SetOutput(nameof(TEST2CLAMP2HOT), value);
            get => GetOutStat(nameof(TEST2CLAMP2HOT));
        }


        /// <summary>
        /// 测试2升降气缸1
        /// </summary>
        [Description("测试2升降气缸1")]
        public bool TEST2UL1
        {
            set => SetOutput(nameof(TEST2UL1), value);
            get => GetOutStat(nameof(TEST2UL1));
        }

        /// <summary>
        /// 测试2升降气缸2
        /// </summary>
        [Description("测试2升降气缸2")]
        public bool TEST2UL2
        {
            set => SetOutput(nameof(TEST2UL2), value);
            get => GetOutStat(nameof(TEST2UL2));
        }
        /// <summary>
        /// 测试2夹紧1气缸
        /// </summary>
        [Description("测试2夹紧1气缸")]
        public bool TEST2CLAMP1
        {
            set => SetOutput(nameof(TEST2CLAMP1), value);
            get => GetOutStat(nameof(TEST2CLAMP1));
        }
        /// <summary>
        /// 测试2夹紧2气缸
        /// </summary>
        [Description("测试2夹紧2气缸")]
        public bool TEST2CLAMP2
        {
            set => SetOutput(nameof(TEST2CLAMP2), value);
            get => GetOutStat(nameof(TEST2CLAMP2));
        }
        /// <summary>
        /// 测试2加热升降气缸
        /// </summary>
        [Description("测试2加热升降气缸")]
        public bool TEST2HOTUL
        {
            set => SetOutput(nameof(TEST2HOTUL), value);
            get => GetOutStat(nameof(TEST2HOTUL));
        }
        /// <summary>
        /// 测试2定位顶升气缸
        /// </summary>
        [Description("测试2定位顶升气缸")]
        public bool TEST2SUP
        {
            set => SetOutput(nameof(TEST2SUP), value);
            get => GetOutStat(nameof(TEST2SUP));
        }
        /// <summary>
        /// 测试2阻挡气缸1
        /// </summary>
        [Description("测试2阻挡气缸1")]
        public bool TEST2B1
        {
            set => SetOutput(nameof(TEST2B1), value);
            get => GetOutStat(nameof(TEST2B1));
        }
        /// <summary>
        /// 测试2阻挡气缸2
        /// </summary>
        [Description("测试2阻挡气缸2")]
        public bool TEST2B2
        {
            set => SetOutput(nameof(TEST2B2), value);
            get => GetOutStat(nameof(TEST2B2));
        }

        #endregion

        #region 测试3    2+3+8

        /// <summary>
        /// 测试3输出正转
        /// </summary>
        [Description("测试3输出正转")]
        public bool TEST3C
        {
            set => SetOutput(nameof(TEST3C), value);
            get => GetOutStat(nameof(TEST3C));
        }

        /// <summary>
        /// 测试3输出反转
        /// </summary>
        [Description("测试3输出反转")]
        public bool TEST3W
        {
            set => SetOutput(nameof(TEST3W), value);
            get => GetOutStat(nameof(TEST3W));
        }


        /// <summary>
        /// 测试3工装加热
        /// </summary>
        [Description("测试3工装加热")]
        public bool TEST3WHOT
        {
            set => SetOutput(nameof(TEST3WHOT), value);
            get => GetOutStat(nameof(TEST3WHOT));
        }
        /// <summary>
        /// 测试3夹紧1加热
        /// </summary>
        [Description("测试3夹紧1加热")]
        public bool TEST3CLAMP1HOT
        {
            set => SetOutput(nameof(TEST3CLAMP1HOT), value);
            get => GetOutStat(nameof(TEST3CLAMP1HOT));
        }
        /// <summary>
        /// 测试3夹紧2加热
        /// </summary>
        [Description("测试3夹紧2加热")]
        public bool TEST3CLAMP2HOT
        {
            set => SetOutput(nameof(TEST3CLAMP2HOT), value);
            get => GetOutStat(nameof(TEST3CLAMP2HOT));
        }


        /// <summary>
        /// 测试3升降气缸1
        /// </summary>
        [Description("测试3升降气缸1")]
        public bool TEST3UL1
        {
            set => SetOutput(nameof(TEST3UL1), value);
            get => GetOutStat(nameof(TEST3UL1));
        }

        /// <summary>
        /// 测试3升降气缸2
        /// </summary>
        [Description("测试3升降气缸2")]
        public bool TEST3UL2
        {
            set => SetOutput(nameof(TEST3UL2), value);
            get => GetOutStat(nameof(TEST3UL2));
        }
        /// <summary>
        /// 测试3夹紧1气缸
        /// </summary>
        [Description("测试3夹紧1气缸")]
        public bool TEST3CLAMP1
        {
            set => SetOutput(nameof(TEST3CLAMP1), value);
            get => GetOutStat(nameof(TEST3CLAMP1));
        }
        /// <summary>
        /// 测试3夹紧2气缸
        /// </summary>
        [Description("测试3夹紧2气缸")]
        public bool TEST3CLAMP2
        {
            set => SetOutput(nameof(TEST3CLAMP2), value);
            get => GetOutStat(nameof(TEST3CLAMP2));
        }
        /// <summary>
        /// 测试3加热升降气缸
        /// </summary>
        [Description("测试3加热升降气缸")]
        public bool TEST3HOTUL
        {
            set => SetOutput(nameof(TEST3HOTUL), value);
            get => GetOutStat(nameof(TEST3HOTUL));
        }
        /// <summary>
        /// 测试3定位顶升气缸
        /// </summary>
        [Description("测试3定位顶升气缸")]
        public bool TEST3SUP
        {
            set => SetOutput(nameof(TEST3SUP), value);
            get => GetOutStat(nameof(TEST3SUP));
        }
        /// <summary>
        /// 测试3阻挡气缸1
        /// </summary>
        [Description("测试3阻挡气缸1")]
        public bool TEST3B1
        {
            set => SetOutput(nameof(TEST3B1), value);
            get => GetOutStat(nameof(TEST3B1));
        }
        /// <summary>
        /// 测试3阻挡气缸2
        /// </summary>
        [Description("测试3阻挡气缸2")]
        public bool TEST3B2
        {
            set => SetOutput(nameof(TEST3B2), value);
            get => GetOutStat(nameof(TEST3B2));
        }

        #endregion

        #region 测试4    2+3+8

        /// <summary>
        /// 测试4输出正转
        /// </summary>
        [Description("测试4输出正转")]
        public bool TEST4C
        {
            set => SetOutput(nameof(TEST4C), value);
            get => GetOutStat(nameof(TEST4C));
        }

        /// <summary>
        /// 测试4输出反转
        /// </summary>
        [Description("测试4输出反转")]
        public bool TEST4W
        {
            set => SetOutput(nameof(TEST4W), value);
            get => GetOutStat(nameof(TEST4W));
        }


        /// <summary>
        /// 测试4工装加热
        /// </summary>
        [Description("测试4工装加热")]
        public bool TEST4WHOT
        {
            set => SetOutput(nameof(TEST4WHOT), value);
            get => GetOutStat(nameof(TEST4WHOT));
        }
        /// <summary>
        /// 测试4夹紧1加热
        /// </summary>
        [Description("测试4夹紧1加热")]
        public bool TEST4CLAMP1HOT
        {
            set => SetOutput(nameof(TEST4CLAMP1HOT), value);
            get => GetOutStat(nameof(TEST4CLAMP1HOT));
        }
        /// <summary>
        /// 测试4夹紧2加热
        /// </summary>
        [Description("测试4夹紧2加热")]
        public bool TEST4CLAMP2HOT
        {
            set => SetOutput(nameof(TEST4CLAMP2HOT), value);
            get => GetOutStat(nameof(TEST4CLAMP2HOT));
        }


        /// <summary>
        /// 测试4升降气缸1
        /// </summary>
        [Description("测试4升降气缸1")]
        public bool TEST4UL1
        {
            set => SetOutput(nameof(TEST4UL1), value);
            get => GetOutStat(nameof(TEST4UL1));
        }

        /// <summary>
        /// 测试4升降气缸2
        /// </summary>
        [Description("测试4升降气缸2")]
        public bool TEST4UL2
        {
            set => SetOutput(nameof(TEST4UL2), value);
            get => GetOutStat(nameof(TEST4UL2));
        }
        /// <summary>
        /// 测试4夹紧1气缸
        /// </summary>
        [Description("测试4夹紧1气缸")]
        public bool TEST4CLAMP1
        {
            set => SetOutput(nameof(TEST4CLAMP1), value);
            get => GetOutStat(nameof(TEST4CLAMP1));
        }
        /// <summary>
        /// 测试4夹紧2气缸
        /// </summary>
        [Description("测试4夹紧2气缸")]
        public bool TEST4CLAMP2
        {
            set => SetOutput(nameof(TEST4CLAMP2), value);
            get => GetOutStat(nameof(TEST4CLAMP2));
        }
        /// <summary>
        /// 测试4加热升降气缸
        /// </summary>
        [Description("测试4加热升降气缸")]
        public bool TEST4HOTUL
        {
            set => SetOutput(nameof(TEST4HOTUL), value);
            get => GetOutStat(nameof(TEST4HOTUL));
        }
        /// <summary>
        /// 测试4定位顶升气缸
        /// </summary>
        [Description("测试4定位顶升气缸")]
        public bool TEST4SUP
        {
            set => SetOutput(nameof(TEST4SUP), value);
            get => GetOutStat(nameof(TEST4SUP));
        }
        /// <summary>
        /// 测试4阻挡气缸1
        /// </summary>
        [Description("测试4阻挡气缸1")]
        public bool TEST4B1
        {
            set => SetOutput(nameof(TEST4B1), value);
            get => GetOutStat(nameof(TEST4B1));
        }
        /// <summary>
        /// 测试4阻挡气缸2
        /// </summary>
        [Description("测试4阻挡气缸2")]
        public bool TEST4B2
        {
            set => SetOutput(nameof(TEST4B2), value);
            get => GetOutStat(nameof(TEST4B2));
        }

        #endregion

    }
}
