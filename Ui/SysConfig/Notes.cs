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
    public partial class Notes : UserControl
    {
        public Notes()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tb_Station.Text)) {
                MessageBox.Show("工作中心未输入");
                return;
            }

            MessageBoxButtons messButton = MessageBoxButtons.OKCancel;
            DialogResult result = MessageBox.Show($"请确认是从服务器下载数据配置，此操作可能覆盖当前工站未提交配置！", "提示", messButton);
            if (result == DialogResult.OK) {

                MessageBox.Show("覆盖完成");
            }
        }

        private void Notes_Load(object sender, EventArgs e) {

        }
    }
}
