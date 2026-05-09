using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Ui.SysConfig {
    public partial class CopyProductCodeFrom : Form {

        public string ProductName = "";
        public string ProductCode = "";

        public CopyProductCodeFrom() {
            InitializeComponent();
        }

        private void bt_Check_Click(object sender, EventArgs e) {

            if (!string.IsNullOrEmpty(tb_Code.Text)
                && !string.IsNullOrEmpty(tb_Name.Text)) {

                ProductCode = tb_Code.Text.Trim();
                ProductName = tb_Name.Text.Trim();

                this.Close();
            }
        }
    }
}
