
using System.Windows.Forms;

namespace EvtApp.Ui.SysConfig {
    partial class Drivercfg {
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
            this.components = new System.ComponentModel.Container();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgv_Drivers = new System.Windows.Forms.DataGridView();
            this.Devs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cb_DriverName = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.dgv_Params = new System.Windows.Forms.DataGridView();
            this.DevName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Type = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button1 = new System.Windows.Forms.Button();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Drivers)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Params)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgv_Drivers);
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 474);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // dgv_Drivers
            // 
            this.dgv_Drivers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Drivers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Devs});
            this.dgv_Drivers.Location = new System.Drawing.Point(6, 9);
            this.dgv_Drivers.Name = "dgv_Drivers";
            this.dgv_Drivers.RowTemplate.Height = 23;
            this.dgv_Drivers.Size = new System.Drawing.Size(188, 450);
            this.dgv_Drivers.TabIndex = 0;
            this.dgv_Drivers.SelectionChanged += new System.EventHandler(this.DgvDrivers_SelectionChanged);
            this.dgv_Drivers.MouseClick += new System.Windows.Forms.MouseEventHandler(this.dataGridView2_MouseClick);
            // 
            // Devs
            // 
            this.Devs.HeaderText = "驱动列表";
            this.Devs.Name = "Devs";
            this.Devs.Width = 140;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cb_DriverName);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Location = new System.Drawing.Point(209, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(426, 51);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            // 
            // cb_DriverName
            // 
            this.cb_DriverName.FormattingEnabled = true;
            this.cb_DriverName.Location = new System.Drawing.Point(65, 21);
            this.cb_DriverName.Name = "cb_DriverName";
            this.cb_DriverName.Size = new System.Drawing.Size(346, 20);
            this.cb_DriverName.TabIndex = 4;
            this.cb_DriverName.SelectedIndexChanged += new System.EventHandler(this.cb_DriverName_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "DevName:";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.dgv_Params);
            this.groupBox3.Location = new System.Drawing.Point(209, 60);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(426, 379);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            // 
            // dgv_Params
            // 
            this.dgv_Params.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Params.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.DevName,
            this.Type,
            this.Value});
            this.dgv_Params.Location = new System.Drawing.Point(9, 20);
            this.dgv_Params.Name = "dgv_Params";
            this.dgv_Params.RowTemplate.Height = 23;
            this.dgv_Params.Size = new System.Drawing.Size(404, 344);
            this.dgv_Params.TabIndex = 0;
            this.dgv_Params.MouseClick += new System.Windows.Forms.MouseEventHandler(this.dataGridView1_MouseClick);
            // 
            // DevName
            // 
            this.DevName.HeaderText = "参数名";
            this.DevName.Name = "DevName";
            // 
            // Type
            // 
            this.Type.HeaderText = "参数类型";
            this.Type.Name = "Type";
            this.Type.ReadOnly = true;
            this.Type.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // Value
            // 
            this.Value.HeaderText = "值";
            this.Value.Name = "Value";
            this.Value.Width = 160;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightSkyBlue;
            this.button1.Location = new System.Drawing.Point(498, 445);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(122, 31);
            this.button1.TabIndex = 3;
            this.button1.Text = "保存配置";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // Drivercfg
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.button1);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Drivercfg";
            this.Size = new System.Drawing.Size(660, 490);
            this.Load += new System.EventHandler(this.DriverConfig_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Drivers)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Params)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.DataGridView dgv_Params;
        private System.Windows.Forms.DataGridView dgv_Drivers;
        private ComboBox cb_DriverName;
        private DataGridViewTextBoxColumn Devs;
        private DataGridViewTextBoxColumn DevName;
        private DataGridViewTextBoxColumn Type;
        private DataGridViewTextBoxColumn Value;
    }
}
