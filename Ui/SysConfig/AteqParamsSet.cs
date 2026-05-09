using EvtApp.Common.Config;
using EvtApp.Controller;
using EvtApp.modle.Atfeq;
using EvtApp.modle.Common;
using EvtApp.Tools;
using EvtApp.Ui.Common;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Ui.SysConfig
{
    public partial class AteqParamsSet : Form
    {
        private string _code;
        private bool check = false;
        private bool NotChange = false;
        public bool Exitstat = false;
        public AtfeqParamsModle atfeqParams { set; get; }
        public bool ParamsChange = false;
        BasicModle config = new BasicModle();

        public AteqParamsSet(string code, AtfeqParamsModle atfeq,bool needCheck = false,bool notChange = false,string note = "")
        {
            atfeqParams = atfeq;
            _code = code;
            check = needCheck;
            NotChange = notChange;

            InitializeComponent();

            if (!string.IsNullOrEmpty(note)) {

                label17.Text = $"请注意：{note}";
            }
        }

        private void AteqParamsSet_Load(object sender, EventArgs e)
        {
            lb_Code.Text = $"料号：{_code}";

            //增加单位选择
            cb_Uint.Items.Add("Pa");
            cb_Uint.Items.Add("Ml/Min");
            cb_Uint.Text = "Pa";
            tb_Size.Enabled = false;

            //时间
            tb_Fill.Text = atfeqParams.FillTime.ToString();
            tb_Keep.Text = atfeqParams.HoldTime.ToString();
            tb_Test.Text = atfeqParams.TestTime.ToString();
            tb_Dump.Text = atfeqParams.DumpTime.ToString();

            tb_FillAir.Text = atfeqParams.PressureValue.ToString();
            tb_FillMax.Text = atfeqParams.PressureMax.ToString();
            tb_FillMin.Text = atfeqParams.PressureMin.ToString();
            tb_Leak.Text = atfeqParams.LeakValue.ToString();
            tb_RefLeak.Text = atfeqParams.RefLeakValue.ToString();
            tb_SoptCheckProgram.Text = atfeqParams.SoptCheckProgram;

            if (atfeqParams.LeakUnit == "pa")
            {
                cb_Uint.Text = "Pa";
            }
            else {

                cb_Uint.Text = "Ml/Min";
                tb_Size.Text = atfeqParams.Size.ToString();
            }

            if (check) {

                MessageBox.Show("首台请联系品质确认参数");
            }
        }

        private void bt_Save_Click(object sender, EventArgs e)
        {
            if (NotChange)
            {

                MessageBox.Show(
                    "从数字化车间加载参数成功，上位机本地已经禁止修改！" +
                    "如欲变更参数，请联系工艺在数字化车间侧修改服务端参数后，重启上位机谢谢\n\r" +
                    "重复1：请联系对应工艺工程师\n\r" +
                    "重复2：请联系对应工艺工程师\n\r" +
                    "重复3：请联系对应工艺工程师\n\r");

                return;
            }

            if (tb_RefLeak.Text.Contains('-')) {

                MessageBox.Show("泄漏量负值默认为负值，不允许再添加-号");
                return;
            }

            try
            {
                var pest = int.Parse(tb_SoptCheckProgram.Text.Trim());
            }
            catch (Exception ex) {

                MessageBox.Show($"请联系设备确认配置：点检通道未配置或者配置格式不对；\n\r" +
                    $"正确格式(正整数)1-150：例如101\n\r" +
                    $"异常报错：{ex.Message}");
                return;
            }

            try
            {

                var stationInfo = new StationInfoModle();
                MessageBox.Show("请联系工艺确认解锁");
                atfeqParams.FillTime = float.Parse(tb_Fill.Text);
                atfeqParams.HoldTime = float.Parse(tb_Keep.Text);
                atfeqParams.TestTime = float.Parse(tb_Test.Text);
                atfeqParams.DumpTime = float.Parse(tb_Dump.Text);

                atfeqParams.PressureValue = float.Parse(tb_FillAir.Text);
                atfeqParams.PressureMax = float.Parse(tb_FillMax.Text);
                atfeqParams.PressureMin = float.Parse(tb_FillMin.Text);
                atfeqParams.LeakValue = float.Parse(tb_Leak.Text);
                atfeqParams.RefLeakValue = float.Parse(tb_RefLeak.Text);
                atfeqParams.SoptCheckProgram = tb_SoptCheckProgram.Text.Trim();              

                if (cb_Uint.Text == "Pa")
                {
                    atfeqParams.LeakUnit = "pa";
                }
                else
                {
                    atfeqParams.LeakUnit = "mlmin";
                    atfeqParams.Size = float.Parse(tb_Size.Text.Trim());
                }

                AlarmFrom from = new AlarmFrom(Tools.AlarmType.ParamsChange);
                from.ShowDialog();

                //存入数据库
                var tool = new UtilsTools();
                var database = tool.GetDatabaseDriver();
                var re = database.RecordAteqParams(new ParamValue("ProductCode", _code)
                    , new ParamValue("AteqParams", JsonConvert.SerializeObject(atfeqParams)));
                if (!re.Success)
                {
                    MessageBox.Show($"{re.Message}");
                }

                ParamsChange = true;
                stationInfo.BackUpConfig = true;
                Exitstat = true;
            }
            catch (Exception ex) {

                MessageBox.Show($"设置报错：{ex.Message}");
            }

            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                var pest = int.Parse(tb_SoptCheckProgram.Text.Trim());
            }
            catch (Exception ex)
            {

                MessageBox.Show($"请联系设备确认配置：点检通道未配置或者配置格式不对；\n\r" +
                    $"正确格式(正整数)1-150：例如101\n\r" +
                    $"异常报错：{ex.Message}");
                return;
            }

            AlarmFrom alarm = new AlarmFrom(
                AlarmType.IPQCCheck,
                config.Station,
                $"\n\r机种号：{_code}\n\r" +
                $"充气时间：{atfeqParams.FillTime}\n\r" +
                $"平衡时间：{atfeqParams.HoldTime}\n\r" +
                $"测试时间：{atfeqParams.TestTime}\n\r" +
                $"充气标准(kpa)：{atfeqParams.PressureValue}\n\r" +
                $"充气上限(kpa)：{atfeqParams.PressureMax}\n\r" +
                $"充气下限(kpa)：{atfeqParams.PressureMin}\n\r" +
                $"泄漏量(+pa)：{atfeqParams.LeakValue}\n\r"+
                $"泄漏量(-pa)：-{atfeqParams.RefLeakValue}\n\r");
            alarm.ShowDialog();

            Exitstat = true;
            this.Close();
        }

        private void cb_Uint_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cb_Uint.Text == "Pa") {

                lbUint1.Text = "Pa";
                lbUint2.Text = "Pa";
                tb_Size.Text = "无须配置";
                tb_Size.Enabled = false;
            }
            else if (cb_Uint.Text == "Ml/Min") {

                lbUint1.Text = "ml/min";
                lbUint2.Text = "ml/min";
                tb_Size.Text = "";
                tb_Size.Enabled = true;
            }

        }
    }
}
