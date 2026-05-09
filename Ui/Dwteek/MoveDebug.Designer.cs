
namespace EvtApp.Ui.Dwteek {
    partial class MoveDebug {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent() {
            this.bt_Stop = new System.Windows.Forms.Button();
            this.X_A = new System.Windows.Forms.Button();
            this.X_R = new System.Windows.Forms.Button();
            this.Y_A = new System.Windows.Forms.Button();
            this.Y_R = new System.Windows.Forms.Button();
            this.Z_A = new System.Windows.Forms.Button();
            this.Z_R = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tb_X = new System.Windows.Forms.TextBox();
            this.tb_Y = new System.Windows.Forms.TextBox();
            this.tb_Z = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.bt_Run = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.bt_Reset = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.tb_Desc = new System.Windows.Forms.TextBox();
            this.cb_ID = new System.Windows.Forms.ComboBox();
            this.bt_LoadPoint = new System.Windows.Forms.Button();
            this.bt_Bind = new System.Windows.Forms.Button();
            this.cb_Product = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.Cb_DriverName = new System.Windows.Forms.ComboBox();
            this.bt_SetSpeed = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.tb_Speed = new System.Windows.Forms.TextBox();
            this.lb_Pulse = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.SuspendLayout();
            // 
            // bt_Stop
            // 
            this.bt_Stop.Location = new System.Drawing.Point(125, 20);
            this.bt_Stop.Name = "bt_Stop";
            this.bt_Stop.Size = new System.Drawing.Size(75, 46);
            this.bt_Stop.TabIndex = 0;
            this.bt_Stop.Text = "停止";
            this.bt_Stop.UseVisualStyleBackColor = true;
            this.bt_Stop.Click += new System.EventHandler(this.bt_Stop_Click);
            // 
            // X_A
            // 
            this.X_A.Location = new System.Drawing.Point(8, 34);
            this.X_A.Name = "X_A";
            this.X_A.Size = new System.Drawing.Size(75, 46);
            this.X_A.TabIndex = 1;
            this.X_A.Text = "X+";
            this.X_A.UseVisualStyleBackColor = true;
            this.X_A.MouseDown += new System.Windows.Forms.MouseEventHandler(this.X_A_MouseDown);
            this.X_A.MouseUp += new System.Windows.Forms.MouseEventHandler(this.X_A_MouseUp);
            // 
            // X_R
            // 
            this.X_R.Location = new System.Drawing.Point(8, 96);
            this.X_R.Name = "X_R";
            this.X_R.Size = new System.Drawing.Size(75, 46);
            this.X_R.TabIndex = 2;
            this.X_R.Text = "X-";
            this.X_R.UseVisualStyleBackColor = true;
            this.X_R.MouseDown += new System.Windows.Forms.MouseEventHandler(this.X_R_MouseDown);
            this.X_R.MouseUp += new System.Windows.Forms.MouseEventHandler(this.X_R_MouseUp);
            // 
            // Y_A
            // 
            this.Y_A.Location = new System.Drawing.Point(100, 34);
            this.Y_A.Name = "Y_A";
            this.Y_A.Size = new System.Drawing.Size(75, 46);
            this.Y_A.TabIndex = 3;
            this.Y_A.Text = "Y+";
            this.Y_A.UseVisualStyleBackColor = true;
            this.Y_A.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Y_A_MouseDown);
            this.Y_A.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Y_A_MouseUp);
            // 
            // Y_R
            // 
            this.Y_R.Location = new System.Drawing.Point(100, 96);
            this.Y_R.Name = "Y_R";
            this.Y_R.Size = new System.Drawing.Size(75, 46);
            this.Y_R.TabIndex = 4;
            this.Y_R.Text = "Y-";
            this.Y_R.UseVisualStyleBackColor = true;
            this.Y_R.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Y_R_MouseDown);
            this.Y_R.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Y_R_MouseUp);
            // 
            // Z_A
            // 
            this.Z_A.Location = new System.Drawing.Point(192, 34);
            this.Z_A.Name = "Z_A";
            this.Z_A.Size = new System.Drawing.Size(75, 46);
            this.Z_A.TabIndex = 5;
            this.Z_A.Text = "Z+";
            this.Z_A.UseVisualStyleBackColor = true;
            this.Z_A.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Z_A_MouseDown);
            this.Z_A.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Z_A_MouseUp);
            // 
            // Z_R
            // 
            this.Z_R.Location = new System.Drawing.Point(192, 96);
            this.Z_R.Name = "Z_R";
            this.Z_R.Size = new System.Drawing.Size(75, 46);
            this.Z_R.TabIndex = 6;
            this.Z_R.Text = "Z-";
            this.Z_R.UseVisualStyleBackColor = true;
            this.Z_R.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Z_R_MouseDown);
            this.Z_R.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Z_R_MouseUp);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.Y_R);
            this.groupBox1.Controls.Add(this.Z_R);
            this.groupBox1.Controls.Add(this.X_A);
            this.groupBox1.Controls.Add(this.Z_A);
            this.groupBox1.Controls.Add(this.X_R);
            this.groupBox1.Controls.Add(this.Y_A);
            this.groupBox1.Location = new System.Drawing.Point(32, 45);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(279, 177);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "点动";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(17, 12);
            this.label1.TabIndex = 8;
            this.label1.Text = "X:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 84);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(17, 12);
            this.label2.TabIndex = 9;
            this.label2.Text = "Y:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 130);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(17, 12);
            this.label3.TabIndex = 10;
            this.label3.Text = "Z:";
            // 
            // tb_X
            // 
            this.tb_X.Location = new System.Drawing.Point(38, 35);
            this.tb_X.Name = "tb_X";
            this.tb_X.Size = new System.Drawing.Size(83, 21);
            this.tb_X.TabIndex = 11;
            // 
            // tb_Y
            // 
            this.tb_Y.Location = new System.Drawing.Point(38, 81);
            this.tb_Y.Name = "tb_Y";
            this.tb_Y.Size = new System.Drawing.Size(83, 21);
            this.tb_Y.TabIndex = 12;
            // 
            // tb_Z
            // 
            this.tb_Z.Location = new System.Drawing.Point(38, 127);
            this.tb_Z.Name = "tb_Z";
            this.tb_Z.Size = new System.Drawing.Size(83, 21);
            this.tb_Z.TabIndex = 13;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lb_Pulse);
            this.groupBox2.Controls.Add(this.bt_Run);
            this.groupBox2.Controls.Add(this.tb_Y);
            this.groupBox2.Controls.Add(this.tb_Z);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.tb_X);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Location = new System.Drawing.Point(318, 45);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(217, 177);
            this.groupBox2.TabIndex = 14;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "空间坐标";
            // 
            // bt_Run
            // 
            this.bt_Run.Location = new System.Drawing.Point(136, 67);
            this.bt_Run.Name = "bt_Run";
            this.bt_Run.Size = new System.Drawing.Size(75, 46);
            this.bt_Run.TabIndex = 2;
            this.bt_Run.Text = "运动";
            this.bt_Run.UseVisualStyleBackColor = true;
            this.bt_Run.Click += new System.EventHandler(this.bt_Run_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.bt_Reset);
            this.groupBox3.Controls.Add(this.bt_Stop);
            this.groupBox3.Location = new System.Drawing.Point(318, 228);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(217, 83);
            this.groupBox3.TabIndex = 15;
            this.groupBox3.TabStop = false;
            // 
            // bt_Reset
            // 
            this.bt_Reset.Location = new System.Drawing.Point(27, 20);
            this.bt_Reset.Name = "bt_Reset";
            this.bt_Reset.Size = new System.Drawing.Size(75, 46);
            this.bt_Reset.TabIndex = 1;
            this.bt_Reset.Text = "回原";
            this.bt_Reset.UseVisualStyleBackColor = true;
            this.bt_Reset.Click += new System.EventHandler(this.bt_Reset_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.label7);
            this.groupBox4.Controls.Add(this.tb_Desc);
            this.groupBox4.Controls.Add(this.cb_ID);
            this.groupBox4.Controls.Add(this.bt_LoadPoint);
            this.groupBox4.Controls.Add(this.bt_Bind);
            this.groupBox4.Controls.Add(this.cb_Product);
            this.groupBox4.Controls.Add(this.label4);
            this.groupBox4.Controls.Add(this.label5);
            this.groupBox4.Location = new System.Drawing.Point(32, 229);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(279, 270);
            this.groupBox4.TabIndex = 16;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "数据库配置";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(41, 126);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(53, 12);
            this.label7.TabIndex = 24;
            this.label7.Text = "点位描述";
            // 
            // tb_Desc
            // 
            this.tb_Desc.Location = new System.Drawing.Point(101, 123);
            this.tb_Desc.Name = "tb_Desc";
            this.tb_Desc.Size = new System.Drawing.Size(120, 21);
            this.tb_Desc.TabIndex = 23;
            // 
            // cb_ID
            // 
            this.cb_ID.FormattingEnabled = true;
            this.cb_ID.Location = new System.Drawing.Point(100, 89);
            this.cb_ID.Name = "cb_ID";
            this.cb_ID.Size = new System.Drawing.Size(121, 20);
            this.cb_ID.TabIndex = 21;
            this.cb_ID.SelectedIndexChanged += new System.EventHandler(this.cb_ID_SelectedIndexChanged);
            // 
            // bt_LoadPoint
            // 
            this.bt_LoadPoint.Location = new System.Drawing.Point(6, 191);
            this.bt_LoadPoint.Name = "bt_LoadPoint";
            this.bt_LoadPoint.Size = new System.Drawing.Size(114, 46);
            this.bt_LoadPoint.TabIndex = 22;
            this.bt_LoadPoint.Text = "加载空间坐标";
            this.bt_LoadPoint.UseVisualStyleBackColor = true;
            this.bt_LoadPoint.Click += new System.EventHandler(this.bt_LoadPoint_Click);
            // 
            // bt_Bind
            // 
            this.bt_Bind.Location = new System.Drawing.Point(143, 191);
            this.bt_Bind.Name = "bt_Bind";
            this.bt_Bind.Size = new System.Drawing.Size(111, 46);
            this.bt_Bind.TabIndex = 14;
            this.bt_Bind.Text = "绑定机种序号坐标";
            this.bt_Bind.UseVisualStyleBackColor = true;
            this.bt_Bind.Click += new System.EventHandler(this.bt_Bind_Click);
            // 
            // cb_Product
            // 
            this.cb_Product.FormattingEnabled = true;
            this.cb_Product.Location = new System.Drawing.Point(100, 55);
            this.cb_Product.Name = "cb_Product";
            this.cb_Product.Size = new System.Drawing.Size(121, 20);
            this.cb_Product.TabIndex = 20;
            this.cb_Product.SelectedIndexChanged += new System.EventHandler(this.cb_Product_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(41, 55);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 12);
            this.label4.TabIndex = 14;
            this.label4.Text = "机种名：";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(41, 92);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(29, 12);
            this.label5.TabIndex = 15;
            this.label5.Text = "ID：";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 88);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(65, 12);
            this.label6.TabIndex = 17;
            this.label6.Text = "模组驱动：";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(125, 122);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(66, 43);
            this.button1.TabIndex = 2;
            this.button1.Text = "加载驱动";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.Cb_DriverName);
            this.groupBox5.Controls.Add(this.bt_SetSpeed);
            this.groupBox5.Controls.Add(this.label8);
            this.groupBox5.Controls.Add(this.tb_Speed);
            this.groupBox5.Controls.Add(this.button1);
            this.groupBox5.Controls.Add(this.label6);
            this.groupBox5.Location = new System.Drawing.Point(318, 318);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(217, 181);
            this.groupBox5.TabIndex = 19;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "驱动器管理";
            // 
            // Cb_DriverName
            // 
            this.Cb_DriverName.FormattingEnabled = true;
            this.Cb_DriverName.Location = new System.Drawing.Point(66, 85);
            this.Cb_DriverName.Name = "Cb_DriverName";
            this.Cb_DriverName.Size = new System.Drawing.Size(125, 20);
            this.Cb_DriverName.TabIndex = 20;
            // 
            // bt_SetSpeed
            // 
            this.bt_SetSpeed.Location = new System.Drawing.Point(16, 122);
            this.bt_SetSpeed.Name = "bt_SetSpeed";
            this.bt_SetSpeed.Size = new System.Drawing.Size(66, 43);
            this.bt_SetSpeed.TabIndex = 19;
            this.bt_SetSpeed.Text = "设定速度";
            this.bt_SetSpeed.UseVisualStyleBackColor = true;
            this.bt_SetSpeed.Click += new System.EventHandler(this.bt_SetSpeed_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 52);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(59, 12);
            this.label8.TabIndex = 14;
            this.label8.Text = "速度设定:";
            // 
            // tb_Speed
            // 
            this.tb_Speed.Location = new System.Drawing.Point(66, 49);
            this.tb_Speed.Name = "tb_Speed";
            this.tb_Speed.Size = new System.Drawing.Size(125, 21);
            this.tb_Speed.TabIndex = 14;
            // 
            // lb_Pulse
            // 
            this.lb_Pulse.AutoSize = true;
            this.lb_Pulse.Location = new System.Drawing.Point(134, 17);
            this.lb_Pulse.Name = "lb_Pulse";
            this.lb_Pulse.Size = new System.Drawing.Size(71, 12);
            this.lb_Pulse.TabIndex = 14;
            this.lb_Pulse.Text = "单位:脉冲数";
            // 
            // MoveDebug
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "MoveDebug";
            this.Size = new System.Drawing.Size(560, 520);
            this.Load += new System.EventHandler(this.MoveDebug_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button bt_Stop;
        private System.Windows.Forms.Button X_A;
        private System.Windows.Forms.Button X_R;
        private System.Windows.Forms.Button Y_A;
        private System.Windows.Forms.Button Y_R;
        private System.Windows.Forms.Button Z_A;
        private System.Windows.Forms.Button Z_R;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tb_X;
        private System.Windows.Forms.TextBox tb_Y;
        private System.Windows.Forms.TextBox tb_Z;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button bt_Reset;
        private System.Windows.Forms.Button bt_Run;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button bt_Bind;
        private System.Windows.Forms.ComboBox cb_Product;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox cb_ID;
        private System.Windows.Forms.Button bt_LoadPoint;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tb_Desc;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button bt_SetSpeed;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox tb_Speed;
        private System.Windows.Forms.ComboBox Cb_DriverName;
        private System.Windows.Forms.Label lb_Pulse;
    }
}
