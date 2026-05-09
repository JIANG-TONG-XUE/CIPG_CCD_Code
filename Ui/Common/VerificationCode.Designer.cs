
namespace EvtApp.Ui.Common {
    partial class VerificationCode {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VerificationCode));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.bt_Login = new System.Windows.Forms.Button();
            this.bt_Cancle = new System.Windows.Forms.Button();
            this.tb_VerificationCode = new System.Windows.Forms.TextBox();
            this.bt_Send = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.pictureBox1.Location = new System.Drawing.Point(12, 34);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(95, 94);
            this.pictureBox1.TabIndex = 16;
            this.pictureBox1.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("宋体", 9F);
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(113, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 12);
            this.label2.TabIndex = 18;
            this.label2.Text = "验证码:";
            // 
            // bt_Login
            // 
            this.bt_Login.Location = new System.Drawing.Point(236, 96);
            this.bt_Login.Name = "bt_Login";
            this.bt_Login.Size = new System.Drawing.Size(67, 32);
            this.bt_Login.TabIndex = 19;
            this.bt_Login.Text = "确认";
            this.bt_Login.UseVisualStyleBackColor = true;
            this.bt_Login.Click += new System.EventHandler(this.bt_Login_Click);
            // 
            // bt_Cancle
            // 
            this.bt_Cancle.Location = new System.Drawing.Point(166, 96);
            this.bt_Cancle.Name = "bt_Cancle";
            this.bt_Cancle.Size = new System.Drawing.Size(64, 32);
            this.bt_Cancle.TabIndex = 20;
            this.bt_Cancle.Text = "取消";
            this.bt_Cancle.UseVisualStyleBackColor = true;
            this.bt_Cancle.Click += new System.EventHandler(this.bt_Cancle_Click);
            // 
            // tb_VerificationCode
            // 
            this.tb_VerificationCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.tb_VerificationCode.Location = new System.Drawing.Point(166, 52);
            this.tb_VerificationCode.Name = "tb_VerificationCode";
            this.tb_VerificationCode.Size = new System.Drawing.Size(137, 26);
            this.tb_VerificationCode.TabIndex = 17;
            // 
            // bt_Send
            // 
            this.bt_Send.Location = new System.Drawing.Point(309, 52);
            this.bt_Send.Name = "bt_Send";
            this.bt_Send.Size = new System.Drawing.Size(75, 28);
            this.bt_Send.TabIndex = 21;
            this.bt_Send.Text = "发送验证码";
            this.bt_Send.UseVisualStyleBackColor = true;
            this.bt_Send.Click += new System.EventHandler(this.bt_Send_Click);
            // 
            // VerificationCode
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(389, 176);
            this.Controls.Add(this.bt_Send);
            this.Controls.Add(this.bt_Cancle);
            this.Controls.Add(this.bt_Login);
            this.Controls.Add(this.tb_VerificationCode);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Name = "VerificationCode";
            this.Text = "验证码";
            this.Load += new System.EventHandler(this.VerificationCode_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button bt_Login;
        private System.Windows.Forms.Button bt_Cancle;
        private System.Windows.Forms.TextBox tb_VerificationCode;
        private System.Windows.Forms.Button bt_Send;
    }
}