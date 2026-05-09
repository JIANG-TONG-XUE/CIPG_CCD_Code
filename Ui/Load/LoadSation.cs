using EvtApp.Common;
using EvtApp.Common.Config;
using EvtApp.Config;
using EvtApp.Controller.Register;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Ui.Load
{
    public partial class LoadSation : Form
    {
        public LoadSation()
        {
            InitializeComponent();
        }

        private void Load_Load(object sender, EventArgs e)
        {
            cb_SoftType.Items.Add("自动贴标机");
            cb_SoftType.Items.Add("AOI检测");
        }

        private void bt_Confirm_Click(object sender, EventArgs e)
        {
            BasicModle BasicCfg = new BasicModle();

            if (!string.IsNullOrEmpty(cb_SoftType.Text))
            {
                switch (cb_SoftType.Text)
                {
                    case "自动贴标机":
                        BasicCfg.StationType = StationsType.LableStation.ToString();
                        CfgHandle.write(BasicCfg);
                        break;

                    case "AOI检测":
                        BasicCfg.StationType = StationsType.AOI.ToString();
                        CfgHandle.write(BasicCfg);
                        break;

                    default:
                        break;
                }
            }

            this.Close();
        }
    }
}
