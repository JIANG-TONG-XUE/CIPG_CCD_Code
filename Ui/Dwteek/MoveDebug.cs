using EvtApp.Common.Config;
using EvtApp.Controller;
using EvtApp.Controller.Drivers;
using EvtApp.Execption;
using EvtApp.Tools;
using Newtonsoft.Json;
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

namespace EvtApp.Ui.Dwteek {
    public partial class MoveDebug : UserControl {

        GtnDriver Driver;
        UtilsTools tools = new UtilsTools();
        bool EnableScrewsLeadChange = false;
        BasicModle config = new BasicModle();

        public MoveDebug() {
            InitializeComponent();
        }

        private void PointMove(int ID, bool Dir,
            double V = 10000, double A = 100, double D = 500) {

            ParamValue AxisID = new ParamValue("AxisID",ID);
            ParamValue Direction = new ParamValue("Direction",Dir);
            ParamValue Vel = new ParamValue("Vel",V);
            ParamValue Acc = new ParamValue("Acc",A);
            ParamValue Dec = new ParamValue("Dec",D);

            if (Driver != null) {
                Driver.GtnPointMove(AxisID,Direction,Vel,Acc,Dec);
            }
        }
        private void Stop() {

            if (Driver != null) {
                
                Driver.GtnMoveStop();

                if (EnableScrewsLeadChange) {

                    double ratio = 1000.0;
                    double x = double.Parse(config.ScrewsXLead);
                    double y = double.Parse(config.ScrewsYLead);
                    double z = double.Parse(config.ScrewsZLead);
                    int countz = int.Parse(config.PulseNumber);

                    tb_X.Text = ((int)Driver.GetPosition(new ParamValue("Aix", 0)).Obj * ratio / countz * x).ToString();
                    tb_Y.Text = ((int)Driver.GetPosition(new ParamValue("Aix", 1)).Obj * ratio / countz * y).ToString();
                    tb_Z.Text = ((int)Driver.GetPosition(new ParamValue("Aix", 2)).Obj * ratio / countz * z).ToString();

                } else {

                    tb_X.Text = ((int)Driver.GetPosition(new ParamValue("Aix", 0)).Obj).ToString();
                    tb_Y.Text = ((int)Driver.GetPosition(new ParamValue("Aix", 1)).Obj).ToString();
                    tb_Z.Text = ((int)Driver.GetPosition(new ParamValue("Aix", 2)).Obj).ToString();
                }
            }
        }
        private void button1_Click(object sender, EventArgs e) {
            try {

                if (string.IsNullOrEmpty(Cb_DriverName.Text)) {
                    MessageBox.Show("请输入配置GTN驱动器名称");
                    return;
                }

                if (BaseDriverManager.DeviceDrivers.ContainsKey(Cb_DriverName.Text)) {
                    var drv = BaseDriverManager.DeviceDrivers[Cb_DriverName.Text];
                    Driver = drv as GtnDriver;
                    if (Driver != null) {
                        button1.Text = "加载成功";
                    }
                } else {
                    MessageBox.Show("未在驱动列表中找到该驱动器，请检查怕配置");
                }
            } 
            catch (Exception ex) {
                ErrHandle.ReportWarn(ex);
            }
        }
        private void bt_Reset_Click(object sender, EventArgs e) {
            try {

                bt_Run.Enabled = false;
                bt_Reset.Enabled = false;

                if (Driver != null) {

                    Driver.GtnMoveHome(
                        new ParamValue("Aix", 2),
                        new ParamValue("MoveVM", 1700000),
                        new ParamValue("MoveVS", 1000000)
                        );

                    if (Driver.WaitMoveHomeFin(new ParamValue("Aix",2)).Success) { 

                        Driver.GtnMoveHome(
                            new ParamValue("Aix", 0),
                            new ParamValue("MoveVM", 1700000),
                            new ParamValue("MoveVS", 1000000)
                            );

                        Driver.GtnMoveHome(
                            new ParamValue("Aix", 1),
                            new ParamValue("MoveVM", 1700000),
                            new ParamValue("MoveVS", 1000000)
                            );
                    }
                }

                if (Driver.WaitMoveHomeFin(new ParamValue("Aix", 0)).Success 
                    && Driver.WaitMoveHomeFin(new ParamValue("Aix", 1)).Success) {
                    tb_X.Text = ((int)Driver.GetPosition(new ParamValue("Aix", 0)).Obj).ToString();
                    tb_Y.Text = ((int)Driver.GetPosition(new ParamValue("Aix", 1)).Obj).ToString();
                    tb_Z.Text = ((int)Driver.GetPosition(new ParamValue("Aix", 2)).Obj).ToString();
                }

                bt_Run.Enabled = true;
                bt_Reset.Enabled = true;
            } 
            catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
            }
        }
        private void bt_Stop_Click(object sender, EventArgs e) {
            Driver.GtnMoveStop();
        }

