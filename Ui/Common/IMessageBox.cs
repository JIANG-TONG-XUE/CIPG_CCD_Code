using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Ui.Common
{
    public partial class IMessageBox : Form
    {
        //静态变量
        private static string CsvFilePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "language.csv");

        private string NoteMsg = "";
        private string OkMsg = "";
        private string NgMsg = "";
        private int LanguageType = 0;

        public bool OkConfirm = false;
        public bool NgConfirm = false;

        public IMessageBox(string Note,string Ok_msg,string Ng_msg,int type)
        {
            //赋值变量
            this.NoteMsg = Note;
            this.OkMsg = Ok_msg;
            this.NgMsg = Ng_msg;
            this.LanguageType = type;
            InitializeComponent();
        }

        private void bt_Ng_Click(object sender, EventArgs e)
        {
            OkConfirm = true;
            this.Close();
        }

        private void bt_ok_Click(object sender, EventArgs e)
        {
            NgConfirm = true;
            this.Close();
        }

        private void IMessageBox_Load(object sender, EventArgs e)
        {
            //注册字符串
            //Step1:检查CsvFilePath是否存在,不存在便创建

            //Step2：解析csv的数据，如果没有该字段就注册

            //解析字符串
            switch (LanguageType) {

                //中文
                case 0: 
                    tb_Node.Text = this.NoteMsg;
                    bt_ok.Text = this.OkMsg;
                    bt_Ng.Text = this.NgMsg;
                    break;

                //英文:
                case 1:
                    break;
                
                //泰语
                case 2:
                    break;

                default:
                    break;
            }
            
        }
    }
}
