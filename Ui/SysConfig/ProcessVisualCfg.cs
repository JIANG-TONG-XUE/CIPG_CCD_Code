using EvtApp.Controller;
using EvtApp.Controller.Register;
using EvtApp.UiModle.SysConfig;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace EvtApp.Ui.SysConfig {
    public partial class ProcessVisualCfg : UserControl {
        private readonly ProcessModle modle = new ProcessModle();
        private readonly List<VisualStep> steps = new List<VisualStep>();
        private VisualStep selectedStep;
        private VisualStep copyStep;
        private bool updatingEditor;
        private ContextMenuStrip nodeMenu;

        public ProcessVisualCfg() {
            InitializeComponent();
            Load += ProcessVisualCfg_Load;
        }

        private void ProcessVisualCfg_Load(object sender, EventArgs e) {
            if (nodeMenu == null) {
                nodeMenu = new ContextMenuStrip();
                nodeMenu.Items.Add("复制", null, btCopy_Click);
                nodeMenu.Items.Add("粘贴", null, btPaste_Click);
                nodeMenu.Items.Add("删除", null, btDelete_Click);
            }
            if (mainSplit != null) {
                mainSplit.SplitterDistance = 250;
            }
            if (workSplit != null) {
                workSplit.SplitterDistance = 540;
            }
            LoadStationTypes();
            LoadHandlers(null);
            LoadProductCodes();
            SetEditorEnabled(false);
        }

        private void LoadStationTypes() {
            cbStationType.Items.Clear();
            foreach (StationType type in Enum.GetValues(typeof(StationType))) {
                if (type != StationType.Unknow) {
                    cbStationType.Items.Add(type.ToString());
                }
            }
        }

        private void LoadProductCodes() {
            cbProductCode.Items.Clear();
            List<string> products = modle.ProductCodes;
            if (products == null) {
                return;
            }
            foreach (string product in products) {
                cbProductCode.Items.Add(product);
            }
        }

        private void LoadHandlers(StationType? stationType) {
            lbHandlers.Items.Clear();
            cbHandles.Items.Clear();
            foreach (ProcessHandler handler in RegisterMethods.ProcessHandlers) {
                bool match = !stationType.HasValue || ((int)stationType.Value & (int)handler.StationType) > 0;
                if (match) {
                    lbHandlers.Items.Add(handler.HandlerName);
                }
                cbHandles.Items.Add(handler.HandlerName);
            }
        }

        private void cbStationType_SelectedIndexChanged(object sender, EventArgs e) {
            StationType parsed;
            if (Enum.TryParse<StationType>(cbStationType.Text, out parsed)) {
                LoadHandlers(parsed);
            }
        }

        private void cbProductCode_SelectedIndexChanged(object sender, EventArgs e) {
            if (string.IsNullOrEmpty(cbProductCode.Text)) {
                return;
            }
            modle.SelectProductCode = cbProductCode.Text;
            tbProductName.Text = modle.ProductName;
        }

        private void btLoadProduct_Click(object sender, EventArgs e) {
            if (string.IsNullOrEmpty(tbProductName.Text)) {
                MessageBox.Show("请先选择或输入机种名");
                return;
            }

            modle.ProductName = tbProductName.Text;
            cbProcessName.Items.Clear();
            List<string> processes = modle.Process;
            if (processes != null) {
                foreach (string process in processes) {
                    cbProcessName.Items.Add(process);
                }
            }
            if (cbProcessName.Items.Count > 0) {
                cbProcessName.SelectedIndex = 0;
            }
        }

        private void btBindProduct_Click(object sender, EventArgs e) {
            if (string.IsNullOrEmpty(cbProductCode.Text) || string.IsNullOrEmpty(tbProductName.Text)) {
                MessageBox.Show("机种料号或机种名为空");
                return;
            }

            DialogResult result = MessageBox.Show(
                $"是否绑定机种: {cbProductCode.Text} -> {tbProductName.Text}", "提示", MessageBoxButtons.OKCancel);
            if (result != DialogResult.OK) {
                return;
            }

            modle.SelectProductCode = cbProductCode.Text;
            modle.ProductName = tbProductName.Text;
            modle.BtCommit = true;
            LoadProductCodes();
        }

        private void btCopyProduct_Click(object sender, EventArgs e) {
            if (string.IsNullOrEmpty(cbProductCode.Text)) {
                MessageBox.Show("请先选择源料号");
                return;
            }

            modle.SelectProductCode = cbProductCode.Text;
            string sourceProductName = modle.ProductName;
            if (string.IsNullOrEmpty(sourceProductName)) {
                MessageBox.Show("源料号未绑定机种名");
                return;
            }

            using (Form dialog = new Form()) {
                dialog.Text = "复制机种";
                dialog.Size = new Size(420, 240);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;

                Label lblSource = new Label() {
                    Text = $"源机种：{sourceProductName} ({cbProductCode.Text})",
                    Location = new Point(20, 15),
                    Size = new Size(360, 20),
                    ForeColor = Color.FromArgb(56, 66, 82)
                };

                Label lblNewName = new Label() {
                    Text = "新机种名：",
                    Location = new Point(20, 50),
                    Size = new Size(80, 20),
                    ForeColor = Color.FromArgb(56, 66, 82)
                };
                TextBox tbNewName = new TextBox() {
                    Location = new Point(110, 48),
                    Size = new Size(260, 21)
                };

                Label lblNewCode = new Label() {
                    Text = "新料号：",
                    Location = new Point(20, 85),
                    Size = new Size(80, 20),
                    ForeColor = Color.FromArgb(56, 66, 82)
                };
                TextBox tbNewCode = new TextBox() {
                    Location = new Point(110, 83),
                    Size = new Size(260, 21)
                };

                Button btnOk = new Button() {
                    Text = "确定",
                    DialogResult = DialogResult.OK,
                    Location = new Point(110, 130),
                    Size = new Size(80, 29)
                };
                Button btnCancel = new Button() {
                    Text = "取消",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(220, 130),
                    Size = new Size(80, 29)
                };

                dialog.Controls.Add(lblSource);
                dialog.Controls.Add(lblNewName);
                dialog.Controls.Add(tbNewName);
                dialog.Controls.Add(lblNewCode);
                dialog.Controls.Add(tbNewCode);
                dialog.Controls.Add(btnOk);
                dialog.Controls.Add(btnCancel);
                dialog.AcceptButton = btnOk;
                dialog.CancelButton = btnCancel;

                if (dialog.ShowDialog(this) != DialogResult.OK) {
                    return;
                }

                string newProductName = tbNewName.Text.Trim();
                string newProductCode = tbNewCode.Text.Trim();

                if (string.IsNullOrEmpty(newProductName) || string.IsNullOrEmpty(newProductCode)) {
                    MessageBox.Show("新机种名和新料号不能为空");
                    return;
                }

                List<string> existingCodes = modle.ProductCodes;
                if (existingCodes != null && existingCodes.Contains(newProductCode)) {
                    MessageBox.Show("新料号已存在，请更换");
                    return;
                }

                CopyProductData(sourceProductName, newProductName, newProductCode);
            }
        }

        private void CopyProductData(string sourceName, string newName, string newCode) {
            modle.ProductName = sourceName;
            List<string> processes = modle.Process;
            if (processes == null || processes.Count == 0) {
                MessageBox.Show("源机种没有流程数据");
                return;
            }

            int totalSteps = 0;

            foreach (string processName in processes) {
                modle.SelectProcessName = processName;
                List<string> stepNames = modle.Steps;
                if (stepNames == null || stepNames.Count == 0) {
                    continue;
                }

                for (int i = 0; i < stepNames.Count; i++) {
                    modle.SelectStep = stepNames[i];
                    modle.StepIndex = i;
                    modle.ProductName = newName;
                    modle.SelectProcessName = processName;
                    modle.BtSave = true;
                    totalSteps++;
                    modle.ProductName = sourceName;
                }
            }

            modle.SelectProductCode = newCode;
            modle.ProductName = newName;
            modle.BtCommit = true;

            LoadProductCodes();
            cbProductCode.Text = newCode;
            tbProductName.Text = newName;

            cbProcessName.Items.Clear();
            modle.ProductName = newName;
            List<string> newProcesses = modle.Process;
            if (newProcesses != null) {
                foreach (string process in newProcesses) {
                    cbProcessName.Items.Add(process);
                }
            }
            if (cbProcessName.Items.Count > 0) {
                cbProcessName.SelectedIndex = 0;
            }

            MessageBox.Show($"复制完成！共复制 {processes.Count} 个流程，{totalSteps} 个步骤。");
        }

        private void btLoadProcess_Click(object sender, EventArgs e) {
            if (!ValidateProcessBase(true)) {
                return;
            }
            LoadProcessSteps();
        }

        private void cbProcessName_SelectedIndexChanged(object sender, EventArgs e) {
            if (string.IsNullOrEmpty(cbProcessName.Text) || string.IsNullOrEmpty(tbProductName.Text)) {
                return;
            }
            LoadProcessSteps();
        }

        private void btNewProcess_Click(object sender, EventArgs e) {
            if (string.IsNullOrEmpty(tbProductName.Text)) {
                MessageBox.Show("请先输入机种名");
                return;
            }

            cbProcessName.Text = GetUniqueProcessName("NewProcess");
            ClearCanvas();
        }

        private string GetUniqueProcessName(string baseName) {
            string name = baseName;
            int index = 1;
            while (cbProcessName.Items.Cast<object>().Any(item => item.ToString() == name)) {
                name = baseName + index;
                index++;
            }
            return name;
        }

        private void LoadProcessSteps() {
            if (!ValidateProcessBase(false)) {
                return;
            }

            ClearCanvas();
            modle.ProductName = tbProductName.Text;
            modle.SelectProcessName = cbProcessName.Text;
            List<string> dbSteps = modle.Steps;
            if (dbSteps == null || dbSteps.Count == 0) {
                return;
            }

            foreach (string stepName in dbSteps) {
                modle.SelectStep = stepName;
                VisualStep step = new VisualStep {
                    StepName = stepName,
                    HandleName = modle.SelectHandles,
                    Desc = modle.Desc,
                    Params = ParseParams(modle.Params),
                    Saved = true
                };
                AddStep(step, steps.Count);
            }
            RefreshStepIndexes();
            if (steps.Count > 0) {
                SelectStep(steps[0]);
            }
        }

        private List<ParamModel> ParseParams(string json) {
            try {
                List<ParamModel> result = JsonConvert.DeserializeObject<List<ParamModel>>(json);
                return result ?? new List<ParamModel>();
            } catch {
                return new List<ParamModel>();
            }
        }

        private void ClearCanvas() {
            selectedStep = null;
            steps.Clear();
            flowCanvas.Controls.Clear();
            ClearEditor();
        }

        private bool ValidateProcessBase(bool showMessage) {
            string message = string.Empty;
           
            if (string.IsNullOrWhiteSpace(tbProductName.Text)) {
                message += "请填写机种名\r\n";
            }
            if (string.IsNullOrWhiteSpace(cbProcessName.Text)) {
                message += "请填写流程名\r\n";
            } else if (!Regex.IsMatch(cbProcessName.Text, @"^[A-Za-z_][A-Za-z0-9_]*$")) {
                message += "流程名必须为英文、数字或下划线，且不能以数字开头\r\n";
            }

            if (!string.IsNullOrEmpty(message) && showMessage) {
                MessageBox.Show(message);
            }
            return string.IsNullOrEmpty(message);
        }

        private void lbHandlers_MouseDown(object sender, MouseEventArgs e) {
            int index = lbHandlers.IndexFromPoint(e.Location);
            if (index < 0) {
                return;
            }
            lbHandlers.SelectedIndex = index;
            lbHandlers.DoDragDrop(lbHandlers.Items[index].ToString(), DragDropEffects.Copy);
        }

        private void lbHandlers_DoubleClick(object sender, EventArgs e) {
            if (lbHandlers.SelectedItem == null) {
                return;
            }
            VisualStep step = CreateStepFromHandler(lbHandlers.SelectedItem.ToString());
            AddStep(step, steps.Count);
            SelectStep(step);
        }

        private void flowCanvas_DragEnter(object sender, DragEventArgs e) {
            SetDragEffect(e);
        }

        private void flowCanvas_DragOver(object sender, DragEventArgs e) {
            SetDragEffect(e);
        }

        private void SetDragEffect(DragEventArgs e) {
            if (e.Data.GetDataPresent(typeof(string))) {
                e.Effect = DragDropEffects.Copy;
            } else if (e.Data.GetDataPresent(typeof(VisualStep))) {
                e.Effect = DragDropEffects.Move;
            } else {
                e.Effect = DragDropEffects.None;
            }
        }

        private void flowCanvas_DragDrop(object sender, DragEventArgs e) {
            Point clientPoint = flowCanvas.PointToClient(new Point(e.X, e.Y));
            int insertIndex = GetDropIndex(clientPoint);

            if (e.Data.GetDataPresent(typeof(string))) {
                VisualStep step = CreateStepFromHandler(e.Data.GetData(typeof(string)).ToString());
                AddStep(step, insertIndex);
                SelectStep(step);
            } else if (e.Data.GetDataPresent(typeof(VisualStep))) {
                VisualStep step = e.Data.GetData(typeof(VisualStep)) as VisualStep;
                if (step != null) {
                    MoveStep(step, insertIndex);
                    SelectStep(step);
                }
            }
        }

        private int GetDropIndex(Point clientPoint) {
            for (int i = 0; i < flowCanvas.Controls.Count; i++) {
                Control control = flowCanvas.Controls[i];
                if (clientPoint.Y < control.Top + control.Height / 2) {
                    return i;
                }
            }
            return flowCanvas.Controls.Count;
        }

        private VisualStep CreateStepFromHandler(string handlerName) {
            return new VisualStep {
                StepName = GetUniqueStepName(handlerName),
                HandleName = handlerName,
                Desc = string.Empty,
                Params = GetDefaultParams(handlerName),
                Saved = false
            };
        }

        private List<ParamModel> GetDefaultParams(string handlerName) {
            List<ParamModel> source = RegisterMethods.GetProcessParams(handlerName);
            return CloneParams(source);
        }

        private List<ParamModel> CloneParams(IEnumerable<ParamModel> source) {
            List<ParamModel> result = new List<ParamModel>();
            if (source == null) {
                return result;
            }
            foreach (ParamModel param in source) {
                result.Add(new ParamModel(param.Identify, param.DataType, param.Value, param.Mapping, param.Description));
            }
            return result;
        }

        private string GetUniqueStepName(string baseName) {
            string safeName = string.IsNullOrWhiteSpace(baseName) ? "Step" : baseName.Trim();
            string name = safeName;
            int index = 1;
            while (steps.Any(step => step.StepName == name)) {
                name = safeName + "_" + index;
                index++;
            }
            return name;
        }

        private void AddStep(VisualStep step, int index) {
            Panel view = CreateStepView(step);
            step.View = view;
            if (index < 0 || index > steps.Count) {
                index = steps.Count;
            }
            steps.Insert(index, step);
            flowCanvas.Controls.Add(view);
            flowCanvas.Controls.SetChildIndex(view, index);
            ResizeStepViews();
            RefreshStepIndexes();
        }

        private Panel CreateStepView(VisualStep step) {
            Panel panel = new Panel {
                Height = 68,
                Width = Math.Max(260, flowCanvas.ClientSize.Width - 35),
                Margin = new Padding(0, 0, 0, 8),
                BackColor = Color.FromArgb(248, 251, 255),
                BorderStyle = BorderStyle.FixedSingle,
                Tag = step,
                Cursor = Cursors.Hand,
                ContextMenuStrip = nodeMenu
            };

            Label name = new Label {
                Name = "lbName",
                Location = new Point(12, 9),
                Size = new Size(panel.Width - 24, 22),
                Font = new Font("微软雅黑", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(37, 47, 65),
                AutoEllipsis = true
            };
            Label handler = new Label {
                Name = "lbHandler",
                Location = new Point(12, 36),
                Size = new Size(panel.Width - 24, 22),
                ForeColor = Color.FromArgb(94, 103, 119),
                AutoEllipsis = true
            };
            panel.Controls.Add(name);
            panel.Controls.Add(handler);

            panel.MouseDown += node_MouseDown;
            panel.MouseMove += node_MouseMove;
            name.MouseDown += nodeChild_MouseDown;
            name.MouseMove += nodeChild_MouseMove;
            handler.MouseDown += nodeChild_MouseDown;
            handler.MouseMove += nodeChild_MouseMove;
            UpdateStepView(step);
            return panel;
        }

        private void UpdateStepView(VisualStep step) {
            if (step == null || step.View == null) {
                return;
            }
            int index = steps.IndexOf(step) + 1;
            Label name = step.View.Controls["lbName"] as Label;
            Label handler = step.View.Controls["lbHandler"] as Label;
            if (name != null) {
                name.Text = index + ". " + step.StepName;
            }
            if (handler != null) {
                handler.Text = "Handle: " + step.HandleName;
            }
            step.View.BackColor = step == selectedStep ? Color.FromArgb(221, 236, 255) : Color.FromArgb(248, 251, 255);
        }

        private void node_MouseDown(object sender, MouseEventArgs e) {
            Panel panel = sender as Panel;
            SelectStepFromControl(panel);
        }

        private void node_MouseMove(object sender, MouseEventArgs e) {
            if (e.Button != MouseButtons.Left) {
                return;
            }
            Panel panel = sender as Panel;
            StartNodeDrag(panel);
        }

        private void nodeChild_MouseDown(object sender, MouseEventArgs e) {
            Control control = sender as Control;
            SelectStepFromControl(control == null ? null : control.Parent as Panel);
        }

        private void nodeChild_MouseMove(object sender, MouseEventArgs e) {
            if (e.Button != MouseButtons.Left) {
                return;
            }
            Control control = sender as Control;
            StartNodeDrag(control == null ? null : control.Parent as Panel);
        }

        private void StartNodeDrag(Panel panel) {
            if (panel == null) {
                return;
            }
            VisualStep step = panel.Tag as VisualStep;
            if (step != null) {
                panel.DoDragDrop(step, DragDropEffects.Move);
            }
        }

        private void SelectStepFromControl(Panel panel) {
            if (panel == null) {
                return;
            }
            VisualStep step = panel.Tag as VisualStep;
            if (step != null) {
                SelectStep(step);
            }
        }

        private void MoveStep(VisualStep step, int insertIndex) {
            int oldIndex = steps.IndexOf(step);
            if (oldIndex < 0) {
                return;
            }
            if (insertIndex > oldIndex) {
                insertIndex--;
            }
            if (insertIndex < 0) {
                insertIndex = 0;
            }
            if (insertIndex >= steps.Count) {
                insertIndex = steps.Count - 1;
            }
            steps.RemoveAt(oldIndex);
            steps.Insert(insertIndex, step);
            flowCanvas.Controls.SetChildIndex(step.View, insertIndex);
            RefreshStepIndexes();
        }

        private void SelectStep(VisualStep step) {
            if (selectedStep != null && selectedStep != step) {
                UpdateSelectedFromEditor(false);
            }
            selectedStep = step;
            SetEditorEnabled(step != null);
            LoadEditor(step);
            RefreshStepIndexes();
        }

        private void LoadEditor(VisualStep step) {
            updatingEditor = true;
            try {
                if (step == null) {
                    ClearEditor();
                    return;
                }
                lblSelected.Text = "当前模块：" + step.StepName;
                tbStepName.Text = step.StepName;
                cbHandles.Text = step.HandleName;
                tbDesc.Text = step.Desc;
                PopulateParamGrid(step.Params);
            } finally {
                updatingEditor = false;
            }
        }

        private void ClearEditor() {
            updatingEditor = true;
            try {
                lblSelected.Text = "未选择模块";
                tbStepName.Text = string.Empty;
                cbHandles.Text = string.Empty;
                tbDesc.Text = string.Empty;
                dgvParams.Rows.Clear();
                SetEditorEnabled(false);
            } finally {
                updatingEditor = false;
            }
        }

        private void SetEditorEnabled(bool enabled) {
            tbStepName.Enabled = enabled;
            cbHandles.Enabled = enabled;
            tbDesc.Enabled = enabled;
            dgvParams.Enabled = enabled;
            btSaveSelected.Enabled = enabled;
            btCopy.Enabled = enabled;
            btDelete.Enabled = enabled;
            btPaste.Enabled = copyStep != null;
        }

        private void PopulateParamGrid(List<ParamModel> parameters) {
            dgvParams.Rows.Clear();
            if (parameters == null) {
                return;
            }
            foreach (ParamModel param in parameters) {
                dgvParams.Rows.Add(param.Identify, param.DataType.ToString(), param.Value);
            }
        }

        private void editorValue_Changed(object sender, EventArgs e) {
            if (updatingEditor || selectedStep == null) {
                return;
            }
            UpdateSelectedFromEditor(false);
            UpdateStepView(selectedStep);
        }

        private void cbHandles_SelectedIndexChanged(object sender, EventArgs e) {
            if (updatingEditor || selectedStep == null) {
                return;
            }
            selectedStep.HandleName = cbHandles.Text;
            selectedStep.Params = GetDefaultParams(cbHandles.Text);
            PopulateParamGrid(selectedStep.Params);
            UpdateStepView(selectedStep);
        }

        private void dgvParams_CellValueChanged(object sender, DataGridViewCellEventArgs e) {
            if (!updatingEditor) {
                UpdateSelectedFromEditor(false);
            }
        }

        private void dgvParams_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e) {
            if (!updatingEditor) {
                UpdateSelectedFromEditor(false);
            }
        }

        private bool UpdateSelectedFromEditor(bool showMessage) {
            if (selectedStep == null) {
                return true;
            }

            string message = string.Empty;
            string stepName = tbStepName.Text.Trim();
            if (string.IsNullOrEmpty(stepName)) {
                message += "步骤名为空\r\n";
            }
            if (string.IsNullOrEmpty(cbHandles.Text)) {
                message += "操作方法为空\r\n";
            }
            if (string.IsNullOrWhiteSpace(tbDesc.Text))
            {
                message += "请填写步骤描述\r\n";
            }

            List<ParamModel> parameters = ReadParamsFromGrid(ref message);
            if (!string.IsNullOrEmpty(message)) {
                if (showMessage) {
                    MessageBox.Show(message);
                }
                return false;
            }

            selectedStep.StepName = stepName;
            selectedStep.HandleName = cbHandles.Text;
            selectedStep.Desc = tbDesc.Text;
            selectedStep.Params = parameters;
            UpdateStepView(selectedStep);
            return true;
        }

        private List<ParamModel> ReadParamsFromGrid(ref string message) {
            List<ParamModel> parameters = new List<ParamModel>();
            foreach (DataGridViewRow row in dgvParams.Rows) {
                if (row.IsNewRow) {
                    continue;
                }

                object nameValue = row.Cells[0].Value;
                object typeValue = row.Cells[1].Value;
                object dataValue = row.Cells[2].Value;
                if (nameValue == null && typeValue == null && dataValue == null) {
                    continue;
                }
                if (nameValue == null || typeValue == null) {
                    message += "参数名称或类型为空\r\n";
                    continue;
                }

                DataType parsed;
                if (!Enum.TryParse<DataType>(typeValue.ToString(), out parsed)) {
                    message += "参数类型不正确: " + typeValue + "\r\n";
                    continue;
                }

                parameters.Add(new ParamModel(nameValue.ToString(), parsed, dataValue == null ? string.Empty : dataValue.ToString()));
            }
            return parameters;
        }

        private void btSaveSelected_Click(object sender, EventArgs e) {
            if (!ValidateProcessBase(true) || !UpdateSelectedFromEditor(true)) {
                return;
            }
            if (!ValidateStepNames(true)) {
                return;
            }
            SaveStep(selectedStep, steps.IndexOf(selectedStep));
            MessageBox.Show("当前模块保存完成");
        }

        private void btSaveAll_Click(object sender, EventArgs e) {
            if (!ValidateProcessBase(true) || !UpdateSelectedFromEditor(true)) {
                return;
            }
            if (steps.Count == 0) {
                MessageBox.Show("请先拖拽模块到流程画布");
                return;
            }
            if (!ValidateStepNames(true)) {
                return;
            }

            DialogResult result = MessageBox.Show(
                $"是否保存流程 {tbProductName.Text}->{cbProcessName.Text} 的 {steps.Count} 个模块", "提示", MessageBoxButtons.OKCancel);
            if (result != DialogResult.OK) {
                return;
            }

            for (int i = 0; i < steps.Count; i++) {
                SaveStep(steps[i], i);
            }
            if (!cbProcessName.Items.Cast<object>().Any(item => item.ToString() == cbProcessName.Text)) {
                cbProcessName.Items.Add(cbProcessName.Text);
            }
            RefreshStepIndexes();
            MessageBox.Show("流程保存完成");
        }

        private bool ValidateStepNames(bool showMessage) {
            var empty = steps.FirstOrDefault(step => string.IsNullOrWhiteSpace(step.StepName));
            if (empty != null) {
                if (showMessage) {
                    MessageBox.Show("存在空步骤名");
                }
                return false;
            }

            var duplicate = steps.GroupBy(step => step.StepName).FirstOrDefault(group => group.Count() > 1);
            if (duplicate != null) {
                if (showMessage) {
                    MessageBox.Show("步骤名重复: " + duplicate.Key);
                }
                return false;
            }
            return true;
        }

        private void SaveStep(VisualStep step, int index) {
            modle.ProductName = tbProductName.Text;
            modle.SelectProductCode = cbProductCode.Text;
            modle.SelectProcessName = cbProcessName.Text;
            modle.SelectStep = step.StepName;
            modle.StepIndex = index;
            modle.SelectHandles = step.HandleName;
            modle.Desc = step.Desc;
            modle.Params = JsonConvert.SerializeObject(step.Params ?? new List<ParamModel>());
            modle.BtSave = true;
            step.Saved = true;
        }

        private void btCopy_Click(object sender, EventArgs e) {
            if (selectedStep == null) {
                MessageBox.Show("请先选择需要复制的模块");
                return;
            }
            copyStep = selectedStep.Clone();
            btPaste.Enabled = true;
        }

        private void btPaste_Click(object sender, EventArgs e) {
            if (copyStep == null) {
                MessageBox.Show("没有可粘贴的模块");
                return;
            }
            VisualStep clone = copyStep.Clone();
            clone.StepName = GetUniqueStepName(copyStep.StepName + "_Copy");
            clone.Saved = false;
            int index = selectedStep == null ? steps.Count : steps.IndexOf(selectedStep) + 1;
            AddStep(clone, index);
            SelectStep(clone);
        }

        private void btDelete_Click(object sender, EventArgs e) {
            if (selectedStep == null) {
                MessageBox.Show("请先选择需要删除的模块");
                return;
            }

            DialogResult result = MessageBox.Show("是否删除模块: " + selectedStep.StepName, "提示", MessageBoxButtons.OKCancel);
            if (result != DialogResult.OK) {
                return;
            }

            VisualStep deleting = selectedStep;
            int oldIndex = steps.IndexOf(deleting);
            if (deleting.Saved && !string.IsNullOrEmpty(cbProcessName.Text)) {
                modle.SelectProcessName = cbProcessName.Text;
                modle.DeleteStpes = deleting.StepName;
            }

            steps.Remove(deleting);
            flowCanvas.Controls.Remove(deleting.View);
            deleting.View.Dispose();
            selectedStep = null;
            if (steps.Count > 0) {
                SelectStep(steps[Math.Min(oldIndex, steps.Count - 1)]);
            } else {
                ClearEditor();
            }
            RefreshStepIndexes();
        }

        private void flowCanvas_MouseDown(object sender, MouseEventArgs e) {
            if (e.Button == MouseButtons.Left && flowCanvas.GetChildAtPoint(e.Location) == null) {
                selectedStep = null;
                ClearEditor();
                RefreshStepIndexes();
            }
        }

        private void flowCanvas_Resize(object sender, EventArgs e) {
            ResizeStepViews();
        }

        private void ResizeStepViews() {
            int width = Math.Max(260, flowCanvas.ClientSize.Width - 35);
            foreach (VisualStep step in steps) {
                if (step.View == null) {
                    continue;
                }
                step.View.Width = width;
                foreach (Control child in step.View.Controls) {
                    child.Width = width - 24;
                }
            }
        }

        private void RefreshStepIndexes() {
            foreach (VisualStep step in steps) {
                UpdateStepView(step);
            }
        }

        private class VisualStep {
            public string StepName { get; set; }
            public string HandleName { get; set; }
            public string Desc { get; set; }
            public List<ParamModel> Params { get; set; }
            public bool Saved { get; set; }
            public Panel View { get; set; }

            public VisualStep Clone() {
                return new VisualStep {
                    StepName = StepName,
                    HandleName = HandleName,
                    Desc = Desc,
                    Params = CloneParamList(Params),
                    Saved = false
                };
            }

            private static List<ParamModel> CloneParamList(IEnumerable<ParamModel> source) {
                List<ParamModel> result = new List<ParamModel>();
                if (source == null) {
                    return result;
                }
                foreach (ParamModel param in source) {
                    result.Add(new ParamModel(param.Identify, param.DataType, param.Value, param.Mapping, param.Description));
                }
                return result;
            }
        }
    }
}
