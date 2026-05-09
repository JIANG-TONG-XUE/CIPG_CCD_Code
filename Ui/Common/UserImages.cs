using EvtApp.Tools;
using EvtApp.UiModle.CommonModle;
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
    public partial class UserImages : UserControl
    {
        int Type = -1;
        ImageModle image;
        PreviewPage PictureHandle = new PreviewPage();
        string FilePath = "";
        string Station;
        public UserImages(int type,string station)
        {
            InitializeComponent();
            Station = station;
        }

        private void pictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            PictureHandle.pictureBox_MouseDown(pictureBox, sender, e);
        }

        private void pictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            PictureHandle.pictureBox_MouseUp(sender, e);
        }

        private void pictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            PictureHandle.pictureBox_MouseMove(pictureBox, sender, e);
        }

        private void pictureBox_MouseWheel(object sender, MouseEventArgs e)
        {
            PictureHandle.pictureBox_MouseWheel(pictureBox, sender, e);
        }

        private bool SetImage(object obj) {
            bool ret = false;
            try
            {
                Image image = (Image)obj;
                pictureBox.Invoke(new Action(()=> {
                    pictureBox.Image = image;
                }));

                if (!File.Exists(FilePath))
                {
                    File.Create(FilePath);
                }
                pictureBox.Image.Save(FilePath);
                PictureHandle.OpenPictureComon(pictureBox,FilePath);
            }
            catch (Exception ex)
            {
                ExHandle handle = new ExHandle(
                    ExCode.UIEx,
                    WarnCode.Interface_Run_Err,
                    ex.ToString()
                    );
            }
            return ret;
        }
        private void UserImages_Load(object sender, EventArgs e)
        {
            switch (Type)
            {
                case 1:
                    image = new ImageModle(Station + "SetEsop", SetImage);
                    string FileFold = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TEMP");
                    if (!Directory.Exists(FileFold))
                    {
                        Directory.CreateDirectory(FileFold);
                    }
                    FilePath = Path.Combine(FileFold, "Esop.png");
                    break;
                default:
                    break;
            }
        }
    }
}
