using EvtApp.Controller.Drivers;
using EvtApp.Execption;
using EvtApp.modle.ScrewData;
using EvtApp.Tools;
using Lib.Base;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller.Handles {

    [Bean(Type = typeof(IProcessController), Name = nameof(ScrewDataHandle))]
    [StationType(StationType.ScrewData)]
    [ProcessController("ScrewDataHandle", "锁付数据处理流程")]
    public class ScrewDataHandle : BaseDriverManager, IProcessController {

        [ProcessHandler("GetAt12ScrewData", "记录At12锁付数据")]
        [Param("DriverName", DataType.String, "AT12_25")]
        [Param("Station", DataType.String, "JASS04-01A")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult GetAt12ScrewData(IProcedureContext context) {
            
            try {

                var DriverName = context.CurrentProc.Param("DriverName");
                var driver = Driver(DriverName) as DepaiAt12Driver;
                var num = context.StationInfo.ScrewNum++;

                //Step1:读取数据
                if (driver != null) {

                    driver.linenum++;

                    Task.Run(()=>{

                        var ret = driver.GetAt12ScrewData(
                            new ParamValue("Sn", context.StationInfo.ProductSn),
                            new ParamValue("Num", num));
                        if (ret.Success) {

                            At12ScrewDataModle ScrewDatas = JsonConvert.DeserializeObject<At12ScrewDataModle>(ret.Message);

                            ScrewDatas.Mo = context.StationInfo.Mo;
                            ScrewDatas.Station = context.CurrentProc.Param("Station");
                            ScrewDatas.High = context.StationInfo.ScrewHigh.ToString();

                            //Step2:存入数据库
                            var tools = new UtilsTools();
                            var database = tools.GetDatabaseDriver();
                            var res = database.InsertAt12ScrewData(
                                new ParamValue("At12ScrewData", 
                                JsonConvert.SerializeObject(ScrewDatas)));
                            if (res.Success) {

                                driver.linenum++;

                                Task.Factory.StartNew(new Action(() => {

                                    driver.GetAt12Curve(
                                        new ParamValue("Station", ScrewDatas.Station),
                                        new ParamValue("Sn", ScrewDatas.SN),
                                        new ParamValue("Num", ScrewDatas.Num),
                                        new ParamValue("Url", ScrewDatas.CurveUrl));
                                }));
                            }
                        }
                    });
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("UploadAt12ScrewData", "上传At12锁付数据和曲线文件")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult UploadAt12ScrewData(IProcedureContext context) {
            try {

                List<At12ScrewDataModle> lists = null;

                //Step1:从数据库读取数据
                var tools = new UtilsTools();
                var database = tools.GetDatabaseDriver();
                var res = database.GetAt12ScrewDatas();
                if (res.Success) {
                    lists = JsonConvert.DeserializeObject<List<At12ScrewDataModle>>(res.Message);
                }

                //Step2：上传数据并删除数据库
                if ( lists != null && lists.Count > 0) {


                    foreach (var data in lists) {

                        var mes = new MesDriver();
                        var evtdriver = new EvtDriver();
                        var mesreslut = mes.UploadScrewData(

                                        new ParamValue("SN", data.SN != null ? data.SN : "Dianjian"),
                                        new ParamValue("MO", data.Mo.Length > 0 ? data.Mo : "Unknow"),
                                        new ParamValue("Station", data.Station != null ? data.Station : context.StationInfo.Station),
                                        new ParamValue("PointNum", data.Num != null ? data.Num : "1"),
                                        new ParamValue("ToolSn", data.High != null ? data.High : "0"),
                                        new ParamValue("TorqueMax", data.TorqueMax != null ? data.TorqueMax : "Unknow"),
                                        new ParamValue("TorqueMin", data.TorqueMin != null ? data.TorqueMin : "Unknow"),
                                        new ParamValue("Torque", data.Torque != null ? data.Torque : "Unknow"),
                                        new ParamValue("AngleMax", data.AngleMax != null ? data.AngleMax : "Unknow"),
                                        new ParamValue("AngleMin", data.AngleMin != null ? data.AngleMin : "Unknow"),
                                        new ParamValue("Angle", data.Angle != null ? data.Angle : "Unknow"),
                                        new ParamValue("RunDownAngle", "0"),
                                        new ParamValue("Result", data.Result != null ? data.Result : "NG"),
                                        new ParamValue("MesNumber", "202102006"),
                                        new ParamValue("NuzzleSn", data.High != null ? data.High : "0"),
                                        new ParamValue("ProName", " "),
                                        new ParamValue("DateTime", data.Time == null ? (DateTime.Parse(data.Time)).ToString("yyyyMMddHHmmss") : DateTime.Now.ToString("yyyyMMddHHmmss")),
                                        new ParamValue("Pest", data.PestStr != null ? data.PestStr : "Unknow")
                                        ); ;

                        var evtresult = evtdriver.UploadIngersollRandScrewData(
                            new ParamValue("ScrewData", JsonConvert.SerializeObject(data))
                            );

                        if (mesreslut.Success)
                        {

                            var ress = database.DelAt12ScrewData(new ParamValue("ScrewData", JsonConvert.SerializeObject(data)));
                            context.Log.LogInfo($"删除记录({ress.Success})：上传成功MES锁附数据：{JsonConvert.SerializeObject(data)}");
                        }
                    }
                }

                //Step3: 清除本地多余的曲线


                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("UploadIngersollRandDataToServer", "上传锁附数据到服务器")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult UploadIngersollRandDataToServer(IProcedureContext context) {
            try {

                var tools = new UtilsTools();
                var database = tools.GetDatabaseDriver();
                var mes = new MesDriver();

                var ret = database.GetIngersollRandScrewDatas();
                if (ret.Success)
                {

                    var lists = JsonConvert.DeserializeObject<List<OpReturnData>>(ret.Message);
                    foreach (var data in lists)
                    {

                        try
                        {
                            var evtdriver = new EvtDriver();

                            context.Log.LogInfo($"上传锁附数据：{JsonConvert.SerializeObject(data)}");

                            var mesreslut = mes.RecordUploadScrewData(

                                new ParamValue("SN", data.ProductSn != null ? data.ProductSn : "Dianjian"),
                                new ParamValue("MO", data.Mo.Length > 0 ? data.Mo : "Unknow"),
                                new ParamValue("Station", data.Station != null ? data.Station : context.StationInfo.Station),
                                new ParamValue("PointNum", data.Num != null ? data.Num : "1"),
                                new ParamValue("ToolSn", data.High != null ? data.High : "0"),
                                new ParamValue("TorqueMax", data.TorqueMax != null ? data.TorqueMax : "Unknow"),
                                new ParamValue("TorqueMin", data.TorqueMin != null ? data.TorqueMin : "Unknow"),
                                new ParamValue("Torque", data.Torque != null ? data.Torque : "Unknow"),
                                new ParamValue("AngleMax", data.AngleMax != null ? data.AngleMax : "Unknow"),
                                new ParamValue("AngleMin", data.AngleMin != null ? data.AngleMin : "Unknow"),
                                new ParamValue("Angle", data.Angle != null ? data.Angle : "Unknow"),
                                new ParamValue("RunDownAngle", "0"),
                                new ParamValue("Result", data.Result != null ? data.Result : "NG"),
                                new ParamValue("MesNumber", "202102006"),
                                new ParamValue("NuzzleSn", data.High != null ? data.High : "0"),
                                new ParamValue("ProName", " "),
                                new ParamValue("DateTime", data.Time == null ? (DateTime.Parse(data.Time)).ToString("yyyyMMddHHmmss") : DateTime.Now.ToString("yyyyMMddHHmmss")),
                                new ParamValue("Pest", data.PestStr != null ? data.PestStr : "Unknow")
                                ); ;

                            var evtresult = evtdriver.UploadIngersollRandScrewData(
                                new ParamValue("ScrewData", JsonConvert.SerializeObject(data))
                                );

                        }
                        catch (Exception ex)
                        {
                            context.Log.LogError($"上传锁附数据失败：{ex}");
                        }
                    }

                    var result = mes.UploadRecordUploadScrewData();
                    if (result.Success)
                    {

                        foreach (var data in lists)
                        {
                            var ress = database.DelIngersollRandScrewData(new ParamValue("ScrewData", JsonConvert.SerializeObject(data)));
                            context.Log.LogInfo($"【上传成功，删数据({ress.Success})】— 锁附数据：{JsonConvert.SerializeObject(data)}");
                            UtilsTools.Delay(1000);
                        }

                    }
                    else {
                        context.Log.LogInfo($"上传数据失败，不删除数据；{result.Message}");
                    }
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }
    }
}
