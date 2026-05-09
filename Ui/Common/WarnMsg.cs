using HZH_Controls.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Ui.Common
{
    public partial class WarnMsg : UserControl
    {
        public WarnMsg()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            List<TimeLineItem> lists = new List<TimeLineItem>();
            if (ExHandle.msg.Count > 0)
            {
                for (int i = 0; i < ExHandle.msg.Count; i++)
                {
                    string msg = "";
                    TimeLineItem item = new TimeLineItem();
                    item.Title = ExHandle.msg[i].T.ToString("g");
                    msg += "警告类型：" + ExHandle.msg[i].Code.ToString() + "\n\r";
                    msg += "警告编码：" + ExHandle.msg[i].Warn.ToString() + "\n\r";
                    msg += "警告详情：" + ExHandle.msg[i].Ex.ToString() + "\n\r";
                    msg += "相关建议：" + ExHandle.msg[i].Suggest.ToString() + "\n\r";
                    item.Details = msg;
                    lists.Add(item);
                }
                TimeLineItem[] timeLine = new TimeLineItem[lists.Count];
                for (int i = 0; i < lists.Count; i++)
                {
                    timeLine[i] = lists[i];
                }
                ucTimeLine1.Items = timeLine;
            }
        }
    }
}
