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
    public partial class RobootMove : UserControl
    {
        public string Cmd = "";

        public RobootMove()
        {
            InitializeComponent();
        }

        private void tb_cmdChanged(object sender, EventArgs e)
        {
            Cmd = tb_cmd.Text;
        }
    }
}
