
namespace EvtApp.Ui.Common
{
    partial class RecordTools
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.cb_ToolsCode = new System.Windows.Forms.ComboBox();
            this.tb_ToolsDesc = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.bt_Save = new System.Windows.Forms.Button();
            this.bt_Delete = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.tb_OneProductUseTimes = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(41, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "治工具:";
            // 
            // cb_ToolsCode
            // 
            this.cb_ToolsCode.FormattingEnabled = true;
            this.cb_ToolsCode.Location = new System.Drawing.Point(94, 28);
            this.cb_ToolsCode.Name = "cb_ToolsCode";
            this.cb_ToolsCode.Size = new System.Drawing.Size(228, 20);
            this.cb_ToolsCode.TabIndex = 1;
            this.cb_ToolsCode.SelectedIndexChanged += new System.EventHandler(this.cb_ToolsCode_SelectedIndexChanged);
            // 
            // tb_ToolsDesc
            // 
            this.tb_ToolsDesc.Location = new System.Drawing.Point(94, 73);
            this.tb_ToolsDesc.Name = "tb_ToolsDesc";
            this.tb_ToolsDesc.Size = new System.Drawing.Size(228, 21);
            this.tb_ToolsDesc.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(41, 76);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 12);
            this.label2.TabIndex = 3;
            this.label2.Text = "描述:";
            // 
            // bt_Save
            // 
            this.bt_Save.Location = new System.Drawing.Point(43, 160);
            this.bt_Save.Name = "bt_Save";
            this.bt_Save.Size = new System.Drawing.Size(75, 39);
            this.bt_Save.TabIndex = 4;
            this.bt_Save.Text = "录入";
            this.bt_Save.UseVisualStyleBackColor = true;
            this.bt_Save.Click += new System.EventHandler(this.bt_Save_Click);
            // 
            // bt_Delete
            // 
            this.bt_Delete.Location = new System.Drawing.Point(247, 160);
            this.bt_Delete.Name = "bt_Delete";
            this.bt_Delete.Size = new System.Drawing.Size(75, 39);
            this.bt_Delete.TabIndex = 5;
            this.bt_Delete.Text = "删除";
            this.bt_Delete.UseVisualStyleBackColor = true;
            this.bt_Delete.Click += new System.EventHandler(this.bt_Delete_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(92, 122);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 12);
            this.label3.TabIndex = 7;
            this.label3.Text = "每台产品使用次数:";
            // 
            // tb_OneProductUseTimes
            // 
            this.tb_OneProductUseTimes.Location = new System.Drawing.Point(230, 119);
            this.tb_OneProductUseTimes.Name = "tb_OneProductUseTimes";
            this.tb_OneProductUseTimes.Size = new System.Drawing.Size(92, 21);
            this.tb_OneProductUseTimes.TabIndex = 6;
            this.tb_OneProductUseTimes.Text = "1";
            // 
            // RecordTools
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(368, 222);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tb_OneProductUseTimes);
            this.Controls.Add(this.bt_Delete);
            this.Controls.Add(this.bt_Save);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tb_ToolsDesc);
            this.Controls.Add(this.cb_ToolsCode);
            this.Controls.Add(this.label1);
            this.Name = "RecordTools";
            this.Text = "治工具管理";
            this.Load += new System.EventHandler(this.RecordTools_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cb_ToolsCode;
        private System.Windows.Forms.TextBox tb_ToolsDesc;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button bt_Save;
        private System.Windows.Forms.Button bt_Delete;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tb_OneProductUseTimes;
    }
}