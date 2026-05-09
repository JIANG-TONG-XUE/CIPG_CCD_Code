using EvtApp.Controller;
using EvtApp.Controller.Drivers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Ui.Common {
    public partial class VerificationCode : Form {

        public bool IsLogoin = true;
        private string randomString;
        private bool cansend = false;
        private Thread _timer;

        public VerificationCode() {
            InitializeComponent();
        }

        private void bt_Login_Click(object sender, EventArgs e) {

            if (tb_VerificationCode.Text.Trim() == randomString) {
                
                this.IsLogoin = true;
                _timer.Abort();
                this.Close();
            } 
            else {
                MessageBox.Show("校验失败！！！");
            }
        }

        private void bt_Cancle_Click(object sender, EventArgs e) {

            this.Close();
        }

        private void VerificationCode_Load(object sender, EventArgs e) {
            
            cansend = true;
            bt_Send.Text = "发送验证码";
        }

        private void uploadbt() {

            try {
                
                cansend = false;
                bt_Send.Invoke(new Action(() => {
                    bt_Send.Enabled = false;
                }));

                for (int i = 60; i > 0; i--) {

                    Task.Delay(1000).Wait();
                    bt_Send.Invoke(new Action(() => {
                        bt_Send.Text = $"{i}S";
                    }));
                }

                bt_Send.Invoke(new Action(() => {
                    bt_Send.Enabled = true;
                    bt_Send.Text = "发送验证码";
                }));
                cansend = true;
            } 
            catch (Exception) { 
            
            }
        }

        private void bt_Send_Click(object sender, EventArgs e) {
            
            var evtapp = new EvtDriver();
            var ret = false;
            int failtimes = 0;
            Random random = new Random();

            if (cansend) {

                //生成随机码
                randomString = random.Next(100000, 999999).ToString();

                //通过数字化车间发送验证码
                do {

                    var res = evtapp.evtsendDing(new ParamValue("Msg", randomString));
                    ret = res.Success;

                    Thread.Sleep(10);
                    if (failtimes++ > 500) {
                        MessageBox.Show($"发送验证码失败：{res.Message}");
                        break;
                    }
                }
                while (!ret);

                _timer = new Thread(uploadbt);
                _timer.Start();
            }

        }
    }
}
