using EvtApp.Common.Config;
using EvtApp.Controller.Drivers;
using EvtApp.modle.Common;
using EvtApp.Tools;
using hzevt.Public.Model.Model;
using hzevt.Public.Model.Request;
using Lib.Base;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Ui.Common
{
    public partial class VisualAlarmForm : Form
    {
        public static int AlarmStat = -1;
        private static bool alarmUploadState;
        private static bool LockStat = false;

        EsopPreviewPage PictureHandle = new EsopPreviewPage();
        private HzevtRequest hzevtRequest = new HzevtRequest();
        private StationInfoModle stationInfo = new StationInfoModle();
        private EvtDriver Evt = new EvtDriver();
        private LogMgr Log;
        private string _errcode;
        private string _station;
        private string _desc;
        private static bool uploadFalt = false;
        private int ID = -1;

        public bool HandleResultOK = false;
        public bool HandleResultNG = false;
        public bool TestAgain = false;

        // 当前显示的图片索引
        private int currentImageIndex = -1;
        List<string> imagePaths = new List<string>();

        public VisualAlarmForm(string desc = "")
        {
            InitializeComponent();

            var Config = new BasicModle();
            this.Closing += MainForm_Closing;
            this._desc = desc;
            tb_AlarmMsg.Text = this._desc;

            if (Log == null)
            {
                _station = Config.Station;
                Log = new LogMgr(LogType.AlarmWarn, _station);
            }
        }

        private void MainForm_Closing(object sender, CancelEventArgs e)
        {

            if (LockStat)
            {

                MessageBox.Show("当前设备锁定状态，您无权强制关闭！！！", "关闭通知", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                e.Cancel = true;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "admin" && textBox2.Text == "12345678")
            {

                HandleResultOK = true;
                LockStat = false;

                var tools = new UtilsTools();
                tools.SetAlarm(true, false, false, false);
                Log.LogInfo($"临时账号密码解锁一次，错误代码：{_errcode}");
                MessageBox.Show("使用固定模式解锁，存在质量隐患，您的操作将会被记录，后续将会匹配时间&录像追溯。");
                // 使用Invoke安全关闭窗体      
                this.Invoke(new Action(() =>
                {
                    ReleaseImageResources();
                    this.Close();
                }));
            }
            else
            {
                MessageBox.Show("固定解锁模式关闭。联系数字化车间开权限或解锁");
            }
        }
        private void UploadDeviceAlarm()
        {
            try
            {
                //MessageBox.Show("开始上传图片");
                VisualAlarm visualAlarm = new VisualAlarm();
                visualAlarm.ASTATE = 0;
                visualAlarm.WORKCENTER_NAME = stationInfo.Station;
                visualAlarm.PRODUCTCODE = stationInfo.ProductSn;
                visualAlarm.CREATETIME = DateTime.Now;
                visualAlarm.IMGS = @"E:\\Image\\Temp1layout";
                visualAlarm.REMARK = "视觉检测报警";
                visualAlarm.imgbytes = new List<byte[]>();
                visualAlarm.OLDIMGS = "";
                visualAlarm.WORKCENTER_ID = 0;
                visualAlarm.HANDLEUSER_USERID = "";
                visualAlarm.HANDLEUSER_USERNAME = "";
                visualAlarm.DESCRIPTION = "视觉检测报警";

                // 检查目录是否存在
                if (Directory.Exists(visualAlarm.IMGS))
                {
                    //MessageBox.Show("检查目录");
                    string[] imageFiles = Directory.GetFiles(visualAlarm.IMGS, "*.*", SearchOption.TopDirectoryOnly)
                        .Where(file => file.ToLower().EndsWith(".jpg") || file.ToLower().EndsWith(".png"))
                        .ToArray();

                    foreach (string imageFile in imageFiles)
                    {
                        byte[] imageBytes = File.ReadAllBytes(imageFile);
                        visualAlarm.imgbytes.Add(imageBytes);
                    }


                    Log.LogInfo("[数字化车间]方法（hzevtRequest.UploadVisualAlarmV2）请求：" + JsonConvert.SerializeObject(visualAlarm.IMGS));
                    var re = JsonConvert.DeserializeObject<ResultModel>(hzevtRequest.UploadVisualAlarmV2(visualAlarm));
                    Log.LogInfo("[数字化车间]方法（hzevtRequest.UploadVisualAlarmV2）结果：" + JsonConvert.SerializeObject(re));

                    if (re.state == 1)
                    {
                        ID = int.Parse(re.obj.ToString());
                        alarmUploadState = true;
                    }
                    else
                    {
                        tb_AlarmMsg.Invoke(new Action(() => {

                            tb_AlarmMsg.Text = $"上传{this._desc}报警信息失败，" +
                            $"状态:{JsonConvert.SerializeObject(re)};\n\r请检查网络和数字化车间服务器";
                        }));
                    }

                }
            }
            catch (Exception ex)
            {

                tb_AlarmMsg.Invoke(new Action(() => {
                    tb_AlarmMsg.Text = "设备报警信息上传失败，点击确认后将重新上传！" + ex.ToString();
                }));
            }
        }

        private void HandleInputPassword()
        {

            int counts = 0;
            bool confirm = false;
            bool warnstat = true;
            var tools = new UtilsTools();

            LockStat = true;

            // 添加窗体状态检查
            while (LockStat && !this.IsDisposed && this.IsHandleCreated)
            {

                try
                {
                    //MessageBox.Show("监控远程信号");
                    counts++;

                    if (!alarmUploadState)
                    {
                        UploadDeviceAlarm();
                    }

                    UtilsTools.Delay(10);

                    Log.LogInfo("[数字化车间]方法（hzevtRequest.GetVisualAlarm）请求：" + ID);
                    var res = JsonConvert.DeserializeObject<ResultModel>(hzevtRequest.GetVisualAlarm(ID));
                    Log.LogInfo("[数字化车间]方法（hzevtRequest.GetVisualAlarm）结果：" + JsonConvert.SerializeObject(res));

                    if (res.state == 1)
                    {
                        //0待解锁 1已收到 2已解锁
                        //AlarmStat = int.Parse(res.obj.ToString());
                        var result = JsonConvert.DeserializeObject<VisualAlarm>(res.obj.ToString());

                        if (result.ASTATE == 1)
                        {
                            //MessageBox.Show("接受到远程OK信号");
                            HandleResultOK = true;
                            LockStat = false;
                            break;
                        }

                        if (result.ASTATE == 2)
                        {
                            //MessageBox.Show("接受到远程NG信号");
                            HandleResultNG = true;
                            LockStat = false;
                            break;
                        }

                        if (result.ASTATE == 3)
                        {
                            //MessageBox.Show("接受到远程再测信号");
                            TestAgain = true;
                            LockStat = false;
                            break;
                        }
                    }
                    else
                    {
                        Log.LogError($"数字化车间接口(IsUnlockV3),返回值：{res.state}，Msg:{res.msg}");
                        MessageBox.Show($"数字化车间接口(IsUnlockV3),返回值：{res.state}，Msg:{res.msg}");
                    }


                    //报警状态，解除蜂鸣器
                    if (warnstat && counts % 12 == 0)
                    {
                        warnstat = false;
                        tools.SetAlarm(false, false, true, false);
                    }

                    //未解锁和确认情况下，60*500ms,每隔大约30秒开始警报使用蜂鸣器
                    if (!confirm && counts % 60 == 0)
                    {

                        tools.SetAlarm(false, false, true, true);
                        warnstat = true;
                    }

                    //获取待解锁的信息
                    var wcwaningsStr = hzevtRequest.GetWorkcenterLockInfos(stationInfo.Station);
                    var wcwaningsResult = JsonConvert.DeserializeObject<ResultModel>(wcwaningsStr);
                    if (wcwaningsResult.state == 1)
                    {

                        //所有的报警信息
                        var list = JsonConvert.DeserializeObject<List<EquipmentMessage>>(wcwaningsResult.obj.ToString());
                        if (list.Count > 0)
                        {

                            if (!string.IsNullOrEmpty(list[0].FAULTDESCRIPTION))
                            {
                                // 在调用 Invoke 前检查窗体状态
                                if (this.IsDisposed || !this.IsHandleCreated)
                                {
                                    break;
                                }

                                tb_AlarmMsg.Invoke(new Action(() =>
                                {
                                    tb_AlarmMsg.Text = $"服务器锁定信息：{list[0].FAULTDESCRIPTION}\r\n本轮报警详细推送：{this._desc}";
                                }));
                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                    Log.LogError($"报警状态获取异常：{ex}");
                    // 如果窗体已关闭，不再显示消息框
                    if (!this.IsDisposed && this.IsHandleCreated)
                    {
                        this.Invoke(new Action(() =>
                        {
                            MessageBox.Show(ex.ToString());
                        }));
                    }
                }
            }

            // 安全关闭窗体
            if (!this.IsDisposed && this.IsHandleCreated)
            {
                this.Invoke(new Action(() =>
                {
                    ReleaseImageResources();
                    this.Close();
                }));
            }
        }

        private void ShowPicture()
        {

            string imgPath = @"E:\\Image\\Temp1layout";
            if (Directory.Exists(imgPath))
            {

                imagePaths = Directory.GetFiles(imgPath, "*.*", SearchOption.TopDirectoryOnly)
                  .Where(file => !Path.GetFileName(file).StartsWith(".wait-del", StringComparison.OrdinalIgnoreCase))
                  .Where(file => file.ToLower().EndsWith(".jpg") || file.ToLower().EndsWith(".png"))
                  .ToList();

                if (imagePaths.Count > 0)
                {
                    currentImageIndex = 0;
                    LoadImage(imagePaths[currentImageIndex]);
                }

            }

        }
        private void VisualAlarmForm_Load(object sender, EventArgs e)
        {
            UploadDeviceAlarm();
            ShowPicture();

            //开启后台逻辑
            var thread = new Thread(HandleInputPassword);
            thread.IsBackground = true;
            thread.Start();
        }

        private void LoadImage(string imagePath)
        {
            // 先检查文件是否存在
            if (!File.Exists(imagePath))
            {
                MessageBox.Show($"图片文件不存在: {imagePath}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Image newImage = null;

            try
            {
                // 1. 加载新图片
                newImage = Image.FromFile(imagePath);

                // 2. 释放旧的图片资源
                if (pictureBox2.Image != null)
                {
                    // 先保存旧的引用
                    var oldImage = pictureBox2.Image;
                    // 清空PictureBox的引用
                    pictureBox2.Image = null;
                    // 释放旧的图片
                    oldImage.Dispose();
                }

                // 3. 设置新图片
                pictureBox2.Image = newImage;
                pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;

                // 4. 更新窗体标题
                this.Text = $"图片浏览器 - {Path.GetFileName(imagePath)} " +
                           $"({currentImageIndex + 1}/{imagePaths.Count})";

                // 5. 转移所有权后清空引用（避免在finally中重复释放）
                newImage = null;
            }
            catch (OutOfMemoryException)
            {
                // 内存不足的特殊处理
                MessageBox.Show("内存不足，无法加载图片。请尝试：" +
                               "\n1. 关闭其他应用程序" +
                               "\n2. 减少同时打开的图片数量" +
                               "\n3. 重启程序",
                               "内存不足", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // 强制垃圾回收（仅在内存不足时）
                GC.Collect();
                GC.WaitForPendingFinalizers();

                // 尝试清理资源
                newImage?.Dispose();
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show($"找不到图片文件: {imagePath}", "文件不存在",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentException ex) when (ex.Message.Contains("不是有效的参数"))
            {
                MessageBox.Show($"图片格式不支持或文件已损坏: {imagePath}", "格式错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // 记录详细错误日志
                Log?.LogError($"加载图片失败: {ex.Message}\nStackTrace: {ex.StackTrace}");

                MessageBox.Show($"加载图片失败: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // 确保在异常情况下释放已加载但未使用的图片
                newImage?.Dispose();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (imagePaths.Count == 0) return;

            currentImageIndex--;
            if (currentImageIndex < 0)
            {
                currentImageIndex = imagePaths.Count - 1; // 循环到最后一张
            }

            LoadImage(imagePaths[currentImageIndex]);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (imagePaths.Count == 0) return;

            currentImageIndex++;
            if (currentImageIndex >= imagePaths.Count)
            {
                currentImageIndex = 0; // 循环到第一张
            }

            LoadImage(imagePaths[currentImageIndex]);
        }


        private void pictureBox2_MouseDown(object sender, MouseEventArgs e)
        {
            PictureHandle.pictureBox_MouseDown(pictureBox2, sender, e);
        }

        private void pictureBox2_MouseUp(object sender, MouseEventArgs e)
        {
            PictureHandle.pictureBox_MouseUp(sender, e);
        }

        private void pictureBox2_MouseMove(object sender, MouseEventArgs e)
        {
            PictureHandle.pictureBox_MouseMove(pictureBox2, sender, e);
        }

        private void pictureBox2_MouseWheel(object sender, MouseEventArgs e)
        {
            PictureHandle.pictureBox_MouseWheel(pictureBox2, sender, e);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                TestAgain = true;
                LockStat = false;
                UpdateUpdateVisualAlarm();

                // 检查窗体状态
                if (this.IsDisposed || !this.IsHandleCreated)
                {
                    return; // 窗体已关闭，直接返回
                }

                //这里先取消手动关闭页面的操作
                //if (this.InvokeRequired)
                //{
                //    // 使用 BeginInvoke 避免阻塞
                //    this.BeginInvoke(new Action(() =>
                //    {
                //        if (!this.IsDisposed && this.IsHandleCreated)
                //        {
                //            ReleaseImageResources();
                //            this.Close();
                //        }
                //    }));
                //}
                //else
                //{
                //    if (!this.IsDisposed && this.IsHandleCreated)
                //    {
                //        ReleaseImageResources();
                //        this.Close();
                //    }
                //}
            }
            catch (ObjectDisposedException)
            {
                // 窗体已释放，忽略异常
            }
            catch (InvalidOperationException)
            {
                // 跨线程访问异常，忽略
            }
            catch (Exception ex)
            {
                // 其他异常
                if (!this.IsDisposed && this.IsHandleCreated)
                {
                    MessageBox.Show($"操作失败: {ex.Message}");
                }
            }
        }

        private void UpdateUpdateVisualAlarm()
        {
            try
            {

                VisualAlarm visualAlarm = new VisualAlarm();
                visualAlarm.ASTATE = 3;
                visualAlarm.WORKCENTER_NAME = stationInfo.Station;
                visualAlarm.PRODUCTCODE = stationInfo.ProductSn;
                visualAlarm.CREATETIME = DateTime.Now;
                visualAlarm.IMGS = @"E:\\Image\\Temp1layout";
                visualAlarm.REMARK = "视觉检测报警";
                visualAlarm.imgbytes = new List<byte[]>();
                visualAlarm.OLDIMGS = "";
                visualAlarm.WORKCENTER_ID = 0;
                visualAlarm.HANDLEUSER_USERID = "";
                visualAlarm.HANDLEUSER_USERNAME = "";
                visualAlarm.DESCRIPTION = "视觉检测报警";
                visualAlarm.ID = ID;

                Log.LogInfo("[数字化车间]方法（hzevtRequest.UploadVisualAlarmV2）请求：" + JsonConvert.SerializeObject(visualAlarm.IMGS));
                var re = JsonConvert.DeserializeObject<ResultModel>(hzevtRequest.UpdateVisualAlarmV2(visualAlarm));
                Log.LogInfo("[数字化车间]方法（hzevtRequest.UploadVisualAlarmV2）结果：" + JsonConvert.SerializeObject(re));

                if (re.state != 1)
                {
                    tb_AlarmMsg.Invoke(new Action(() => {

                        tb_AlarmMsg.Text = $"上传{this._desc}报警信息失败，" +
                        $"状态:{JsonConvert.SerializeObject(re)};\n\r请检查网络和数字化车间服务器";
                    }));
                }


            }
            catch (Exception ex)
            {

                tb_AlarmMsg.Invoke(new Action(() => {
                    tb_AlarmMsg.Text = "设备报警信息上传失败，点击确认后将重新上传！" + ex.ToString();
                }));
            }
        }

        private void ReleaseImageResources()
        {
            try
            {
                // 释放 PictureBox 中的图片
                if (pictureBox2.Image != null)
                {
                    pictureBox2.Image.Dispose();
                    pictureBox2.Image = null;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"释放图片资源时出错: {ex.Message}");
                Log?.LogError($"释放图片资源时出错: {ex.Message}");
            }
        }
    }
}
