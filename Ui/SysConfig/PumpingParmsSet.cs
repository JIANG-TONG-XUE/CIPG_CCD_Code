using EvtApp.Controller;
using EvtApp.modle.PumpingModel;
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
    public partial class PumpingParmsSet : Form
    {
        private string _code;
        private bool check = false;
        PumpingDataModel modle;
        public bool ParamsChange = false;

        public PumpingParmsSet(string code, PumpingDataModel p, bool needCheck = false)
        {
            modle = p;
            _code = code;
            check = needCheck;
            InitializeComponent();
        }

        private void PumpingParmsSet_Load(object sender, EventArgs e)
        {
            lb_Code.Text = $"料号：{_code}";

            tb_PressureMax.Text = modle.PressureMax;
            tb_PressureMin.Text = modle.PressureMin;
            tb_KeepPressureMax.Text = modle.KeepPressureMax;
            tb_KeepPressureMin.Text = modle.KeepPressureMin;
            tb_KeepPressureTime.Text = modle.KeepTime;
            tb_PressureAdvance.Text = modle.PressureAdvance;

            if (check)
            {
                MessageBox.Show("首台请联系品质确认参数");
            }
        }

        private void bt_Save_Click(object sender, EventArgs e)
        {
            MessageBox.Show("请联系品质确认解锁");

            modle.PressureMax = tb_PressureMax.Text;
            modle.PressureMin = tb_PressureMin.Text;
            modle.KeepPressureMax = tb_KeepPressureMax.Text;
            modle.KeepPressureMin = tb_KeepPressureMin.Text;
            modle.KeepTime = tb_KeepPressureTime.Text;
            modle.PressureAdvance = tb_PressureAdvance.Text;

            AlarmFrom from = new AlarmFrom(Tools.AlarmType.ParamsChange);
            from.ShowDialog();

            //存入数据库
            var tool = new UtilsTools();
            var database = tool.GetDatabaseDriver();
            var re = database.RecordParamsConfig(
                new ParamValue("ProductCode", _code),
                new ParamValue("ParamsType", "PumpingParms"),
                new ParamValue("CfgParams", JsonConvert.SerializeObject(modle)));
            if (!re.Success)
            {
                MessageBox.Show($"{re.Message}");
            }

            ParamsChange = true;
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
