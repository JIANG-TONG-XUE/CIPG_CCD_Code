using EvtApp.Common.Config;
using EvtApp.Controller.Drivers;
using EvtApp.modle.Common;
using EvtApp.Tools;
using EvtLib.hzevt;
using EvtLib.tools;
using hzevt.Public.Model.Model;
using hzevt.Public.Model.Request;
using Lib.Base;
using Newtonsoft.Json;
using NLog.LayoutRenderers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Ui.Common
{
    public partial class AlarmFrom : Form
    {
        public static int AlarmStat = -1;
        private static bool alarmUploadState;
        private static bool LockStat = false;

        //private HzevtRequest hzevtRequest = new HzevtRequest();
        private HzEvtHelps hzevtRequest = new HzEvtHelps();
        private StationInfoModle stationInfo = new StationInfoModle();
        private EvtDriver Evt = new EvtDriver();
        private LogMgr Log;
        private string _errcode;
        private string _station;
        private string _desc;
        private static bool uploadFalt = false;


        public AlarmFrom(AlarmType alarm,string station = "",string desc = "")
        {
            InitializeComponent();

            var Config = new BasicModle();
            var field = alarm.GetType().GetField(alarm.ToString());
            var attribute = (DescriptionAttribute)Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute));
            this._errcode = attribute.Description;
            this._station = string.IsNullOrEmpty(station)? Config.Station:station;
            this._desc = desc;
            this.Closing += MainForm_Closing;
            
            LockStat = true;

            if (Log == null) {
                Log = new LogMgr(LogType.AlarmWarn, _station);
            }
        }

        private void MainForm_Closing(object sender, System.ComponentModel.CancelEventArgs e) {

            if (LockStat) {

                MessageBox.Show("当前设备锁定状态，您无权强制关闭！！！", "关闭通知", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                e.Cancel = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "admin" && textBox2.Text == "12348888") {

                LockStat = false;

                var tools = new UtilsTools();
                tools.SetAlarm(true, false, false, false);
                Log.LogInfo($"临时账号密码解锁一次，错误代码：{_errcode}");
                MessageBox.Show("使用固定模式解锁，存在质量隐患，您的操作将会被记录，后续将会匹配时间&录像追溯。");
                this.Close();
            } 
            else {
                MessageBox.Show("固定解锁模式关闭。联系数字化车间开权限或解锁");
            }
            
        }
        private void UploadDeviceAlarm() {
            
            try {

                var station = new StationInfoModle();
                var equipmentMessage = new EquipmentMessage();
                equipmentMessage.WORKCENTER = _station;//工作中心
                equipmentMessage.FAULTCODE = _errcode;//故障代码
                equipmentMessage.FAULTDESCRIPTION = "";
                equipmentMessage.REMARK = this._desc;//报警描述
                equipmentMessage.CREATETIME = DateTime.Now;//时间
                equipmentMessage.PRODUCTSN = station.ProductSn;//应品质王经理要求报警加上SN
                //equipmentMessage.ISNEEDIMG = 1;
                string resultModel = hzevtRequest.AddEquipmentMessage(equipmentMessage);

                //上传故障代码
                if (!uploadFalt) {
                    hzevtRequest.AddEquipmentFault(_station, _errcode);
                    uploadFalt = true;
                }

                var res = JsonConvert.DeserializeObject<ResultModel>(resultModel);
                if (res.state == 1) {
                    alarmUploadState = true;
                } 
                else {

                    tb_AlarmMsg.Invoke(new Action(()=> {
                        
                        tb_AlarmMsg.Text = $"上传{this._desc}报警信息失败，" +
                        $"状态:{JsonConvert.SerializeObject(res)};\n\r请检查网络和数字化车间服务器";
                    }));
                }

            } catch (Exception ex) {

                tb_AlarmMsg.Invoke(new Action(() => {
                    tb_AlarmMsg.Text = "设备报警信息上传失败，点击确认后将重新上传！" + ex.ToString();
                }));
            }

        }
        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
        }
        private void HandleInputPassword() {

            int counts = 0;
            bool confirm = false;
            bool warnstat = true;
            var tools = new UtilsTools();
            var _reurl = "";
            var _relasturl = "";
            LockStat = true;
            Task task = null;

            while (LockStat) {
                
                try {

                    if (task == null)
                    {
                        task = Task.Run(() => {

                            try {

                                var utools = new utilsTools();
                                var ip = utools.GetAllEsternIpv4();
                                var url = utools.GetAlarmCodeUrl();
                                if (!string.IsNullOrEmpty(url)
                                    && !string.IsNullOrEmpty(ip[0]))
                                {

                                    var reurl = $"http://{ip[0]}:10086/api/Unlock?";
                                    _reurl = $"{url}{reurl}";

                                }

                                if (_relasturl != _reurl)
                                {

                                    pictureBox1.Invoke(new Action(() => {

                                        pictureBox1.Image = utools.CreateCode(_reurl);
                                    }));
                                    _relasturl = _reurl;
                                }

                            }
                            catch (Exception) { 
                            
                            }
                            task = null;
                        });
                    }

                    counts++;

                    if (!alarmUploadState) {
                        UploadDeviceAlarm();
                    }

                    UtilsTools.Delay(100);

                    //Log.LogDebug($"开始查询(IsUnlockV3)解锁状态{DateTime.Now}");
                    var unlockstat = hzevtRequest.IsUnlockV3(_station);
                    if (unlockstat.state == 1) {

                        //0待解锁 1已收到 2已解锁
                        AlarmStat = int.Parse(unlockstat.obj.ToString());
                        if (AlarmStat == 2) {

                            hzevtRequest.QueryUnlock(_station);
                            if (!string.IsNullOrEmpty(unlockstat.msg)) {
                                stationInfo.UnlockUser = unlockstat.msg;
                            }
                            
                            LockStat = false;
                            tools.SetAlarm(true, false, false, false);

                            break;
                        } 
                        else if (AlarmStat == 1) {

                            confirm = true;
                        } 
                        else {

                            //do nothing                        
                        }
                    } 
                    else {

                        Log.LogError($"数字化车间接口(IsUnlockV3),返回值：{unlockstat.state}，Msg:{unlockstat.msg}");
                        MessageBox.Show($"数字化车间接口(IsUnlockV3),返回值：{unlockstat.state}，Msg:{unlockstat.msg}");
                    }

                    //报警状态，解除蜂鸣器
                    if (warnstat && counts % 12 == 0) {
                        warnstat = false;
                        tools.SetAlarm(false,false,true,false);
                    }

                    //未解锁和确认情况下，60*500ms,每隔大约30秒开始警报使用蜂鸣器
                    if (!confirm && counts % 60 == 0) {

                        tools.SetAlarm(false, false, true, true);
                        warnstat = true;
                    }

                    //获取待解锁的信息
                    var wcwaningsStr = hzevtRequest.GetWorkcenterLockInfos(_station);
                    var wcwaningsResult = JsonConvert.DeserializeObject<ResultModel>(wcwaningsStr);
                    if (wcwaningsResult.state == 1) {

                        //所有的报警信息
                        var list = JsonConvert.DeserializeObject<List<EquipmentMessage>>(wcwaningsResult.obj.ToString());
                        if (list.Count > 0) {
                            
                            if (!string.IsNullOrEmpty(list[0].FAULTDESCRIPTION)) {
                                
                                tb_AlarmMsg.Invoke(new Action(() => {
                                    tb_AlarmMsg.Text = $"服务器锁定信息：{list[0].FAULTDESCRIPTION}\r\n本轮报警详细推送：{this._desc}";
                                }));
                            }
                        }
                    }

                } 
                catch (Exception ex) {

                    Log.LogError($"报警状态获取异常：{ex}");
                    MessageBox.Show(ex.ToString());
                }
            }

            this.Close();
        }

        private void Alarm_Load(object sender, EventArgs e)
        {
            uploadFalt = false;

            //上传报警信息
            UploadDeviceAlarm();

            //开启后台逻辑
            var thread = new Thread(HandleInputPassword);
            thread.IsBackground = true;
            thread.Start();            
        }
    }
}
