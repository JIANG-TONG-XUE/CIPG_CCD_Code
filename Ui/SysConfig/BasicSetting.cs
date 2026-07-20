using EvtApp.Common;
using EvtApp.Common.Config;
using EvtApp.Config;
using EvtApp.modle.Common;
using EvtApp.UiModle.CommonModle;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Ui.SysConfig
{
    public partial class BasicSetting : UserControl
    {
        BasicModle cfg = new BasicModle();

        //预设页面字典
        static LableName[] lbtext = {

            new LableName("基础设置","Parameter settings","การตั้งค่าพารามิเตอร์"),
            new LableName("语言","language","ภาษา"),
            new LableName("工站类型","Work Station type","ประเภทสถานีอุปกรณ์"),

        };

        public BasicSetting()
        {
            InitializeComponent();
        }

        List<Label> lables = new List<Label>();
        List<CheckBox> checkboxes = new List<CheckBox>();
        List<ComboBox> combos = new List<ComboBox>();
        List<TextBox> textboxs = new List<TextBox>();

        private void BasicSetting_Load(object sender, EventArgs e)
        {

            cb_Langue.Items.Add("简体中文");
            cb_Langue.Items.Add("English");
            cb_Langue.Items.Add("ภาษาไทย");

            cb_StationType.Items.Add(StationsType.Unknow.ToString());
            cb_StationType.Items.Add(StationsType.AOI.ToString());
            cb_StationType.Items.Add(StationsType.LableStation.ToString());
            cb_StationType.Items.Add(StationsType.A02Plc.ToString());
            cb_StationType.Items.Add(StationsType.EMIMb.ToString());
            cb_StationType.Items.Add(StationsType.MultiaxisScrew.ToString());
            cb_StationType.Items.Add(StationsType.HumanStation.ToString());
            cb_StationType.Items.Add(StationsType.CoverPlateStation.ToString());
            cb_StationType.Items.Add(StationsType.PumpingStation.ToString());
            cb_StationType.Items.Add(StationsType.LeakTest.ToString());
            cb_StationType.Items.Add(StationsType.SmtStation.ToString());
            cb_StationType.Items.Add(StationsType.CCD.ToString());
           

            tb_Line.Text = cfg.Line;
            tb_Station.Text = cfg.Station;
            tb_LastStation.Text = cfg.LastStion;
            tb_NextStation.Text = cfg.NextStation;
            tb_HikvisionMac.Text = cfg.HikvisionMac;
            tb_BaseCtTime.Text = cfg.BaseCtAddTime;
            tb_WorkStep.Text = cfg.WorkStep;
            cb_StationType.Text = cfg.StationType;

            tb_XLead.Text = cfg.ScrewsXLead;
            tb_YLead.Text = cfg.ScrewsYLead;
            tb_ZLead.Text = cfg.ScrewsZLead;

            tb_pulses.Text = cfg.PulseNumber;

            if (!string.IsNullOrEmpty(cfg.CheckIN))
                cb_CheckIN.Checked = Boolean.Parse(cfg.CheckIN);
            if (!string.IsNullOrEmpty(cfg.CheckOUT))
                cb_CheckOUT.Checked = Boolean.Parse(cfg.CheckOUT);
            if (!string.IsNullOrEmpty(cfg.UseNewMes))
                UseNewMes.Checked = Boolean.Parse(cfg.UseNewMes);
            if (!string.IsNullOrEmpty(cfg.OnlineBackup))
                cB_BackSave.Checked = Boolean.Parse(cfg.OnlineBackup);
            if(!string.IsNullOrEmpty(cfg.UseDefaultStation))
                cB_UseStationConfig.Checked = Boolean.Parse(cfg.UseDefaultStation);
            if (!string.IsNullOrEmpty(cfg.EnableScrewsLeadChange))
                cb_EnableScrewsLeadChange.Checked = Boolean.Parse(cfg.EnableScrewsLeadChange);
            if (!string.IsNullOrEmpty(cfg.OfflineStation))
                cB_OfflineStation.Checked = Boolean.Parse(cfg.OfflineStation);
            if (!string.IsNullOrEmpty(cfg.Language)) {
                cb_Langue.Text = cfg.Language;
            }

            cB_ProductCodeCheck.Checked = cfg.ProductCheck;
        }
        
        private void bt_Save_Click(object sender, EventArgs e)
        {
            var stationInfo = new StationInfoModle();
            cfg.Line = tb_Line.Text;
            cfg.Station = tb_Station.Text;
            cfg.LastStion = tb_LastStation.Text;
            cfg.NextStation = tb_NextStation.Text;
            cfg.HikvisionMac = tb_HikvisionMac.Text;
            cfg.StationType = cb_StationType.Text;
            cfg.WorkStep = tb_WorkStep.Text;
            cfg.BaseCtAddTime = tb_BaseCtTime.Text;
            cfg.CheckIN = cb_CheckIN.Checked.ToString();
            cfg.CheckOUT = cb_CheckOUT.Checked.ToString();
            cfg.UseNewMes = UseNewMes.Checked.ToString();
            cfg.OnlineBackup = cB_BackSave.Checked.ToString();
            cfg.UseDefaultStation = cB_UseStationConfig.Checked.ToString();
            cfg.OfflineStation = cB_OfflineStation.Checked.ToString();
            cfg.EnableScrewsLeadChange = cb_EnableScrewsLeadChange.Checked.ToString();
            cfg.ScrewsXLead = tb_XLead.Text;
            cfg.ScrewsYLead = tb_YLead.Text;
            cfg.ScrewsZLead = tb_ZLead.Text;
            cfg.PulseNumber = tb_pulses.Text;
            cfg.ProductCheck = cB_ProductCodeCheck.Checked;

            CfgHandle.write(cfg);
            stationInfo.BackUpConfig = true;
            bt_Save.Text = "保存成功";
        }

        private void tb__Enter(object sender, EventArgs e)
        {

        }

        private void cb_Langue_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            //修改lable
            foreach (var lable in lables) {

                lable.Invoke(new Action(()=> {

                    lable.Text = GetLangeDesc(lable.Text);
                }));               
            }


        }

        private string GetLangeDesc(string comparestr) {

            foreach (var txt in lbtext)
            {
                if (comparestr == txt.chinese) {

                    if (cb_Langue.Text == "简体中文")
                    {
                        return txt.chinese;
                    }

                    if (cb_Langue.Text == "English")
                    {
                        return txt.English;
                    }

                    if (cb_Langue.Text == "ภาษาไทย")
                    {
                        return txt.Thai;
                    }
                }
            }

            return comparestr;
        }
    }
}
