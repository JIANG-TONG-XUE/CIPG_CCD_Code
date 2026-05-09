
namespace EvtApp.Ui.SysConfig
{
    partial class SetIo
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cb_Name = new System.Windows.Forms.ComboBox();
            this.tb_Desc = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tb_Mod = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tb_Index = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.bt_Load = new System.Windows.Forms.Button();
            this.bt_Delete = new System.Windows.Forms.Button();
            this.bt_Save = new System.Windows.Forms.Button();
            this.cB_ShowIn = new System.Windows.Forms.CheckBox();
            this.cB_ShowOut = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cb_IoBoard = new System.Windows.Forms.ComboBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dGv_IoMsg = new System.Windows.Forms.DataGridView();
            this.IoName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Mod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Index = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IsOutPut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Desc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label6 = new System.Windows.Forms.Label();
            this.cb_IOClass = new System.Windows.Forms.ComboBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGv_IoMsg)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "名称：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(220, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 12);
            this.label2.TabIndex = 1;
            this.label2.Text = "描述：";
            // 
            // cb_Name
            // 
            this.cb_Name.FormattingEnabled = true;
            this.cb_Name.Location = new System.Drawing.Point(90, 20);
            this.cb_Name.Name = "cb_Name";
            this.cb_Name.Size = new System.Drawing.Size(100, 20);
            this.cb_Name.TabIndex = 2;
            this.cb_Name.SelectedIndexChanged += new System.EventHandler(this.cb_Name_SelectedIndexChanged);
            // 
            // tb_Desc
            // 
            this.tb_Desc.Location = new System.Drawing.Point(267, 21);
            this.tb_Desc.Multiline = true;
            this.tb_Desc.Name = "tb_Desc";
            this.tb_Desc.Size = new System.Drawing.Size(260, 21);
            this.tb_Desc.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(19, 81);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 12);
            this.label4.TabIndex = 6;
            this.label4.Text = "Mod：";
            // 
            // tb_Mod
            // 
            this.tb_Mod.Location = new System.Drawing.Point(90, 78);
            this.tb_Mod.Name = "tb_Mod";
            this.tb_Mod.Size = new System.Drawing.Size(100, 21);
            this.tb_Mod.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(19, 109);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(47, 12);
            this.label5.TabIndex = 8;
            this.label5.Text = "Index：";
            // 
            // tb_Index
            // 
            this.tb_Index.Location = new System.Drawing.Point(90, 106);
            this.tb_Index.Name = "tb_Index";
            this.tb_Index.Size = new System.Drawing.Size(100, 21);
            this.tb_Index.TabIndex = 9;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cb_IOClass);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.bt_Load);
            this.groupBox1.Controls.Add(this.bt_Delete);
            this.groupBox1.Controls.Add(this.bt_Save);
            this.groupBox1.Controls.Add(this.cb_Name);
            this.groupBox1.Controls.Add(this.cB_ShowIn);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.cB_ShowOut);
            this.groupBox1.Controls.Add(this.tb_Index);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.tb_Desc);
            this.groupBox1.Controls.Add(this.tb_Mod);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.cb_IoBoard);
            this.groupBox1.Location = new System.Drawing.Point(15, 15);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(622, 147);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            // 
            // bt_Load
            // 
            this.bt_Load.Location = new System.Drawing.Point(342, 100);
            this.bt_Load.Name = "bt_Load";
            this.bt_Load.Size = new System.Drawing.Size(75, 31);
            this.bt_Load.TabIndex = 13;
            this.bt_Load.Text = "加载配置";
            this.bt_Load.UseVisualStyleBackColor = true;
            this.bt_Load.Click += new System.EventHandler(this.bt_Load_Click);
            // 
            // bt_Delete
            // 
            this.bt_Delete.Location = new System.Drawing.Point(452, 54);
            this.bt_Delete.Name = "bt_Delete";
            this.bt_Delete.Size = new System.Drawing.Size(75, 31);
            this.bt_Delete.TabIndex = 12;
            this.bt_Delete.Text = "删除配置";
            this.bt_Delete.UseVisualStyleBackColor = true;
            this.bt_Delete.Click += new System.EventHandler(this.bt_Delete_Click);
            // 
            // bt_Save
            // 
            this.bt_Save.Location = new System.Drawing.Point(452, 100);
            this.bt_Save.Name = "bt_Save";
            this.bt_Save.Size = new System.Drawing.Size(75, 31);
            this.bt_Save.TabIndex = 11;
            this.bt_Save.Text = "保存配置";
            this.bt_Save.UseVisualStyleBackColor = true;
            this.bt_Save.Click += new System.EventHandler(this.bt_Save_Click);
            // 
            // cB_ShowIn
            // 
            this.cB_ShowIn.AutoSize = true;
            this.cB_ShowIn.Location = new System.Drawing.Point(222, 108);
            this.cB_ShowIn.Name = "cB_ShowIn";
            this.cB_ShowIn.Size = new System.Drawing.Size(72, 16);
            this.cB_ShowIn.TabIndex = 3;
            this.cB_ShowIn.Text = "展示输入";
            this.cB_ShowIn.UseVisualStyleBackColor = true;
            this.cB_ShowIn.CheckedChanged += new System.EventHandler(this.cB_ShowIn_CheckedChanged);
            // 
            // cB_ShowOut
            // 
            this.cB_ShowOut.AutoSize = true;
            this.cB_ShowOut.Location = new System.Drawing.Point(222, 80);
            this.cB_ShowOut.Name = "cB_ShowOut";
            this.cB_ShowOut.Size = new System.Drawing.Size(72, 16);
            this.cB_ShowOut.TabIndex = 2;
            this.cB_ShowOut.Text = "展示输出";
            this.cB_ShowOut.UseVisualStyleBackColor = true;
            this.cB_ShowOut.CheckedChanged += new System.EventHandler(this.cB_ShowOut_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(19, 53);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 12);
            this.label3.TabIndex = 4;
            this.label3.Text = "IO卡：";
            // 
            // cb_IoBoard
            // 
            this.cb_IoBoard.FormattingEnabled = true;
            this.cb_IoBoard.Location = new System.Drawing.Point(90, 50);
            this.cb_IoBoard.Name = "cb_IoBoard";
            this.cb_IoBoard.Size = new System.Drawing.Size(100, 20);
            this.cb_IoBoard.TabIndex = 5;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dGv_IoMsg);
            this.groupBox2.Location = new System.Drawing.Point(15, 169);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(622, 300);
            this.groupBox2.TabIndex = 12;
            this.groupBox2.TabStop = false;
            // 
            // dGv_IoMsg
            // 
            this.dGv_IoMsg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGv_IoMsg.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IoName,
            this.Mod,
            this.Index,
            this.IsOutPut,
            this.Desc});
            this.dGv_IoMsg.Location = new System.Drawing.Point(21, 20);
            this.dGv_IoMsg.Name = "dGv_IoMsg";
            this.dGv_IoMsg.RowTemplate.Height = 23;
            this.dGv_IoMsg.Size = new System.Drawing.Size(579, 273);
            this.dGv_IoMsg.TabIndex = 4;
            // 
            // IoName
            // 
            this.IoName.HeaderText = "IO";
            this.IoName.Name = "IoName";
            this.IoName.ReadOnly = true;
            // 
            // Mod
            // 
            this.Mod.HeaderText = "模块编号";
            this.Mod.Name = "Mod";
            this.Mod.ReadOnly = true;
            this.Mod.Width = 50;
            // 
            // Index
            // 
            this.Index.HeaderText = "点位编号";
            this.Index.Name = "Index";
            this.Index.ReadOnly = true;
            this.Index.Width = 50;
            // 
            // IsOutPut
            // 
            this.IsOutPut.HeaderText = "是否输出点位";
            this.IsOutPut.Name = "IsOutPut";
            this.IsOutPut.ReadOnly = true;
            this.IsOutPut.Width = 50;
            // 
            // Desc
            // 
            this.Desc.HeaderText = "描述";
            this.Desc.Name = "Desc";
            this.Desc.ReadOnly = true;
            this.Desc.Width = 280;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(220, 53);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 12);
            this.label6.TabIndex = 14;
            this.label6.Text = "IO类型：";
            // 
            // cb_IOClass
            // 
            this.cb_IOClass.FormattingEnabled = true;
            this.cb_IOClass.Location = new System.Drawing.Point(267, 50);
            this.cb_IOClass.Name = "cb_IOClass";
            this.cb_IOClass.Size = new System.Drawing.Size(100, 20);
            this.cb_IOClass.TabIndex = 15;
            // 
            // SetIo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "SetIo";
            this.Size = new System.Drawing.Size(660, 490);
            this.Load += new System.EventHandler(this.SetIo_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dGv_IoMsg)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cb_Name;
        private System.Windows.Forms.TextBox tb_Desc;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tb_Mod;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tb_Index;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button bt_Save;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox cB_ShowIn;
        private System.Windows.Forms.CheckBox cB_ShowOut;
        private System.Windows.Forms.DataGridView dGv_IoMsg;
        private System.Windows.Forms.Button bt_Delete;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cb_IoBoard;
        private System.Windows.Forms.DataGridViewTextBoxColumn IoName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Mod;
        private System.Windows.Forms.DataGridViewTextBoxColumn Index;
        private System.Windows.Forms.DataGridViewTextBoxColumn IsOutPut;
        private System.Windows.Forms.DataGridViewTextBoxColumn Desc;
        private System.Windows.Forms.Button bt_Load;
        private System.Windows.Forms.ComboBox cb_IOClass;
        private System.Windows.Forms.Label label6;
    }
}
