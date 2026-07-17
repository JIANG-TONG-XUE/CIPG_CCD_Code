using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EvtApp.Ui.Dwteek;
using hzevt.Public.Model.Model;
using HZH_Controls;
using HZH_Controls.Controls;
using HZH_Controls.Forms;

namespace EvtApp.Ui.SysConfig
{
    public partial class Parameter : Form
    {
        int Type = 0;

        public Parameter(int type = 0)
        {
            Type = type;
            InitializeComponent();
        }

        private void tvMenu_AfterSelect(object sender, TreeViewEventArgs e)
        {
            panel.Controls.Clear();
            string strName = e.Node.Text.Trim();
            switch (strName)
            {
                case "注意事项":
                    AddControl(new Notes());
                    break;
                case "系统配置":
                    AddControl(new BasicSetting());
                    break;
                case "IO配置":
                    AddControl(new SetIo());
                    break;
                case "硬件配置":
                    AddControl(new Drivercfg());
                    break;
                case "流程配置":
                    AddControl(new Processcfg()); 
                    break;
                case "可视化流程配置":
                    AddControl(new ProcessVisualCfg()); 
                    break;
                case "硬件工具":
                    AddControl(new DriverTools());
                    break;
                case "IO调试":
                    AddControl(new IoDebug());
                    break;
                case "模组调试":
                    AddControl(new MoveDebug());
                    break;
                case "料仓配置":
                    AddControl(new MateriaCfg());
                    break;

                default:
                    break;
            }
        }
        private void AddControl(Control c)
        {
            this.panel.Controls.Add(c);
        }
        private void Parameter_Load(object sender, EventArgs e)
        {
            ControlHelper.FreezeControl(this, true);
            tvMenu.Nodes.Add("注意事项");
            if (Type == 0)
            {
                tvMenu.Nodes.Add("系统配置");
                tvMenu.Nodes.Add("料仓配置");
                tvMenu.Nodes.Add("IO配置");
                tvMenu.Nodes.Add("流程配置");
                tvMenu.Nodes.Add("可视化流程配置"); 
                tvMenu.Nodes.Add("硬件配置");
            }

            TreeNode tnForm = new TreeNode("业务调试");
            tnForm.Nodes.Add("IO调试");
            tnForm.Nodes.Add("硬件工具");
            
            if (Type == 0) {
                tnForm.Nodes.Add("模组调试");
            }

            tvMenu.Nodes.Add(tnForm);
        }
        
        private void Parameter_Close(object sender, EventArgs e)
        {
            //MessageBoxButtons messButton = MessageBoxButtons.OKCancel;
            //DialogResult result = MessageBox.Show($"请确认是否备份当前所有配置", "提示", messButton);
            //if (result == DialogResult.OK) {

            //    MessageBox.Show("备份完成");
            //}  
        }
    }
}
