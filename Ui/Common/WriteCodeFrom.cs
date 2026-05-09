using EvtApp.modle.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Ui.Common {
    public partial class WriteCodeFrom : Form {

        StationInfoModle stationInfo = new StationInfoModle();
        public string ProductSN = "";
        string title = "请扫码";

        public WriteCodeFrom(string node = "") {

            this.title = node;
            InitializeComponent();
        }

        private void WriteRfidFrom_Load(object sender, EventArgs e) {

            lb_Note.Text = title;
            tb_Sn.Focus();
            tb_Sn.SelectAll();
        }

        private void tb_SN_KeyPress(object sender, KeyPressEventArgs e) {
            try {
                
                if (e.KeyChar == Convert.ToChar(13)) {

                    stationInfo.WaitWriteSN = tb_Sn.Text.Trim();
                    ProductSN = tb_Sn.Text.Trim();

                    this.Close();
                }
                
            } catch (Exception ex) {
                MessageBox.Show($"{ex}");
            }
        }

    }
}
