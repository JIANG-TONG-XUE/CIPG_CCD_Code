namespace EvtApp.Ui.SysConfig {
    partial class ProcessVisualCfg {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent() {
            this.cbProductCode = new System.Windows.Forms.ComboBox();
            this.tbProductName = new System.Windows.Forms.TextBox();
            this.cbProcessName = new System.Windows.Forms.ComboBox();
            this.btLoadProduct = new System.Windows.Forms.Button();
            this.btLoadProcess = new System.Windows.Forms.Button();
            this.btBindProduct = new System.Windows.Forms.Button();
            this.btCopyProduct = new System.Windows.Forms.Button();
            this.btNewProcess = new System.Windows.Forms.Button();
            this.btSaveAll = new System.Windows.Forms.Button();
            this.cbStationType = new System.Windows.Forms.ComboBox();
            this.lbHandlers = new System.Windows.Forms.ListBox();
            this.tbStepName = new System.Windows.Forms.TextBox();
            this.cbHandles = new System.Windows.Forms.ComboBox();
            this.tbDesc = new System.Windows.Forms.TextBox();
            this.dgvParams = new System.Windows.Forms.DataGridView();
            this.ParamName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btSaveSelected = new System.Windows.Forms.Button();
            this.btCopy = new System.Windows.Forms.Button();
            this.btPaste = new System.Windows.Forms.Button();
            this.btDelete = new System.Windows.Forms.Button();
            this.lblSelected = new System.Windows.Forms.Label();
            this.flowCanvas = new System.Windows.Forms.FlowLayoutPanel();
            this.mainSplit = new System.Windows.Forms.SplitContainer();
            this.workSplit = new System.Windows.Forms.SplitContainer();
            this.panelTop = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBoxModule = new System.Windows.Forms.GroupBox();
            this.labelTip = new System.Windows.Forms.Label();
            this.groupBoxCanvas = new System.Windows.Forms.GroupBox();
            this.panelTool = new System.Windows.Forms.Panel();
            this.groupBoxEditor = new System.Windows.Forms.GroupBox();
            this.panelEditorTop = new System.Windows.Forms.Panel();
            this.labelStepName = new System.Windows.Forms.Label();
            this.labelHandle = new System.Windows.Forms.Label();
            this.labelDesc = new System.Windows.Forms.Label();
            this.panelEditorBottom = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvParams)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mainSplit)).BeginInit();
            this.mainSplit.Panel1.SuspendLayout();
            this.mainSplit.Panel2.SuspendLayout();
            this.mainSplit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.workSplit)).BeginInit();
            this.workSplit.Panel1.SuspendLayout();
            this.workSplit.Panel2.SuspendLayout();
            this.workSplit.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.groupBoxModule.SuspendLayout();
            this.groupBoxCanvas.SuspendLayout();
            this.panelTool.SuspendLayout();
            this.groupBoxEditor.SuspendLayout();
            this.panelEditorTop.SuspendLayout();
            this.panelEditorBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbProductCode
            // 
            this.cbProductCode.FormattingEnabled = true;
            this.cbProductCode.Location = new System.Drawing.Point(82, 12);
            this.cbProductCode.Name = "cbProductCode";
            this.cbProductCode.Size = new System.Drawing.Size(170, 20);
            this.cbProductCode.TabIndex = 0;
            this.cbProductCode.SelectedIndexChanged += new System.EventHandler(this.cbProductCode_SelectedIndexChanged);
            // 
            // tbProductName
            // 
            this.tbProductName.Location = new System.Drawing.Point(330, 12);
            this.tbProductName.Name = "tbProductName";
            this.tbProductName.Size = new System.Drawing.Size(160, 21);
            this.tbProductName.TabIndex = 1;
            // 
            // cbProcessName
            // 
            this.cbProcessName.FormattingEnabled = true;
            this.cbProcessName.Location = new System.Drawing.Point(82, 46);
            this.cbProcessName.Name = "cbProcessName";
            this.cbProcessName.Size = new System.Drawing.Size(170, 20);
            this.cbProcessName.TabIndex = 2;
            this.cbProcessName.SelectedIndexChanged += new System.EventHandler(this.cbProcessName_SelectedIndexChanged);
            // 
            // btLoadProduct
            // 
            this.btLoadProduct.Location = new System.Drawing.Point(510, 9);
            this.btLoadProduct.Name = "btLoadProduct";
            this.btLoadProduct.Size = new System.Drawing.Size(86, 29);
            this.btLoadProduct.TabIndex = 3;
            this.btLoadProduct.Text = "加载机种";
            this.btLoadProduct.UseVisualStyleBackColor = true;
            this.btLoadProduct.Click += new System.EventHandler(this.btLoadProduct_Click);
            // 
            // btLoadProcess
            // 
            this.btLoadProcess.Location = new System.Drawing.Point(270, 43);
            this.btLoadProcess.Name = "btLoadProcess";
            this.btLoadProcess.Size = new System.Drawing.Size(86, 29);
            this.btLoadProcess.TabIndex = 4;
            this.btLoadProcess.Text = "加载流程";
            this.btLoadProcess.UseVisualStyleBackColor = true;
            this.btLoadProcess.Click += new System.EventHandler(this.btLoadProcess_Click);
            // 
            // btBindProduct
            // 
            this.btBindProduct.Location = new System.Drawing.Point(602, 9);
            this.btBindProduct.Name = "btBindProduct";
            this.btBindProduct.Size = new System.Drawing.Size(86, 29);
            this.btBindProduct.TabIndex = 5;
            this.btBindProduct.Text = "绑定机种";
            this.btBindProduct.UseVisualStyleBackColor = true;
            this.btBindProduct.Click += new System.EventHandler(this.btBindProduct_Click);
            // 
            // btCopyProduct
            // 
            this.btCopyProduct.Location = new System.Drawing.Point(694, 9);
            this.btCopyProduct.Name = "btCopyProduct";
            this.btCopyProduct.Size = new System.Drawing.Size(86, 29);
            this.btCopyProduct.TabIndex = 8;
            this.btCopyProduct.Text = "复制机种";
            this.btCopyProduct.UseVisualStyleBackColor = true;
            this.btCopyProduct.Click += new System.EventHandler(this.btCopyProduct_Click);
            // 
            // btNewProcess
            // 
            this.btNewProcess.Location = new System.Drawing.Point(362, 43);
            this.btNewProcess.Name = "btNewProcess";
            this.btNewProcess.Size = new System.Drawing.Size(86, 29);
            this.btNewProcess.TabIndex = 6;
            this.btNewProcess.Text = "新建流程";
            this.btNewProcess.UseVisualStyleBackColor = true;
            this.btNewProcess.Click += new System.EventHandler(this.btNewProcess_Click);
            // 
            // btSaveAll
            // 
            this.btSaveAll.Location = new System.Drawing.Point(510, 43);
            this.btSaveAll.Name = "btSaveAll";
            this.btSaveAll.Size = new System.Drawing.Size(86, 29);
            this.btSaveAll.TabIndex = 7;
            this.btSaveAll.Text = "保存流程";
            this.btSaveAll.UseVisualStyleBackColor = true;
            this.btSaveAll.Click += new System.EventHandler(this.btSaveAll_Click);
            // 
            // cbStationType
            // 
            this.cbStationType.Dock = System.Windows.Forms.DockStyle.Top;
            this.cbStationType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStationType.FormattingEnabled = true;
            this.cbStationType.Location = new System.Drawing.Point(3, 17);
            this.cbStationType.Name = "cbStationType";
            this.cbStationType.Size = new System.Drawing.Size(226, 20);
            this.cbStationType.TabIndex = 0;
            this.cbStationType.SelectedIndexChanged += new System.EventHandler(this.cbStationType_SelectedIndexChanged);
            // 
            // lbHandlers
            // 
            this.lbHandlers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbHandlers.FormattingEnabled = true;
            this.lbHandlers.IntegralHeight = false;
            this.lbHandlers.ItemHeight = 12;
            this.lbHandlers.Location = new System.Drawing.Point(3, 37);
            this.lbHandlers.Name = "lbHandlers";
            this.lbHandlers.Size = new System.Drawing.Size(226, 352);
            this.lbHandlers.TabIndex = 1;
            this.lbHandlers.MouseDown += new System.Windows.Forms.MouseEventHandler(this.lbHandlers_MouseDown);
            this.lbHandlers.DoubleClick += new System.EventHandler(this.lbHandlers_DoubleClick);
            // 
            // tbStepName
            // 
            this.tbStepName.Location = new System.Drawing.Point(62, 6);
            this.tbStepName.Name = "tbStepName";
            this.tbStepName.Size = new System.Drawing.Size(210, 21);
            this.tbStepName.TabIndex = 0;
            this.tbStepName.TextChanged += new System.EventHandler(this.editorValue_Changed);
            // 
            // cbHandles
            // 
            this.cbHandles.FormattingEnabled = true;
            this.cbHandles.Location = new System.Drawing.Point(62, 37);
            this.cbHandles.Name = "cbHandles";
            this.cbHandles.Size = new System.Drawing.Size(210, 20);
            this.cbHandles.TabIndex = 1;
            this.cbHandles.SelectedIndexChanged += new System.EventHandler(this.cbHandles_SelectedIndexChanged);
            // 
            // tbDesc
            // 
            this.tbDesc.Location = new System.Drawing.Point(62, 69);
            this.tbDesc.Name = "tbDesc";
            this.tbDesc.Size = new System.Drawing.Size(210, 21);
            this.tbDesc.TabIndex = 2;
            this.tbDesc.TextChanged += new System.EventHandler(this.editorValue_Changed);
            // 
            // dgvParams
            // 
            this.dgvParams.AllowUserToAddRows = true;
            this.dgvParams.AllowUserToDeleteRows = true;
            this.dgvParams.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvParams.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvParams.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ParamName,
            this.DataType,
            this.DataValue});
            this.dgvParams.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvParams.Location = new System.Drawing.Point(3, 148);
            this.dgvParams.Name = "dgvParams";
            this.dgvParams.RowHeadersWidth = 24;
            this.dgvParams.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvParams.Size = new System.Drawing.Size(284, 430);
            this.dgvParams.TabIndex = 0;
            this.dgvParams.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvParams_CellValueChanged);
            this.dgvParams.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgvParams_RowsRemoved);
            // 
            // ParamName
            // 
            this.ParamName.HeaderText = "参数名称";
            this.ParamName.Name = "ParamName";
            // 
            // DataType
            // 
            this.DataType.HeaderText = "参数类型";
            this.DataType.Name = "DataType";
            this.DataType.ReadOnly = true;
            // 
            // DataValue
            // 
            this.DataValue.HeaderText = "参数值";
            this.DataValue.Name = "DataValue";
            // 
            // btSaveSelected
            // 
            this.btSaveSelected.Location = new System.Drawing.Point(0, 7);
            this.btSaveSelected.Name = "btSaveSelected";
            this.btSaveSelected.Size = new System.Drawing.Size(110, 29);
            this.btSaveSelected.TabIndex = 0;
            this.btSaveSelected.Text = "保存当前模块";
            this.btSaveSelected.UseVisualStyleBackColor = true;
            this.btSaveSelected.Click += new System.EventHandler(this.btSaveSelected_Click);
            // 
            // btCopy
            // 
            this.btCopy.Location = new System.Drawing.Point(0, 4);
            this.btCopy.Name = "btCopy";
            this.btCopy.Size = new System.Drawing.Size(62, 27);
            this.btCopy.TabIndex = 0;
            this.btCopy.Text = "复制";
            this.btCopy.UseVisualStyleBackColor = true;
            this.btCopy.Click += new System.EventHandler(this.btCopy_Click);
            // 
            // btPaste
            // 
            this.btPaste.Location = new System.Drawing.Point(68, 4);
            this.btPaste.Name = "btPaste";
            this.btPaste.Size = new System.Drawing.Size(62, 27);
            this.btPaste.TabIndex = 1;
            this.btPaste.Text = "粘贴";
            this.btPaste.UseVisualStyleBackColor = true;
            this.btPaste.Click += new System.EventHandler(this.btPaste_Click);
            // 
            // btDelete
            // 
            this.btDelete.Location = new System.Drawing.Point(136, 4);
            this.btDelete.Name = "btDelete";
            this.btDelete.Size = new System.Drawing.Size(62, 27);
            this.btDelete.TabIndex = 2;
            this.btDelete.Text = "删除";
            this.btDelete.UseVisualStyleBackColor = true;
            this.btDelete.Click += new System.EventHandler(this.btDelete_Click);
            // 
            // lblSelected
            // 
            this.lblSelected.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSelected.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(66)))), ((int)(((byte)(82)))));
            this.lblSelected.Location = new System.Drawing.Point(3, 17);
            this.lblSelected.Name = "lblSelected";
            this.lblSelected.Size = new System.Drawing.Size(284, 28);
            this.lblSelected.TabIndex = 0;
            this.lblSelected.Text = "未选择模块";
            // 
            // flowCanvas
            // 
            this.flowCanvas.AllowDrop = true;
            this.flowCanvas.AutoScroll = true;
            this.flowCanvas.BackColor = System.Drawing.Color.White;
            this.flowCanvas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowCanvas.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowCanvas.Location = new System.Drawing.Point(3, 50);
            this.flowCanvas.Name = "flowCanvas";
            this.flowCanvas.Padding = new System.Windows.Forms.Padding(10);
            this.flowCanvas.Size = new System.Drawing.Size(510, 330);
            this.flowCanvas.TabIndex = 0;
            this.flowCanvas.WrapContents = false;
            this.flowCanvas.DragDrop += new System.Windows.Forms.DragEventHandler(this.flowCanvas_DragDrop);
            this.flowCanvas.DragEnter += new System.Windows.Forms.DragEventHandler(this.flowCanvas_DragEnter);
            this.flowCanvas.DragOver += new System.Windows.Forms.DragEventHandler(this.flowCanvas_DragOver);
            this.flowCanvas.MouseDown += new System.Windows.Forms.MouseEventHandler(this.flowCanvas_MouseDown);
            this.flowCanvas.Resize += new System.EventHandler(this.flowCanvas_Resize);
            // 
            // mainSplit
            // 
            this.mainSplit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(233)))), ((int)(((byte)(238)))));
            this.mainSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainSplit.Location = new System.Drawing.Point(0, 78);
            this.mainSplit.Name = "mainSplit";
            // 
            // mainSplit.Panel1
            // 
            this.mainSplit.Panel1.Controls.Add(this.groupBoxModule);
            this.mainSplit.Panel1.Padding = new System.Windows.Forms.Padding(8);
            // 
            // mainSplit.Panel2
            // 
            this.mainSplit.Panel2.Controls.Add(this.workSplit);
            this.mainSplit.Panel2.Padding = new System.Windows.Forms.Padding(8);
            this.mainSplit.Size = new System.Drawing.Size(1149, 639);
            this.mainSplit.SplitterDistance = 250;
            this.mainSplit.TabIndex = 0;
            // 
            // workSplit
            // 
            this.workSplit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(233)))), ((int)(((byte)(238)))));
            this.workSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.workSplit.Location = new System.Drawing.Point(8, 8);
            this.workSplit.Name = "workSplit";
            // 
            // workSplit.Panel1
            // 
            this.workSplit.Panel1.Controls.Add(this.groupBoxCanvas);
            // 
            // workSplit.Panel2
            // 
            this.workSplit.Panel2.Controls.Add(this.groupBoxEditor);
            this.workSplit.Size = new System.Drawing.Size(879, 623);
            this.workSplit.SplitterDistance = 540;
            this.workSplit.TabIndex = 0;
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.label3);
            this.panelTop.Controls.Add(this.cbProcessName);
            this.panelTop.Controls.Add(this.btNewProcess);
            this.panelTop.Controls.Add(this.btLoadProcess);
            this.panelTop.Controls.Add(this.btSaveAll);
            this.panelTop.Controls.Add(this.label1);
            this.panelTop.Controls.Add(this.cbProductCode);
            this.panelTop.Controls.Add(this.label2);
            this.panelTop.Controls.Add(this.tbProductName);
            this.panelTop.Controls.Add(this.btLoadProduct);
            this.panelTop.Controls.Add(this.btBindProduct);
            this.panelTop.Controls.Add(this.btCopyProduct);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Height = 78;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.panelTop.Size = new System.Drawing.Size(1149, 78);
            this.panelTop.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(66)))), ((int)(((byte)(82)))));
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 12);
            this.label1.TabIndex = 8;
            this.label1.Text = "机种料号：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(66)))), ((int)(((byte)(82)))));
            this.label2.Location = new System.Drawing.Point(270, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 12);
            this.label2.TabIndex = 9;
            this.label2.Text = "机种名：";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(66)))), ((int)(((byte)(82)))));
            this.label3.Location = new System.Drawing.Point(12, 49);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 12);
            this.label3.TabIndex = 10;
            this.label3.Text = "流程名：";
            // 
            // groupBoxModule
            // 
            this.groupBoxModule.Controls.Add(this.lbHandlers);
            this.groupBoxModule.Controls.Add(this.labelTip);
            this.groupBoxModule.Controls.Add(this.cbStationType);
            this.groupBoxModule.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxModule.Location = new System.Drawing.Point(8, 8);
            this.groupBoxModule.Name = "groupBoxModule";
            this.groupBoxModule.Padding = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.groupBoxModule.Size = new System.Drawing.Size(232, 623);
            this.groupBoxModule.TabIndex = 0;
            this.groupBoxModule.TabStop = false;
            this.groupBoxModule.Text = "模块库";
            // 
            // labelTip
            // 
            this.labelTip.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.labelTip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(99)))), ((int)(((byte)(112)))));
            this.labelTip.Location = new System.Drawing.Point(3, 389);
            this.labelTip.Name = "labelTip";
            this.labelTip.Size = new System.Drawing.Size(226, 42);
            this.labelTip.TabIndex = 2;
            this.labelTip.Text = "选择工站类型后，将模块拖到中间流程画布。";
            // 
            // groupBoxCanvas
            // 
            this.groupBoxCanvas.Controls.Add(this.flowCanvas);
            this.groupBoxCanvas.Controls.Add(this.panelTool);
            this.groupBoxCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxCanvas.Location = new System.Drawing.Point(0, 0);
            this.groupBoxCanvas.Name = "groupBoxCanvas";
            this.groupBoxCanvas.Padding = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.groupBoxCanvas.Size = new System.Drawing.Size(516, 623);
            this.groupBoxCanvas.TabIndex = 0;
            this.groupBoxCanvas.TabStop = false;
            this.groupBoxCanvas.Text = "可视化流程";
            // 
            // panelTool
            // 
            this.panelTool.Controls.Add(this.btCopy);
            this.panelTool.Controls.Add(this.btPaste);
            this.panelTool.Controls.Add(this.btDelete);
            this.panelTool.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTool.Location = new System.Drawing.Point(3, 17);
            this.panelTool.Name = "panelTool";
            this.panelTool.Size = new System.Drawing.Size(510, 33);
            this.panelTool.TabIndex = 1;
            // 
            // groupBoxEditor
            // 
            this.groupBoxEditor.Controls.Add(this.dgvParams);
            this.groupBoxEditor.Controls.Add(this.panelEditorTop);
            this.groupBoxEditor.Controls.Add(this.panelEditorBottom);
            this.groupBoxEditor.Controls.Add(this.lblSelected);
            this.groupBoxEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxEditor.Location = new System.Drawing.Point(0, 0);
            this.groupBoxEditor.Name = "groupBoxEditor";
            this.groupBoxEditor.Padding = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.groupBoxEditor.Size = new System.Drawing.Size(290, 623);
            this.groupBoxEditor.TabIndex = 0;
            this.groupBoxEditor.TabStop = false;
            this.groupBoxEditor.Text = "参数设置";
            // 
            // panelEditorTop
            // 
            this.panelEditorTop.Controls.Add(this.labelDesc);
            this.panelEditorTop.Controls.Add(this.tbDesc);
            this.panelEditorTop.Controls.Add(this.labelHandle);
            this.panelEditorTop.Controls.Add(this.cbHandles);
            this.panelEditorTop.Controls.Add(this.labelStepName);
            this.panelEditorTop.Controls.Add(this.tbStepName);
            this.panelEditorTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelEditorTop.Location = new System.Drawing.Point(3, 45);
            this.panelEditorTop.Name = "panelEditorTop";
            this.panelEditorTop.Size = new System.Drawing.Size(284, 100);
            this.panelEditorTop.TabIndex = 1;
            // 
            // labelStepName
            // 
            this.labelStepName.AutoSize = true;
            this.labelStepName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(66)))), ((int)(((byte)(82)))));
            this.labelStepName.Location = new System.Drawing.Point(0, 9);
            this.labelStepName.Name = "labelStepName";
            this.labelStepName.Size = new System.Drawing.Size(53, 12);
            this.labelStepName.TabIndex = 2;
            this.labelStepName.Text = "步骤名：";
            // 
            // labelHandle
            // 
            this.labelHandle.AutoSize = true;
            this.labelHandle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(66)))), ((int)(((byte)(82)))));
            this.labelHandle.Location = new System.Drawing.Point(0, 40);
            this.labelHandle.Name = "labelHandle";
            this.labelHandle.Size = new System.Drawing.Size(65, 12);
            this.labelHandle.TabIndex = 3;
            this.labelHandle.Text = "操作方法：";
            // 
            // labelDesc
            // 
            this.labelDesc.AutoSize = true;
            this.labelDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(66)))), ((int)(((byte)(82)))));
            this.labelDesc.Location = new System.Drawing.Point(0, 72);
            this.labelDesc.Name = "labelDesc";
            this.labelDesc.Size = new System.Drawing.Size(41, 12);
            this.labelDesc.TabIndex = 4;
            this.labelDesc.Text = "描述：";
            // 
            // panelEditorBottom
            // 
            this.panelEditorBottom.Controls.Add(this.btSaveSelected);
            this.panelEditorBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelEditorBottom.Location = new System.Drawing.Point(3, 578);
            this.panelEditorBottom.Name = "panelEditorBottom";
            this.panelEditorBottom.Size = new System.Drawing.Size(284, 42);
            this.panelEditorBottom.TabIndex = 2;
            // 
            // ProcessVisualCfg
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.Controls.Add(this.mainSplit);
            this.Controls.Add(this.panelTop);
            this.Name = "ProcessVisualCfg";
            this.Size = new System.Drawing.Size(1149, 717);
            ((System.ComponentModel.ISupportInitialize)(this.dgvParams)).EndInit();
            this.mainSplit.Panel1.ResumeLayout(false);
            this.mainSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.mainSplit)).EndInit();
            this.mainSplit.ResumeLayout(false);
            this.workSplit.Panel1.ResumeLayout(false);
            this.workSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.workSplit)).EndInit();
            this.workSplit.ResumeLayout(false);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.groupBoxModule.ResumeLayout(false);
            this.groupBoxCanvas.ResumeLayout(false);
            this.panelTool.ResumeLayout(false);
            this.groupBoxEditor.ResumeLayout(false);
            this.panelEditorTop.ResumeLayout(false);
            this.panelEditorTop.PerformLayout();
            this.panelEditorBottom.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cbProductCode;
        private System.Windows.Forms.TextBox tbProductName;
        private System.Windows.Forms.ComboBox cbProcessName;
        private System.Windows.Forms.Button btLoadProduct;
        private System.Windows.Forms.Button btLoadProcess;
        private System.Windows.Forms.Button btBindProduct;
        private System.Windows.Forms.Button btCopyProduct;
        private System.Windows.Forms.Button btNewProcess;
        private System.Windows.Forms.Button btSaveAll;
        private System.Windows.Forms.ComboBox cbStationType;
        private System.Windows.Forms.ListBox lbHandlers;
        private System.Windows.Forms.TextBox tbStepName;
        private System.Windows.Forms.ComboBox cbHandles;
        private System.Windows.Forms.TextBox tbDesc;
        private System.Windows.Forms.DataGridView dgvParams;
        private System.Windows.Forms.DataGridViewTextBoxColumn ParamName;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataType;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataValue;
        private System.Windows.Forms.Button btSaveSelected;
        private System.Windows.Forms.Button btCopy;
        private System.Windows.Forms.Button btPaste;
        private System.Windows.Forms.Button btDelete;
        private System.Windows.Forms.Label lblSelected;
        private System.Windows.Forms.FlowLayoutPanel flowCanvas;
        private System.Windows.Forms.SplitContainer mainSplit;
        private System.Windows.Forms.SplitContainer workSplit;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBoxModule;
        private System.Windows.Forms.Label labelTip;
        private System.Windows.Forms.GroupBox groupBoxCanvas;
        private System.Windows.Forms.Panel panelTool;
        private System.Windows.Forms.GroupBox groupBoxEditor;
        private System.Windows.Forms.Panel panelEditorTop;
        private System.Windows.Forms.Label labelStepName;
        private System.Windows.Forms.Label labelHandle;
        private System.Windows.Forms.Label labelDesc;
        private System.Windows.Forms.Panel panelEditorBottom;
    }
}
