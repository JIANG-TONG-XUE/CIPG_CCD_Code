namespace EvtApp.Ui.SysConfig
{
    partial class KeyToolsBind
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
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tb_Binds = new System.Windows.Forms.TextBox();
            this.tb_SN = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tb_Counts = new System.Windows.Forms.TextBox();
            this.tb_Msg = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.bt_help = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(165, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(185, 24);
            this.label1.TabIndex = 6;
            this.label1.Text = "治工具扫码绑定";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(39, 73);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(154, 21);
            this.label2.TabIndex = 1;
            this.label2.Text = "工艺配置数量:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.Location = new System.Drawing.Point(39, 146);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(154, 21);
            this.label3.TabIndex = 2;
            this.label3.Text = "扫码绑定成功:";
            // 
            // tb_Binds
            // 
            this.tb_Binds.Location = new System.Drawing.Point(199, 146);
            this.tb_Binds.Multiline = true;
            this.tb_Binds.Name = "tb_Binds";
            this.tb_Binds.ReadOnly = true;
            this.tb_Binds.Size = new System.Drawing.Size(100, 36);
            this.tb_Binds.TabIndex = 4;
            // 
            // tb_SN
            // 
            this.tb_SN.Location = new System.Drawing.Point(43, 232);
            this.tb_SN.Multiline = true;
            this.tb_SN.Name = "tb_SN";
            this.tb_SN.Size = new System.Drawing.Size(457, 31);
            this.tb_SN.TabIndex = 0;
            this.tb_SN.TextChanged += new System.EventHandler(this.tb_SN_TextChanged);
            this.tb_SN.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_SN_KeyPress);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.Location = new System.Drawing.Point(39, 197);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(88, 21);
            this.label4.TabIndex = 5;
            this.label4.Text = "请扫码:";
            // 
            // tb_Counts
            // 
            this.tb_Counts.Location = new System.Drawing.Point(199, 73);
            this.tb_Counts.Multiline = true;
            this.tb_Counts.Name = "tb_Counts";
            this.tb_Counts.ReadOnly = true;
            this.tb_Counts.Size = new System.Drawing.Size(100, 36);
            this.tb_Counts.TabIndex = 7;
            // 
            // tb_Msg
            // 
            this.tb_Msg.Location = new System.Drawing.Point(43, 269);
            this.tb_Msg.Multiline = true;
            this.tb_Msg.Name = "tb_Msg";
            this.tb_Msg.ReadOnly = true;
            this.tb_Msg.Size = new System.Drawing.Size(457, 31);
            this.tb_Msg.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.ForeColor = System.Drawing.Color.Red;
            this.label5.Location = new System.Drawing.Point(38, 314);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(462, 19);
            this.label5.TabIndex = 9;
            this.label5.Text = "注意：治具绑定异常，请及时联系工艺工程师和MES";
            // 
            // bt_help
            // 
            this.bt_help.Location = new System.Drawing.Point(366, 69);
            this.bt_help.Name = "bt_help";
            this.bt_help.Size = new System.Drawing.Size(134, 37);
            this.bt_help.TabIndex = 10;
            this.bt_help.Text = "品质人工处理";
            this.bt_help.UseVisualStyleBackColor = true;
            this.bt_help.Click += new System.EventHandler(this.bt_help_Click);
            // 
            // KeyToolsBind
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(540, 352);
            this.Controls.Add(this.bt_help);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tb_Msg);
            this.Controls.Add(this.tb_Counts);
            this.Controls.Add(this.tb_SN);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tb_Binds);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "KeyToolsBind";
            this.Text = "治工具绑定";
            this.Load += new System.EventHandler(this.KeyToolsBind_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tb_Binds;
        private System.Windows.Forms.TextBox tb_SN;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tb_Counts;
        private System.Windows.Forms.TextBox tb_Msg;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button bt_help;
    }
}