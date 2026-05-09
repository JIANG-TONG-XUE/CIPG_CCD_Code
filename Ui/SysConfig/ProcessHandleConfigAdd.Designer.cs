
namespace EvtApp.Ui.SysConfig
{
    partial class ProcessHandleConfigAdd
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.bt_Save = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cb_Station_Type = new System.Windows.Forms.ComboBox();
            this.tb_Desc = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cb_Handles = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dgv_Params = new System.Windows.Forms.DataGridView();
            this.ParamName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DateType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Params)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(28, 278);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "产品料号：";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(95, 275);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(393, 21);
            this.textBox1.TabIndex = 1;
            // 
            // bt_Save
            // 
            this.bt_Save.Location = new System.Drawing.Point(360, 329);
            this.bt_Save.Name = "bt_Save";
            this.bt_Save.Size = new System.Drawing.Size(128, 63);
            this.bt_Save.TabIndex = 2;
            this.bt_Save.Text = "保存提交";
            this.bt_Save.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.bt_Save);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.textBox1);
            this.groupBox3.Controls.Add(this.cb_Station_Type);
            this.groupBox3.Controls.Add(this.tb_Desc);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.cb_Handles);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.dgv_Params);
            this.groupBox3.Location = new System.Drawing.Point(53, 18);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(516, 445);
            this.groupBox3.TabIndex = 5;
            this.groupBox3.TabStop = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(27, 315);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 12);
            this.label5.TabIndex = 17;
            this.label5.Text = "工站类型：";
            // 
            // cb_Station_Type
            // 
            this.cb_Station_Type.FormattingEnabled = true;
            this.cb_Station_Type.Location = new System.Drawing.Point(95, 312);
            this.cb_Station_Type.Name = "cb_Station_Type";
            this.cb_Station_Type.Size = new System.Drawing.Size(250, 20);
            this.cb_Station_Type.TabIndex = 16;
            // 
            // tb_Desc
            // 
            this.tb_Desc.Location = new System.Drawing.Point(95, 373);
            this.tb_Desc.Name = "tb_Desc";
            this.tb_Desc.Size = new System.Drawing.Size(250, 21);
            this.tb_Desc.TabIndex = 15;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(28, 379);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 12);
            this.label4.TabIndex = 12;
            this.label4.Text = "描述：";
            // 
            // cb_Handles
            // 
            this.cb_Handles.FormattingEnabled = true;
            this.cb_Handles.Location = new System.Drawing.Point(95, 347);
            this.cb_Handles.Name = "cb_Handles";
            this.cb_Handles.Size = new System.Drawing.Size(250, 20);
            this.cb_Handles.TabIndex = 11;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(27, 350);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 12);
            this.label2.TabIndex = 11;
            this.label2.Text = "操作方法：";
            // 
            // dgv_Params
            // 
            this.dgv_Params.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Params.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ParamName,
            this.DateType,
            this.DataValue});
            this.dgv_Params.Location = new System.Drawing.Point(24, 20);
            this.dgv_Params.Name = "dgv_Params";
            this.dgv_Params.RowTemplate.Height = 23;
            this.dgv_Params.Size = new System.Drawing.Size(464, 209);
            this.dgv_Params.TabIndex = 2;
            // 
            // ParamName
            // 
            this.ParamName.HeaderText = "参数名称";
            this.ParamName.Name = "ParamName";
            // 
            // DateType
            // 
            this.DateType.HeaderText = "参数类型";
            this.DateType.Name = "DateType";
            this.DateType.ReadOnly = true;
            // 
            // DataValue
            // 
            this.DataValue.HeaderText = "参数值";
            this.DataValue.Name = "DataValue";
            this.DataValue.Width = 220;
            // 
            // ProcessHandleConfigAdd
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.Controls.Add(this.groupBox3);
            this.Name = "ProcessHandleConfigAdd";
            this.Size = new System.Drawing.Size(660, 490);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Params)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button bt_Save;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cb_Station_Type;
        private System.Windows.Forms.TextBox tb_Desc;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cb_Handles;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgv_Params;
        private System.Windows.Forms.DataGridViewTextBoxColumn ParamName;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateType;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataValue;
    }
}
