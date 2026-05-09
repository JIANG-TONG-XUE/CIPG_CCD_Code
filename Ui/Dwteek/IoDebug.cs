using EvtApp.Common;
using EvtApp.modle;
using EvtApp.modle.IOModle;
using EvtApp.Tools;
using EvtApp.UiModle;
using Lib.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Ui
{
    public partial class IoDebug : UserControl
    {
        int Mod = 1;
        bool btlock = false;
        bool btnlock = false;

        IOInput input = new IOInput();
        IOOutput output = new IOOutput();
        LogMgr Log = new LogMgr(LogType.IODebug);

        public IoDebug()
        {
            InitializeComponent();
        }

        #region 页面展示
        public void RefreshIn(int mod)
        {
            input.GetINput();
            for (int j = 0; j < 16; j++) {
                int i = 0;

                for ( i = 0; i < IoManager.Ios.Count; i++) {
                    
                    if (!IoManager.Ios[i].IsOutput
                    && IoManager.Ios[i].Mod == mod
                    && IoManager.Ios[i].Index == j) {                       
                        gB_Input.Controls[j].Text = IoManager.Ios[i].Desc;
                        ((Button)gB_Input.Controls[j]).BackColor = IoManager.Ios[i].Stat ? Color.Lime : Color.White;
                        break;
                    }

                    if (mod == 4) {
                        
                        if (!IoManager.Ios[i].IsOutput
                        && IoManager.Ios[i].Mod == 3
                        && IoManager.Ios[i].Index == (j +16)) {
                            gB_Input.Controls[j].Text = IoManager.Ios[i].Desc;
                            ((Button)gB_Input.Controls[j]).BackColor = IoManager.Ios[i].Stat ? Color.Lime : Color.White;
                            break;
                        }
                    }
                }

                if (i == IoManager.Ios.Count) {
                    gB_Input.Controls[j].Text = "保留";
                    ((Button)gB_Input.Controls[j]).BackColor = Color.White;
                }
            }
        }
        public void RefreshOut(int mod)
        {
            output.GetOutput();
            for (int j = 0; j < 16; j++) {
                int i = 0;
                
                for (i = 0; i < IoManager.Ios.Count; i++) {
                    
                    if (IoManager.Ios[i].IsOutput
                        && IoManager.Ios[i].Mod == mod
                        & IoManager.Ios[i].Index == j) {

                        gB_Output.Controls[j].Text = IoManager.Ios[i].Desc;
                        ((Button)gB_Output.Controls[j]).BackColor = IoManager.Ios[i].Stat ? Color.Lime : Color.White;
                        break;
                    }

                    if (mod == 4) {

                        if (IoManager.Ios[i].IsOutput
                            && IoManager.Ios[i].Mod == 3
                            && IoManager.Ios[i].Index == (j + 16)) {

                            gB_Output.Controls[j].Text = IoManager.Ios[i].Desc;
                            ((Button)gB_Output.Controls[j]).BackColor = IoManager.Ios[i].Stat ? Color.Lime : Color.White;
                            break;
                        }
                    }

                }

                if (i == IoManager.Ios.Count) {
                     gB_Output.Controls[j].Text = "保留";
                    ((Button)gB_Output.Controls[j]).BackColor = Color.White;
                }
            }
        }
        private void InitView()
        {
            int intputNumner = 16;
            int outputNumber = 16;
            int rowSpace = 60;
            int columnSpace = 105;
            int leftSpace = 5;
            int topSpace = 15;
            int numberInRow = 4;
            int buttonWidth = 100;
            int buttonHeight = 40;

            for (int i = 0; i < intputNumner; i++)
            {
                int rowIndex = i / numberInRow;
                int columnIndex = i % numberInRow;
                Button button = new Button
                {
                    Name = "intput" + i.ToString(),
                    Text = i.ToString(),
                    FlatStyle = FlatStyle.Flat,
                    Width = buttonWidth,
                    Height = buttonHeight,
                    Location = new Point(
                        columnIndex * columnSpace + leftSpace,
                        rowIndex * rowSpace + topSpace),
                    Font = new System.Drawing.Font(
                        "微软雅黑", 6F, System.Drawing.FontStyle.Bold,
                        System.Drawing.GraphicsUnit.Point, ((byte)(134)))
            };
                gB_Input.Controls.Add(button);
            }

            for (int i = 0; i < outputNumber; i++)
            {
                int rowIndex = i / numberInRow;
                int columnIndex = i % numberInRow;
                Button button = new Button
                {
                    Name = "output" + i.ToString(),
                    Text = i.ToString(),
                    Tag = i.ToString(),
                    FlatStyle = FlatStyle.Flat,
                    Width = buttonWidth,
                    Height = buttonHeight,
                    Location = new Point(
                        columnIndex * columnSpace + leftSpace, 
                        rowIndex * rowSpace + topSpace),
                    Font = new System.Drawing.Font(
                        "微软雅黑", 6F, System.Drawing.FontStyle.Bold,
                        System.Drawing.GraphicsUnit.Point, ((byte)(134)))

                };
                button.Click += new System.EventHandler(this.OutputButton_Click);
                gB_Output.Controls.Add(button);
            }
        }
        #endregion

        #region 命令事件
        private void setOut(int mod, int index, bool stat) {
            
            for (int i = 0; i < IoManager.Ios.Count; i++) {
                
                if (IoManager.Ios[i].IsOutput
                && IoManager.Ios[i].Mod == mod
                && IoManager.Ios[i].Index == index) {

                    Log.LogInfo($"IO调试，点击：{IoManager.Ios[i].Desc}--->{stat}");
                    output.SetOutput(IoManager.Ios[i].Name, stat);
                    break;
                }

                if (IoManager.Ios[i].IsOutput
                    && IoManager.Ios[i].Mod == 3
                    && mod == 4
                    && IoManager.Ios[i].Index == (index + 16)) {

                    Log.LogInfo($"IO调试，点击：{IoManager.Ios[i].Desc}--->{stat}");
                    output.SetOutput(IoManager.Ios[i].Name, stat);
                    break;
                }
            }
        }
        private void OutputButton_Click(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(((Button)sender).Tag);
            bool newValue = ((Button)sender).BackColor 
                == Color.Lime ? false : true;
            setOut(Mod -1, index, newValue);
        }
        
        private void Bt_Last_Click(object sender, EventArgs e)
        {
            if (!btlock) {
                btlock = true;
                
                
                if (Mod >= 2) {
                    Mod--;
                    RefreshIn(Mod - 1);
                    RefreshOut(Mod - 1);
                    lb_Pages.Text = Mod.ToString() + "/9";
                } 
                else {
                    //Mod = 1;
                    //RefreshIn(Mod - 1);
                    //RefreshOut(Mod - 1);
                    //lb_Pages.Text = Mod.ToString() + "/5";
                    //return;
                }

                btlock = false;
            }
                
        }
        private void Bt_Next_Click(object sender, EventArgs e)
        {
            if (!btnlock) {
                btnlock = true;
                
                
                if (Mod <= 8) {
                    Mod++;
                    RefreshIn(Mod - 1);
                    RefreshOut(Mod - 1);
                    lb_Pages.Text = Mod.ToString() + "/9";
                    //Mod++;

                } 
                else {
                    //Mod = 1;
                    //RefreshIn(Mod - 1);
                    //RefreshOut(Mod - 1);
                    //lb_Pages.Text = Mod.ToString() + "/5";
                    //return;
                }

                btnlock = false;
            }
        }
        #endregion

        private void IODebu_Load(object sender, EventArgs e)
        {
            InitView();
            RefreshIn(Mod - 1);
            RefreshOut(Mod - 1);
        }

        private void timer1_Tick(object sender, EventArgs e) {
            RefreshIn(Mod - 1);
            RefreshOut(Mod - 1);
        }
    }
}
