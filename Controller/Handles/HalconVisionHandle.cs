using EvtApp.Controller.Drivers;
using EvtApp.Execption;
using EvtApp.modle.AOI;
using EvtApp.modle.HpSocketModel;
using EvtApp.modle.Vision;
using EvtApp.Tools;
using EvtApp.Ui.Common;
using hzevt.Public.Model.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Handles {

    [Bean(Type = typeof(IProcessController), Name = nameof(HalconVisionHandle))]
    [StationType(StationType.AOI)]
    [ProcessController("HalconVisionHandle", "Halcon视觉")]
    public class HalconVisionHandle : BaseDriverManager, IProcessController {

        [ProcessHandler("HandleClientMsg")]
        [Param("DriverName", DataType.String, "HalconServer")]
        public IProcessResult HandleClientMsg(IProcedureContext context) {

            try {

                var DriverName = context.CurrentProc.Param("DriverName");
                var driver = Driver(DriverName) as HalconDriver;
                var evtdriver = new EvtDriver();

                var ret = driver.GetMsg();
                if (ret.Success) {

                    var msglists = JsonConvert.DeserializeObject<Dictionary<string, string>>(ret.Message);
                    if (msglists != null) {

                        Task.Factory.StartNew(() => {

                            try {

                                foreach (KeyValuePair<string, string> kvp in msglists) {

                                    var msg = JsonConvert.DeserializeObject<HpHeader>(kvp.Key);
                                    if (msg.MessageType == HpMessageType.SendSense) {

                                        int actualLength = Array.FindLastIndex(msg.Data, b => b != 0) + 1;
                                        byte[] trimmedData = new byte[actualLength];
                                        Array.Copy(msg.Data, trimmedData, actualLength);
                                        var tempstr = Encoding.UTF8.GetString(trimmedData).Trim();
                                        var req = JsonConvert.DeserializeObject<SenseModle>(tempstr);

                                        HalconFunction halcon = null;
                                        //Step1:查询对应halcon方法
                                        var res = evtdriver.GetHalconFunc(
                                            new ParamValue("Station", req.Station),
                                            new ParamValue("Code", req.SN.Substring(9, 18)),
                                            new ParamValue("Step", req.Step)
                                            );
                                        if (res.Success && !string.IsNullOrEmpty(res.Message)) {
                                            halcon = JsonConvert.DeserializeObject<HalconFunction>(res.Message);
                                        } else {

                                            //Step3: 响应客户端请求
                                            msg.MessageType = HpMessageType.ReplySense;
                                            msg.Extrastring = "NG;Not Found Halcon Func!";
                                            driver.SendMsg(
                                                new ParamValue("Client", kvp.Value),
                                                new ParamValue("Msg", JsonConvert.SerializeObject(msg)));
                                        }

                                        context.Log.LogInfo($"halcon:{res.Message}");

                                        //Step2：调用halcon处理
                                        if (halcon != null) {

                                            // 获取程序集
                                            Assembly assembly = Assembly.LoadFrom(AppDomain.CurrentDomain.BaseDirectory + "\\HalconServer.dll");
                                            // 获取命名空间下的类型
                                            Type type = assembly.GetType(halcon.NAMESPACENAME + "." + halcon.CLASSNAME);
                                            object instance = Activator.CreateInstance(type);

                                            var output = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                                                "客户端文件", req.Station, req.SN, "Result");
                                            if (Directory.Exists(output) == false) {
                                                Directory.CreateDirectory(output);
                                            }

                                            // 调用方法
                                            MethodInfo method = type.GetMethod(halcon.FUNCTIONAME);
                                            object[] paths = new object[2] {

                                                Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                                                "客户端文件", req.Station,req.SN),
                                                //Path.Combine(output,"1A.jpg"),
                                                output,
                                            };

                                            //返回处理图片
                                            var list = (List<PointMsg>)method.Invoke(instance, paths);
                                            if (list.Count > 0) {

                                                var filelists = new Dictionary<string,string>();
                                                foreach (string filePath in Directory.GetFiles(output)) {
                                                    filelists.Add(filePath, Path.GetFileName(filePath));
                                                }

                                                foreach (var dir in filelists) {

                                                    var fileret = driver.FileStreamTrans(
                                                                new ParamValue("Client", kvp.Value),
                                                                new ParamValue("FilePath", dir.Key),
                                                                new ParamValue("Name", dir.Value)
                                                                );
                                                    if (!fileret.Success) {

                                                        ErrHandle.SendWarnMsg($"回传图片:{ dir.Key}失败！", context.StationInfo.Station);
                                                    }
                                                }

                                            }

                                            //返回结果
                                            if (list.Count == 0) {

                                                msg.Data = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(list));
                                                msg.MessageType = HpMessageType.ReplySense;
                                                msg.Extrastring = "NG;Halcon No Result Return";
                                            } else {

                                                msg.Data = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(list));
                                                msg.MessageType = HpMessageType.ReplySense;
                                                msg.Extrastring = "OK";
                                            }


                                            var re = driver.SendMsg(
                                                new ParamValue("Client", kvp.Value),
                                                new ParamValue("Msg", JsonConvert.SerializeObject(msg)));
                                            if (!re.Success) {

                                                ErrHandle.SendWarnMsg(re.Message, context.StationInfo.Station);
                                            }
                                        }
                                    }

                                    driver.RemoveMsg(new ParamValue("Msg", kvp.Key));
                                }
                            } catch (Exception err) {

                                ErrHandle.ReportWarn(err);
                            }
                        });
                    }
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
        }

        [ProcessHandler("halconVisionCheck")]
        [Param("Step", DataType.String, "1")]
        public IProcessResult halconVisionCheck(IProcedureContext context) {

            try {
                
                var evtdriver = new EvtDriver();
                var mes = new MesDriver();
                HalconFunction halcon = null;
                string product = String.IsNullOrEmpty(context.StationInfo.ProductSn) ? ("未知产品") : (context.StationInfo.ProductSn);

                var res = evtdriver.GetHalconFunc(
                     new ParamValue("Station", context.BasicConfig.Station),
                     new ParamValue("Code", context.StationInfo.ProductCode),
                     context.CurrentProc.Param("Step"));
                if (res.Success && !string.IsNullOrEmpty(res.Message)) {
                    
                    halcon = JsonConvert.DeserializeObject<HalconFunction>(res.Message);
                    Assembly assembly = Assembly.LoadFrom(AppDomain.CurrentDomain.BaseDirectory + "\\HalconServer.dll");
                    Type type = assembly.GetType(halcon.NAMESPACENAME + "." + halcon.CLASSNAME);
                    object instance = Activator.CreateInstance(type);

                    string date = DateTime.Now.ToString("yyyyMMdd");
                    string FloderPath = Path.Combine(@"E:\Image", date, product);
                    if (Directory.Exists(FloderPath) == false) {
                        Directory.CreateDirectory(FloderPath);
                    }

                    string FilePath = Path.Combine(FloderPath, $"{context.CurrentProc.Param("Step")}.jpg");
                    string CheckFilePath = Path.Combine(FloderPath, $"{context.CurrentProc.Param("Step")}A.jpg");

                    MethodInfo method = type.GetMethod(halcon.FUNCTIONAME);
                    object[] paths = new object[2] {
                        FilePath,
                        CheckFilePath
                    };

                    var list = (List<PointMsg>)method.Invoke(instance, paths);
                    //context.Log.LogInfo($"****Halcon方法调用****\n\r" +
                    //    $"方法名：{halcon.FUNCTIONAME}\n\r " +
                    //    $"参数：{JsonConvert.SerializeObject(paths)}\n\r" +
                    //    $"返回值：{JsonConvert.SerializeObject(list)}\n\r" +
                    //    $"****Halcon方法调用****");
                    if (list.Count > 0) {

                        VisionCheckShowModel visionCheckShow = new VisionCheckShowModel(context.StationInfo.ProductSn, CheckFilePath);
                        VisionCheckShowModel.VisionInfos.Add(visionCheckShow);

                        //展示图片
                        if (MainCore.MainPicture != null) {

                            MainCore.MainPicture.Image?.Dispose();
                            MainCore.MainPicture.Image = null;
                            MainCore.MainPicture.Image = Image.FromFile(CheckFilePath);  // 替换为你的图片路径
                            MainCore.MainPicture.SizeMode = PictureBoxSizeMode.Zoom;  // 设置图片显示模式为缩放以填充PictureBox
                        }

                        //NG报警
                        for (int i = 0; i < list.Count; i++) {
                            
                            if (!list[i].Result) {

                                if (!context.StationInfo.SpotCheck) {


                                    if (context.StationInfo.MesCheckIn) {

                                        var from = new AlarmFrom(AlarmType.Visual_Inspection_NG, context.StationInfo.Station);
                                        from.ShowDialog();

                                        MessageBoxButtons messButton = MessageBoxButtons.OKCancel;
                                        DialogResult result = MessageBox.Show($"请确认是否打不良：\n\r" +
                                            $"确认 ---> 打不良\n\r" +
                                            $"取消 ---> 系统误判进行下一步", "提示", messButton);
                                        if (result == DialogResult.OK) {

                                             mes.Sn_Pass_Staion(
                                                new ParamValue("ModelNo", context.StationInfo.Mo),
                                                new ParamValue("SerialNo", context.StationInfo.ProductSn),
                                                new ParamValue("Station", context.StationInfo.Station),
                                                new ParamValue("ResultStr", "NG"),
                                                new ParamValue("Ng_Code", "A01"),
                                                new ParamValue("Ng_Info", "视觉检测NG，人工判定NG"),
                                                new ParamValue("PersonName", context.StationInfo.UnlockUser)
                                            );
                                            context.Result = ProcessStatus.Pass;

                                            return new ProcessResult(0);
                                        }
                                    }
                                }
                                else {
                                    MessageBox.Show("点检模式！确认NG点位后继续");
                                }

                            }

                            //场外码专用
                            if (!string.IsNullOrEmpty(list[i].RetMsg) && (list[i].RetMsg.Length > 30)) {
                                context.StationInfo.OutSideProductSn = list[i].RetMsg;
                            }

                            //二维码格式
                            if (!string.IsNullOrEmpty(list[i].CodeMessage))
                            {
                                //测试
                                TestAOIDataModle modle = new TestAOIDataModle(
                                    "默认标签",
                                    context.StationInfo.ProductSn,
                                    list[i].CodeMessage.Split(';')
                                    );
                                var labledata = new ParamValue("data", JsonConvert.SerializeObject(modle));
                                var result = mes.Test_Upload_Lable(labledata);

                                context.Log.LogInfo($"上传数据{JsonConvert.SerializeObject(modle)}\n\r" +
                                    $"返回结果{JsonConvert.SerializeObject(result.Message)}");

                                if (!result.Success)
                                {

                                    MessageBox.Show($"上传标签数据异常，{result.Message}");

                                    return new ProcessResult(context.CurrentProcIndex);
                                }
                            }
                        }
                    }
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex) {

                context.Log.LogError($"调用方法报错：{ex}");
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
        }

        [ProcessHandler("halconVisionCheckByName")]
        [Param("Step", DataType.String, "1")]
        [Param("NameSpace", DataType.String, "xxxxx")]
        [Param("FuncClass", DataType.String, "xxxxx")]
        [Param("FuncName", DataType.String, "xxxxx")]
        public IProcessResult halconVisionCheckByName(IProcedureContext context) {

            try {

                var product = String.IsNullOrEmpty(context.StationInfo.ProductSn) ? ("未知产品") : (context.StationInfo.ProductSn);
                var mes = new MesDriver();

                Assembly assembly = Assembly.LoadFrom(AppDomain.CurrentDomain.BaseDirectory + "\\HalconServer.dll");
                Type type = assembly.GetType($"{context.CurrentProc.Param("NameSpace")}.{context.CurrentProc.Param("FuncClass")}");
                object instance = Activator.CreateInstance(type);

                string date = DateTime.Now.ToString("yyyyMMdd");
                string FloderPath = Path.Combine(@"E:\Image", date, product);
                if (Directory.Exists(FloderPath) == false) {
                    Directory.CreateDirectory(FloderPath);
                }

                string FilePath = Path.Combine(FloderPath, $"{context.CurrentProc.Param("Step")}.jpg");
                string CheckFilePath = Path.Combine(FloderPath, $"{context.CurrentProc.Param("Step")}A.jpg");

                MethodInfo method = type.GetMethod($"{context.CurrentProc.Param("FuncName")}");
                object[] paths = new object[2] {
                        FilePath,
                        CheckFilePath    
                };

                var list = (List<PointMsg>)method.Invoke(instance, paths);
                context.Log.LogInfo($"****Halcon方法调用****\n\r" +
                    $"方法名：{context.CurrentProc.Param("FuncName")}\n\r " +
                    $"参数：{JsonConvert.SerializeObject(paths)}\n\r" +
                    $"返回值：{JsonConvert.SerializeObject(list)}\n\r" +
                    $"****Halcon方法调用****");
                if (list.Count > 0) {

                    VisionCheckShowModel visionCheckShow = new VisionCheckShowModel(context.StationInfo.ProductSn, CheckFilePath);
                    VisionCheckShowModel.VisionInfos.Add(visionCheckShow);

                    //展示图片
                    if (MainCore.MainPicture != null) {

                        MainCore.MainPicture.Image?.Dispose();
                        MainCore.MainPicture.Image = null;
                        MainCore.MainPicture.Image = Image.FromFile(CheckFilePath);  // 替换为你的图片路径
                        MainCore.MainPicture.SizeMode = PictureBoxSizeMode.Zoom;  // 设置图片显示模式为缩放以填充PictureBox
                    }

                    //NG报警
                    for (int i = 0; i < list.Count; i++) {

                        if (!list[i].Result) {

                            if (int.Parse(context.RFID.CheckType) != 1) {

                                //发送远程报警
                                var from = new AlarmFrom(AlarmType.Visual_Inspection_NG, context.StationInfo.Station);
                                from.ShowDialog();

                                if (context.StationInfo.MesCheckIn) {

                                    MessageBoxButtons messButton = MessageBoxButtons.OKCancel;
                                    DialogResult result = MessageBox.Show($"请确认是否打不良：\n\r" +
                                        $"确认 ---> 打不良\n\r" +
                                        $"取消 ---> 系统误判进行下一步", "提示", messButton);
                                    if (result == DialogResult.OK) {

                                        mes.Sn_Pass_Staion(
                                            new ParamValue("ModelNo", context.StationInfo.Mo),
                                            new ParamValue("SerialNo", context.StationInfo.ProductSn),
                                            new ParamValue("Station", context.StationInfo.Station),
                                            new ParamValue("ResultStr", "NG"),
                                            new ParamValue("Ng_Code", "A01"),
                                            new ParamValue("Ng_Info", "视觉检测NG，人工判定NG"),
                                            new ParamValue("PersonName", context.StationInfo.UnlockUser)
                                        );
                                        context.Result = ProcessStatus.Pass;

                                        return new ProcessResult(0);
                                    }
                                }

                            } 
                            else {
                                MessageBox.Show("点检模式！确认NG点位后继续");
                            }

                        }

                        //场外码专用
                        //context.Log.LogInfo($"Halcon检测结果：{JsonConvert.SerializeObject(list[i])}");
                        if (!string.IsNullOrEmpty(list[i].RetMsg) && (list[i].RetMsg.Length > 10)) {

                            
                            var ret = mes.EVT_GET_REALSE_SN(new ParamValue("SerialNo", context.StationInfo.ProductSn));
                            if (!ret.Success) {

                                MessageBox.Show($"MES校验失败：{ret.Message}");
                            }

                            context.Log.LogInfo($"场内码：{context.StationInfo.ProductSn}；场外码：{list[i].RetMsg};mes：{ret.Message}");

                            if (list[i].RetMsg != ret.Message.Substring(3, ret.Message.Length - 3)) {

                                var from = new AlarmFrom(AlarmType.Visual_Inspection_NG, context.StationInfo.Station, $"场内码：{context.StationInfo.ProductSn}；场外码：{list[i].RetMsg};mes：{ret.Message}");
                                from.ShowDialog();

                                if (context.StationInfo.MesCheckIn) {

                                    MessageBoxButtons messButton = MessageBoxButtons.OKCancel;
                                    DialogResult result = MessageBox.Show($"请确认是否打不良：\n\r" +
                                        $"确认 ---> 打不良" +
                                        $"取消 ---> 系统误判进行下一步", "提示", messButton);
                                    if (result == DialogResult.OK) {

                                        mes.Sn_Pass_Staion(
                                            new ParamValue("ModelNo", context.StationInfo.Mo),
                                            new ParamValue("SerialNo", context.StationInfo.ProductSn),
                                            new ParamValue("Station", context.StationInfo.Station),
                                            new ParamValue("ResultStr", "NG"),
                                            new ParamValue("Ng_Code", "A01"),
                                            new ParamValue("Ng_Info", "视觉检测NG，人工判定NG"),
                                            new ParamValue("PersonName", context.StationInfo.UnlockUser)
                                        );
                                        context.Result = ProcessStatus.Pass;

                                        return new ProcessResult(0);
                                    }
                                }
                            }
                        }

                        //标签信息描述
                        if (!string.IsNullOrEmpty(list[i].CodeMessage)) {
                            
                            //测试
                            TestAOIDataModle modle = new TestAOIDataModle(
                                "默认标签",
                                context.StationInfo.ProductSn,
                                list[i].CodeMessage.Split(';')
                                );
                            var labledata = new ParamValue("data", JsonConvert.SerializeObject(modle));
                            var result = mes.Test_Upload_Lable(labledata);
                            
                            context.Log.LogInfo($"上传数据{JsonConvert.SerializeObject(modle)}\n\r" +
                                $"返回结果{JsonConvert.SerializeObject(result.Message)}");

                            if (!result.Success) {

                                MessageBox.Show($"上传标签数据异常，{result.Message}");

                                return new ProcessResult(context.CurrentProcIndex);
                            }
                        }
                    }
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception ex) {

                context.Log.LogError($"调用方法报错：{ex}");
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
        }

    }
}
