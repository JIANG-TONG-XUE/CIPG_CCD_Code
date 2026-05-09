using EvtApp.Controller.Drivers;
using EvtApp.Execption;
using EvtApp.modle.TaskProcess;
using EvtApp.Tools;
using hzevt.Public.Model.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller.Handles {

    [Bean(Type = typeof(IProcessController), Name = nameof(HumanStationHandle))]
    [StationType(StationType.HumanStation)]
    [ProcessController("HumanStationHandle", "人工站操作流程")]
    public class HumanStationHandle : BaseDriverManager, IProcessController {

        private string sn = "";
        
        /// <summary>
        /// 物料指引
        /// </summary>
        /// <param name="index"></param>
        private void MateriaGuide(MateriaLampDriver driver,int index,bool AdvanceToNext = false) {

            try {

                //Step1：设置物料指引绿色
                driver.SetMateriaLampColor(new ParamValue("Id",index),new ParamValue("Color",2));

                //Step2: 监控物料是否拾取
                do {

                    var stat = driver.GetAllMateriaLampStat();
                    foreach (var temp in driver.keyValues) {

                        if (temp.Key == index && temp.Value) {

                            driver.SetMateriaLampColor(new ParamValue("Id", index), new ParamValue("Color", 0));
                            driver.ClearMateriaLampStat(new ParamValue("Id",index));
                            return;
                        }
                    }
                    UtilsTools.Delay(10);
                }
                while (true);
                
            } 
            catch (Exception e) {
                
                ErrHandle.ReportWarn(e);
            }
        }

        [ProcessHandler("LoadProjectSteps", "加载作业步骤")]
        [Param("UseDefaultCode", DataType.String, "1", Description = "UseDefaultCode")]
        [Param("MateriaLamp", DataType.String, "MateriaLamp", Description = "MateriaLamp Driver Name")]
        [Param("ProductCode", DataType.String, "10.10.10.10", Description = "ProductCode")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult LoadProjectSteps(IProcedureContext context) {
            try {

                var evtdriver = new EvtDriver();
                var modle = new ProjectProcessModle();
                var tools = new UtilsTools();
                var usecode = int.Parse(context.CurrentProc.Param("UseDefaultCode").Value);
                var code = "";

                if (usecode > 0) {
                    code = context.StationInfo.ProductCode;
                } else {
                    code = context.CurrentProc.Param("ProductCode");
                }

                var driver = Driver(context.CurrentProc.Param("MateriaLamp").Value) as MateriaLampDriver;
                if (driver == null) {

                    ErrHandle.SendWarnMsg("物料灯硬件未配置或者流程配置硬件名称不匹配",context.BasicConfig.Station);
                    UtilsTools.Delay(30000);
                    return new ProcessResult(context.CurrentProcIndex);
                }

                var ret = evtdriver.LoadProject(
                    new ParamValue("Station",context.BasicConfig.Station),
                    new ParamValue("ProductCode", code)
                    );
                if (ret.Success) {

                    var workproduce = JsonConvert.DeserializeObject<WorkProduce>(ret.Message);
                    if (workproduce.steps.Count > 0) {

                        //初始化物料灯状态
                        for (int d = 0; d < driver.LmapCount; d++) {

                            if (!driver.SetMateriaLampNum(new ParamValue("Id", d+1), new ParamValue("Num", 0)).Success) {
                                ErrHandle.SendWarnMsg($"设置物料灯{d+1}号灯，数量：{0} 失败", context.BasicConfig.Station);
                            }

                            if (!driver.SetMateriaLampColor(new ParamValue("Id", d+1), new ParamValue("Color", 0)).Success) {
                                ErrHandle.SendWarnMsg($"设置物料灯{d+1}号灯灭，失败", context.BasicConfig.Station);
                            }

                            if (!driver.ClearMateriaLampStat(new ParamValue("Id", d + 1)).Success) {
                                ErrHandle.SendWarnMsg($"设置物料灯{d + 1}号状态，失败", context.BasicConfig.Station);
                            }

                        }

                        //设置主图
                        modle.MainPicturePath = tools.DownloadImage(workproduce.imgs[0]);
                        modle.TotalTask = workproduce.steps.Count;
                        modle.StepRefresh = true;

                        //设置物料灯数量
                        var materianum = new Dictionary<int, int>();
                        for (int i = 0; i < workproduce.steps.Count; i++) {
                            
                            var step = workproduce.steps[i];
                            if (step.TYPE == (int)WorkProduceStepType.MaterialGuide
                                || step.TYPE == (int)WorkProduceStepType.RETURNMATERIAL) {

                                if (materianum.ContainsKey(step.MATERIALLAMP)) {
                                    materianum[step.MATERIALLAMP]++;
                                } else {
                                    materianum.Add(step.MATERIALLAMP, 1);
                                }
                            }
                        }
                        foreach (var dir in materianum) {

                            if (!driver.SetMateriaLampNum(new ParamValue("Id", dir.Key), new ParamValue("Num", dir.Value)).Success) {
                                ErrHandle.SendWarnMsg($"设置物料灯{dir.Key + 1}号灯，数量：{dir.Value} 失败", context.BasicConfig.Station);
                            }
                        }

                        //加载作业步骤
                        for (int index = 0; index < workproduce.steps.Count; index++) {
                            
                            var step = workproduce.steps[index];

                            if (step.TYPE == (int)WorkProduceStepType.MaterialGuide 
                                || step.TYPE == (int)WorkProduceStepType.RETURNMATERIAL) {
                                if (!string.IsNullOrEmpty(step.IMGS)) {

                                    modle.MainPicturePath = tools.DownloadImage(step.IMGS);
                                }

                                MateriaGuide(driver,step.MATERIALLAMP);
                                materianum[step.MATERIALLAMP]--;
                                driver.SetMateriaLampNum(new ParamValue("Id",step.MATERIALLAMP),new ParamValue("Id", materianum[step.MATERIALLAMP]));
                            }

                            if (step.TYPE == (int)WorkProduceStepType.SettleGuide) {
                               
                                modle.Xposition = Convert.ToInt32(step.X);
                                modle.Yposition = Convert.ToInt32(step.Y);
                                modle.PlaceGuideRefresh = true;
                            }

                            modle.NowTask = index + 1;
                            modle.StepRefresh = true;

                            //UtilsTools.Delay(1000);
                        }
                    }
                }
                
                return new ProcessResult(context.CurrentProcIndex + 1);
            } 
            catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("MateriaMonitor", "物料灯状态监控")]
        [Param("MateriaLamp", DataType.String, "MateriaLamp", Description = "MateriaLamp Driver Name")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult MateriaMonitor(IProcedureContext context) {
            try {

                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("MonitorSn", "SN切换")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult MonitorSn(IProcedureContext context) {
            try {

                if (context.StationInfo.ProductSn != sn) {
                    
                    sn = context.StationInfo.ProductSn;
                    context.StationInfo.ProductCode = sn.Substring(18, 9);

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                return new ProcessResult(context.CurrentProcIndex);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);
                UtilsTools.Delay(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }
    }
}
