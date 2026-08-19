using EvtApp.Common.Config;
using EvtApp.Controller;
using EvtApp.Controller.Drivers;
using EvtApp.modle.Common;
using EvtApp.modle.MOMInfoModel;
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
        MomDriver MOM = new MomDriver();
        public bool LoginStat = false;
        private bool _isAutoLogin = false; // 标记是否为自动登录

        public Login()
        {
            InitializeComponent();
        }

        // 新增：带自动登录参数的构造函数
        public Login(bool isAutoLogin)
        {
            InitializeComponent();
            _isAutoLogin = isAutoLogin;

            if (_isAutoLogin)
            {
                login();
            }
        }

        private class UserModle
        {
            public string WorkerNum { set; get; }
            public string WorkerName { set; get; }
            public List<string> Skills { set; get; }
            public string PhotoPath { set; get; }
        }

        [Serializable]
        class UserPhoto
        {
            public string EMP_PHOTO { set; get; }
            public string RES { set; get; }
        }

        private void login()
        {
            var config = new BasicModle();

            // 如果是自动登录，直接执行自动登录逻辑
            if (_isAutoLogin)
            {
                AutoLogin();
                return;
            }

            // 原有登录逻辑保持不变
            if (bool.Parse(config.UseNewMes))
            {
                var retMom = MOM.LoginVerification(
                    new ParamValue("MES_USER", tb_UserName.Text),
                    new ParamValue("PassWord", tb_PassWord.Text));
                var resMom = JsonConvert.DeserializeObject<MomResponsecs<LoginItem>>(retMom.Message);
                if (resMom.IsSuccess)
                {
                    var info = new StationInfoModle();
                    info.Worker = tb_UserName.Text;

                    var uerInfoStr = MOM.GetUserInfo(new ParamValue("MES_USER", tb_UserName.Text));
                    var uerInfo = JsonConvert.DeserializeObject<MomResponsecs<EmployeeInfoData>>(uerInfoStr.Message);
                    if (!uerInfo.IsSuccess)
                    {
                        MessageBox.Show($"{uerInfo.Msg}");
                        this.Close();
                        return;
                    };

                    var worker = new UserModle();
                    var mainCore = new MainCore();

                    worker.WorkerNum = tb_UserName.Text;
                    worker.Skills = uerInfo.Data.Skill;
                    worker.PhotoPath = uerInfo.Data.Base.PhotoPath;
                    worker.WorkerName = uerInfo.Data.Base.Name;

                    var hook = mainCore.CallBack("UpdateUserInfo");
                    if (hook != null)
                    {
                        hook.call(JsonConvert.SerializeObject(worker));
                    }

                    LoginStat = true;
                    this.Close();
                    return;
                }
                else
                {
                    MessageBox.Show($"{resMom.Msg}");
                    return;
                }
            }

            var ret = MES.CheckStationEmp(
                new ParamValue("MES_USER", tb_UserName.Text),
                new ParamValue("PassWord", tb_PassWord.Text),
                new ParamValue("StationSN", config.Station),
                new ParamValue("ModelNo", "null")
                );
            if (ret.Success && ret.Message.Contains("OK"))
            {
                var info = new StationInfoModle();
                info.Worker = tb_UserName.Text;

                var mesuerjsonstr = MES.GET_MES_WORKOR_INFO(new ParamValue("MES_USER", tb_UserName.Text));
                if (mesuerjsonstr.Message.Contains("用户不存在"))
                {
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
                if (hook != null)
                {
                    hook.call(JsonConvert.SerializeObject(worker));
                }

                LoginStat = true;
                this.Close();
            }
            else
            {
                MessageBox.Show($"{ret.Message}");
                return;
            }
        }

        /// <summary>
        /// 自动登录方法
        /// </summary>
        private void AutoLogin()
        {
            try
            {
                var config = new BasicModle();
                string userName = "EVT001";
                string password = "Aa#edc4rfv5tgb"; // 如果EVT001有密码，请在这里设置

                // 使用新MES系统登录
                if (bool.Parse(config.UseNewMes))
                {
                    var retMom = MOM.LoginVerification(
                        new ParamValue("MES_USER", userName),
                        new ParamValue("PassWord", password));
                    var resMom = JsonConvert.DeserializeObject<MomResponsecs<LoginItem>>(retMom.Message);

                    if (resMom.IsSuccess)
                    {
                        // 获取用户信息
                        var uerInfoStr = MOM.GetUserInfo(new ParamValue("MES_USER", userName));
                        var uerInfo = JsonConvert.DeserializeObject<MomResponsecs<EmployeeInfoData>>(uerInfoStr.Message);

                        if (!uerInfo.IsSuccess)
                        {
                            MessageBox.Show($"自动登录失败: {uerInfo.Msg}");
                            this.Close();
                            return;
                        }

                        // 构建用户信息
                       
                        var info = new StationInfoModle();
                        info.Worker = userName;
                        var worker = new UserModle();
                        var mainCore = new MainCore();
                        worker.WorkerNum = userName;
                        worker.Skills = uerInfo.Data.Skill;
                        worker.PhotoPath = uerInfo.Data.Base.PhotoPath;
                        worker.WorkerName = uerInfo.Data.Base.Name;

                        // 更新用户信息
                        var hook = mainCore.CallBack("UpdateUserInfo");
                        if (hook != null)
                        {
                            hook.call(JsonConvert.SerializeObject(worker));
                        }

                        LoginStat = true;
                        this.Close();
                        return;
                    }
                    else
                    {
                        MessageBox.Show($"自动登录失败: {resMom.Msg}");
                        this.Close();
                        return;
                    }
                }

                 userName = "201806004";
                 password = "123456"; // 如果EVT001有密码，请在这里设置
                // 使用旧MES系统登录
                var ret = MES.CheckStationEmp(
                    new ParamValue("MES_USER", userName),
                    new ParamValue("PassWord", password),
                    new ParamValue("StationSN", config.Station),
                    new ParamValue("ModelNo", "null")
                );

                if (ret.Success && ret.Message.Contains("OK"))
                {
                    // 获取用户信息
                    var mesuerjsonstr = MES.GET_MES_WORKOR_INFO(new ParamValue("MES_USER", userName));
                    if (mesuerjsonstr.Message.Contains("用户不存在"))
                    {
                        MessageBox.Show($"自动登录失败: {mesuerjsonstr.Message}");
                        this.Close();
                        return;
                    }

                    var worker = new UserModle();
                    var mainCore = new MainCore();
                    var mesuer = JsonConvert.DeserializeObject<MESUserInfo>(mesuerjsonstr.Message);
                    var userPhoto = MES.SetMESPHOTO(new ParamValue("MES_USER", userName));
                    mesuer.Pic = JsonConvert.DeserializeObject<UserPhoto>(userPhoto.Message).EMP_PHOTO;
                    var skilljsonstr = MES.GET_MES_WORKOR_POWER(new ParamValue("MES_USER", userName));
                    mesuer.Skills = JsonConvert.DeserializeObject<List<string>>(skilljsonstr.Message);

                    worker.WorkerNum = userName;
                    worker.Skills = mesuer.Skills;
                    worker.PhotoPath = mesuer.Pic;
                    worker.WorkerName = mesuer.EMP_NAME;

                    var hook = mainCore.CallBack("UpdateUserInfo");
                    if (hook != null)
                    {
                        hook.call(JsonConvert.SerializeObject(worker));
                    }

                    LoginStat = true;
                    this.Close();
                }
                else
                {
                    MessageBox.Show($"自动登录失败: {ret.Message}");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"自动登录异常: {ex.Message}");
                this.Close();
            }
        }

        // 其他原有方法保持不变
        private void bt_Login_Click(object sender, EventArgs e)
        {
            login();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            // 如果是自动登录，Load时自动执行登录
            if (_isAutoLogin)
            {
                login();
            }
        }

        private void bt_Exit_Click(object sender, EventArgs e)
        {
            this.Invoke(new Action(() =>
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