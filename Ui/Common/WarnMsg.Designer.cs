
namespace EvtApp.Ui.Common
{
    partial class WarnMsg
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
            this.components = new System.ComponentModel.Container();
            HZH_Controls.Controls.TimeLineItem timeLineItem1 = new HZH_Controls.Controls.TimeLineItem();
            HZH_Controls.Controls.TimeLineItem timeLineItem2 = new HZH_Controls.Controls.TimeLineItem();
            HZH_Controls.Controls.TimeLineItem timeLineItem3 = new HZH_Controls.Controls.TimeLineItem();
            HZH_Controls.Controls.TimeLineItem timeLineItem4 = new HZH_Controls.Controls.TimeLineItem();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.ucTimeLine1 = new HZH_Controls.Controls.UCTimeLine();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 10000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // ucTimeLine1
            // 
            this.ucTimeLine1.AutoScroll = true;
            this.ucTimeLine1.DetailsFont = new System.Drawing.Font("微软雅黑", 10F);
            this.ucTimeLine1.DetailsForcolor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.ucTimeLine1.Items = new HZH_Controls.Controls.TimeLineItem[] {};
            this.ucTimeLine1.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(147)))), ((int)(((byte)(153)))));
            this.ucTimeLine1.Location = new System.Drawing.Point(3, 3);
            this.ucTimeLine1.Name = "ucTimeLine1";
            this.ucTimeLine1.Padding = new System.Windows.Forms.Padding(30, 0, 0, 0);
            this.ucTimeLine1.Size = new System.Drawing.Size(545, 514);
            this.ucTimeLine1.TabIndex = 0;
            this.ucTimeLine1.TitleFont = new System.Drawing.Font("微软雅黑", 14F);
            this.ucTimeLine1.TitleForcolor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(49)))), ((int)(((byte)(51)))));
            // 
            // WarnMsg
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.ucTimeLine1);
            this.Name = "WarnMsg";
            this.Size = new System.Drawing.Size(560, 520);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer timer1;
        private HZH_Controls.Controls.UCTimeLine ucTimeLine1;
    }
}
