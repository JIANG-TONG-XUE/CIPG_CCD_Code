using EvtApp.Common.Config;
using EvtApp.Controller.Drivers;
using EvtApp.Execption;
using EvtApp.modle.Vision;
using EvtApp.Tools;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Handles {

    [Bean(Type = typeof(IProcessController), Name = nameof(CameraHandle))]
    [StationType(StationType.AOI)]
    [ProcessController("CameraHandle", "相机操作流程")]
    public class CameraHandle : BaseDriverManager, IProcessController {

        [ProcessHandler("DaHengTakePhotos","大恒相机拍照")]
        [Param("CameraName", DataType.String, "Daheng")]
        [Param("CameraIp", DataType.String, "192.168.1.4")]
        [Param("Num", DataType.String, "1")]
        [Param("EsposeTime", DataType.String, "90000")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult DaHengTakePhotos(IProcedureContext context) {
            try {

                var DriverName = context.CurrentProc.Param("CameraName");
                var DriverIP = context.CurrentProc.Param("CameraIp");
                var Num = int.Parse(context.CurrentProc.Param("Num"));
                var EsposeTime = context.CurrentProc.Param("EsposeTime");
                var driver = Driver(DriverName) as DahengDrivercs;

                string product = String.IsNullOrEmpty(context.StationInfo.ProductSn) ? ("未知产品") : (context.StationInfo.ProductSn);

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);

                string date = DateTime.Now.ToString("yyyyMMdd");
                string FloderPath = Path.Combine(@"E:\Image", date, product);
                if (Directory.Exists(FloderPath) == false) {
                    Directory.CreateDirectory(FloderPath);
                }

                string FilePath = Path.Combine(FloderPath,  $"{Num}.jpg");
                if (File.Exists(FilePath)) {
                    File.Delete(FilePath);
                }

                if (driver != null) {

                    var tools = new UtilsTools();
                    var database = tools.GetDatabaseDriver();
                    var ret = driver.DHSavePicture(
                        new ParamValue("Path", FilePath),
                        new ParamValue("Ip", DriverIP),
                        new ParamValue("EsposeTime", EsposeTime)
                        );
                    if (!ret.Success) {

                        context.CurrentProc.Result = ProcessStatus.Error;
                        context.Message = $"大恒相机拍照异常：{ret.Message}";

                        return new ProcessResult(errorProcessIndex);
                    }

                    var imagedata = new ImagesModle();
                    imagedata.ProductSn = product;
                    imagedata.Path = FilePath;
                    imagedata.Code = (product.Length > 30) ? product.Substring(9, 18) : "Unknow";
                    imagedata.Station = context.BasicConfig.Station;
                    imagedata.Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    imagedata.Type = 1;

                    database.InsertImagePath(new ParamValue("PathMsg", JsonConvert.SerializeObject(imagedata)));

                    File.Copy(FilePath, Path.Combine(@"E:\Image", "Temp", $"{Num}.jpg"), true);

                    return new ProcessResult(context.CurrentProcIndex + 1);
                } else {

                    context.CurrentProc.Result = ProcessStatus.Error;
                    context.Message = $"大恒相机配置异常，检查硬件配置：{DriverName}";

                    return new ProcessResult(errorProcessIndex);
                }

            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("HIKTakePhotos","海康相机拍照")]
        [Param("CameraName", DataType.String, "HIK")]
        [Param("PictureIndex", DataType.String, "1")]
        [Param("ExposureTime", DataType.String, "100000")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult HIKTakePhotos(IProcedureContext context) {
            try {

                var DriverName = context.CurrentProc.Param("CameraName");
                var index = int.Parse(context.CurrentProc.Param("PictureIndex"));
                var exposuretime = int.Parse(context.CurrentProc.Param("ExposureTime"));
                var errorProcess = context.CurrentProc.Param("FailProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                string product = String.IsNullOrEmpty(context.StationInfo.ProductSn) ? ("UnknowProduct") : (context.StationInfo.ProductSn);

                var driver = Driver(DriverName) as HikvisionDriver;

                var res = driver.SavePicture(new ParamValue("Index",index), new ParamValue("ExposureTime",exposuretime));
                if (!res.Success) {
        
                    ErrHandle.SendWarnMsg( $"{res.Message}",context.BasicConfig.Station);
                    return new ProcessResult(errorProcessIndex);
                }

                string copyFloderPath = Path.Combine(@"E:\Image", "Temp");
                string temp1LayouPath = Path.Combine(@"E:\Image", "Temp1Layout");
                if (index == 1)
                {
                    try
                    {
                        if (Directory.Exists(copyFloderPath))
                        {
                            var imageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tiff", ".webp" };
                            var imageFiles = Directory.GetFiles(copyFloderPath);  
                            //var imageFiles = Directory.GetFiles(copyFloderPath).Where(file => imageExtensions.Contains(Path.GetExtension(file).ToLower()));
                            foreach (string file in imageFiles)
                            {
                                File.Delete(file);
                            }

                        }
                        if (Directory.Exists(temp1LayouPath))
                        {
                            var imageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tiff", ".webp" };
                            var imageFiles = Directory.GetFiles(temp1LayouPath);                                       
                            foreach (string file in imageFiles)
                            {
                                File.Delete(file);
                            }

                        }

                    }
                    catch (Exception ex)
                    {
                       MessageBox.Show(ex.Message);
                    }
                }
                if (Directory.Exists(copyFloderPath) == false) {
                    Directory.CreateDirectory(copyFloderPath);
                }

                string copypath = Path.Combine(copyFloderPath, $"{index}.jpg");

                if (File.Exists(copypath)) {
                    File.Delete(copypath);
                }

                File.Copy(res.Message, copypath, true);

                var tools = new UtilsTools();
                var database = tools.GetDatabaseDriver();
                //var imagedata = new ImagesModle();
                //imagedata.ProductSn = product;
                //imagedata.Path = copypath;
                //imagedata.Code = (product.Length > 30) ? product.Substring(9, 18) : "Unknow";
                //imagedata.Station = context.BasicConfig.Station;
                //imagedata.Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                //imagedata.Type = 1;
                //database.InsertImagePath(new ParamValue("PathMsg", JsonConvert.SerializeObject(imagedata)));

                //打开图像
                if (MainCore.MainPicture != null) {

                    MainCore.MainPicture.Image?.Dispose();
                    MainCore.MainPicture.Image = null;

                    try
                    {
                        // 使用 FileShare.ReadWrite 允许其他进程读写
                        using (FileStream stream = new FileStream(copypath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                        {
                            MainCore.MainPicture.Image = new Bitmap(stream);
                        }
                        MainCore.MainPicture.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                    catch (IOException ex)
                    {
                        MessageBox.Show($"图片文件被占用，无法访问: {ex.Message}", "文件占用",
                                       MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"加载图片失败: {ex.Message}", "错误",
                                       MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("HIKStartRecord","海康相机开始录像")]
        [Param("CameraName", DataType.String, "HIK")]
        [Param("Num", DataType.String, "1")]
        [Param("ExposureTime", DataType.String, "100000")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult HIKStartRecord(IProcedureContext context) {
            try {

                var DriverName = context.CurrentProc.Param("CameraName");
                var num = int.Parse(context.CurrentProc.Param("Num"));
                var exposuretime = int.Parse(context.CurrentProc.Param("ExposureTime"));
                var errorProcess = context.CurrentProc.Param("FailProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);

                string product = String.IsNullOrEmpty(context.StationInfo.ProductSn)?("UnknowProduct"):(context.StationInfo.ProductSn);
                var driver = Driver(DriverName) as HikvisionDriver;

                string date = DateTime.Now.ToString("yyyyMMdd");
                string FloderPath = Path.Combine(@"E:\Image", date, product);
                if (Directory.Exists(FloderPath) == false) {
                    Directory.CreateDirectory(FloderPath);
                }
                string FilePath = Path.Combine(FloderPath, $"{DateTime.Now.ToString("HHmmss")}.avi");

                var res = driver.StartRecord(new ParamValue("Path", FilePath), new ParamValue("ExposureTime", exposuretime));
                if (!res.Success) {

                    //提示拍照异常和处理手段
                    ErrHandle.SendWarnMsg($"{res.Message}", context.BasicConfig.Station);

                    //跳转异常
                    return new ProcessResult(errorProcessIndex);
                }
                

                var tools = new UtilsTools();
                var database = tools.GetDatabaseDriver();
                var imagedata = new ImagesModle();

                imagedata.ProductSn = product;
                imagedata.Path = FilePath;
                imagedata.Code = (product.Length > 30) ? product.Substring(9, 18) : "Unknow";
                imagedata.Station = context.BasicConfig.Station;
                imagedata.Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                imagedata.Type = 2;

                database.InsertImagePath(new ParamValue("PathMsg",JsonConvert.SerializeObject(imagedata)));

                return new ProcessResult(context.CurrentProcIndex + 1);
            } 
            catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("HIKEndRecord","海康相机停止录像")]
        [Param("CameraName", DataType.String, "HIK")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult HIKEndRecord(IProcedureContext context) {
            try {

                var DriverName = context.CurrentProc.Param("CameraName");
                var errorProcess = context.CurrentProc.Param("FailProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);

                var driver = Driver(DriverName) as HikvisionDriver;
                var res = driver.EndRecord();
                if (!res.Success) {

                    ErrHandle.SendWarnMsg($"{res.Message}", context.BasicConfig.Station);

                    //跳转异常
                    return new ProcessResult(errorProcessIndex);
                }


                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("LightsControls","光源控制")]
        [Param("DriverName", DataType.String, "Light")]
        [Param("Channel", DataType.String, "1,3")]
        [Param("Enable", DataType.String, "0")]
        [Param("LightPower", DataType.String, "35")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult LightsControls(IProcedureContext context) {
            try {

                var DriverName = context.CurrentProc.Param("DriverName");
                var Channel = context.CurrentProc.Param("Channel");
                var Enable = int.Parse(context.CurrentProc.Param("Enable").Value);
                var LightPower = int.Parse(context.CurrentProc.Param("LightPower").Value);
                var driver = Driver(DriverName) as MdpwDriver;

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);

                if (driver != null) {

                    var channels = Channel.Value.Split(',');
                    for (int i = 0; i < channels.Length; i++) {

                        try {

                            var temp = int.Parse(channels[i]);
                            if (temp > 0 && temp <5) {
                      

                                byte power = Convert.ToByte(LightPower);
                               
                                var ret = driver.DLightControl(new ParamValue("Cmd", channels[i]), 
                                    new ParamValue("Cmd", Enable),
                                    new ParamValue("Cmd", power));
                                if (!ret.Success) {

                                    context.CurrentProc.Result = ProcessStatus.Error;
                                    context.Message = $"光源设置{channels[i]} 失败：{ret.Message}";

                                    return new ProcessResult(errorProcessIndex);
                                }
                            }

                        } catch (Exception) { 
                        
                        }
                    }

                    return new ProcessResult(context.CurrentProcIndex + 1);
                } else {

                    context.CurrentProc.Result = ProcessStatus.Error;
                    context.Message = $"光源配置异常，检查硬件配置：{DriverName}";

                    return new ProcessResult(errorProcessIndex);
                }

            } catch (Exception ex) {
                
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;

                ErrHandle.SendWarnMsg($"光源设置异常：{ex.Message}{ex.StackTrace}", context.BasicConfig.Station);

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("LightControl", "光源控制")]
        [Param("DriverName", DataType.String, "Light")]
        [Param("Channel", DataType.String, "1-3")]
        [Param("Enable", DataType.String, "0")]
        [Param("LightPower", DataType.String, "35")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult LightControl(IProcedureContext context)
        {
            try
            {

                var DriverName = context.CurrentProc.Param("DriverName");
                var Channel = context.CurrentProc.Param("Channel");
                var Enable = int.Parse(context.CurrentProc.Param("Enable").Value);
                var LightPower = int.Parse(context.CurrentProc.Param("LightPower").Value);
                var driver = Driver(DriverName) as MdpwDriver;

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);

                if (driver != null)
                {

                    var channels = Channel.Value.Split('-');
                    for (int i = 0; i < channels.Length; i++)
                    {

                        try
                        {

                            var temp = int.Parse(channels[i]);
                            if (temp > 0 && temp < 5)
                            {
                                byte ch = 0;
                                switch (temp)
                                {
                                    case 1:
                                        ch = 0x0B;
                                        break;
                                    case 2:
                                        ch = 0x0C;
                                        break;
                                    case 3:
                                        ch = 0X0D;
                                        break;
                                    case 4:
                                        ch = 0X0E;
                                        break;
                                    case 5:
                                        ch = 0X0A;
                                        break;
                                    default:
                                        throw new Exception("参数不合法");
                                }

                                byte power = Convert.ToByte(LightPower);
                                byte stat = (Enable == 1) ? (byte)0x00 : (byte)0x01;
                                string cmd = $"{0xA9},{ch},{stat},{power},00";

                                var ret = driver.SetCommad(new ParamValue("Cmd", cmd));
                                if (!ret.Success)
                                {

                                    context.CurrentProc.Result = ProcessStatus.Error;
                                    context.Message = $"光源设置{cmd} 失败：{ret.Message}";

                                    return new ProcessResult(errorProcessIndex);
                                }
                            }

                        }
                        catch (Exception)
                        {

                        }
                        
                    }
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }
                else
                {

                    context.CurrentProc.Result = ProcessStatus.Error;
                    context.Message = $"光源配置异常，检查硬件配置：{DriverName}";

                    return new ProcessResult(errorProcessIndex);
                }

                
            }
            catch (Exception ex)
            {

                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;

                ErrHandle.SendWarnMsg($"光源设置异常：{ex.Message}{ex.StackTrace}", context.BasicConfig.Station);

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);

                return new ProcessResult(errorProcessIndex);
            }
        }

    }
}
