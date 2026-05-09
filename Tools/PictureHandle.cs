using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Tools
{
    class PreviewPage
    {
        Bitmap myBmp;
        Point mouseDownPoint = new Point(); //记录拖拽过程鼠标位置
        bool isMove = false;    //判断鼠标在picturebox上移动时，是否处于拖拽过程(鼠标左键是否按下)
        int zoomStep = 100;      //缩放步长
        string DirPath = "E:\\Image\\Temp1layout"; //判定NG结果的图片存放文件夹
        List<string> PicturePath = new List<string>();//图片路径集合

        //遍历文件夹
        void Director(string dir)
        {
            DirectoryInfo d = new DirectoryInfo(dir);
            FileSystemInfo[] fsinfos = d.GetFileSystemInfos();

            //清除图片集合
            PicturePath.Clear();

            foreach (FileSystemInfo fsinfo in fsinfos)
            {
                if (fsinfo is DirectoryInfo)     //判断是否为文件夹
                {
                    Director(fsinfo.FullName);//递归调用
                }
                else
                {
                    PicturePath.Add(fsinfo.FullName);//将全部路径加入集合中
                }
            }
        }

        //切换图片
        private void TraverseFolder(string OldFilePath, bool NextDirection, out string FilePath)
        {
            //step1 :遍历文件夹下全部图片
            Director(DirPath);

            //step2 ：对比图片路径
            if (string.IsNullOrEmpty(OldFilePath))
            {
                //上一张图片路径为空，默认使用集合中第一张图片
                FilePath = PicturePath[0];
            }
            else
            {
                //上一张图片路径不为空
                FilePath = OldFilePath;
                for (int i = 0; i < PicturePath.Count; i++)
                {
                    if (OldFilePath == PicturePath[i])
                    {
                        if (NextDirection)
                        {
                            if (++i < PicturePath.Count)
                            {
                                FilePath = PicturePath[i];
                            }
                        }
                        else
                        {
                            if (--i >= 0)
                            {
                                FilePath = PicturePath[i];
                            }
                        }

                        break;
                    }
                }
            }
        }

        //打开图片
        public void OpenPicture(System.Windows.Forms.PictureBox pictureBox, string OldFilePath, bool NextDirection, out string NewFilePath)
        {
            //获取下一张图片路径
            TraverseFolder(OldFilePath, NextDirection, out string FilePath);

            //更新当前文件路径
            NewFilePath = FilePath;

            //打开图片
            myBmp = new Bitmap(FilePath);
            if (myBmp == null)
            {
                MessageBox.Show("读取失败");
                return;
            }
            pictureBox.Text = FilePath;
            pictureBox.Image = myBmp;
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom; //设置picturebox为缩放模式
        }

        public void OpenPictureComon(PictureBox pictureBox, string FilePath)
        {
            myBmp = new Bitmap(FilePath);
            if (myBmp == null)
            {
                MessageBox.Show("读取失败");
                return;
            }
            pictureBox.Text = FilePath;
            pictureBox.Image = myBmp;
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom; //设置picturebox为缩放模式
        }

        //鼠标按下功能
        public void pictureBox_MouseDown(System.Windows.Forms.PictureBox pictureBox, object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                mouseDownPoint.X = Cursor.Position.X;
                mouseDownPoint.Y = Cursor.Position.Y;
                isMove = true;
                pictureBox.Focus();
            }
        }

        //鼠标松开功能
        public void pictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isMove = false;
            }
        }

        //鼠标移动功能
        public void pictureBox_MouseMove(System.Windows.Forms.PictureBox pictureBox1, object sender, MouseEventArgs e)
        {
            pictureBox1.Focus();
            if (isMove)
            {
                int x, y;
                int moveX, moveY;
                moveX = Cursor.Position.X - mouseDownPoint.X;
                moveY = Cursor.Position.Y - mouseDownPoint.Y;
                x = pictureBox1.Location.X + moveX;
                y = pictureBox1.Location.Y + moveY;
                pictureBox1.Location = new Point(x, y);
                mouseDownPoint.X = Cursor.Position.X;
                mouseDownPoint.Y = Cursor.Position.Y;
            }
        }
        //鼠标滚轮滚动功能
        public void pictureBox_MouseWheel(System.Windows.Forms.PictureBox pictureBox1, object sender, MouseEventArgs e)
        {
            int x = e.Location.X;
            int y = e.Location.Y;
            int ow = pictureBox1.Width;
            int oh = pictureBox1.Height;
            int VX, VY;
            if (e.Delta > 0)
            {
                pictureBox1.Width += zoomStep;
                pictureBox1.Height += zoomStep;

                PropertyInfo pInfo = pictureBox1.GetType().GetProperty("ImageRectangle", BindingFlags.Instance |
                    BindingFlags.NonPublic);
                Rectangle rect = (Rectangle)pInfo.GetValue(pictureBox1, null);

                pictureBox1.Width = rect.Width;
                pictureBox1.Height = rect.Height;
            }
            if (e.Delta < 0)
            {

                if (pictureBox1.Width < myBmp.Width / 10)
                    return;

                pictureBox1.Width -= zoomStep;
                pictureBox1.Height -= zoomStep;
                PropertyInfo pInfo = pictureBox1.GetType().GetProperty("ImageRectangle", BindingFlags.Instance |
                    BindingFlags.NonPublic);
                Rectangle rect = (Rectangle)pInfo.GetValue(pictureBox1, null);
                pictureBox1.Width = rect.Width;
                pictureBox1.Height = rect.Height;
            }

            VX = (int)((double)x * (ow - pictureBox1.Width) / ow);
            VY = (int)((double)y * (oh - pictureBox1.Height) / oh);
            pictureBox1.Location = new Point(pictureBox1.Location.X + VX, pictureBox1.Location.Y + VY);
        }
    }
}
