
namespace EvtApp.Ui.Dwteek {
    partial class DriverTools {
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
            this.dgv_Drivers = new System.Windows.Forms.DataGridView();
            this.Drivers = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgv_Params = new System.Windows.Forms.DataGridView();
            this.ParamsName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ParamValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.bt_Clerar = new System.Windows.Forms.Button();
            this.bt_Run = new System.Windows.Forms.Button();
            this.bt_DisConnect = new System.Windows.Forms.Button();
            this.bt_Connect = new System.Windows.Forms.Button();
            this.dgv_DriverHandles = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.tb_GetValue = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Drivers)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Params)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_DriverHandles)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgv_Drivers
            // 
            this.dgv_Drivers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Drivers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Drivers});
            this.dgv_Drivers.Location = new System.Drawing.Point(4, 3);
            this.dgv_Drivers.Name = "dgv_Drivers";
            this.dgv_Drivers.RowTemplate.Height = 23;
            this.dgv_Drivers.Size = new System.Drawing.Size(152, 234);
            this.dgv_Drivers.TabIndex = 0;
            this.dgv_Drivers.SelectionChanged += dgv_Drivers_SelectionChanged;
            // 
            // Drivers
            // 
            this.Drivers.FillWeight = 10F;
            this.Drivers.HeaderText = "驱动列表";
            this.Drivers.Name = "Drivers";
            this.Drivers.ReadOnly = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgv_Params);
            this.groupBox1.Location = new System.Drawing.Point(162, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(395, 233);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            // 
            // dgv_Params
            // 
            this.dgv_Params.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Params.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ParamsName,
            this.DataType,
            this.ParamValue});
            this.dgv_Params.Location = new System.Drawing.Point(4, 11);
            this.dgv_Params.Name = "dgv_Params";
            this.dgv_Params.RowHeadersVisible = false;
            this.dgv_Params.RowTemplate.Height = 23;
            this.dgv_Params.Size = new System.Drawing.Size(390, 216);
            this.dgv_Params.TabIndex = 0;
            // 
            // ParamsName
            // 
            this.ParamsName.HeaderText = "参数名";
            this.ParamsName.Name = "ParamsName";
            this.ParamsName.Width = 120;
            // 
            // DataType
            // 
            this.DataType.HeaderText = "数据类型";
            this.DataType.Name = "DataType";
            this.DataType.ReadOnly = true;
            // 
            // ParamValue
            // 
            this.ParamValue.HeaderText = "值";
            this.ParamValue.Name = "ParamValue";
            this.ParamValue.Width = 160;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.bt_Clerar);
            this.groupBox2.Controls.Add(this.bt_Run);
            this.groupBox2.Controls.Add(this.bt_DisConnect);
            this.groupBox2.Controls.Add(this.bt_Connect);
            this.groupBox2.Location = new System.Drawing.Point(161, 243);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(395, 55);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            // 
            // bt_Clerar
            // 
            this.bt_Clerar.Location = new System.Drawing.Point(289, 20);
            this.bt_Clerar.Name = "bt_Clerar";
            this.bt_Clerar.Size = new System.Drawing.Size(75, 23);
            this.bt_Clerar.TabIndex = 3;
            this.bt_Clerar.Text = "清空";
            this.bt_Clerar.UseVisualStyleBackColor = true;
            this.bt_Clerar.Click += new System.EventHandler(this.bt_Clerar_Click);
            // 
            // bt_Run
            // 
            this.bt_Run.Location = new System.Drawing.Point(191, 20);
            this.bt_Run.Name = "bt_Run";
            this.bt_Run.Size = new System.Drawing.Size(75, 23);
            this.bt_Run.TabIndex = 2;
            this.bt_Run.Text = "运行";
            this.bt_Run.UseVisualStyleBackColor = true;
            this.bt_Run.Click += new System.EventHandler(this.bt_Run_Click);
            // 
            // bt_DisConnect
            // 
            this.bt_DisConnect.Location = new System.Drawing.Point(96, 20);
            this.bt_DisConnect.Name = "bt_DisConnect";
            this.bt_DisConnect.Size = new System.Drawing.Size(75, 23);
            this.bt_DisConnect.TabIndex = 1;
            this.bt_DisConnect.Text = "断开";
            this.bt_DisConnect.UseVisualStyleBackColor = true;
            this.bt_DisConnect.Click += new System.EventHandler(this.bt_DisConnect_Click);
            // 
            // bt_Connect
            // 
            this.bt_Connect.Location = new System.Drawing.Point(6, 20);
            this.bt_Connect.Name = "bt_Connect";
            this.bt_Connect.Size = new System.Drawing.Size(75, 23);
            this.bt_Connect.TabIndex = 0;
            this.bt_Connect.Text = "连接";
            this.bt_Connect.UseVisualStyleBackColor = true;
            this.bt_Connect.Click += new System.EventHandler(this.bt_Connect_Click);
            // 
            // dgv_DriverHandles
            // 
            this.dgv_DriverHandles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_DriverHandles.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1});
            this.dgv_DriverHandles.Location = new System.Drawing.Point(3, 243);
            this.dgv_DriverHandles.Name = "dgv_DriverHandles";
            this.dgv_DriverHandles.RowTemplate.Height = 23;
            this.dgv_DriverHandles.Size = new System.Drawing.Size(152, 260);
            this.dgv_DriverHandles.TabIndex = 3;
            this.dgv_DriverHandles.SelectionChanged += dgv_Handles_SelectionChanged;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.FillWeight = 10F;
            this.dataGridViewTextBoxColumn1.HeaderText = "操作列表";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.tb_GetValue);
            this.groupBox3.Location = new System.Drawing.Point(162, 305);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(394, 198);
            this.groupBox3.TabIndex = 4;
            this.groupBox3.TabStop = false;
            // 
            // tb_GetValue
            // 
            this.tb_GetValue.Location = new System.Drawing.Point(0, 12);
            this.tb_GetValue.Multiline = true;
            this.tb_GetValue.Name = "tb_GetValue";
            this.tb_GetValue.Size = new System.Drawing.Size(381, 180);
            this.tb_GetValue.TabIndex = 0;
            // 
            // DriverTools
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.dgv_DriverHandles);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dgv_Drivers);
            this.Name = "DriverTools";
            this.Size = new System.Drawing.Size(560, 520);
            this.Load += new System.EventHandler(this.DriverTools_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Drivers)).EndInit();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Params)).EndInit();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_DriverHandles)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_Drivers;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dgv_DriverHandles;
        private System.Windows.Forms.Button bt_Clerar;
        private System.Windows.Forms.Button bt_Run;
        private System.Windows.Forms.Button bt_DisConnect;
        private System.Windows.Forms.Button bt_Connect;
        private System.Windows.Forms.DataGridView dgv_Params;
        private System.Windows.Forms.DataGridViewTextBoxColumn ParamsName;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataType;
        private System.Windows.Forms.DataGridViewTextBoxColumn ParamValue;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox tb_GetValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn Drivers;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
    }
}
