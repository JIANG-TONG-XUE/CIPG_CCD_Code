using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Ui.Common
{
    public partial class VisionCheck : UserControl
    {
        public string Cmd = "";
        public string VisionProgram = "";
        public string Exposure = "";
        public bool Light = false;

        public VisionCheck()
        {
            InitializeComponent();
        }

        private void tb_Cmd_TextChanged(object sender, EventArgs e)
        {
            Cmd = tb_Cmd.Text;
        }

        private void tb_VisionProgram_TextChanged(object sender, EventArgs e)
        {
            VisionProgram = tb_VisionProgram.Text;
        }

        private void tb_Exp_TextChanged(object sender, EventArgs e)
        {
            Exposure = tb_Exp.Text;
        }

        private void cb_LightEnable_CheckedChanged(object sender, EventArgs e)
        {
            Light = cb_LightEnable.Checked;
        }
    }
}
