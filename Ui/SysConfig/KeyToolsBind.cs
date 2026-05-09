using EvtApp.Controller;
using EvtApp.Controller.Drivers;
using EvtApp.Ui.Common;
using hzevt.Public.Model.Request;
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
    public partial class KeyToolsBind : Form
    {

        public List<string> Tools = new List<string>();
        HzevtRequest hzevtRequest = new HzevtRequest();
        public int Counts = 0;
        public int Binds = 0;
        public string ToolsSN = "";
        public string ProductSn = "";
        public string Station = "";

        public KeyToolsBind(int counts,string sn,string station,string productsn)
        {
            InitializeComponent();
            this.Counts = counts;
            this.ToolsSN = sn;
            this.ProductSn = productsn;
            this.Station = station;
        }

        private void KeyToolsBind_Load(object sender, EventArgs e)
        {

            //显示设置关键件数量
            tb_Counts.Text = Counts.ToString();
            tb_Binds.BackColor = Color.Yellow;

            //关闭界面
            if (Counts == 0) {
                this.Close();
            }

            //光标定位
            this.BeginInvoke(new Action(() =>
            {
                tb_SN.Focus();
                tb_SN.SelectAll();
            }));

            this.Closing += Form_Closing;
        }

        private void tb_SN_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {

                if (e.KeyChar == Convert.ToChar(13))
                {
                    #region 数字化车间保留
                    ////绑定治工具
                    //var result1 = hzevtRequest.CheckFixtureStatus(tb_SN.Text.Trim(), SN, Station);
                    //if (result1.state == 1)
                    //{

                    //    Tools.Add(tb_SN.Text.Trim());
                    //    Binds++;
                    //    tb_Binds.Text = Binds.ToString();
                    //    tb_Msg.Text = $"绑定({tb_SN.Text}):OK";
                    //    if (Counts == Binds)
                    //    {
                    //        tb_Binds.BackColor = Color.Green;

                    //        this.Close();
                    //    }
                    //}
                    //else
                    //{

                    //    tb_Msg.Text = result1.msg;
                    //}
                    #endregion

                    #region MES 管控
                    var mes = new MesDriver();
                    var res = mes.Add_FixTools(
                        new ParamValue("projectSN", ProductSn),
                        new ParamValue("fixSn", tb_SN.Text.Trim()),
                        new ParamValue("qty","1"));
                    if (res.Success)
                    {

                        Tools.Add(tb_SN.Text.Trim());
                        Binds++;

                        tb_Binds.Text = Binds.ToString();
                        tb_Msg.Text = $"绑定({tb_SN.Text}):OK";
                        if (Counts == Binds)
                        {
                            tb_Binds.BackColor = Color.Green;
                            this.Close();
                        }
                    }
                    else {

                        tb_Msg.Text = $"绑定({tb_SN.Text.Trim()}):NG,{ res.Message}";

                        DialogResult result = MessageBox.Show($"工装异常:{tb_Msg.Text}\n\r" +
                            "请联系工艺、品质确认,治具绑定异常需要确认，并由工艺确认 交待——》品质确认工装状态进行解锁！！！\n\r" +
                            "确认---》 申请品质解锁\n\r" +
                            "取消---》 重新绑定", "提示", MessageBoxButtons.OKCancel);
                        if (result == DialogResult.OK)
                        {
                            var from = new AlarmFrom(EvtApp.Tools.AlarmType.KeyToolsCheck);
                            from.ShowDialog();
                            Binds++;
                            tb_Binds.Text = Binds.ToString();
                            
                            if (Counts == Binds)
                            {
                                tb_Binds.BackColor = Color.Green;
                                this.Close();
                            }
                            //this.Close();
                        }
                    }
                        
                    #endregion

                    tb_SN.Focus();
                    tb_SN.SelectAll();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex}");
            }
        }

        private void Form_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {

            if (Counts != Binds)
            {

                MessageBox.Show("治具绑定未完成，禁止关闭弹窗。如工艺修改治具数量需要退出，重开软件！！！", 
                    "关闭通知", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                e.Cancel = true;
            }
        }

        private void tb_SN_TextChanged(object sender, EventArgs e)
        {

        }

        private void bt_help_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("请联系工艺、品质确认,治具绑定异常需要屏蔽，并由工艺确认 " +
                "交待——》设备技术员 进行解锁！！！", "提示", MessageBoxButtons.OKCancel);
            if (result == DialogResult.OK)
            {
                var from = new AlarmFrom(EvtApp.Tools.AlarmType.KeyToolsCheck);
                from.ShowDialog();

                this.Close();
            }
        }
    }
}
