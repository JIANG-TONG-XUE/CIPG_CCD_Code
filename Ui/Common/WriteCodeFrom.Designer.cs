
namespace EvtApp.Ui.Common {
    partial class WriteCodeFrom {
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
            this.lb_Note = new System.Windows.Forms.Label();
            this.tb_Sn = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lb_Note
            // 
            this.lb_Note.AutoSize = true;
            this.lb_Note.Location = new System.Drawing.Point(32, 49);
            this.lb_Note.Name = "lb_Note";
            this.lb_Note.Size = new System.Drawing.Size(41, 12);
            this.lb_Note.TabIndex = 1;
            this.lb_Note.Text = "请扫码";
            // 
            // tb_Sn
            // 
            this.tb_Sn.Location = new System.Drawing.Point(34, 77);
            this.tb_Sn.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.tb_Sn.Name = "tb_Sn";
            this.tb_Sn.Size = new System.Drawing.Size(348, 21);
            this.tb_Sn.TabIndex = 37;
            this.tb_Sn.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_SN_KeyPress);
            // 
            // WriteCodeFrom
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(429, 202);
            this.Controls.Add(this.tb_Sn);
            this.Controls.Add(this.lb_Note);
            this.Name = "WriteCodeFrom";
            this.Text = "请扫码或输入";
            this.Load += new System.EventHandler(this.WriteRfidFrom_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lb_Note;
        private System.Windows.Forms.TextBox tb_Sn;
    }
}