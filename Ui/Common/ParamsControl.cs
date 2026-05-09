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
    public partial class ParamsControl : Form
    {
        public string Titile = "通用工艺参数配置";
        public ParamsControl()
        {
            InitializeComponent();
        }

        public ParamsControl(string desc) {
            Titile = desc;
        }

        private void ParamsControl_Load(object sender, EventArgs e)
        {
            lb_Titile.Text = Titile;
        }

        private void bt_Save_Click(object sender, EventArgs e)
        {

        }

        private void bt_Exit_Click(object sender, EventArgs e)
        {
            
        }
    }
}
