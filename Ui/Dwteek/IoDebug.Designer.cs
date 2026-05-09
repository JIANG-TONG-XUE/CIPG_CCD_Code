
namespace EvtApp.Ui
{
    partial class IoDebug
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
            this.components = new System.ComponentModel.Container();
            this.gB_Input = new System.Windows.Forms.GroupBox();
            this.gB_Output = new System.Windows.Forms.GroupBox();
            this.Bt_Last = new System.Windows.Forms.Button();
            this.Bt_Next = new System.Windows.Forms.Button();
            this.lb_Pages = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // gB_Input
            // 
            this.gB_Input.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.gB_Input.Location = new System.Drawing.Point(12, 12);
            this.gB_Input.Name = "gB_Input";
            this.gB_Input.Size = new System.Drawing.Size(480, 245);
            this.gB_Input.TabIndex = 0;
            this.gB_Input.TabStop = false;
            this.gB_Input.Text = "输入";
            // 
            // gB_Output
            // 
            this.gB_Output.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.gB_Output.Location = new System.Drawing.Point(12, 263);
            this.gB_Output.Name = "gB_Output";
            this.gB_Output.Size = new System.Drawing.Size(480, 245);
            this.gB_Output.TabIndex = 1;
            this.gB_Output.TabStop = false;
            this.gB_Output.Text = "输出";
            // 
            // Bt_Last
            // 
            this.Bt_Last.Location = new System.Drawing.Point(498, 368);
            this.Bt_Last.Name = "Bt_Last";
            this.Bt_Last.Size = new System.Drawing.Size(59, 30);
            this.Bt_Last.TabIndex = 2;
            this.Bt_Last.Text = "上一页";
            this.Bt_Last.UseVisualStyleBackColor = true;
            this.Bt_Last.Click += new System.EventHandler(this.Bt_Last_Click);
            // 
            // Bt_Next
            // 
            this.Bt_Next.Location = new System.Drawing.Point(498, 413);
            this.Bt_Next.Name = "Bt_Next";
            this.Bt_Next.Size = new System.Drawing.Size(59, 32);
            this.Bt_Next.TabIndex = 3;
            this.Bt_Next.Text = "下一页";
            this.Bt_Next.UseVisualStyleBackColor = true;
            this.Bt_Next.Click += new System.EventHandler(this.Bt_Next_Click);
            // 
            // lb_Pages
            // 
            this.lb_Pages.AutoSize = true;
            this.lb_Pages.Location = new System.Drawing.Point(511, 466);
            this.lb_Pages.Name = "lb_Pages";
            this.lb_Pages.Size = new System.Drawing.Size(23, 12);
            this.lb_Pages.TabIndex = 4;
            this.lb_Pages.Text = "1/5";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 10;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // IoDebug
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lb_Pages);
            this.Controls.Add(this.gB_Output);
            this.Controls.Add(this.Bt_Last);
            this.Controls.Add(this.gB_Input);
            this.Controls.Add(this.Bt_Next);
            this.Name = "IoDebug";
            this.Size = new System.Drawing.Size(560, 520);
            this.Load += new System.EventHandler(this.IODebu_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gB_Input;
        private System.Windows.Forms.GroupBox gB_Output;
        private System.Windows.Forms.Button Bt_Last;
        private System.Windows.Forms.Button Bt_Next;
        private System.Windows.Forms.Label lb_Pages;
        private System.Windows.Forms.Timer timer1;
    }
}