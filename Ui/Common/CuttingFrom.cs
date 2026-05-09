using EvtApp.Controller;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.UI {

    public partial class CuttingFrom : Form {
        
        public CuttingFrom() {
            InitializeComponent();
        }

        private void CuttingFrom_Load(object sender, EventArgs e) {


        }

        private void button1_Click(object sender, EventArgs e) {

            MessageBox.Show("我已经确认当前切料安全，执行切料");
            var mainCore = new MainCore();
            var hook = mainCore.CallBack("CuttingBackCall");
            if (hook != null) {
                hook.call("0");
            }
            MessageBox.Show("确认切料完成后，软件自动退出，请重开软件");

            Application.Exit();
            Environment.Exit(0);
        }

        private void button2_Click(object sender, EventArgs e) {

            MessageBox.Show("我已经确认当前切料安全，执行切料，切料完成需要重启软件");
            var mainCore = new MainCore();
            var hook = mainCore.CallBack("CuttingBackCall");
            if (hook != null) {
                hook.call("1");
            }
            MessageBox.Show("确认切料完成后，软件自动退出，请重开软件");

            Application.Exit();
            Environment.Exit(0);
        }
    }
}
