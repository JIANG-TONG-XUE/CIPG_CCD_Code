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
    public partial class VisionGuide : UserControl
    {
        public string GuideName = "";
        public string VisionMain = "";
        
        public string RobootCmd1 = "";
        public string Exposure1 = "";
        public string CameraCmd1 = "";
        public bool LightEnable1 = false;
        public bool VisionCheckEnable1 = false;

        public string RobootCmd2 = "";
        public string Exposure2 = "";
        public string CameraCmd2 = "";
        public bool LightEnable2 = false;
        public bool VisionCheckEnable2 = false;

        public string XOffSetMin = "";
        public string YOffSetMin = "";
        public string AngleOffSetMin = "";

        public string XOffSetMax = "";
        public string YOffSetMax = "";
        public string AngleOffSetMax = "";

        public VisionGuide()
        {
            InitializeComponent();
        }

        private void tb_GuideName_TextChanged(object sender, EventArgs e)
        {
            GuideName = tb_GuideName.Text;
        }

        private void tb_VisionMain_TextChanged(object sender, EventArgs e)
        {
            VisionMain = tb_VisionMain.Text;
        }

        private void tb_RobootCmd1_TextChanged(object sender, EventArgs e)
        {
            RobootCmd1 = tb_RobootCmd1.Text;
        }

        private void tb_CameraCmd1_TextChanged(object sender, EventArgs e)
        {
            CameraCmd1 = tb_CameraCmd1.Text;
        }

        private void tb_Exposure1_TextChanged(object sender, EventArgs e)
        {
            Exposure1 = tb_Exposure1.Text;
        }

        private void cB_LightEnable1_CheckedChanged(object sender, EventArgs e)
        {
            LightEnable1 = cB_LightEnable1.Checked;
        }

        private void cB_VisionCheckEnable1_CheckedChanged(object sender, EventArgs e)
        {
            VisionCheckEnable1 = cB_VisionCheckEnable1.Checked;
        }

        private void tb_RobootCmd2_TextChanged(object sender, EventArgs e)
        {
            RobootCmd2 = tb_RobootCmd2.Text;
        }

        private void tb_Exposure2_TextChanged(object sender, EventArgs e)
        {
            Exposure2 = tb_Exposure2.Text;
        }

        private void tb_CameraCmd2_TextChanged(object sender, EventArgs e)
        {
            CameraCmd2 = tb_CameraCmd2.Text;
        }

        private void cB_LightEnable2_CheckedChanged(object sender, EventArgs e)
        {
            LightEnable2 = cB_LightEnable2.Checked;
        }

        private void cB_VisionCheckEnable2_CheckedChanged(object sender, EventArgs e)
        {
            VisionCheckEnable2 = cB_VisionCheckEnable2.Checked;
        }

        private void tB_OffsetXMin_TextChanged(object sender, EventArgs e)
        {
            XOffSetMin = tB_OffsetXMin.Text;
        }

        private void tB_OffsetYMin_TextChanged(object sender, EventArgs e)
        {
            YOffSetMin = tB_OffsetYMin.Text;
        }

        private void tB_OffsetAngleMin_TextChanged(object sender, EventArgs e)
        {
            AngleOffSetMin = tB_OffsetAngleMin.Text;
        }

        private void tB_OffsetXMax_TextChanged(object sender, EventArgs e)
        {
            XOffSetMax = tB_OffsetXMax.Text;
        }

        private void tB_OffsetYMax_TextChanged(object sender, EventArgs e)
        {
            YOffSetMax = tB_OffsetYMax.Text;
        }

        private void tB_OffsetAngleMax_TextChanged(object sender, EventArgs e)
        {
            AngleOffSetMax = tB_OffsetAngleMax.Text;
        }
    }
}
