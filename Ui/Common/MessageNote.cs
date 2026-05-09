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
    public partial class MessageNote : Form
    {
        Image _image = null;
        string _note = "";

        public MessageNote(string note, Image p = null )
        {
            InitializeComponent();

            _image = p;
            _note = note;
        }

        private void MessageNote_Load(object sender, EventArgs e)
        {
            if (_image != null) {

                this.pictureBox1.Image = _image;
                this.label1.Text = "扫码查看";
            }

            this.textBox1.Text = _note;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
