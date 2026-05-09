using EvtApp.Controller;
using EvtApp.Controller.Register;
using EvtApp.UiModle.DtweekModle;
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

namespace EvtApp.Ui.Dwteek {
    public partial class DriverTools : UserControl {
        
        DriverToolsModle modle = new DriverToolsModle();
       
        public DriverTools() {

            InitializeComponent();
        }

        private void DriverTools_Load(object sender, EventArgs e) {
            
            if (modle.Devices != null) {
                for (int i = 0; i < modle.Devices.Count; i++) {
                    dgv_Drivers.Rows.Add(modle.Devices[i]);
                }
            }
        }

        private void bt_Clerar_Click(object sender, EventArgs e) {
            tb_GetValue.Text = "";
        }

        private void bt_Connect_Click(object sender, EventArgs e) {
            if (modle.SelectDriver != null) {
                if (!modle.SelectDriver.Driver.Connected) {
                    modle.SelectDriver.Driver.Connect();
                }

                bt_Connect.Enabled = false;
                bt_DisConnect.Enabled = true;
            }
        }

        private void bt_DisConnect_Click(object sender, EventArgs e) {
            bt_DisConnect.Enabled = false;
            bt_Connect.Enabled = true;
        }

        private void bt_Run_Click(object sender, EventArgs e) {
            try {
                if (modle.SelectDriver != null) {
                    List<ParamModel> _params = new List<ParamModel>();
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

                    modle.RunCmd = JsonConvert.SerializeObject(_params);
                    tb_GetValue.Text = modle.ReslutMsg;
                }
            }
            catch (Exception ex) {
                MessageBox.Show($"调试异常：{ex.Message};{ex.StackTrace}");
            }
        }

        private void dgv_Drivers_SelectionChanged(object sender, EventArgs e) {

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

            dgv_DriverHandles.Rows.Clear();
            for (int i = 0; i < modle.Drivers.Count; i++) {
                dgv_DriverHandles.Rows.Add(modle.Drivers[i]);
            }

        }

        private void dgv_Handles_SelectionChanged(object sender, EventArgs e) {
            
            var validDRows = dgv_DriverHandles.SelectedRows
                .Cast<DataGridViewRow>()
                .Where(row => row.Cells[0].Value != null);

            foreach (DataGridViewRow row in validDRows) {
                if (row.Cells[0].Value == null
                    || string.IsNullOrEmpty(row.Cells[0].Value.ToString())) {
                    MessageBox.Show("选中内容为空!");
                    return;
                } else {
                    var Driver = row.Cells[0].Value.ToString();
                    if (!string.IsNullOrEmpty(Driver)) {
                        dgv_Params.Rows.Clear();
                        List<ParamModel> ret = RegisterMethods.GetDriverHandles(Driver);
                        if (ret.Count > 0) {
                            for (int i = 0; i < ret.Count; i++) {
                                object[] rowValues = { ret[i].Identify, ret[i].DataType.ToString(), ret[i].Value };
                                dgv_Params.Rows.Add(rowValues);
                            }
                        }

                        modle.Handle = Driver;
                    }
                }
            }
        }   
    }
}