        #region X点动
        private void X_A_MouseDown(object sender, MouseEventArgs e) {
            PointMove(0,true);
        }
        private void X_A_MouseUp(object sender, MouseEventArgs e) {
            Stop();
        }
        private void X_R_MouseDown(object sender, MouseEventArgs e) {
            PointMove(0, false);
        }
        private void X_R_MouseUp(object sender, MouseEventArgs e) {
            Stop();
        }
        #endregion

        #region Y点动
        private void Y_A_MouseDown(object sender, MouseEventArgs e) {
            PointMove(1, true);
        }
        private void Y_A_MouseUp(object sender, MouseEventArgs e) {
            Stop();
        }
        private void Y_R_MouseDown(object sender, MouseEventArgs e) {
            PointMove(1, false);
        }
        private void Y_R_MouseUp(object sender, MouseEventArgs e) {
            Stop();
        }
        #endregion

        #region Z点动
        private void Z_A_MouseDown(object sender, MouseEventArgs e) {
            PointMove(2, true);
        }
        private void Z_A_MouseUp(object sender, MouseEventArgs e) {
            Stop();
        }
        private void Z_R_MouseDown(object sender, MouseEventArgs e) {
            PointMove(2, false);
        }
        private void Z_R_MouseUp(object sender, MouseEventArgs e) {
            Stop();
        }
        #endregion

