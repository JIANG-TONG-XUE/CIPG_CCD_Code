
namespace EvtApp.Ui.Common
{
    partial class AutoScrew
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tb_Pest = new System.Windows.Forms.TextBox();
            this.tb_cmd = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tb_Highmin = new System.Windows.Forms.TextBox();
            this.tb_Highmax = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tb_Num = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "锁附程序号：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(19, 89);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 12);
            this.label2.TabIndex = 1;
            this.label2.Text = "机械臂程序：";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tb_Num);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.tb_Highmax);
            this.groupBox1.Controls.Add(this.tb_Highmin);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.tb_cmd);
            this.groupBox1.Controls.Add(this.tb_Pest);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(25, 29);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(424, 188);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            // 
            // tb_Pest
            // 
            this.tb_Pest.Location = new System.Drawing.Point(102, 51);
            this.tb_Pest.Name = "tb_Pest";
            this.tb_Pest.Size = new System.Drawing.Size(100, 21);
            this.tb_Pest.TabIndex = 2;
            this.tb_Pest.TextChanged += new System.EventHandler(this.tb_Pest_TextChanged);
            // 
            // tb_cmd
            // 
            this.tb_cmd.Location = new System.Drawing.Point(102, 86);
            this.tb_cmd.Name = "tb_cmd";
            this.tb_cmd.Size = new System.Drawing.Size(100, 21);
            this.tb_cmd.TabIndex = 3;
            this.tb_cmd.TextChanged += new System.EventHandler(this.tb_cmd_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(19, 124);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 12);
            this.label3.TabIndex = 4;
            this.label3.Text = "高度 - Min：";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(19, 154);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 12);
            this.label4.TabIndex = 5;
            this.label4.Text = "高度 - Max：";
            // 
            // tb_Highmin
            // 
            this.tb_Highmin.Location = new System.Drawing.Point(102, 121);
            this.tb_Highmin.Name = "tb_Highmin";
            this.tb_Highmin.Size = new System.Drawing.Size(100, 21);
            this.tb_Highmin.TabIndex = 6;
            this.tb_Highmin.TextChanged += new System.EventHandler(this.tb_Highmin_TextChanged);
            // 
            // tb_Highmax
            // 
            this.tb_Highmax.Location = new System.Drawing.Point(102, 151);
            this.tb_Highmax.Name = "tb_Highmax";
            this.tb_Highmax.Size = new System.Drawing.Size(100, 21);
            this.tb_Highmax.TabIndex = 7;
            this.tb_Highmax.TextChanged += new System.EventHandler(this.tb_Highmax_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(19, 26);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 12);
            this.label5.TabIndex = 8;
            this.label5.Text = "锁附序号：";
            // 
            // tb_Num
            // 
            this.tb_Num.Location = new System.Drawing.Point(102, 20);
            this.tb_Num.Name = "tb_Num";
            this.tb_Num.Size = new System.Drawing.Size(100, 21);
            this.tb_Num.TabIndex = 9;
            this.tb_Num.TextChanged += new System.EventHandler(this.tb_Num_TextChanged);
            // 
            // AutoScrew
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox1);
            this.Name = "AutoScrew";
            this.Size = new System.Drawing.Size(485, 475);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox tb_Pest;
        private System.Windows.Forms.TextBox tb_cmd;
        private System.Windows.Forms.TextBox tb_Highmax;
        private System.Windows.Forms.TextBox tb_Highmin;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tb_Num;
        private System.Windows.Forms.Label label5;
    }
}
