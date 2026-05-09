using EvtApp.Common.Config;
using EvtApp.Controller;
using EvtApp.Controller.Drivers;
using EvtApp.modle.Common;
using EvtApp.UiModle.CommonModle;
using hzevt.Public.Model.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Ui.Common
{
    public partial class Login : Form
    {
        MesDriver MES = new MesDriver();
        public bool LoginStat = false;

        public Login()
        {
            InitializeComponent();
        }

        private class UserModle {

            public string WorkerNum { set; get; }
            public string WorkerName { set; get; }
            public List<string> Skills { set; get; }

            public string PhotoPath { set; get; }
        }

        [Serializable]
        class UserPhoto {
            public string EMP_PHOTO { set; get; }
            public string RES { set; get; }
        }

        private void login() {

            var config = new BasicModle();
            var ret = MES.CheckStationEmp(
                new ParamValue("MES_USER", tb_UserName.Text),
                new ParamValue("PassWord", tb_PassWord.Text),
                new ParamValue("StationSN", config.Station),
                new ParamValue("ModelNo", "null")
                );
            if (ret.Success && ret.Message.Contains("OK")) {
                
                var info = new StationInfoModle();
                info.Worker = tb_UserName.Text;

                var mesuerjsonstr = MES.GET_MES_WORKOR_INFO(new ParamValue("MES_USER", tb_UserName.Text));
                if (mesuerjsonstr.Message.Contains("用户不存在")) {
                    
                    MessageBox.Show($"{mesuerjsonstr.Message}");
                    this.Close();
                };

                var worker = new UserModle();
                var mainCore = new MainCore();
                var mesuer = JsonConvert.DeserializeObject<MESUserInfo>(mesuerjsonstr.Message);
                var userPhoto = MES.SetMESPHOTO(new ParamValue("MES_USER", tb_UserName.Text));
                mesuer.Pic = JsonConvert.DeserializeObject<UserPhoto>(userPhoto.Message).EMP_PHOTO;
                var skilljsonstr = MES.GET_MES_WORKOR_POWER(new ParamValue("MES_USER", tb_UserName.Text));
                JsonConvert.DeserializeObject<List<string>>(skilljsonstr.Message);
                mesuer.Skills = JsonConvert.DeserializeObject<List<string>>(skilljsonstr.Message);

                worker.WorkerNum = tb_UserName.Text;
                worker.Skills = mesuer.Skills;
                worker.PhotoPath = mesuer.Pic;
                worker.WorkerName = mesuer.EMP_NAME;

                var hook = mainCore.CallBack("UpdateUserInfo");
                if (hook != null) {
                    hook.call(JsonConvert.SerializeObject(worker));
                }

                LoginStat = true;
                this.Close();
            } 
            else {
                MessageBox.Show($"{ret.Message}");
            }
        }
        private void bt_Login_Click(object sender, EventArgs e)
        {
            login();
        }
        
        private void Login_Load(object sender, EventArgs e)
        {

        }
        
        private void bt_Exit_Click(object sender, EventArgs e)
        {
            this.Invoke(new Action(()=>
            {
                this.Hide();
            }));
        }
        
        private void tb_PassWord_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                login();
            }

        }
        
        private void tb_UserName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(13))
            {
                tb_PassWord.Focus();
            }
        }

        public bool FromClose(object obj)
        {
            bool ret = false;
            try
            {
                this.Hide();
                ret = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            return ret;
        }
    }

}