        private void bt_Run_Click(object sender, EventArgs e) {
            
            try {

                DialogResult result = MessageBox.Show("请注意批头等硬件是否处理好，否则发生碰撞","提示", MessageBoxButtons.OKCancel);
                if (result == DialogResult.OK) {
                    
                    bt_Run.Enabled = false;
                    Task.Run(()=> {

                        int xp = 0, yp = 0, zp = 0;

                        if (EnableScrewsLeadChange) {

                            double ratio = 1000.0;
                            double x = double.Parse(config.ScrewsXLead);
                            double y = double.Parse(config.ScrewsYLead);
                            double z = double.Parse(config.ScrewsZLead);
                            int countz = int.Parse(config.PulseNumber);

                            double x_1 = double.Parse(tb_X.Text);
                            double y_1 = double.Parse(tb_Y.Text);
                            double z_1 = double.Parse(tb_Z.Text);

                            xp = Convert.ToInt32(x_1 * countz / x / ratio);
                            yp = Convert.ToInt32(y_1 * countz / y / ratio);
                            zp = Convert.ToInt32(z_1 * countz / z / ratio);

                        } else {

                            xp = int.Parse(tb_X.Text);
                            yp = int.Parse(tb_Y.Text);
                            zp = int.Parse(tb_Z.Text);
                        }

                        if (Driver != null) {

                            Driver.GetSafeMove(
                                new ParamValue("XPosition", xp),
                                new ParamValue("YPosition", yp),
                                new ParamValue("ZPosition", zp)
                                );
                        }

                        //移动完成给使能
                        bt_Run.Invoke(new Action(()=> {
                            bt_Run.Enabled = true;
                        }));
                    });
                }
            }
            catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
            }
        }
        private void bt_Bind_Click(object sender, EventArgs e) {

            if (!string.IsNullOrEmpty(cb_ID.Text) 
                && !string.IsNullOrEmpty(cb_Product.Text)
                && !string.IsNullOrEmpty(tb_Desc.Text)) {

                //先加载空间坐标
                var database = tools.GetDatabaseDriver();

                //更新或者新增坐标
                MessageBoxButtons messButton = MessageBoxButtons.OKCancel;
                var result = MessageBox.Show($"请确认:\n\r" +
                $"机种名:{cb_Product.Text}\n\r" +
                $"锁附序号：{cb_ID.Text}\n\r" +
                $"空间坐标：{tb_X.Text}，{tb_Y.Text}，{tb_Z.Text}",
                "提示:此处机种名应当和流程配置匹配，否则运行会有异常", messButton);
                if (result == DialogResult.OK) {

                    database.UpdateAixsPoints(
                        new ParamValue("ProductCode", cb_Product.Text),
                        new ParamValue("PointsID", cb_ID.Text),
                        new ParamValue("Desc", tb_Desc.Text),
                        new ParamValue("Xp", tb_X.Text),
                        new ParamValue("Yp", tb_Y.Text),
                        new ParamValue("Zp", tb_Z.Text)
                        );
                }
            }
        }
        private void bt_LoadPoint_Click(object sender, EventArgs e) {

            try {

                if (!string.IsNullOrEmpty(cb_ID.Text)
                    && !string.IsNullOrEmpty(cb_Product.Text)) {

                    var database = tools.GetDatabaseDriver();
                    var ret = database.GetAixsPointsINFO(
                        new ParamValue("ProductCode", cb_Product.Text),
                        new ParamValue("PointsID", cb_ID.Text));
                    if (ret.Success) {

                        var temp = ret.Message.Split(':');
                        var msg = temp[1].Split(';');

                        if (EnableScrewsLeadChange) {

                            double ratio = 1000.0;
                            double x = double.Parse(config.ScrewsXLead);
                            double y = double.Parse(config.ScrewsYLead);
                            double z = double.Parse(config.ScrewsZLead);
                            int countz = int.Parse(config.PulseNumber);

                            tb_X.Text = (int.Parse(msg[0])* x * ratio / countz).ToString();
                            tb_Y.Text = (int.Parse(msg[1])* y * ratio / countz).ToString();
                            tb_Z.Text = (int.Parse(msg[2])* z * ratio / countz).ToString();

                        } else {

                            tb_X.Text = msg[0];
                            tb_Y.Text = msg[1];
                            tb_Z.Text = msg[2];
                        }
                    }

                }
            }
            catch(Exception ex) {

                MessageBox.Show($"{ex}");
            }
        }
        private void bt_SetSpeed_Click(object sender, EventArgs e) {
            try {

                if (Driver != null) {

                    var speed = int.Parse(tb_Speed.Text);
                    if (speed <= 0 || speed > 30000) {
                        MessageBox.Show("速度设定超过保护值(0-30000)请重新设置");
                        return;
                    }
                    Driver.SetMoveSpeed(new ParamValue("Speed", speed));
                }
            }
            catch (Exception ex) {

                MessageBox.Show($"设置报错：{ex}");
            }
        }
        private void cb_Product_SelectedIndexChanged(object sender, EventArgs e) {

            try {
                var database = tools.GetDatabaseDriver();

                //加载所有机种
                cb_ID.Items.Clear();
                var ret = database.GetAixsPointsIDs(new ParamValue("ProductCode", cb_Product.Text));
                if (ret.Success) {
                    var lists = JsonConvert.DeserializeObject<List<string>>(ret.Message);
                    if (lists?.Count > 0) {

                        for (int i = 0; i < lists.Count; i++) {
                            cb_ID.Items.Add(lists[i]);
                        }
                    }
                }
            }
            catch (Exception ex) {
                MessageBox.Show($"{ex}");
            }
        }
        private void cb_ID_SelectedIndexChanged(object sender, EventArgs e) {

            try {

                var database = tools.GetDatabaseDriver();
                var ret = database.GetAixsPointsINFO(
                    new ParamValue("ProductCode", cb_Product.Text),
                    new ParamValue("PointsID", cb_ID.Text)
                    );
                if (ret.Success) {

                    var msgs = ret.Message.Split(':');
                    tb_Desc.Text = msgs[0];
                }
            } 
            catch (Exception ex) {
                MessageBox.Show($"{ex}");
            }
        }
        private void MoveDebug_Load(object sender, EventArgs e) {

            try {

                var database = tools.GetDatabaseDriver();
                tb_Speed.Text = "10000";

                //加载驱动器

                //加载所有机种
                cb_Product.Items.Clear();
                var ret = database.GetAixsPointsProduct();
                if (ret.Success) {
                    var lists = JsonConvert.DeserializeObject<List<string>>(ret.Message);
                    if (lists?.Count > 0) {

                        for (int i = 0; i < lists.Count; i++) {
                            cb_Product.Items.Add(lists[i]);
                        }
                    }
                }

                if (!string.IsNullOrWhiteSpace(config.EnableScrewsLeadChange)
                    && bool.Parse(config.EnableScrewsLeadChange)) {
                    
                    EnableScrewsLeadChange = true;
                    lb_Pulse.Text = "单位:mm";
                }
            } 
            catch (Exception ex) {
                MessageBox.Show($"{ex}");
            }
        }
    }
}
