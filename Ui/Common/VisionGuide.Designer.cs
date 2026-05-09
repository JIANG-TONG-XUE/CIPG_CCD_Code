
namespace EvtApp.Ui.Common
{
    partial class VisionGuide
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cB_VisionCheckEnable1 = new System.Windows.Forms.CheckBox();
            this.cB_LightEnable1 = new System.Windows.Forms.CheckBox();
            this.tb_Exposure1 = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.tb_CameraCmd1 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tb_RobootCmd1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cB_VisionCheckEnable2 = new System.Windows.Forms.CheckBox();
            this.cB_LightEnable2 = new System.Windows.Forms.CheckBox();
            this.tb_Exposure2 = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.tb_CameraCmd2 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tb_RobootCmd2 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.tB_OffsetAngleMin = new System.Windows.Forms.TextBox();
            this.tB_OffsetYMin = new System.Windows.Forms.TextBox();
            this.tB_OffsetXMin = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.tb_GuideName = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.tb_VisionMain = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.tB_OffsetXMax = new System.Windows.Forms.TextBox();
            this.tB_OffsetYMax = new System.Windows.Forms.TextBox();
            this.tB_OffsetAngleMax = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 12);
            this.label1.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cB_VisionCheckEnable1);
            this.groupBox1.Controls.Add(this.cB_LightEnable1);
            this.groupBox1.Controls.Add(this.tb_Exposure1);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.tb_CameraCmd1);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.tb_RobootCmd1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(3, 126);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(464, 98);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Mark1配置";
            // 
            // cB_VisionCheckEnable1
            // 
            this.cB_VisionCheckEnable1.AutoSize = true;
            this.cB_VisionCheckEnable1.Location = new System.Drawing.Point(248, 69);
            this.cB_VisionCheckEnable1.Name = "cB_VisionCheckEnable1";
            this.cB_VisionCheckEnable1.Size = new System.Drawing.Size(132, 16);
            this.cB_VisionCheckEnable1.TabIndex = 10;
            this.cB_VisionCheckEnable1.Text = "是否Mark点视觉检测";
            this.cB_VisionCheckEnable1.UseVisualStyleBackColor = true;
            this.cB_VisionCheckEnable1.CheckedChanged += new System.EventHandler(this.cB_VisionCheckEnable1_CheckedChanged);
            // 
            // cB_LightEnable1
            // 
            this.cB_LightEnable1.AutoSize = true;
            this.cB_LightEnable1.Location = new System.Drawing.Point(248, 47);
            this.cB_LightEnable1.Name = "cB_LightEnable1";
            this.cB_LightEnable1.Size = new System.Drawing.Size(96, 16);
            this.cB_LightEnable1.TabIndex = 9;
            this.cB_LightEnable1.Text = "是否开启光源";
            this.cB_LightEnable1.UseVisualStyleBackColor = true;
            this.cB_LightEnable1.CheckedChanged += new System.EventHandler(this.cB_LightEnable1_CheckedChanged);
            // 
            // tb_Exposure1
            // 
            this.tb_Exposure1.Location = new System.Drawing.Point(293, 20);
            this.tb_Exposure1.Name = "tb_Exposure1";
            this.tb_Exposure1.Size = new System.Drawing.Size(100, 21);
            this.tb_Exposure1.TabIndex = 8;
            this.tb_Exposure1.TextChanged += new System.EventHandler(this.tb_Exposure1_TextChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(246, 23);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(41, 12);
            this.label11.TabIndex = 7;
            this.label11.Text = "曝光：";
            // 
            // tb_CameraCmd1
            // 
            this.tb_CameraCmd1.Location = new System.Drawing.Point(102, 57);
            this.tb_CameraCmd1.Name = "tb_CameraCmd1";
            this.tb_CameraCmd1.Size = new System.Drawing.Size(100, 21);
            this.tb_CameraCmd1.TabIndex = 3;
            this.tb_CameraCmd1.TextChanged += new System.EventHandler(this.tb_CameraCmd1_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 60);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 12);
            this.label4.TabIndex = 2;
            this.label4.Text = "相机程序号：";
            // 
            // tb_RobootCmd1
            // 
            this.tb_RobootCmd1.Location = new System.Drawing.Point(102, 20);
            this.tb_RobootCmd1.Name = "tb_RobootCmd1";
            this.tb_RobootCmd1.Size = new System.Drawing.Size(100, 21);
            this.tb_RobootCmd1.TabIndex = 1;
            this.tb_RobootCmd1.TextChanged += new System.EventHandler(this.tb_RobootCmd1_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 12);
            this.label2.TabIndex = 0;
            this.label2.Text = "机器臂程序号：";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cB_VisionCheckEnable2);
            this.groupBox2.Controls.Add(this.cB_LightEnable2);
            this.groupBox2.Controls.Add(this.tb_Exposure2);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.tb_CameraCmd2);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.tb_RobootCmd2);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Location = new System.Drawing.Point(3, 230);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(464, 106);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Mark2配置";
            // 
            // cB_VisionCheckEnable2
            // 
            this.cB_VisionCheckEnable2.AutoSize = true;
            this.cB_VisionCheckEnable2.Location = new System.Drawing.Point(248, 76);
            this.cB_VisionCheckEnable2.Name = "cB_VisionCheckEnable2";
            this.cB_VisionCheckEnable2.Size = new System.Drawing.Size(132, 16);
            this.cB_VisionCheckEnable2.TabIndex = 10;
            this.cB_VisionCheckEnable2.Text = "是否Mark点视觉检测";
            this.cB_VisionCheckEnable2.UseVisualStyleBackColor = true;
            this.cB_VisionCheckEnable2.CheckedChanged += new System.EventHandler(this.cB_VisionCheckEnable2_CheckedChanged);
            // 
            // cB_LightEnable2
            // 
            this.cB_LightEnable2.AutoSize = true;
            this.cB_LightEnable2.Location = new System.Drawing.Point(248, 54);
            this.cB_LightEnable2.Name = "cB_LightEnable2";
            this.cB_LightEnable2.Size = new System.Drawing.Size(96, 16);
            this.cB_LightEnable2.TabIndex = 8;
            this.cB_LightEnable2.Text = "是否开启光源";
            this.cB_LightEnable2.UseVisualStyleBackColor = true;
            this.cB_LightEnable2.CheckedChanged += new System.EventHandler(this.cB_LightEnable2_CheckedChanged);
            // 
            // tb_Exposure2
            // 
            this.tb_Exposure2.Location = new System.Drawing.Point(293, 27);
            this.tb_Exposure2.Name = "tb_Exposure2";
            this.tb_Exposure2.Size = new System.Drawing.Size(100, 21);
            this.tb_Exposure2.TabIndex = 7;
            this.tb_Exposure2.TextChanged += new System.EventHandler(this.tb_Exposure2_TextChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(246, 30);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(41, 12);
            this.label10.TabIndex = 6;
            this.label10.Text = "曝光：";
            // 
            // tb_CameraCmd2
            // 
            this.tb_CameraCmd2.Location = new System.Drawing.Point(102, 67);
            this.tb_CameraCmd2.Name = "tb_CameraCmd2";
            this.tb_CameraCmd2.Size = new System.Drawing.Size(100, 21);
            this.tb_CameraCmd2.TabIndex = 5;
            this.tb_CameraCmd2.TextChanged += new System.EventHandler(this.tb_CameraCmd2_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(13, 70);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(77, 12);
            this.label6.TabIndex = 4;
            this.label6.Text = "相机程序号：";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(13, 83);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 12);
            this.label5.TabIndex = 3;
            // 
            // tb_RobootCmd2
            // 
            this.tb_RobootCmd2.Location = new System.Drawing.Point(102, 27);
            this.tb_RobootCmd2.Name = "tb_RobootCmd2";
            this.tb_RobootCmd2.Size = new System.Drawing.Size(100, 21);
            this.tb_RobootCmd2.TabIndex = 2;
            this.tb_RobootCmd2.TextChanged += new System.EventHandler(this.tb_RobootCmd2_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 30);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 12);
            this.label3.TabIndex = 1;
            this.label3.Text = "机器臂程序号：";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label16);
            this.groupBox3.Controls.Add(this.label15);
            this.groupBox3.Controls.Add(this.label14);
            this.groupBox3.Controls.Add(this.tB_OffsetAngleMax);
            this.groupBox3.Controls.Add(this.tB_OffsetYMax);
            this.groupBox3.Controls.Add(this.tB_OffsetXMax);
            this.groupBox3.Controls.Add(this.tB_OffsetAngleMin);
            this.groupBox3.Controls.Add(this.tB_OffsetYMin);
            this.groupBox3.Controls.Add(this.tB_OffsetXMin);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Location = new System.Drawing.Point(3, 342);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(464, 125);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "极限偏移量";
            // 
            // tB_OffsetAngleMin
            // 
            this.tB_OffsetAngleMin.Location = new System.Drawing.Point(129, 87);
            this.tB_OffsetAngleMin.Name = "tB_OffsetAngleMin";
            this.tB_OffsetAngleMin.Size = new System.Drawing.Size(100, 21);
            this.tB_OffsetAngleMin.TabIndex = 9;
            this.tB_OffsetAngleMin.TextChanged += new System.EventHandler(this.tB_OffsetAngleMin_TextChanged);
            // 
            // tB_OffsetYMin
            // 
            this.tB_OffsetYMin.Location = new System.Drawing.Point(129, 60);
            this.tB_OffsetYMin.Name = "tB_OffsetYMin";
            this.tB_OffsetYMin.Size = new System.Drawing.Size(100, 21);
            this.tB_OffsetYMin.TabIndex = 8;
            this.tB_OffsetYMin.TextChanged += new System.EventHandler(this.tB_OffsetYMin_TextChanged);
            // 
            // tB_OffsetXMin
            // 
            this.tB_OffsetXMin.Location = new System.Drawing.Point(129, 33);
            this.tB_OffsetXMin.Name = "tB_OffsetXMin";
            this.tB_OffsetXMin.Size = new System.Drawing.Size(100, 21);
            this.tB_OffsetXMin.TabIndex = 7;
            this.tB_OffsetXMin.TextChanged += new System.EventHandler(this.tB_OffsetXMin_TextChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(13, 90);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(119, 12);
            this.label9.TabIndex = 6;
            this.label9.Text = "偏移量-Angle(min)：";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(13, 63);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(95, 12);
            this.label8.TabIndex = 5;
            this.label8.Text = "偏移量-Y(min)：";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(13, 36);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(95, 12);
            this.label7.TabIndex = 2;
            this.label7.Text = "偏移量-X(min)：";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.tb_GuideName);
            this.groupBox4.Controls.Add(this.label13);
            this.groupBox4.Controls.Add(this.tb_VisionMain);
            this.groupBox4.Controls.Add(this.label12);
            this.groupBox4.Location = new System.Drawing.Point(3, 4);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(464, 116);
            this.groupBox4.TabIndex = 4;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "基本配置";
            // 
            // tb_GuideName
            // 
            this.tb_GuideName.Location = new System.Drawing.Point(102, 30);
            this.tb_GuideName.Name = "tb_GuideName";
            this.tb_GuideName.Size = new System.Drawing.Size(100, 21);
            this.tb_GuideName.TabIndex = 12;
            this.tb_GuideName.TextChanged += new System.EventHandler(this.tb_GuideName_TextChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(13, 33);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(89, 12);
            this.label13.TabIndex = 11;
            this.label13.Text = "引导视觉名称：";
            // 
            // tb_VisionMain
            // 
            this.tb_VisionMain.Location = new System.Drawing.Point(102, 63);
            this.tb_VisionMain.Name = "tb_VisionMain";
            this.tb_VisionMain.Size = new System.Drawing.Size(100, 21);
            this.tb_VisionMain.TabIndex = 10;
            this.tb_VisionMain.TextChanged += new System.EventHandler(this.tb_VisionMain_TextChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(13, 66);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(77, 12);
            this.label12.TabIndex = 0;
            this.label12.Text = "视觉主程序：";
            // 
            // tB_OffsetXMax
            // 
            this.tB_OffsetXMax.Location = new System.Drawing.Point(358, 27);
            this.tB_OffsetXMax.Name = "tB_OffsetXMax";
            this.tB_OffsetXMax.Size = new System.Drawing.Size(100, 21);
            this.tB_OffsetXMax.TabIndex = 13;
            this.tB_OffsetXMax.TextChanged += new System.EventHandler(this.tB_OffsetXMax_TextChanged);
            // 
            // tB_OffsetYMax
            // 
            this.tB_OffsetYMax.Location = new System.Drawing.Point(358, 54);
            this.tB_OffsetYMax.Name = "tB_OffsetYMax";
            this.tB_OffsetYMax.Size = new System.Drawing.Size(100, 21);
            this.tB_OffsetYMax.TabIndex = 14;
            this.tB_OffsetYMax.TextChanged += new System.EventHandler(this.tB_OffsetYMax_TextChanged);
            // 
            // tB_OffsetAngleMax
            // 
            this.tB_OffsetAngleMax.Location = new System.Drawing.Point(358, 87);
            this.tB_OffsetAngleMax.Name = "tB_OffsetAngleMax";
            this.tB_OffsetAngleMax.Size = new System.Drawing.Size(100, 21);
            this.tB_OffsetAngleMax.TabIndex = 15;
            this.tB_OffsetAngleMax.TextChanged += new System.EventHandler(this.tB_OffsetAngleMax_TextChanged);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(235, 36);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(95, 12);
            this.label14.TabIndex = 16;
            this.label14.Text = "偏移量-X(max)：";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(235, 63);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(95, 12);
            this.label15.TabIndex = 17;
            this.label15.Text = "偏移量-Y(max)：";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(235, 90);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(119, 12);
            this.label16.TabIndex = 18;
            this.label16.Text = "偏移量-Angle(max)：";
            // 
            // VisionGuide
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Name = "VisionGuide";
            this.Size = new System.Drawing.Size(485, 475);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox tb_RobootCmd1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox tb_RobootCmd2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tb_CameraCmd1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tb_CameraCmd2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox tB_OffsetAngleMin;
        private System.Windows.Forms.TextBox tB_OffsetYMin;
        private System.Windows.Forms.TextBox tB_OffsetXMin;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tb_Exposure1;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox tb_Exposure2;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.CheckBox cB_LightEnable1;
        private System.Windows.Forms.CheckBox cB_LightEnable2;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox tb_VisionMain;
        private System.Windows.Forms.TextBox tb_GuideName;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.CheckBox cB_VisionCheckEnable1;
        private System.Windows.Forms.CheckBox cB_VisionCheckEnable2;
        private System.Windows.Forms.TextBox tB_OffsetAngleMax;
        private System.Windows.Forms.TextBox tB_OffsetYMax;
        private System.Windows.Forms.TextBox tB_OffsetXMax;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
    }
}
