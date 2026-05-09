
namespace EvtApp.Ui.SysConfig {
    partial class MateriaCfg {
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
            this.label1 = new System.Windows.Forms.Label();
            this.tb_MateriaNum = new System.Windows.Forms.TextBox();
            this.tb_MateriaIndex = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tb_FeederCounts = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tb_RobotCmdOffset = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tb_RobotCmd = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.bt_Save = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.tb_FeederId = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tb_RobotStartGetMateria = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.tb_RobbotStartReadQr = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.tb_FeedRobotOffset = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.tb_StartCmd = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.tb_VisionCmd = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "料仓总数：";
            // 
            // tb_MateriaNum
            // 
            this.tb_MateriaNum.Location = new System.Drawing.Point(122, 23);
            this.tb_MateriaNum.Name = "tb_MateriaNum";
            this.tb_MateriaNum.Size = new System.Drawing.Size(100, 21);
            this.tb_MateriaNum.TabIndex = 1;
            // 
            // tb_MateriaIndex
            // 
            this.tb_MateriaIndex.Location = new System.Drawing.Point(94, 75);
            this.tb_MateriaIndex.Name = "tb_MateriaIndex";
            this.tb_MateriaIndex.Size = new System.Drawing.Size(100, 21);
            this.tb_MateriaIndex.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 78);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "当前仓位：";
            // 
            // tb_FeederCounts
            // 
            this.tb_FeederCounts.Location = new System.Drawing.Point(122, 75);
            this.tb_FeederCounts.Name = "tb_FeederCounts";
            this.tb_FeederCounts.Size = new System.Drawing.Size(100, 21);
            this.tb_FeederCounts.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 75);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 12);
            this.label3.TabIndex = 6;
            this.label3.Text = "供料机数量：";
            // 
            // tb_RobotCmdOffset
            // 
            this.tb_RobotCmdOffset.Location = new System.Drawing.Point(405, 20);
            this.tb_RobotCmdOffset.Name = "tb_RobotCmdOffset";
            this.tb_RobotCmdOffset.Size = new System.Drawing.Size(100, 21);
            this.tb_RobotCmdOffset.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(274, 23);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(101, 12);
            this.label4.TabIndex = 4;
            this.label4.Text = "单步机械臂偏移：";
            // 
            // tb_RobotCmd
            // 
            this.tb_RobotCmd.Location = new System.Drawing.Point(94, 120);
            this.tb_RobotCmd.Name = "tb_RobotCmd";
            this.tb_RobotCmd.Size = new System.Drawing.Size(100, 21);
            this.tb_RobotCmd.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(15, 123);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 12);
            this.label5.TabIndex = 8;
            this.label5.Text = "机械臂指令：";
            // 
            // bt_Save
            // 
            this.bt_Save.Location = new System.Drawing.Point(548, 465);
            this.bt_Save.Name = "bt_Save";
            this.bt_Save.Size = new System.Drawing.Size(101, 44);
            this.bt_Save.TabIndex = 12;
            this.bt_Save.Text = "保存";
            this.bt_Save.UseVisualStyleBackColor = true;
            this.bt_Save.Click += new System.EventHandler(this.bt_Save_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.tb_FeederId);
            this.groupBox1.Controls.Add(this.tb_RobotCmd);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.tb_VisionCmd);
            this.groupBox1.Controls.Add(this.tb_MateriaIndex);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Location = new System.Drawing.Point(21, 215);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(217, 228);
            this.groupBox1.TabIndex = 13;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "当前点位";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(15, 37);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(77, 12);
            this.label7.TabIndex = 12;
            this.label7.Text = "当前供料机：";
            // 
            // tb_FeederId
            // 
            this.tb_FeederId.Location = new System.Drawing.Point(94, 34);
            this.tb_FeederId.Name = "tb_FeederId";
            this.tb_FeederId.Size = new System.Drawing.Size(100, 21);
            this.tb_FeederId.TabIndex = 13;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tb_RobotStartGetMateria);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.tb_RobbotStartReadQr);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.tb_FeedRobotOffset);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.tb_StartCmd);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.tb_RobotCmdOffset);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.tb_MateriaNum);
            this.groupBox2.Controls.Add(this.tb_FeederCounts);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Location = new System.Drawing.Point(21, 22);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(621, 167);
            this.groupBox2.TabIndex = 14;
            this.groupBox2.TabStop = false;
            // 
            // tb_RobotStartGetMateria
            // 
            this.tb_RobotStartGetMateria.Location = new System.Drawing.Point(405, 122);
            this.tb_RobotStartGetMateria.Name = "tb_RobotStartGetMateria";
            this.tb_RobotStartGetMateria.Size = new System.Drawing.Size(100, 21);
            this.tb_RobotStartGetMateria.TabIndex = 15;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(274, 125);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(101, 12);
            this.label11.TabIndex = 14;
            this.label11.Text = "机械臂取料程序：";
            // 
            // tb_RobbotStartReadQr
            // 
            this.tb_RobbotStartReadQr.Location = new System.Drawing.Point(405, 90);
            this.tb_RobbotStartReadQr.Name = "tb_RobbotStartReadQr";
            this.tb_RobbotStartReadQr.Size = new System.Drawing.Size(100, 21);
            this.tb_RobbotStartReadQr.TabIndex = 13;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(274, 93);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(125, 12);
            this.label10.TabIndex = 12;
            this.label10.Text = "机械臂读码起始程序：";
            // 
            // tb_FeedRobotOffset
            // 
            this.tb_FeedRobotOffset.Location = new System.Drawing.Point(122, 122);
            this.tb_FeedRobotOffset.Name = "tb_FeedRobotOffset";
            this.tb_FeedRobotOffset.Size = new System.Drawing.Size(100, 21);
            this.tb_FeedRobotOffset.TabIndex = 11;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(15, 125);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(101, 12);
            this.label9.TabIndex = 10;
            this.label9.Text = "料仓机械臂偏移：";
            // 
            // tb_StartCmd
            // 
            this.tb_StartCmd.Location = new System.Drawing.Point(405, 57);
            this.tb_StartCmd.Name = "tb_StartCmd";
            this.tb_StartCmd.Size = new System.Drawing.Size(100, 21);
            this.tb_StartCmd.TabIndex = 9;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(274, 60);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(125, 12);
            this.label8.TabIndex = 8;
            this.label8.Text = "机械臂起始引导程序：";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(15, 167);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(65, 12);
            this.label6.TabIndex = 10;
            this.label6.Text = "视觉指令：";
            // 
            // tb_VisionCmd
            // 
            this.tb_VisionCmd.Location = new System.Drawing.Point(94, 164);
            this.tb_VisionCmd.Name = "tb_VisionCmd";
            this.tb_VisionCmd.Size = new System.Drawing.Size(100, 21);
            this.tb_VisionCmd.TabIndex = 11;
            // 
            // MateriaCfg
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.bt_Save);
            this.Name = "MateriaCfg";
            this.Size = new System.Drawing.Size(680, 530);
            this.Load += new System.EventHandler(this.MateriaCfg_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tb_MateriaNum;
        private System.Windows.Forms.TextBox tb_MateriaIndex;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tb_FeederCounts;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tb_RobotCmdOffset;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tb_RobotCmd;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button bt_Save;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tb_FeederId;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox tb_FeedRobotOffset;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox tb_StartCmd;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox tb_RobbotStartReadQr;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox tb_RobotStartGetMateria;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox tb_VisionCmd;
        private System.Windows.Forms.Label label6;
    }
}
