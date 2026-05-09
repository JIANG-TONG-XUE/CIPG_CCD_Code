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
    public partial class AutoScrew : UserControl
    {
        public string ScrewNum = "";
        public string ScrewPest = "";
        public string Cmd = "";
        public string HighMin = "";
        public string HighMax = "";

        public AutoScrew()
        {
            InitializeComponent();
        }

        private void tb_Num_TextChanged(object sender, EventArgs e)
        {
            ScrewNum = tb_Num.Text;
        }

        private void tb_Pest_TextChanged(object sender, EventArgs e)
        {
            ScrewPest = tb_Pest.Text;
        }

        private void tb_cmd_TextChanged(object sender, EventArgs e)
        {
            Cmd = tb_cmd.Text;
        }

        private void tb_Highmin_TextChanged(object sender, EventArgs e)
        {
            HighMin = tb_Highmin.Text;
        }

        private void tb_Highmax_TextChanged(object sender, EventArgs e)
        {
            HighMax = tb_Highmax.Text;
        }
    }
}
