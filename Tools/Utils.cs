using Aspose.Cells;
using EvtApp.Common;
using EvtApp.Common.Config;
using EvtApp.Controller;
using EvtApp.Controller.Drivers;
using EvtApp.modle.Common;
using EvtApp.modle.IOModle;
using EvtApp.modle.Vision;
using EvtApp.Ui.Common;
using Lib.Base;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Tools
{
    public enum TaskStat {
        Stop = 0,
        Running = 1,
    }
    public class TaskInfo {

        public static int TasksCount = 0;
        public long Id { set; get; }
        public string Name { set; get; }
        public TaskStat Stat { set; get; }
        public DateTime Start { set; get; }
        public DateTime End { set; get; }

        public Task _task { set; get; }

        public TaskInfo(Task task) {

            _task = task;
            TasksCount++;
        }

        ~TaskInfo() {
            TasksCount--;
        }
    }
    public enum SoftElemType {
        //AM600
        ELEM_QX = 0,     //QX元件
        ELEM_MW = 1,     //MW元件
        ELEM_X = 2,      //X元件(对应QX200~QX300)
        ELEM_Y = 3,      //Y元件(对应QX300~QX400)

        //H3U
        REGI_H3U_Y = 0x20,       //Y元件的定义	
        REGI_H3U_X = 0x21,      //X元件的定义							
        REGI_H3U_S = 0x22,      //S元件的定义				
        REGI_H3U_M = 0x23,      //M元件的定义							
        REGI_H3U_TB = 0x24,     //T位元件的定义				
        REGI_H3U_TW = 0x25,     //T字元件的定义				
        REGI_H3U_CB = 0x26,     //C位元件的定义				
        REGI_H3U_CW = 0x27,     //C字元件的定义				
        REGI_H3U_DW = 0x28,     //D字元件的定义				
        REGI_H3U_CW2 = 0x29,        //C双字元件的定义
        REGI_H3U_SM = 0x2a,     //SM
        REGI_H3U_SD = 0x2b,     //
        REGI_H3U_R = 0x2c,      //
                                //H5u
        REGI_H5U_Y = 0x30,       //Y元件的定义	
        REGI_H5U_X = 0x31,      //X元件的定义							
        REGI_H5U_S = 0x32,      //S元件的定义				
        REGI_H5U_M = 0x33,      //M元件的定义	
        REGI_H5U_B = 0x34,       //B元件的定义
        REGI_H5U_D = 0x35,       //D字元件的定义
        REGI_H5U_R = 0x36,       //R字元件的定义

    }
    public class keyinfo { 
        public string keysn { set; get; }
        public DateTime createtime { set; get; }

        public keyinfo(string sn) {

            this.keysn = sn;
            this.createtime = DateTime.Now;
        }
    }

    public class UtilsTools {
        
        private static DatabaseDriver database;
        private static HttpClient httpClient = new HttpClient();
        private static LogMgr Log = new LogMgr(LogType.ToolsDebug);
        private static Dictionary<TaskInfo, Task> _tasks = new Dictionary<TaskInfo, Task>();
        public static List<keyinfo> Keymaterias = new List<keyinfo>();

        public UtilsTools() {

            if (database == null) {
                database = new DatabaseDriver();
                database.Connect();
            }
        }

        public DatabaseDriver GetDatabaseDriver() {
            return database;
        }

        public static void AddKeymateria(string key) {

            foreach(var itm in Keymaterias) {

                if (itm.keysn == key) {

                    return;
                }
            }

            var tmp = new keyinfo(key);
            Keymaterias.Add(tmp);
        }

        public static void ClearKeymateria()
        {

            Keymaterias.Clear();
        }

        /// <summary>
        /// 递归复制文件夹及其内容
        /// </summary>
        /// <param name="sourceDir">源文件夹路径</param>
        /// <param name="destinationDir">目标文件夹路径</param>
        /// <param name="overwrite">是否覆盖已存在文件</param>
        public static void CopyDirectory(string sourceDir, string destinationDir, bool overwrite)
        {
            // 获取源文件夹信息
            var dir = new DirectoryInfo(sourceDir);

            // 检查源文件夹是否存在
            if (!dir.Exists)
                throw new DirectoryNotFoundException($"源文件夹不存在: {sourceDir}");

            // 在目标路径创建所有子目录
            Directory.CreateDirectory(destinationDir);

            // 复制所有文件
            foreach (FileInfo file in dir.GetFiles())
            {
                string targetFilePath = Path.Combine(destinationDir, file.Name);
                file.CopyTo(targetFilePath, overwrite);
            }

            // 递归复制子目录
            foreach (DirectoryInfo subDir in dir.GetDirectories())
            {
                string newDestinationDir = Path.Combine(destinationDir, subDir.Name);
                CopyDirectory(subDir.FullName, newDestinationDir, overwrite);
            }
        }

        public static string GetDescription(Enum value)
        {
            var type = value.GetType();
            var name = Enum.GetName(type, value);
            if (string.IsNullOrWhiteSpace(name))
                return value.ToString();

            var field = type.GetField(name);
            var des = field?.GetCustomAttribute<DescriptionAttribute>();
            if (des == null)
                return value.ToString();

            return des.Description;
        }

        public static void UpdateWorkInfoShow() {
            
            //刷新页面完成数量
            try {

                var mainCore = new MainCore();
                var modle = new ProductInfoModle();
                var mes = new MesDriver();
                var StationInfo = new StationInfoModle();
                var config = new BasicModle();

                var res = database.GetFiniCount();
                if (res.Success) {

                    var datas = JsonConvert.DeserializeObject<List<ProductFinInfos>>(res.Message);
                    modle.FinishCount = datas.Count;
                    modle.MoFinStat = mes.GetMoCounts(new ParamValue("Mo", StationInfo.Mo)).Message;
                    modle.WorkTime = (DateTime.Now - StationInfo.StartWork).TotalSeconds;
                    modle.CtTime = int.Parse(config.BaseCtAddTime) + modle.WorkTime;
                }

                var hook = mainCore.CallBack("UpdateWorkInfo");
                if (hook != null) {
                    hook.call(JsonConvert.SerializeObject(modle));
                }

            } catch (Exception ex) {
                Log.LogError($"{ex.Message},{ex.StackTrace}");
            }
        }

        private static void AdjustOrientation(Image image)
        {
            const int exifOrientationTagId = 0x0112;
            if (!image.PropertyIdList.Contains(exifOrientationTagId)) return;

            // 获取方向信息
            var prop = image.GetPropertyItem(exifOrientationTagId);
            int orientation = BitConverter.ToUInt16(prop.Value, 0);

            // 根据方向值旋转图像
            RotateFlipType flipType;

            switch (orientation)
            {
                case 2:
                    flipType = RotateFlipType.RotateNoneFlipX;
                    break;
                case 3:
                    flipType = RotateFlipType.Rotate180FlipNone;
                    break;
                case 4:
                    flipType = RotateFlipType.Rotate180FlipX;
                    break;
                case 5:
                    flipType = RotateFlipType.Rotate90FlipX;
                    break;
                case 6:
                    flipType = RotateFlipType.Rotate90FlipNone;
                    break;
                case 7:
                    flipType = RotateFlipType.Rotate270FlipX;
                    break;
                case 8:
                    flipType = RotateFlipType.Rotate270FlipNone;
                    break;
                default:
                    flipType = RotateFlipType.RotateNoneFlipNone;
                    break;
            }

            if (flipType != RotateFlipType.RotateNoneFlipNone)
            {
                image.RotateFlip(flipType);
                image.RemovePropertyItem(exifOrientationTagId); // 移除已处理的标记
            }
        }
        private bool Download(string url, string localfile) {
            //url = @"http://192.168.105.17:6001/File/Img/2021-06-25/112851529.png";
            bool flag = false;
            long startPosition = 0; // 上次下载的文件起始位置
            FileStream writeStream; // 写入本地文件流对象

            // 判断要下载的文件夹是否存在
            if (File.Exists(localfile)) {

                writeStream = File.OpenWrite(localfile);             // 存在则打开要下载的文件
                startPosition = writeStream.Length;                  // 获取已经下载的长度
                writeStream.Seek(startPosition, SeekOrigin.Current); // 本地文件写入位置定位
            } else {
                writeStream = new FileStream(localfile, FileMode.Create);// 文件不保存创建一个文件
                startPosition = 0;
            }


            try {
                HttpWebRequest myRequest = (HttpWebRequest)HttpWebRequest.Create(url);// 打开网络连接

                if (startPosition > 0) {
                    myRequest.AddRange((int)startPosition);// 设置Range值,与上面的writeStream.Seek用意相同,是为了定义远程文件读取位置
                }


                Stream readStream = myRequest.GetResponse().GetResponseStream();// 向服务器请求,获得服务器的回应数据流


                byte[] btArray = new byte[512];// 定义一个字节数据,用来向readStream读取内容和向writeStream写入内容
                int contentSize = readStream.Read(btArray, 0, btArray.Length);// 向远程文件读第一次

                while (contentSize > 0)// 如果读取长度大于零则继续读
                {
                    writeStream.Write(btArray, 0, contentSize);// 写入本地文件
                    contentSize = readStream.Read(btArray, 0, btArray.Length);// 继续向远程文件读取
                }

                //关闭流
                writeStream.Close();
                readStream.Close();

                flag = true;        //返回true下载成功
            } catch (Exception ex) {
                MessageBox.Show(ex.ToString());
                writeStream.Close();
                flag = false;       //返回false下载失败
            }

            return flag;
        }
        public string DownloadImage(string ImagePath) {
            try {
                
                string[] imagePathSplit = ImagePath.Split('/');
                string dateString = "2000-01-01";
                if (imagePathSplit.Count() > 2) {
                    dateString = imagePathSplit[imagePathSplit.Length - 2];
                }
                string severImageName = ImagePath.Split('/').Last();
                string basePath = AppDomain.CurrentDomain.BaseDirectory;
                string dataFolderName = "产品作业图片";
                string floderPath = Path.Combine(basePath, dataFolderName, dateString);
                string fileName = Path.Combine(floderPath, severImageName);

                //新后台更新路径
                if (ImagePath.Contains("192.168.50.18")) {
                    severImageName = ImagePath.Split('=').Last() + ".jpg";
                    fileName = Path.Combine(floderPath, severImageName);
                    ImagePath = ImagePath.Replace("192.168.50.18", "192.168.105.18");
                }

                if (!File.Exists(fileName)) {
                    
                    if (!Directory.Exists(floderPath)) {
                        Directory.CreateDirectory(floderPath);
                    }

                    ImagePath = ImagePath.Replace("192.168.50.17", "192.168.105.17");//若图片地址是办公网地址则转换为生产网地址
                    Download(ImagePath, fileName);
                }

                return fileName;
            } 
            catch (Exception ex) {
                
                MessageBox.Show("加载作业图片失败,请再次尝试：" + ex.ToString());
                return "";
            }
        }
        public static byte[] Hex2Bytes(string sHex, bool isExchange) {
            if (sHex == null || sHex.Length == 0)
                return null;
            sHex = sHex.Length % 2 == 0 ? sHex : "0" + sHex;
            byte[] bRtns = new byte[sHex.Length / 2];
            for (int i = 0; i < bRtns.Length; i++) {
                if (isExchange)
                    bRtns[bRtns.Length - 1 - i] = Convert.ToByte(sHex.Substring(i * 2, 2), 16);
                else
                    bRtns[i] = Convert.ToByte(sHex.Substring(i * 2, 2), 16);
            }

            return bRtns;
        }
        public List<DriverModel> GetDevs() {
            
            List<DriverModel> Devs = new List<DriverModel>();
            
            try {
                DriverModel driver;
                var DeviceInfo = new ParamValue("Drivices", "  ");
                List<string> Drivices = new List<string>();

                //获取 Drivices
                var ret = database.GetDevicesList(DeviceInfo);
                if (ret.Success) {
                    if (!string.IsNullOrEmpty(DeviceInfo)) {
                        Drivices = JsonConvert.DeserializeObject<List<string>>(DeviceInfo);
                    }
                }

                //获取 Driver
                for (int i = 0; i < Drivices.Count; i++) {
                    var DriverTypeInfo = new ParamValue("Drivices", Drivices[i]);
                    var re = database.GetDevDriver(DriverTypeInfo);
                    if (re.Success) {
                        if (!string.IsNullOrEmpty(DriverTypeInfo)) {

                            driver = new DriverModel(Drivices[i], DriverTypeInfo, DriverType.Undefine);

                            var Decive = new ParamValue("Drivices", Drivices[i]);
                            var msg = new ParamValue("Params", "Null");
                            re = database.GetDevicesConfig(Decive, msg);
                            if (!string.IsNullOrEmpty(msg.Value) && msg.Value.Length > 10) {
                                
                                List <ParamModel> Params = JsonConvert.DeserializeObject
                                    <List<ParamModel>>(msg);
                                if (Params!=null) {
                                    for (int k = 0; k < Params.Count; k++) {
                                        driver.Params.Add(Params[k]);
                                    }
                                }
                            }

                            Devs.Add(driver);
                        }
                    }

                }


            } catch (Exception ex) {
                MessageBox.Show($"Func[GetDevs]:{ex}");
                Log.LogError($"Func[GetDevs]:{ex}");
            }

            return Devs;
        }


        public List<ProcessModel> GetProcess(string process = "Default") {
            var lists = new List<ProcessModel>();
            
            try {
                if (!string.IsNullOrEmpty(process)) {
                    
                    var Process = new ParamValue("Process", process);
                    var Steps = new ParamValue("Steps", "NULL");
                    var ret = database.LoadSteps(Process, Steps);
                    var handle = new ParamValue("Handle", "NULL");
                    var desc = new ParamValue("Desc", "NULL");
                    var param = new ParamValue("Params", "NULL");

                    var steps = JsonConvert.DeserializeObject<List<string>>(ret.Message);
                    for (int i = 0; i < steps.Count; i++) {
                      
                        var temp = new ProcessModel();
                        database.LoadParams( Process, new ParamValue("Steps", steps[i]), handle, desc, param);
                        temp.Identify = steps[i];
                        temp.Handler = handle;
                        temp.Description = desc;

                        var paramlists = JsonConvert.DeserializeObject<List<ParamModel>>(param);
                        for (int l = 0; l < paramlists.Count; l++) {
                            temp.Params.Add(paramlists[l]);
                        }

                        lists.Add(temp);
                    }
                } 
            } catch (Exception ex) {
                
                Log.LogError($"Func[GetProcess]:{ex}");
                MessageBox.Show($"Func[GetProcess]:{ex}");
            }

            return lists;
        }
        public List<string> GetProductNames() {

            List<string> lists = null;

            try {
                var param = new ParamValue("ProductName","Null");
                if (database != null) {
                    var ret = database.LoadAllProductName(param);
                    if (ret.Success) {
                        lists = JsonConvert.DeserializeObject<List<string>>(param);
                    }
                }

            } catch (Exception ex) {

                Log.LogError($"GetProductNames Failed:{ex.Message}");
            }

            return lists;
        }
        public List<string> GetProductProcessNames(string name) {
            List<string> lists = null;

            try {
                var product = new ParamValue("ProductName", name);
                var process = new ParamValue("Process", "Null");

                if (database != null) {
                    var ret = database.LoadProcess(product, process);
                    if (ret.Success) {
                        lists = JsonConvert.DeserializeObject<List<string>>(process);
                    }
                }

            } catch (Exception ex) {

                Log.LogError($"GetProductNames Failed:{ex.Message}");
            }

            return lists;
        }
        private static void ResetMultiaxisScrew() {

            var Output = new AixsScrewIoOut();
            var Input = new AixsScrewIoIn();
            var failtimes = 0;

            //复位报警灯
            Output.TowerRed = false;
            Output.TowerYellow = true;
            Output.TowerBuzzer = false;
            Output.TowerGreen = true;

            //检测鸟嘴位置
            do {

                //开鸟嘴
                Output.ScrewGunGripperCylHomePos = false;
                Output.ScrewGunGripperCylWorkingPos = true;

                if (Input.ScrewGunClampingBlockCylinderWorkPosition
                    && !Input.ScrewGunClampingBlockCylinderInitialPosition) {
                    failtimes = 0;
                    break;
                }

                UtilsTools.Delay(5);

                if (failtimes++ > 1000) {

                    AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"夹持磁开到位感应超时");
                    alarmFrom.ShowDialog();
                }
            }
            while (true);

            //开摇臂        
            do {

                Output.ScrewGunSwingArmCylWorkingPos = false;
                Output.ScrewGunSwingArmCylHomePos = true;

                if (!Input.ScrewGunSwingArmCylinderInitialPosition
                    && Input.ScrewGunSwingArmCylinderWorkPosition) {
                    break;
                }

                UtilsTools.Delay(5);

                if (failtimes++ > 1000) {

                    AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"摇臂磁开到位感应超时");
                    alarmFrom.ShowDialog();
                }
            }
            while (true);

            //检测吸钉管位置
            do {

                //收吸钉管
                Output.ScrewGunNailCylHomePos = true;
                Output.ScrewGunNailCylWorkingPos = false;

                if (!Input.ScrewGunSuctionNailCylinderWorkPosition
                    && Input.ScrewGunSuctionNailCylinderInitialPosition) {

                    failtimes = 0;
                    break;
                }

                UtilsTools.Delay(5);

                if (failtimes++ > 1000) {

                    AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"吸钉磁开到位感应超时");
                    alarmFrom.ShowDialog();
                }
            }
            while (true);

            //检测批头位置
            do {

                //收批头
                Output.ScrewGunTightenCylHomePos = true;
                Output.ScrewGunTightenCylWorkingPos = false;

                if (Input.ScrewGunTighteningCylinderInitialPosition
                    && !Input.ScrewGunTighteningCylinderWorkPosition) {

                    failtimes = 0;
                    break;
                }

                UtilsTools.Delay(5);

                if (failtimes++ > 1000) {

                    AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"批头到位磁开到位感应超时");
                    alarmFrom.ShowDialog();
                }
            }
            while (true);

            //检测鸟嘴位置
            do {

                //收鸟嘴
                Output.ScrewGunGripperCylHomePos = true;
                Output.ScrewGunGripperCylWorkingPos = false;

                if (!Input.ScrewGunClampingBlockCylinderWorkPosition
                    && Input.ScrewGunClampingBlockCylinderInitialPosition) {
                    failtimes = 0;
                    break;
                }

                UtilsTools.Delay(5);

                if (failtimes++ > 1000) {

                    AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"夹持磁开到位感应超时");
                    alarmFrom.ShowDialog();
                }
            }
            while (true);

            //收摇臂
            do {

                //收摇臂
                Output.ScrewGunSwingArmCylWorkingPos = true;
                Output.ScrewGunSwingArmCylHomePos = false;

                if (Input.ScrewGunSwingArmCylinderInitialPosition
                    && !Input.ScrewGunSwingArmCylinderWorkPosition) {

                    failtimes = 0;
                    break;
                }

                UtilsTools.Delay(5);

                if (failtimes++ > 1000) {

                    AlarmFrom alarmFrom = new AlarmFrom(AlarmType.SingnalTimeOut, "", $"摇臂磁开到位感应超时");
                    alarmFrom.ShowDialog();
                }
            }
            while (true);
        }
        public void SetAlarm(bool Green, bool Yellow, bool Red, bool Alarm) {

            var BasicCfg = new BasicModle();
            var type = (StationsType)Enum.Parse(typeof(StationsType), BasicCfg.StationType);

            switch (type) {

                case StationsType.LableStation:
                    var Output = new LabellerOut();
                    Output.TowerRed = Red;
                    Output.TowerYellow = Yellow;
                    Output.TowerGreen = Green;
                    Output.TowerBuzzer = Alarm;
                    break;

                case StationsType.EMIMb:
                    var EmiOutput = new EMIMBIoOut();
                    EmiOutput.TowerRed = Red;
                    EmiOutput.TowerYellow = Yellow;
                    EmiOutput.TowerGreen = Green;
                    EmiOutput.TowerBuzzer = Alarm;
                    break;

                case StationsType.AOI:
                    var AoiOutput = new AOIOutput();
                    AoiOutput.TowerGreen = Green;
                    AoiOutput.TowerRed = Red;
                    AoiOutput.TowerYellow = Yellow;
                    AoiOutput.TowerBuzzer = Alarm;
                    break;
                case StationsType.MultiaxisScrew:
                    var MultiaxisScrewOutput = new AOIOutput();
                    MultiaxisScrewOutput.TowerGreen = Green;
                    MultiaxisScrewOutput.TowerRed = Red;
                    MultiaxisScrewOutput.TowerYellow = Yellow;
                    MultiaxisScrewOutput.TowerBuzzer = Alarm;
                    break;
                case StationsType.CoverPlateStation:
                    var coverout = new CoverPlateIoOut();
                    coverout.TowerRed = Red;
                    coverout.TowerYellow = Yellow;
                    coverout.TowerBuzzer = Alarm;
                    coverout.TowerGreen = Green;
                    break;

                case StationsType.PumpingStation:
                    var pumpingOut = new PumpingIoOut();
                    pumpingOut.RedLamp = Red;
                    pumpingOut.YellowLamp = Yellow;
                    pumpingOut.Buzzer = Alarm;
                    pumpingOut.GreenLamp = Green;
                    break;

                case StationsType.HumanStation:
                    var hmOut = new HumanStationIoOut();
                    hmOut.RedLamp = Red;
                    hmOut.YellowLamp = Yellow;
                    hmOut.Buzzer = Alarm;
                    hmOut.GreenLamp = Green;
                    break;

                case StationsType.CCD:
                    var ccdOut = new CcdIoOut();
                    ccdOut.RedLamp = Red;
                    ccdOut.YellowLamp = Yellow;
                    ccdOut.Buzzer = Alarm;
                    ccdOut.GreenLamp = Green;
                    break;
                    
                default:
                    break;
            }
        }
        public static void SetReset() {
            var BasicCfg = new BasicModle();
            var type = (StationsType)Enum.Parse(typeof(StationsType), BasicCfg.StationType);

            switch (type) {

                case StationsType.LableStation: 
                    {
                        var Output = new LabellerOut();
                        Output.TowerRed = false;
                        Output.TowerYellow = true;
                        Output.TowerBuzzer = false;
                        Output.TowerGreen = false;
                        break;
                    }
                case StationsType.EMIMb: 
                    {
                        var EmiOutput = new EMIMBIoOut();
                        EmiOutput.TowerRed = false;
                        EmiOutput.TowerYellow = true;
                        EmiOutput.TowerBuzzer = false;
                        EmiOutput.TowerGreen = false;
                        break;
                    }
                case StationsType.AOI: 
                    {
                        var AoiOutput = new AOIOutput();
                        AoiOutput.TowerRed = false;
                        AoiOutput.TowerYellow = false;
                        AoiOutput.TowerBuzzer = false;
                        AoiOutput.TowerGreen = false;

                        break;
                    }
                case StationsType.MultiaxisScrew: 
                    {
                        //ResetMultiaxisScrew();
                        break;
                    }

                case StationsType.CoverPlateStation: {
                        
                        var coverout = new CoverPlateIoOut();
                        var coverin = new CoverPlateIoIn();

                        coverout.TowerRed = false;
                        coverout.TowerYellow = true;
                        coverout.TowerBuzzer = false;
                        coverout.TowerGreen = false;

                        //需要把下料机升起来
                        if (!coverin.LowerMaterialHandlingUpperPosition
                            && !coverin.MaterialHandlingLowerWorkPositionOuterPhotoelectric
                            && !coverin.MaterialHandlingLowerWorkPositionMiddlePhotoelectric
                            && !coverin.MaterialHandlingLowerWorkPositionInnerPhotoelectric) {

                            coverout.MaterialDischargeLiftingCylinderUpAction = true;
                            coverout.MaterialDischargeLiftingCylinderDownAction = false; 
                        }

                        //工作位下降
                        coverout.UpperLayerWorkPositionLiftUpAction = false;
                        coverout.UpperLayerWorkPositionLiftUpDownAction = true;

                        //线体物料盖板工位顶升
                        coverout.ConveyorUpperLayerWorkPositionLiftUpAction = false;
                        coverout.ConveyorUpperLayerWorkPositionLiftUpDownAction = true;
                        break;
                    
                    }

                case StationsType.PumpingStation:
                    {
                        var pumpingIoOut = new PumpingIoOut();

                        pumpingIoOut.RedLamp = false;
                        pumpingIoOut.YellowLamp = true;
                        pumpingIoOut.Buzzer = false;
                        pumpingIoOut.GreenLamp = false;

                        break;
                    }

                case StationsType.CCD:
                    {
                        var ccdOut = new CcdIoOut();

                        ccdOut.RedLamp = false;
                        ccdOut.YellowLamp = true;
                        ccdOut.Buzzer = false;
                        ccdOut.GreenLamp = false;

                        break;
                    }

                default:
                    break;
            }
        }
        public static Image ReadImageByPath(string fileName) {
            
            // 处理前的图像
            Image originalImage = Image.FromFile(fileName);

            try
            {
                // 克隆图像以避免原始文件锁定
                Image clonedImage = (Image)originalImage.Clone();
                originalImage.Dispose(); // 及时释放原图资源

                // 处理Exif方向信息
                AdjustOrientation(clonedImage);

                return clonedImage;
            }
            catch (Exception)
            {
                return Image.FromFile(fileName);//如果处理图像方向出现问题，直接返回处理前的图像
            }
        }
        public static string PostApiToken(string url, string data)
        {
            string strURL = url;
            //创建一个HTTP请求  
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(strURL);
            //Post请求方式  
            request.Method = "POST";
            //内容类型
            request.ContentType = "application/json";

            //设置参数，并进行URL编码 
            string paraUrlCoded = data;//System.Web.HttpUtility.UrlEncode(jsonParas);   

            //将Json字符串转化为字节  
            byte[] payload = Encoding.UTF8.GetBytes(paraUrlCoded);
            //设置请求的ContentLength   
            request.ContentLength = payload.Length;
            //发送请求，获得请求流 
            Stream writer = request.GetRequestStream();//获取用于写入请求数据的Stream对象
            //将请求参数写入流
            writer.Write(payload, 0, payload.Length);
            writer.Close();//关闭请求流 // String strValue = "";//strValue为http响应所返回的字符流
            HttpWebResponse response;
            
            //获得响应流
            response = (HttpWebResponse)request.GetResponse();
            Stream s = response.GetResponseStream();
            
            //  Stream postData = Request.InputStream;
            StreamReader sRead = new StreamReader(s);
            string postContent = sRead.ReadToEnd();
            sRead.Close();
            
            return postContent;//返回Json数据
        }
        public static string PostApiTokenTLS_12(string url, string data)
        {
            try
            {
                // 1. 设置 TLS 版本
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                // 禁用Expect: 100-continue，这是.NET Framework的另一个大坑
                ServicePointManager.Expect100Continue = false;

                // 禁用SSLv3，防止安全漏洞
                //ServicePointManager.SecurityProtocol &= ~SecurityProtocolType.Ssl3;

                // 增加默认连接限制
                ServicePointManager.DefaultConnectionLimit = 100;

                // 2. 创建请求
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json";
                //request.ContentType = "application/x-www-form-urlencoded";
                request.Timeout = 30000;
                request.KeepAlive = false;

                // 3. 写入请求数据
                byte[] payload = Encoding.UTF8.GetBytes(data);
                request.ContentLength = payload.Length;

                using (Stream writer = request.GetRequestStream())
                {
                    writer.Write(payload, 0, payload.Length);
                }

                // 4. 获取响应
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (Stream s = response.GetResponseStream())
                using (StreamReader sRead = new StreamReader(s))
                {
                    string postContent = sRead.ReadToEnd();
                    return postContent;
                }
            }
            catch (WebException ex)
            {
                // 记录详细错误信息
                string errorMsg = $"请求失败: {ex.Message}";
                if (ex.Response != null)
                {
                    using (StreamReader reader = new StreamReader(ex.Response.GetResponseStream()))
                    {
                        errorMsg += $"\n响应内容: {reader.ReadToEnd()}";
                    }
                }
                throw new Exception(errorMsg, ex);
            }
        }

        /// <summary>
        /// 带Token的POST请求（复用PostApiTokenTLS_12的实现）
        /// </summary>
        public static string PostApiWithTokenTLS_12(string url, string data, string token)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                ServicePointManager.Expect100Continue = false;
                ServicePointManager.DefaultConnectionLimit = 100;

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "application/json";
                request.Timeout = 30000;
                request.KeepAlive = false;

                // 添加Authorization头
                request.Headers.Add("Authorization", "Bearer " + token);

                byte[] payload = Encoding.UTF8.GetBytes(data);
                request.ContentLength = payload.Length;

                using (Stream writer = request.GetRequestStream())
                {
                    writer.Write(payload, 0, payload.Length);
                }

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (Stream s = response.GetResponseStream())
                using (StreamReader sRead = new StreamReader(s))
                {
                    string postContent = sRead.ReadToEnd();
                    return postContent;
                }
            }
            catch (WebException ex)
            {
                string errorMsg = $"请求失败: {ex.Message}";
                if (ex.Response != null)
                {
                    using (StreamReader reader = new StreamReader(ex.Response.GetResponseStream()))
                    {
                        errorMsg += $"\n响应内容: {reader.ReadToEnd()}";
                    }
                }
                throw new Exception(errorMsg, ex);
            }
        }
    
        public static string PostOAuthToken(string url, string clientId, string clientSecret, string username, string password)
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                ServicePointManager.Expect100Continue = false;
                ServicePointManager.DefaultConnectionLimit = 100;

                // ★ 方式1：client_id 和 client_secret 放在 URL 参数中
                string fullUrl = $"{url}?client_id={clientId}&client_secret={clientSecret}";

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(fullUrl);
                request.Method = "POST";
                request.ContentType = "application/x-www-form-urlencoded";
                request.Timeout = 30000;
                request.KeepAlive = false;

                // ★ 只发送 grant_type, username, password（表单格式）
                string postData = $"grant_type=password&username={username}&password={password}";
                byte[] payload = Encoding.UTF8.GetBytes(postData);
                request.ContentLength = payload.Length;

                using (Stream writer = request.GetRequestStream())
                {
                    writer.Write(payload, 0, payload.Length);
                }

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (Stream s = response.GetResponseStream())
                using (StreamReader sRead = new StreamReader(s))
                {
                    return sRead.ReadToEnd();
                }
            }
            catch (WebException ex)
            {
                string errorMsg = $"请求失败: {ex.Message}";
                if (ex.Response != null)
                {
                    using (StreamReader reader = new StreamReader(ex.Response.GetResponseStream()))
                    {
                        errorMsg += $"\n响应内容: {reader.ReadToEnd()}";
                    }
                }
                throw new Exception(errorMsg, ex);
            }
        }

        public static string PostData(string strUrl, string xmlData = "") {
            string strTemp = "";
            try {

                HttpResponseMessage response = new HttpResponseMessage();
                StringContent postContent = new StringContent(xmlData);
                postContent.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
                response = httpClient.PostAsync(strUrl, postContent).Result;
                strTemp = "OK";
            } catch (HttpRequestException hre) {
                strTemp = ("HttpRequestException Error:" + hre.Message);
            } catch (Exception ex) {
                strTemp = ("Exception Error:" + ex.Message);
                Exception sss = ex.InnerException;
            }

            return strTemp;
        }
        public static bool CreatFile(string filePath) {
            if (!string.IsNullOrEmpty(filePath)) {
                if (!Directory.Exists(filePath)) {
                    Directory.CreateDirectory(filePath);
                }
            }
            return true;
        }
        public static void CreatExcel(string filepath) {
            Workbook book = new Workbook(); //创建工作簿
            Worksheet sheet = book.Worksheets[0]; //创建工作表
            Cells cells = sheet.Cells; //单元格

            sheet.AutoFitColumns(); //自适应宽
            book.Save(filepath); //保存
            GC.Collect();
        }
        public static void Delay(int timeout) {
            
            Thread.Sleep(timeout);
        }
        public static string CalculateMD5(string filePath) {
            using (var md5 = MD5.Create()) {
                using (var stream = File.OpenRead(filePath)) {
                    byte[] hash = md5.ComputeHash(stream);
                    return BitConverter.ToString(hash).Replace("-", "").ToLower();
                }
            }
        }
        public static bool CheckCRC16(byte[] value, ushort poly = 0xA001, ushort crcInit = 0xFFFF) {
            if (value == null || value.Length <= 2)
                throw new ArgumentException("value size must > 2");

            var crc16 = GetCRC16(value, poly, crcInit);
            if (crc16[crc16.Length - 2] == crc16[crc16.Length - 1] && crc16[crc16.Length - 1] == 0)
                return true;
            return false;
        }
        public static byte[] GetCRC16(byte[] value, ushort poly = 0xA001, ushort crcInit = 0xFFFF) {
            
            if (value == null || !value.Any())
                throw new ArgumentException("value can't be null or empty");


            ushort crc = crcInit;
            for (int i = 0; i < value.Length; i++) {
                crc = (ushort)(crc ^ (value[i]));
                for (int j = 0; j < 8; j++) {
                    crc = (crc & 1) != 0 ? (ushort)((crc >> 1) ^ poly) : (ushort)(crc >> 1);
                }
            }

            byte hi = (byte)((crc & 0xFF00) >> 8);
            byte lo = (byte)(crc & 0x00FF);
            byte[] buffer = new byte[value.Length + 2];
            value.CopyTo(buffer, 0);
            buffer[buffer.Length - 1] = hi;
            buffer[buffer.Length - 2] = lo;

            return buffer;
        }
        public static bool CheckTcpMsg(List<string> msgs, string matchmsg, ref string msg) {

            msg = "";

            if (msgs == null || string.IsNullOrEmpty(matchmsg)) {
                return false;
            }

            foreach (var m in msgs) {
                
                if (m.Contains(matchmsg)) {
                    
                    msg = m;
                    return true;
                }
            }

            return false;
        }

        public static bool SaveImage(string type, string sn)
        {
                   
            try
            {

                if (String.IsNullOrEmpty(type) == true)
                {
                    type = "OK";
                }
                string sourcePath = @"E:\Image\Temp";
                string date = DateTime.Now.ToString("yyyyMM");
                string day = DateTime.Now.ToString("dd");
                string time = DateTime.Now.ToString("HH-mm-ss-fff");
                string aimPath = Path.Combine(@"E:\Image\" + type, date, day, sn, time);
                CopyFolder(sourcePath, aimPath);

              
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw ex;
            }

            return true;
        }

        public static int CopyFolder(string sourceFolder, string destFolder)
        {
            try
            {
                //如果目标路径不存在,则创建目标路径
                if (!System.IO.Directory.Exists(destFolder))
                {
                    System.IO.Directory.CreateDirectory(destFolder);
                }
                //得到原文件根目录下的所有文件
                string[] files = System.IO.Directory.GetFiles(sourceFolder);
                foreach (string file in files)
                {
                    string name = System.IO.Path.GetFileName(file);
                    string dest = System.IO.Path.Combine(destFolder, name);
                    // 直接移动，比复制+删除快很多
                    System.IO.File.Move(file, dest);

                    //保存图片地址
                    var StationInfo = new StationInfoModle();
                    var imagedata = new ImagesModle();
                    imagedata.ProductSn = StationInfo.ProductSn;
                    imagedata.Path = dest;
                    imagedata.Code = StationInfo.ProductCode;
                    imagedata.Station = StationInfo.Station;
                    imagedata.Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    imagedata.Type = 2;
                    database.InsertImagePath(new ParamValue("PathMsg", JsonConvert.SerializeObject(imagedata)));
                }
                //得到原文件根目录下的所有文件夹
                string[] folders = System.IO.Directory.GetDirectories(sourceFolder);
                foreach (string folder in folders)
                {
                    string name = System.IO.Path.GetFileName(folder);
                    string dest = System.IO.Path.Combine(destFolder, name);

                    CopyFolder(folder, dest);//构建目标路径,递归复制文件
                }
                return 1;
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
                return 0;
            }
        }
    }
    public class EsopPreviewPage {
       
        Bitmap myBmp;
        Point mouseDownPoint = new Point(); //记录拖拽过程鼠标位置
        bool isMove = false;    //判断鼠标在picturebox上移动时，是否处于拖拽过程(鼠标左键是否按下)
        int zoomStep = 100;      //缩放步长
        string DirPath = "E:\\Image\\Temp1layout"; //判定NG结果的图片存放文件夹
        List<string> PicturePath = new List<string>();//图片路径集合

        //遍历文件夹
        void Director(string dir) {
            DirectoryInfo d = new DirectoryInfo(dir);
            FileSystemInfo[] fsinfos = d.GetFileSystemInfos();

            //清除图片集合
            PicturePath.Clear();

            foreach (FileSystemInfo fsinfo in fsinfos) {
                if (fsinfo is DirectoryInfo)     //判断是否为文件夹
                {
                    Director(fsinfo.FullName);//递归调用
                } else {
                    PicturePath.Add(fsinfo.FullName);//将全部路径加入集合中
                }
            }
        }

        //切换图片
        private void TraverseFolder(string OldFilePath, bool NextDirection, out string FilePath) {
            //step1 :遍历文件夹下全部图片
            Director(DirPath);

            //step2 ：对比图片路径
            if (string.IsNullOrEmpty(OldFilePath)) {
                //上一张图片路径为空，默认使用集合中第一张图片
                FilePath = PicturePath[0];
            } else {
                //上一张图片路径不为空
                FilePath = OldFilePath;
                for (int i = 0; i < PicturePath.Count; i++) {
                    if (OldFilePath == PicturePath[i]) {
                        if (NextDirection) {
                            if (++i < PicturePath.Count) {
                                FilePath = PicturePath[i];
                            }
                        } else {
                            if (--i >= 0) {
                                FilePath = PicturePath[i];
                            }
                        }

                        break;
                    }
                }
            }
        }

        //打开图片
        public void OpenPicture(PictureBox pictureBox, string filePath)
        {
            if (pictureBox == null)
                return;


            if (!File.Exists(filePath))
            {
                MessageBox.Show("文件不存在");
                return;
            }

            Image newImage = null;

            try
            {
                // 加载新图片
                newImage = Image.FromFile(filePath);

                // 释放PictureBox中原有的图片
                if (pictureBox.Image != null)
                {
                    var oldImage = pictureBox.Image;
                    pictureBox.Image = null;  // 先清空引用
                    oldImage.Dispose();       // 再释放
                }

                // 设置新图片
                pictureBox.Image = newImage;
                pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                pictureBox.Text = filePath;

                // 注意：这里newImage的所有权已经转移给pictureBox
                // pictureBox会负责释放它
                newImage = null;  // 避免重复释放
            }
            catch (Exception ex)
            {
                // 如果发生异常，释放已经加载的图片
                newImage?.Dispose();
                MessageBox.Show($"加载图片失败: {ex.Message}");
            }
        }

        public void OpenPictureComon(System.Windows.Forms.PictureBox pictureBox, string FilePath)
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
        public void pictureBox_MouseDown(System.Windows.Forms.PictureBox pictureBox, object sender, MouseEventArgs e) {
            if (e.Button == MouseButtons.Left) {
                mouseDownPoint.X = Cursor.Position.X;
                mouseDownPoint.Y = Cursor.Position.Y;
                isMove = true;
                pictureBox.Focus();
            }
        }

        //鼠标松开功能
        public void pictureBox_MouseUp(object sender, MouseEventArgs e) {
            if (e.Button == MouseButtons.Left) {
                isMove = false;
            }
        }

        //鼠标移动功能
        public void pictureBox_MouseMove(System.Windows.Forms.PictureBox pictureBox1, object sender, MouseEventArgs e) {
            pictureBox1.Focus();
            if (isMove) {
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
        public void pictureBox_MouseWheel(PictureBox pictureBox, object sender, MouseEventArgs e)
        {
            try
            {
                if (pictureBox.Image == null) return;

                // 缩放系数
                double scaleFactor = e.Delta > 0 ? 1.1 : 0.9;

                // 限制最小和最大缩放倍数（避免缩到0或者无限大）
                if (pictureBox.Width * scaleFactor < pictureBox.Image.Width / 10) return;
                if (pictureBox.Width * scaleFactor > pictureBox.Image.Width * 10) return;

                int newWidth = (int)(pictureBox.Width * scaleFactor);
                int newHeight = (int)(pictureBox.Height * scaleFactor);

                // 以鼠标指针为中心缩放的位置计算
                int x = e.Location.X;
                int y = e.Location.Y;
                int VX = (int)((double)x * (pictureBox.Width - newWidth) / pictureBox.Width);
                int VY = (int)((double)y * (pictureBox.Height - newHeight) / pictureBox.Height);

                pictureBox.Width = newWidth;
                pictureBox.Height = newHeight;
                pictureBox.Location = new Point(pictureBox.Location.X + VX, pictureBox.Location.Y + VY);
            }
            catch { }
        }
    }
    public class CRC16check {

        /// <summary>
        /// CRC高位校验码checkCRCHigh
        /// </summary>
        static byte[] ArrayCRCHigh =
      {
         0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x01, 0xC0,
          0x80, 0x41, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41,
          0x00, 0xC1, 0x81, 0x40, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0,
         0x80, 0x41, 0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1, 0x81, 0x40,
         0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1,
         0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x01, 0xC0, 0x80, 0x41,
         0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1,
         0x81, 0x40, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41,
         0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x01, 0xC0,
         0x80, 0x41, 0x00, 0xC1, 0x81, 0x40, 0x00, 0xC1, 0x81, 0x40,
         0x01, 0xC0, 0x80, 0x41, 0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1,
          0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1, 0x81, 0x40,
          0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x01, 0xC0,
          0x80, 0x41, 0x00, 0xC1, 0x81, 0x40, 0x00, 0xC1, 0x81, 0x40,
          0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0,
         0x80, 0x41, 0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1, 0x81, 0x40,
          0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x01, 0xC0,
         0x80, 0x41, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41,
         0x00, 0xC1, 0x81, 0x40, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0,
         0x80, 0x41, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41,
         0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0,
         0x80, 0x41, 0x00, 0xC1, 0x81, 0x40, 0x00, 0xC1, 0x81, 0x40,
         0x01, 0xC0, 0x80, 0x41, 0x01, 0xC0, 0x80, 0x41, 0x00, 0xC1,
         0x81, 0x40, 0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41,
          0x00, 0xC1, 0x81, 0x40, 0x01, 0xC0, 0x80, 0x41, 0x01, 0xC0,
         0x80, 0x41, 0x00, 0xC1, 0x81, 0x40
         };
        /// <summary>
        /// CRC地位校验码checkCRCLow
        /// </summary>
        static byte[] checkCRCLow =
         {
         0x00, 0xC0, 0xC1, 0x01, 0xC3, 0x03, 0x02, 0xC2, 0xC6, 0x06,
          0x07, 0xC7, 0x05, 0xC5, 0xC4, 0x04, 0xCC, 0x0C, 0x0D, 0xCD,
          0x0F, 0xCF, 0xCE, 0x0E, 0x0A, 0xCA, 0xCB, 0x0B, 0xC9, 0x09,
          0x08, 0xC8, 0xD8, 0x18, 0x19, 0xD9, 0x1B, 0xDB, 0xDA, 0x1A,
          0x1E, 0xDE, 0xDF, 0x1F, 0xDD, 0x1D, 0x1C, 0xDC, 0x14, 0xD4,
         0xD5, 0x15, 0xD7, 0x17, 0x16, 0xD6, 0xD2, 0x12, 0x13, 0xD3,
          0x11, 0xD1, 0xD0, 0x10, 0xF0, 0x30, 0x31, 0xF1, 0x33, 0xF3,
          0xF2, 0x32, 0x36, 0xF6, 0xF7, 0x37, 0xF5, 0x35, 0x34, 0xF4,
          0x3C, 0xFC, 0xFD, 0x3D, 0xFF, 0x3F, 0x3E, 0xFE, 0xFA, 0x3A,
          0x3B, 0xFB, 0x39, 0xF9, 0xF8, 0x38, 0x28, 0xE8, 0xE9, 0x29,
          0xEB, 0x2B, 0x2A, 0xEA, 0xEE, 0x2E, 0x2F, 0xEF, 0x2D, 0xED,
          0xEC, 0x2C, 0xE4, 0x24, 0x25, 0xE5, 0x27, 0xE7, 0xE6, 0x26,
          0x22, 0xE2, 0xE3, 0x23, 0xE1, 0x21, 0x20, 0xE0, 0xA0, 0x60,
          0x61, 0xA1, 0x63, 0xA3, 0xA2, 0x62, 0x66, 0xA6, 0xA7, 0x67,
          0xA5, 0x65, 0x64, 0xA4, 0x6C, 0xAC, 0xAD, 0x6D, 0xAF, 0x6F,
          0x6E, 0xAE, 0xAA, 0x6A, 0x6B, 0xAB, 0x69, 0xA9, 0xA8, 0x68,
         0x78, 0xB8, 0xB9, 0x79, 0xBB, 0x7B, 0x7A, 0xBA, 0xBE, 0x7E,
         0x7F, 0xBF, 0x7D, 0xBD, 0xBC, 0x7C, 0xB4, 0x74, 0x75, 0xB5,
          0x77, 0xB7, 0xB6, 0x76, 0x72, 0xB2, 0xB3, 0x73, 0xB1, 0x71,
         0x70, 0xB0, 0x50, 0x90, 0x91, 0x51, 0x93, 0x53, 0x52, 0x92,
          0x96, 0x56, 0x57, 0x97, 0x55, 0x95, 0x94, 0x54, 0x9C, 0x5C,
          0x5D, 0x9D, 0x5F, 0x9F, 0x9E, 0x5E, 0x5A, 0x9A, 0x9B, 0x5B,
        0x99, 0x59, 0x58, 0x98, 0x88, 0x48, 0x49, 0x89, 0x4B, 0x8B,
          0x8A, 0x4A, 0x4E, 0x8E, 0x8F, 0x4F, 0x8D, 0x4D, 0x4C, 0x8C,
          0x44, 0x84, 0x85, 0x45, 0x87, 0x47, 0x46, 0x86, 0x82, 0x42,
          0x43, 0x83, 0x41, 0x81, 0x80, 0x40
          };
        /// <summary>
        /// CRC校验
        /// </summary>
        /// <param name="data">校验的字节数组</param>
        /// <param name="length">校验的数组长度</param>
        /// <returns>该字节数组的奇偶校验字节</returns>
        public static Int16 CRC16(byte[] data, int arrayLength) {

            byte CRCHigh = 0xFF;
            byte CRCLow = 0xFF;
            byte index;
            int i = 0;
            while (arrayLength-- > 0) {
                index = (System.Byte)(CRCHigh ^ data[i++]);
                CRCHigh = (System.Byte)(CRCLow ^ ArrayCRCHigh[index]);
                CRCLow = checkCRCLow[index];
            }
            return (Int16)(CRCHigh << 8 | CRCLow);
        }
        public byte[] getcrc16(string[] args) {
            byte[] crc = { 0x0, 0x0 };
            string[] _lstInt16 = args;//待测16进制数组
            byte[] _lstByte = new byte[6];
            for (int i = 0; i < _lstInt16.Length; i++) {
                _lstByte[i] = Convert.ToByte(_lstInt16[i], 16);
            }
            Int16 _returnValue = CRC16(_lstByte, _lstByte.Length);
            string _str = Convert.ToString(_returnValue, 16);
            crc[0] = Convert.ToByte(_str.Substring(0, 2), 16);
            crc[1] = Convert.ToByte(_str.Substring(2, 2), 16);
            return crc;
        }


    }

    class Result
    {
        public bool isOK;
        public double heightMax;
        public double heightMin;
        public double deviationMax;
        public double deviationMin;

    }

    class RangeCmd
    {
        public string cmd;
        public int type;
        public int number;
        public double heightMax;
        public double heightMin;
        public double deviationMax;
        public double deviationMin;

    }
}
