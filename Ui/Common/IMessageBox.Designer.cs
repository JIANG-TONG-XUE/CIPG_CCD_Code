
namespace EvtApp.Ui.Common
{
    partial class IMessageBox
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
            this.bt_ok = new System.Windows.Forms.Button();
            this.bt_Ng = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tb_Node = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // bt_ok
            // 
            this.bt_ok.Location = new System.Drawing.Point(24, 20);
            this.bt_ok.Name = "bt_ok";
            this.bt_ok.Size = new System.Drawing.Size(146, 70);
            this.bt_ok.TabIndex = 0;
            this.bt_ok.Text = "button1";
            this.bt_ok.UseVisualStyleBackColor = true;
            this.bt_ok.Click += new System.EventHandler(this.bt_ok_Click);
            // 
            // bt_Ng
            // 
            this.bt_Ng.Location = new System.Drawing.Point(416, 20);
            this.bt_Ng.Name = "bt_Ng";
            this.bt_Ng.Size = new System.Drawing.Size(146, 70);
            this.bt_Ng.TabIndex = 1;
            this.bt_Ng.Text = "button2";
            this.bt_Ng.UseVisualStyleBackColor = true;
            this.bt_Ng.Click += new System.EventHandler(this.bt_Ng_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.bt_ok);
            this.groupBox1.Controls.Add(this.bt_Ng);
            this.groupBox1.Location = new System.Drawing.Point(34, 325);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(600, 100);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            // 
            // tb_Node
            // 
            this.tb_Node.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tb_Node.Location = new System.Drawing.Point(34, 21);
            this.tb_Node.Multiline = true;
            this.tb_Node.Name = "tb_Node";
            this.tb_Node.Size = new System.Drawing.Size(600, 298);
            this.tb_Node.TabIndex = 3;
            this.tb_Node.Text = "Note:";
            // 
            // IMessageBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(682, 450);
            this.Controls.Add(this.tb_Node);
            this.Controls.Add(this.groupBox1);
            this.Name = "IMessageBox";
            this.Load += new System.EventHandler(this.IMessageBox_Load);
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button bt_ok;
        private System.Windows.Forms.Button bt_Ng;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox tb_Node;
    }
}