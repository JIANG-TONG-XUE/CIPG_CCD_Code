using EvtApp.Controller;
using EvtApp.Controller.Register;
using EvtApp.modle;
using EvtApp.UiModle.SysConfig;
using Newtonsoft.Json;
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
    public partial class Drivercfg : UserControl {
        
        DriverCfgModle modle = new DriverCfgModle();

        public Drivercfg() {
            InitializeComponent();
        }

        private void dataGridView1Option1_Click(object sender, EventArgs e) {
            try {
                if (dgv_Params.SelectedRows.Count > 0) {
                    int selectedIndex = dgv_Params.SelectedRows[0].Index;
                    string[] msg = { "Add new ParamName", "Select Param Type", "Add Value" };
                    dgv_Params.Rows.Insert(selectedIndex + 1, msg);
                } else {
                    dgv_Params.Rows.Insert(0, "Add new Device");
                }
                dgv_Params.Refresh();
            } catch (Exception ex) {
                MessageBox.Show($"{ex}");
            }
        }
        private void dataGridView1Option2_Click(object sender, EventArgs e) {
            if (dgv_Params.SelectedRows.Count > 0) {
                foreach (DataGridViewRow item in dgv_Params.SelectedRows) {
                    if (!item.IsNewRow) {
                        dgv_Params.Rows.Remove(item);
                    }
                }

                dgv_Params.Refresh();
            }
        }
        private void dataGridView2Option1_Click(object sender, EventArgs e) {
            try {
                if (dgv_Drivers.SelectedRows.Count > 0) {
                    int selectedIndex = dgv_Drivers.SelectedRows[0].Index;
                    string[] msg = { "Add new ParamName", "Select Param Type", "Add Value" };
                    dgv_Drivers.Rows.Insert(selectedIndex + 1, msg);
                } else {
                    dgv_Drivers.Rows.Insert(0, "Add new Device");
                }
                dgv_Drivers.Refresh();
            } catch (Exception ex) {
                MessageBox.Show($"{ex}");
            }
        }
        private void dataGridView2Option2_Click(object sender, EventArgs e) {
            if (dgv_Drivers.SelectedRows.Count > 0) {
                foreach (DataGridViewRow item in dgv_Drivers.SelectedRows) {
                    if (!item.IsNewRow)
                    {
                        dgv_Drivers.Rows.Remove(item);
                        modle.DeleteDevice = item.Cells[0].Value.ToString();
                    }
                }
                dgv_Drivers.Refresh();
            }
        }
        private void dataGridView2_MouseClick(object sender, MouseEventArgs e) {
            
            if (e.Button == MouseButtons.Right) {
                
                int currentMouseOverRow = dgv_Drivers.HitTest(e.X, e.Y).RowIndex;
                if (currentMouseOverRow >= 0) {

                    ContextMenuStrip contextMenuStrip = new ContextMenuStrip();

                    ToolStripMenuItem option1 = new ToolStripMenuItem("添加");
                    ToolStripMenuItem option2 = new ToolStripMenuItem("删除");

                    contextMenuStrip.Items.Add(option1);
                    contextMenuStrip.Items.Add(option2);

                    option1.Click += dataGridView2Option1_Click;
                    option2.Click += dataGridView2Option2_Click;

                    contextMenuStrip.Show(dgv_Drivers, new Point(e.X, e.Y));
                }
            }
        }
        private void dataGridView1_MouseClick(object sender, MouseEventArgs e) {
            if (e.Button == MouseButtons.Right) {
                int currentMouseOverRow = dgv_Params.HitTest(e.X, e.Y).RowIndex;
                if (currentMouseOverRow >= 0) {

                    ContextMenuStrip contextMenuStrip = new ContextMenuStrip();

                    ToolStripMenuItem option1 = new ToolStripMenuItem("添加");
                    ToolStripMenuItem option2 = new ToolStripMenuItem("删除");

                    contextMenuStrip.Items.Add(option1);
                    contextMenuStrip.Items.Add(option2);

                    option1.Click += dataGridView1Option1_Click;
                    option2.Click += dataGridView1Option2_Click;

                    contextMenuStrip.Show(dgv_Params, new Point(e.X, e.Y));
                }
            }
        }
        
        private void button1_Click(object sender, EventArgs e) {
            var Device = "";
            List<ParamModel> _params = new List<ParamModel>();

            if (string.IsNullOrEmpty(cb_DriverName.Text)) {
                MessageBox.Show("请补充驱动名称");
                return;
            }

            var validDRows = dgv_Drivers.SelectedRows
            .Cast<DataGridViewRow>()
            .Where(row => row.Cells[0].Value != null);

            foreach (DataGridViewRow row in validDRows) {
                if (row.Cells[0].Value == null
                    || string.IsNullOrEmpty(row.Cells[0].Value.ToString())) {
                    MessageBox.Show("选中内容为空!");
                    return;
                } else {
                    Device = row.Cells[0].Value.ToString();
                }
            }

            if (string.IsNullOrEmpty(Device)) {
                MessageBox.Show("请选中对应的硬件!");
                return;
            }

            var validRows = dgv_Params.Rows
            .Cast<DataGridViewRow>()
            .Where(row => row.Cells[0].Value != null &&
                          row.Cells[1].Value != null &&
                          row.Cells[2].Value != null);

            foreach (var row in validRows) {
                
                var PName = row.Cells[0].Value.ToString();
                var PType = row.Cells[1].Value.ToString();
                var PValue = row.Cells[2].Value.ToString();
                
                _params.Add(new ParamModel(PName, (DataType)Enum.Parse(typeof(DataType), PType), PValue));
            }

            MessageBoxButtons messButton = MessageBoxButtons.OKCancel;
            var DriverName = $"配置硬件名：{Device}";
            var DriverType = $"对应驱动：{cb_DriverName.Text}";
            var Params = $"参数：{JsonConvert.SerializeObject(_params)}";
            
            DialogResult result = MessageBox.Show($"{DriverName}\n\r{DriverType}\n\r{Params}", "修改提示", messButton);
            if (result == DialogResult.OK) {
                //调用驱动
                modle.DriverType = cb_DriverName.Text;
                modle.SelectDevice = Device;
                modle.Params = _params;
                modle.Save = true;
            }
        }
        private void DriverConfig_Load(object sender, EventArgs e) {

            //驱动
            List<string> devs = RegisterMethods.GetAllDeriverTypes();
            for (int i = 0; i < devs.Count; i++) {
                
                cb_DriverName.Items.Add(devs[i]);
            }

            //从数据库取出驱动列表
            if (modle.Devices != null) {
                
                for (int i = 0; i < modle.Devices.Count; i++) {
                    var device = modle.Devices[i];
                    dgv_Drivers.Rows.Add(device);
                }
            }
        }
        private void cb_DriverName_SelectedIndexChanged(object sender, EventArgs e) {
            
            //Load Params
            if (!string.IsNullOrEmpty(cb_DriverName.Text)) {

                dgv_Params.Rows.Clear();
                var items = cb_DriverName.Text.Split(';');
                List<ParamModel> ret = RegisterMethods.GetParameterInfo(items[1].Trim());
                if (ret.Count > 0) {
                    for (int i = 0; i < ret.Count; i++) {
                        object[] rowValues = { ret[i].Identify, ret[i].DataType.ToString(), ret[i].Value };
                        dgv_Params.Rows.Add(rowValues);
                    }
                }
            }
        }
        private void DgvDrivers_SelectionChanged(object sender, EventArgs e) {
            
            var validDRows = dgv_Drivers.SelectedRows
            .Cast<DataGridViewRow>()
            .Where(row => row.Cells[0].Value != null);

            foreach (DataGridViewRow row in validDRows) {
                if (row.Cells[0].Value == null
                    || string.IsNullOrEmpty(row.Cells[0].Value.ToString())) {
                    MessageBox.Show("选中内容为空!");
                    return;
                } else {
                    modle.SelectDevice = row.Cells[0].Value.ToString();
                }
            }

            if (modle.Params != null) {
                dgv_Params.Rows.Clear();

                for (int i = 0; i < modle.Params.Count; i++) {
                    object[] rowValues = { modle.Params[i].Identify,
                    modle.Params[i].DataType.ToString(),
                    modle.Params[i].Value            
                    };

                    dgv_Params.Rows.Add(rowValues);
                }
            }
        }
    }
}
