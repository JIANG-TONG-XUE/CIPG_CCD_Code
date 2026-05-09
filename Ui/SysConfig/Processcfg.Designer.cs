
namespace EvtApp.Ui.SysConfig {
    partial class Processcfg {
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
            this.dgv_Process = new System.Windows.Forms.DataGridView();
            this.Process = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv_Steps = new System.Windows.Forms.DataGridView();
            this.Handles = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv_Params = new System.Windows.Forms.DataGridView();
            this.ParamName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DateType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cb_ProductName = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.bt_Commit = new System.Windows.Forms.Button();
            this.bt_Delete = new System.Windows.Forms.Button();
            this.bt_copy = new System.Windows.Forms.Button();
            this.bt_Load = new System.Windows.Forms.Button();
            this.cb_ProductCode = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.bt_Save = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cb_Station_Type = new System.Windows.Forms.ComboBox();
            this.tb_Desc = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cb_Handles = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Process)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Steps)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Params)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgv_Process
            // 
            this.dgv_Process.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Process.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Process});
            this.dgv_Process.Location = new System.Drawing.Point(6, 11);
            this.dgv_Process.Name = "dgv_Process";
            this.dgv_Process.RowTemplate.Height = 23;
            this.dgv_Process.Size = new System.Drawing.Size(182, 124);
            this.dgv_Process.TabIndex = 0;
            this.dgv_Process.SelectionChanged += new System.EventHandler(this.dgv_Process_SelectionChanged);
            this.dgv_Process.MouseClick += new System.Windows.Forms.MouseEventHandler(this.Process_MouseClick);
            // 
            // Process
            // 
            this.Process.HeaderText = "流程";
            this.Process.Name = "Process";
            this.Process.Width = 138;
            // 
            // dgv_Steps
            // 
            this.dgv_Steps.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Steps.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Handles});
            this.dgv_Steps.Location = new System.Drawing.Point(6, 141);
            this.dgv_Steps.Name = "dgv_Steps";
            this.dgv_Steps.RowTemplate.Height = 23;
            this.dgv_Steps.Size = new System.Drawing.Size(182, 306);
            this.dgv_Steps.TabIndex = 1;
            this.dgv_Steps.SelectionChanged += new System.EventHandler(this.dgv_Steps_SelectionChanged);
            this.dgv_Steps.MouseClick += new System.Windows.Forms.MouseEventHandler(this.Steps_MouseClick);
            // 
            // Handles
            // 
            this.Handles.HeaderText = "步骤";
            this.Handles.Name = "Handles";
            this.Handles.Width = 138;
            // 
            // dgv_Params
            // 
            this.dgv_Params.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Params.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ParamName,
            this.DateType,
            this.DataValue});
            this.dgv_Params.Location = new System.Drawing.Point(6, 20);
            this.dgv_Params.Name = "dgv_Params";
            this.dgv_Params.RowTemplate.Height = 23;
            this.dgv_Params.Size = new System.Drawing.Size(399, 209);
            this.dgv_Params.TabIndex = 2;
            // 
            // ParamName
            // 
            this.ParamName.HeaderText = "参数名称";
            this.ParamName.Name = "ParamName";
            this.ParamName.Width = 90;
            // 
            // DateType
            // 
            this.DateType.HeaderText = "参数类型";
            this.DateType.Name = "DateType";
            this.DateType.ReadOnly = true;
            this.DateType.Width = 80;
            // 
            // DataValue
            // 
            this.DataValue.HeaderText = "参数值";
            this.DataValue.Name = "DataValue";
            this.DataValue.Width = 180;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cb_ProductName);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.bt_Commit);
            this.groupBox1.Controls.Add(this.bt_Delete);
            this.groupBox1.Controls.Add(this.bt_copy);
            this.groupBox1.Controls.Add(this.bt_Load);
            this.groupBox1.Controls.Add(this.cb_ProductCode);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(225, 21);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(411, 99);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            // 
            // cb_ProductName
            // 
            this.cb_ProductName.Location = new System.Drawing.Point(67, 60);
            this.cb_ProductName.Name = "cb_ProductName";
            this.cb_ProductName.Size = new System.Drawing.Size(159, 21);
            this.cb_ProductName.TabIndex = 14;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 63);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 12);
            this.label3.TabIndex = 13;
            this.label3.Text = "机种名：";
            // 
            // bt_Commit
            // 
            this.bt_Commit.Location = new System.Drawing.Point(321, 55);
            this.bt_Commit.Name = "bt_Commit";
            this.bt_Commit.Size = new System.Drawing.Size(75, 29);
            this.bt_Commit.TabIndex = 12;
            this.bt_Commit.Text = "提交";
            this.bt_Commit.UseVisualStyleBackColor = true;
            this.bt_Commit.Click += new System.EventHandler(this.bt_Commit_Click);
            // 
            // bt_Delete
            // 
            this.bt_Delete.Location = new System.Drawing.Point(240, 55);
            this.bt_Delete.Name = "bt_Delete";
            this.bt_Delete.Size = new System.Drawing.Size(75, 29);
            this.bt_Delete.TabIndex = 11;
            this.bt_Delete.Text = "删除";
            this.bt_Delete.UseVisualStyleBackColor = true;
            this.bt_Delete.Click += new System.EventHandler(this.bt_Delete_Click);
            // 
            // bt_copy
            // 
            this.bt_copy.Location = new System.Drawing.Point(321, 17);
            this.bt_copy.Name = "bt_copy";
            this.bt_copy.Size = new System.Drawing.Size(75, 29);
            this.bt_copy.TabIndex = 10;
            this.bt_copy.Text = "复制";
            this.bt_copy.UseVisualStyleBackColor = true;
            this.bt_copy.Click += new System.EventHandler(this.bt_copy_Click);
            // 
            // bt_Load
            // 
            this.bt_Load.Location = new System.Drawing.Point(240, 17);
            this.bt_Load.Name = "bt_Load";
            this.bt_Load.Size = new System.Drawing.Size(75, 29);
            this.bt_Load.TabIndex = 6;
            this.bt_Load.Text = "加载";
            this.bt_Load.UseVisualStyleBackColor = true;
            this.bt_Load.Click += new System.EventHandler(this.bt_Load_Click);
            // 
            // cb_ProductCode
            // 
            this.cb_ProductCode.FormattingEnabled = true;
            this.cb_ProductCode.Location = new System.Drawing.Point(67, 17);
            this.cb_ProductCode.Name = "cb_ProductCode";
            this.cb_ProductCode.Size = new System.Drawing.Size(159, 20);
            this.cb_ProductCode.TabIndex = 1;
            this.cb_ProductCode.SelectedIndexChanged += new System.EventHandler(this.cb_ProductCode_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "机种料号：";
            // 
            // bt_Save
            // 
            this.bt_Save.Location = new System.Drawing.Point(330, 268);
            this.bt_Save.Name = "bt_Save";
            this.bt_Save.Size = new System.Drawing.Size(75, 58);
            this.bt_Save.TabIndex = 9;
            this.bt_Save.Text = "保存";
            this.bt_Save.UseVisualStyleBackColor = true;
            this.bt_Save.Click += new System.EventHandler(this.bt_Save_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dgv_Process);
            this.groupBox2.Controls.Add(this.dgv_Steps);
            this.groupBox2.Location = new System.Drawing.Point(14, 21);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(205, 453);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.cb_Station_Type);
            this.groupBox3.Controls.Add(this.tb_Desc);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.cb_Handles);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.dgv_Params);
            this.groupBox3.Controls.Add(this.bt_Save);
            this.groupBox3.Location = new System.Drawing.Point(225, 126);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(411, 348);
            this.groupBox3.TabIndex = 4;
            this.groupBox3.TabStop = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 256);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 12);
            this.label5.TabIndex = 17;
            this.label5.Text = "工站类型：";
            // 
            // cb_Station_Type
            // 
            this.cb_Station_Type.FormattingEnabled = true;
            this.cb_Station_Type.Location = new System.Drawing.Point(74, 253);
            this.cb_Station_Type.Name = "cb_Station_Type";
            this.cb_Station_Type.Size = new System.Drawing.Size(250, 20);
            this.cb_Station_Type.TabIndex = 16;
            this.cb_Station_Type.SelectedIndexChanged += new System.EventHandler(this.cb_Station_Type_SelectedIndexChanged);
            // 
            // tb_Desc
            // 
            this.tb_Desc.Location = new System.Drawing.Point(74, 314);
            this.tb_Desc.Name = "tb_Desc";
            this.tb_Desc.Size = new System.Drawing.Size(250, 21);
            this.tb_Desc.TabIndex = 15;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(7, 320);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 12);
            this.label4.TabIndex = 12;
            this.label4.Text = "描述：";
            // 
            // cb_Handles
            // 
            this.cb_Handles.FormattingEnabled = true;
            this.cb_Handles.Location = new System.Drawing.Point(74, 288);
            this.cb_Handles.Name = "cb_Handles";
            this.cb_Handles.Size = new System.Drawing.Size(250, 20);
            this.cb_Handles.TabIndex = 11;
            this.cb_Handles.SelectedIndexChanged += new System.EventHandler(this.cb_Handles_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 291);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 12);
            this.label2.TabIndex = 11;
            this.label2.Text = "操作方法：";
            // 
            // Processcfg
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Processcfg";
            this.Size = new System.Drawing.Size(660, 490);
            this.Load += new System.EventHandler(this.Processcfg_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Process)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Steps)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Params)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_Process;
        private System.Windows.Forms.DataGridView dgv_Steps;
        private System.Windows.Forms.DataGridView dgv_Params;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ComboBox cb_ProductCode;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button bt_Load;
        private System.Windows.Forms.DataGridViewTextBoxColumn Process;
        private System.Windows.Forms.DataGridViewTextBoxColumn Handles;
        private System.Windows.Forms.DataGridViewTextBoxColumn ParamName;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateType;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataValue;
        private System.Windows.Forms.Button bt_Save;
        private System.Windows.Forms.Button bt_copy;
        private System.Windows.Forms.ComboBox cb_Handles;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button bt_Commit;
        private System.Windows.Forms.Button bt_Delete;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox cb_ProductName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tb_Desc;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cb_Station_Type;
    }
}
