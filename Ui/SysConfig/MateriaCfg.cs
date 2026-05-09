using EvtApp.Common.Config;
using EvtApp.Config;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Ui.SysConfig {
    public partial class MateriaCfg : UserControl {

        BasicModle cfg = new BasicModle();

        public MateriaCfg() {
            InitializeComponent();
        }

        private void MateriaCfg_Load(object sender, EventArgs e) {

            tb_MateriaNum.Text = cfg.MateriaToltalNum;
            tb_FeederCounts.Text = cfg.FeederCounts;
            tb_RobotCmdOffset.Text = cfg.RobotCmdOffset;
            tb_RobbotStartReadQr.Text = cfg.RobotStartReadQr;
            tb_RobotStartGetMateria.Text = cfg.RobotStartGetMateria;
            tb_FeedRobotOffset.Text = cfg.RobotCmdFeedOffset;
            tb_StartCmd.Text = cfg.RobotStartCmd;
            tb_FeederId.Text = cfg.FeederID;
            tb_MateriaIndex.Text = cfg.MateriaIndexInfo;
            tb_RobotCmd.Text = cfg.RobotCmd;
            tb_VisionCmd.Text = cfg.VisionCheckCmd;
            tb_RobotStartGetMateria.Text = cfg.RobotStartGetMateria;
            tb_RobbotStartReadQr.Text = cfg.RobotStartReadQr;
        }

        private void bt_Save_Click(object sender, EventArgs e) {

            string[] msgs = { };
            var id = -1;

            if (!string.IsNullOrEmpty(cfg.MateriaIndexInfo)) {
                msgs = cfg.MateriaIndexInfo.Split(';');
            }

            if (!string.IsNullOrEmpty(tb_FeederId.Text)) {
                id = int.Parse(tb_FeederId.Text);
            }

            cfg.MateriaToltalNum = tb_MateriaNum.Text;
            cfg.FeederCounts = tb_FeederCounts.Text;
            cfg.RobotCmdOffset = tb_RobotCmdOffset.Text;
            cfg.RobotCmdFeedOffset = tb_FeedRobotOffset.Text;
            cfg.RobotStartCmd = tb_StartCmd.Text;
            cfg.RobotStartReadQr = tb_RobbotStartReadQr.Text;
            cfg.RobotStartGetMateria = tb_RobotStartGetMateria.Text;
            cfg.FeederID = tb_FeederId.Text;
            cfg.MateriaIndexInfo = tb_MateriaIndex.Text;

            cfg.RobotCmd = tb_RobotCmd.Text;
            cfg.VisionCheckCmd = tb_VisionCmd.Text;

            CfgHandle.write(cfg);
            bt_Save.Text = "保存成功";
        }
    }
}
