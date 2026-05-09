using EvtApp.Controller.Drivers;
using EvtApp.Execption;
using EvtApp.modle.Common;
using hzevt.Public.Model.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Handles {


    [Bean(Type = typeof(IProcessController), Name = nameof(NoticeHandle))]
    [StationType(StationType.Common)]
    [ProcessController("NoticeHandle", "MainlogicFlowContorller")]
    public class NoticeHandle : BaseDriverManager, IProcessController {

        private Dictionary<string, StationStatModle> StationInfos = new Dictionary<string, StationStatModle>(); 

        [ProcessHandler("MonitoringStationStat")]
        [Param("Station", DataType.String, "JASS09-09")]
        [Param("TimeOut", DataType.String, "300")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult MonitoringStationStat(IProcedureContext context) {

            try {
                
                var evtdriver = new EvtDriver();
                var station = context.CurrentProc.Param("Station");
                var timeout = int.Parse(context.CurrentProc.Param("TimeOut"));

                //注册监控对象
                if (!StationInfos.ContainsKey(station.Value)) {
                    StationInfos.Add(station.Value,new StationStatModle());
                }
                
                //获取监控数据
                var ret = evtdriver.GetEquipmentInstance(station);
                if (ret.Success) {
                    var equipMentInstantInfo = JsonConvert.DeserializeObject<EquipMentInstantInfo>(ret.Message);

                    if ((DateTime.Now - equipMentInstantInfo.UpdateTime).TotalMinutes < 3 ) {

                        if (equipMentInstantInfo.produceInfo != null &&
                            !string.IsNullOrEmpty(equipMentInstantInfo.produceInfo.ProductSN)) {

                            if (equipMentInstantInfo.produceInfo.ProductSN.Length > 18) {
                                
                                StationInfos[station.Value].ProductSn = equipMentInstantInfo.produceInfo.ProductSN;
                                
                                if (StationInfos[station.Value].WorkTime > timeout && !StationInfos[station.Value].IsSend) {
                                    var msg = $"产品：{StationInfos[station.Value].ProductSn}\n\n\r " +
                                        $"在此处停留:{StationInfos[station.Value].WorkTime} 秒;" +
                                        $"已经超过设定时间：{timeout} 秒\n\n\r请互相通知相关人员尽快处理。";
                                    
                                    ErrHandle.SendWarnMsg(msg, station.Value);
                                    StationInfos[station.Value].IsSend = true;
                                    //MessageBox.Show(msg);
                                } 
                            }
                        }                       
                    }                  
                }

                Thread.Sleep(100);

                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);

                return new ProcessResult(errorProcessIndex);
            }
        }


    }
}
