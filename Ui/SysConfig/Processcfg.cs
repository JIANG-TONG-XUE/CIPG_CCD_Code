using EvtApp.Controller;
using EvtApp.Controller.Register;
using EvtApp.modle.Common;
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

    public partial class Processcfg : UserControl {

        ProcessModle modle = new ProcessModle();

        public Processcfg() {
            InitializeComponent();
        }

        #region 主界面加载事件
        private void Processcfg_Load(object sender, EventArgs e) {
            
            for (int i = 0; i < RegisterMethods.ProcessHandlers.Count; i++) {
                cb_Handles.Items.Add(RegisterMethods.ProcessHandlers[i].HandlerName);
            }

            if (modle.ProductCodes != null ) {
                for (int i = 0; i< modle.ProductCodes.Count; i++) {
                    cb_ProductCode.Items.Add(modle.ProductCodes[i]);
                }
            }

            cb_Station_Type.Items.Clear();

            cb_Station_Type.Items.Add($"{StationType.Common}");
            cb_Station_Type.Items.Add($"{StationType.RobotScrew}");
            cb_Station_Type.Items.Add($"{StationType.AOI}");
            cb_Station_Type.Items.Add($"{StationType.MultiAxesScrew}");
            cb_Station_Type.Items.Add($"{StationType.LeakTest}");
            cb_Station_Type.Items.Add($"{StationType.Mes}");
            cb_Station_Type.Items.Add($"{StationType.ScrewData}");
            cb_Station_Type.Items.Add($"{StationType.H5uPlc}");
            cb_Station_Type.Items.Add($"{StationType.Robot}");
            cb_Station_Type.Items.Add($"{StationType.Glink}");
            cb_Station_Type.Items.Add($"{StationType.Labeling}");
            cb_Station_Type.Items.Add($"{StationType.EmiMb}");
            cb_Station_Type.Items.Add($"{StationType.CoverPlate}");
            cb_Station_Type.Items.Add($"{StationType.HumanStation}");
            cb_Station_Type.Items.Add($"{StationType.AutoReverseStation}");
            cb_Station_Type.Items.Add($"{StationType.PumpingStation}");
            cb_Station_Type.Items.Add($"{StationType.SmtHandle}");
        }
        #endregion

        #region 文本框事件
        private void cb_Handles_SelectedIndexChanged(object sender, EventArgs e) {
            dgv_Params.Rows.Clear();
            List<ParamModel> ret = RegisterMethods.GetProcessParams(cb_Handles.Text);
            if (ret.Count > 0) {
                for (int i = 0; i < ret.Count; i++) {
                    object[] rowValues = { ret[i].Identify, ret[i].DataType.ToString(), ret[i].Value };
                    dgv_Params.Rows.Add(rowValues);
                }
            }
        }
        private void cb_ProductCode_SelectedIndexChanged(object sender, EventArgs e) {
            modle.SelectProductCode = cb_ProductCode.Text;
            cb_ProductName.Text = modle.ProductName;
        }
        #endregion

        #region 业务流程鼠标事件
        private void dgv_ProcessDelete_Click(object sender, EventArgs e) {
            if (dgv_Process.SelectedRows.Count > 0) {
                foreach (DataGridViewRow item in dgv_Process.SelectedRows) {
                    if (!item.IsNewRow) {
                        dgv_Process.Rows.Remove(item);
                        //modle.DeleteDevice = item.Cells[0].Value.ToString();
                    }
                }
                dgv_Process.Refresh();
            }
        }
        private void Process_MouseClick(object sender, MouseEventArgs e) {
            if (e.Button == MouseButtons.Right) {
                int currentMouseOverRow = dgv_Process.HitTest(e.X, e.Y).RowIndex;
                if (currentMouseOverRow >= 0) {

                    ContextMenuStrip contextMenuStrip = new ContextMenuStrip();
                    ToolStripMenuItem delete = new ToolStripMenuItem("删除");

                    contextMenuStrip.Items.Add(delete);
                    delete.Click += dgv_ProcessDelete_Click;

                    contextMenuStrip.Show(dgv_Process, new Point(e.X, e.Y));
                }
            }
        }
        #endregion

        #region 步骤流程鼠标事件
        private void dgv_StepsAdd_Click(object sender, EventArgs e) {
            
            if (dgv_Steps.SelectedRows.Count > 0) {
                
                int selectedIndex = dgv_Steps.SelectedRows[0].Index;
                string[] msg = { "Add new Steps"};
                modle.InsertStepsIndex = selectedIndex;
                dgv_Steps.Rows.Insert(selectedIndex + 1, msg);
                dgv_Steps.Refresh();
            }
        }
        private void dgv_StepsDelete_Click(object sender, EventArgs e) {
            
            if (dgv_Steps.SelectedRows.Count > 0) {
                foreach (DataGridViewRow item in dgv_Steps.SelectedRows) {
                    if (!item.IsNewRow) {

                        dgv_Steps.Rows.Remove(item);
                        modle.DeleteStpes = item.Cells[0].Value.ToString();
                    }
                }
                dgv_Steps.Refresh();
            }
        }
        private void Steps_MouseClick(object sender, MouseEventArgs e) {
            
            if (e.Button == MouseButtons.Right) {
                int currentMouseOverRow = dgv_Steps.HitTest(e.X, e.Y).RowIndex;
                if (currentMouseOverRow >= 0) {

                    ContextMenuStrip contextMenuStrip = new ContextMenuStrip();
                    ToolStripMenuItem delete = new ToolStripMenuItem("删除");
                    ToolStripMenuItem add = new ToolStripMenuItem("添加");
                    
                    delete.Click += dgv_StepsDelete_Click;
                    add.Click += dgv_StepsAdd_Click;

                    contextMenuStrip.Items.Add(delete);
                    contextMenuStrip.Items.Add(add);
                    contextMenuStrip.Show(dgv_Steps, new Point(e.X, e.Y));
                }
            }
        }
        #endregion

        #region 按钮事件
        private void bt_Commit_Click(object sender, EventArgs e) {

            if (string.IsNullOrEmpty(cb_ProductName.Text)
                || string.IsNullOrEmpty(cb_ProductCode.Text)) {
                MessageBox.Show("机种或机种名为空");
                return;
            }
            
            DialogResult result = MessageBox.Show(
                $"是否提交覆盖: {cb_ProductName.Text}->{cb_ProductCode.Text}", "提示", MessageBoxButtons.OKCancel);
            if (result == DialogResult.OK) {
                
                modle.ProductName = cb_ProductName.Text;
                modle.SelectProductCode = cb_ProductCode.Text;
                modle.BtCommit = true;
            }
        }
        private void bt_Delete_Click(object sender, EventArgs e) {
            
            if (string.IsNullOrEmpty(cb_ProductCode.Text)) {
                MessageBox.Show("机种为空");
                return;
            }
            
            DialogResult result = MessageBox.Show(
                $"是否要删除改机种的配方: {cb_ProductCode.Text}", "提示", MessageBoxButtons.OKCancel);
            if (result == DialogResult.OK) {
                modle.SelectProductCode = cb_ProductCode.Text;
                modle.BtDelete = true;
            }
        }
        private void bt_copy_Click(object sender, EventArgs e) {

            if (string.IsNullOrEmpty(cb_ProductName.Text)) {
                
                MessageBox.Show($"机种名为空\n\r请选择机种，会自动加载出机种名。");
                return;
            }

            CopyProductCodeFrom codeFrom = new CopyProductCodeFrom();
            codeFrom.ShowDialog();

            DialogResult result = MessageBox.Show(
                $"是否新增挂靠机种的配方: {codeFrom.ProductCode}---》{codeFrom.ProductName}\n\r" +
                $"请注意：机种号和机种名保证正确无误\n\r" +
                $"确认后重启软件生效", "提示", MessageBoxButtons.OKCancel);
            if (result == DialogResult.OK) {
                
                //关联机种与机种名
                modle.SelectProductCode = codeFrom.ProductCode;
                modle.ProductName = codeFrom.ProductName;
                modle.BtCommit = true;

                //关联流程与机种名字
                result = MessageBox.Show(
                $"是否复制当前机种下的业务流程配置？", "提示", MessageBoxButtons.OKCancel);
                if (result == DialogResult.OK) { 
                
                }  
            }
        }
        private void bt_Load_Click(object sender, EventArgs e) {
            if (!string.IsNullOrEmpty(cb_ProductName.Text)) {
                
                modle.ProductName = cb_ProductName.Text;

                if (modle.Process != null) {
                    dgv_Process.Rows.Clear();

                    for (int i = 0; i < modle.Process.Count; i++) {
                        string[] msg = { modle.Process[i] };
                        dgv_Process.Rows.Insert(i, msg);
                    }

                    dgv_Process.Refresh();
                }
            }
        }
        private void bt_Save_Click(object sender, EventArgs e) {
            
            var msg = "";
            var process = "";
            var steps = "";
            
            List<ParamModel> _params = new List<ParamModel>();

            if (dgv_Process.SelectedRows.Count == 0) {
                msg += $"Step1:请选择对应的业务流程\n\r";
            } else {
                var validDRows = dgv_Process.SelectedRows
                .Cast<DataGridViewRow>()
                .Where(row => row.Cells[0].Value != null);
                foreach (DataGridViewRow row in validDRows) {
                    if (row.Cells[0].Value == null
                        || string.IsNullOrEmpty(row.Cells[0].Value.ToString())) {
                        msg += $"Step1:请选择对应的业务流程\n\r";
                        break;
                    } else {
                        process = row.Cells[0].Value.ToString();
                    }
                }
            }

            if (dgv_Steps.SelectedRows.Count == 0) {
                msg += "Step2:请选择对应的步骤\n\r";
            } else {
                var validDRows = dgv_Steps.SelectedRows
                .Cast<DataGridViewRow>()
                .Where(row => row.Cells[0].Value != null);

                foreach (DataGridViewRow row in validDRows) {
                    if (row.Cells[0].Value == null
                        || string.IsNullOrEmpty(row.Cells[0].Value.ToString())) {
                        msg += "Step2:请选择对应的步骤\n\r";
                        break;
                    } else {
                        steps = row.Cells[0].Value.ToString();
                    }
                } 
            }

            if (string.IsNullOrEmpty(cb_Handles.Text) 
                || string.IsNullOrEmpty(cb_ProductCode.Text)
                || string.IsNullOrEmpty(cb_ProductName.Text)) {
                msg += "Step3:请完成对应的Handle、机种号、机种名、参数\n\r";
            }


            if (!string.IsNullOrEmpty(msg)) {
                MessageBox.Show(msg);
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

            DialogResult result = MessageBox.Show(
                $"是否要修改该步骤参数", "提示", MessageBoxButtons.OKCancel);
            if (result == DialogResult.OK) {
                
                modle.SelectProcessName = process;
                modle.ProductName = cb_ProductName.Text;
                modle.SelectStep = steps;
                modle.SelectProductCode = cb_ProductCode.Text;
                modle.StepIndex = dgv_Steps.CurrentRow.Index;
                modle.SelectHandles = cb_Handles.Text;
                modle.Desc = tb_Desc.Text;
                modle.Params = JsonConvert.SerializeObject(_params);
                modle.BtSave = true;

                //var stationInfo = new StationInfoModle();
                //stationInfo.BackUpConfig = true;
            }
        }
        #endregion

        #region 表格变化事件
        private void dgv_Steps_SelectionChanged(object sender, EventArgs e) {
            try {
                if (dgv_Steps.SelectedRows.Count > 0) {
                    int rowIndex = dgv_Steps.SelectedCells[0].RowIndex;
                    if (dgv_Steps.Rows[rowIndex].Cells[0].Value != null) {
                        modle.SelectStep = dgv_Steps.Rows[rowIndex].Cells[0].Value.ToString();

                        cb_Handles.Text = modle.SelectHandles;
                        tb_Desc.Text = modle.Desc;

                        dgv_Params.Rows.Clear();

                        var list = JsonConvert.DeserializeObject<List<ParamModel>>(modle.Params);
                        if (list != null) {
                            for (int i = 0; i < list.Count; i++) {
                                string[] msg = { list[i].Identify, list[i].DataType.ToString(), list[i].Value };
                                dgv_Params.Rows.Insert(i, msg);
                            }
                        }
                    }
                }
            } catch (Exception) { 
            
            }
        }
        private void dgv_Process_SelectionChanged(object sender, EventArgs e) {
            if (dgv_Process.SelectedRows.Count > 0) {
                int rowIndex = dgv_Process.SelectedCells[0].RowIndex;
                modle.SelectProcessName = dgv_Process.Rows[rowIndex].Cells[0].Value.ToString();

                dgv_Steps.Rows.Clear();

                var list = modle.Steps;
                if (list != null) {
                    for (int i = 0; i < list.Count; i++) {
                        string[] msg = { list[i] };
                        dgv_Steps.Rows.Insert(i, msg);
                    }
                }
            }
        }
        #endregion

        private void cb_Station_Type_SelectedIndexChanged(object sender, EventArgs e) {

            var type = (StationType)Enum.Parse(typeof(StationType), cb_Station_Type.Text);
            cb_Handles.Items.Clear();
            for (int i = 0; i < RegisterMethods.ProcessHandlers.Count; i++) {
                
                if (((int)type & (int)RegisterMethods.ProcessHandlers[i].StationType) > 0) {
                    cb_Handles.Items.Add(RegisterMethods.ProcessHandlers[i].HandlerName);
                }
            }
        }
    }
}
