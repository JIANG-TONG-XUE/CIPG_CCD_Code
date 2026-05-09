
namespace EvtApp.Ui.Common
{
    partial class VisionCheck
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
            this.tb_Cmd = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tb_VisionProgram = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cb_LightEnable = new System.Windows.Forms.CheckBox();
            this.tb_Exp = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(30, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "机械臂程序号：";
            // 
            // tb_Cmd
            // 
            this.tb_Cmd.Location = new System.Drawing.Point(125, 46);
            this.tb_Cmd.Name = "tb_Cmd";
            this.tb_Cmd.Size = new System.Drawing.Size(100, 21);
            this.tb_Cmd.TabIndex = 1;
            this.tb_Cmd.TextChanged += new System.EventHandler(this.tb_Cmd_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 96);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "视觉程序号：";
            // 
            // tb_VisionProgram
            // 
            this.tb_VisionProgram.Location = new System.Drawing.Point(125, 93);
            this.tb_VisionProgram.Name = "tb_VisionProgram";
            this.tb_VisionProgram.Size = new System.Drawing.Size(100, 21);
            this.tb_VisionProgram.TabIndex = 3;
            this.tb_VisionProgram.TextChanged += new System.EventHandler(this.tb_VisionProgram_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(30, 139);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 12);
            this.label3.TabIndex = 4;
            this.label3.Text = "曝光设定：";
            // 
            // cb_LightEnable
            // 
            this.cb_LightEnable.AutoSize = true;
            this.cb_LightEnable.BackColor = System.Drawing.SystemColors.Control;
            this.cb_LightEnable.Location = new System.Drawing.Point(313, 48);
            this.cb_LightEnable.Name = "cb_LightEnable";
            this.cb_LightEnable.Size = new System.Drawing.Size(72, 16);
            this.cb_LightEnable.TabIndex = 5;
            this.cb_LightEnable.Text = "光源开启";
            this.cb_LightEnable.UseVisualStyleBackColor = false;
            this.cb_LightEnable.CheckedChanged += new System.EventHandler(this.cb_LightEnable_CheckedChanged);
            // 
            // tb_Exp
            // 
            this.tb_Exp.Location = new System.Drawing.Point(125, 136);
            this.tb_Exp.Name = "tb_Exp";
            this.tb_Exp.Size = new System.Drawing.Size(100, 21);
            this.tb_Exp.TabIndex = 6;
            this.tb_Exp.TextChanged += new System.EventHandler(this.tb_Exp_TextChanged);
            // 
            // VisionCheck
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tb_Exp);
            this.Controls.Add(this.cb_LightEnable);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tb_VisionProgram);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tb_Cmd);
            this.Controls.Add(this.label1);
            this.Name = "VisionCheck";
            this.Size = new System.Drawing.Size(485, 475);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tb_Cmd;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tb_VisionProgram;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox cb_LightEnable;
        private System.Windows.Forms.TextBox tb_Exp;
    }
}
