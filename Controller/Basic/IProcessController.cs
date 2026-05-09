using EvtApp.Common.Config;
using EvtApp.Controller.Drivers;
using EvtApp.Controller.Register;
using EvtApp.Execption;
using EvtApp.modle;
using EvtApp.modle.Common;
using EvtApp.modle.TaskProcess;
using EvtApp.Tools;
using EvtApp.UI;
using EvtApp.UI.Process;
using EvtApp.UiModle;
using Lib.Base;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller
{
    public interface IProcedureManager
    {

        /// <summary>
        /// get process handler by name
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        IProcessHandler this[string name] { get; }

        /// <summary>
        /// the identifications of supported process handlers 
        /// </summary>
        IList<ProcessHandler> ProcessHandlers { get; }

    }
    public class BaseProcessManager : IProcedureManager {

        public IList<ProcessHandler> ProcessHandlers { private set; get; }

        public IProcessHandler this[string handlerName] => ProcessHandlers.FirstOrDefault(h => h.HandlerName == handlerName);

        public BaseProcessManager() {
            this.ProcessHandlers = new List<ProcessHandler>();
        }

        public void Initilize() {

            if (ProcessHandlers != null) {
                for (int i = 0; i < RegisterMethods.ProcessHandlers.Count; i++) {

                    var handle = RegisterMethods.CreateProcessHandler(
                        RegisterMethods.ProcessHandlers[i].ControllerName,
                        RegisterMethods.ProcessHandlers[i].Controller,
                        RegisterMethods.ProcessHandlers[i].Handler,
                        RegisterMethods.ProcessHandlers[i].HandlerName,
                        RegisterMethods.ProcessHandlers[i].StationType
                        );
                    ProcessHandlers.Add(handle);
                }
            }
        }

    }


    public interface IProcessModel : IObserverModel
    {
        string Handler { get; }
        string Description { get; }
        bool Skip { get; }
        string Driver { get; }
        ObserverModelList<ParamModel> Params { get; }
        ProcessStatus Result { get; set; }
        string Message { get; set; }
        ParamValue Param(string key);

        void SetParam(string key,string value);
    }


    public class ProcessModel : ObserverModel, IObserverModel, IProcessModel
    {
        #region params
        ProcessStatus _result;
        #endregion

        #region serializable properties

       [Required]
        public string Identify { get; set; }

        [Required]
        public string Handler { get; set; }

        [Required]
        [DefaultValue("default process")]
        public string Description { get; set; }

        public string Driver { get; set; }

        [DefaultValue(false)]
        public bool Skip { get; set; }

        public ObserverModelList<ParamModel> Params { set; get; }

        #endregion


        #region non serializable properties

        [JsonIgnore]
        public ProcessStatus Result { 
            set {
                _result = value;
            }
            get => _result;
        }

        [JsonIgnore]
        public string Message { get; set; }

        #endregion

        public ProcessModel()
        {
            this.Params = new ObserverModelList<ParamModel>();
        }

        public ParamValue Param(string name)
        {
            return Params.First(p => p.Identify.Equals(name));
        }

        public void SetParam(string name, string value) {
            
            var pa = Params.First(p => p.Identify.Equals(name));
            if (pa != null) {

                pa.Value = value;
            }
        }

        public override string ToString()
        {
            return Identify;
        }
        public override int GetHashCode() { return 0; }
        public override bool Equals(object obj)
        {
            return obj is ProcessModel model && Identify == model.Identify;
        }
    }
    public interface IProcedureModel : IObserverModel
    {

        string Description { set; get; }

        bool IsBackgroud { set; get; }

        ObserverModelList<ProcessModel> Processes { get; set; }

        ProcessModel Process(string identify);

    }

    public class ProcedureModel : ObserverModel, IObserverModel, IProcedureModel
    {

        #region serializable properties
        [Required]
        public string Identify { get; set; }
        [Required]
        public string Description { set; get; }
        public bool IsBackgroud { set; get; }
        public ObserverModelList<ProcessModel> Processes { get; set; }
        #endregion

        public ProcedureModel()
        {
            this.Processes = new ObserverModelList<ProcessModel>();
        }

        public override string ToString()
        {
            return Identify;
        }

        public ProcessModel Process(string identify)
        {
            return Processes.FirstOrDefault(m => m.Identify == identify);
        }

        public override bool Equals(object obj)
        {
            return obj is ProcedureModel model && Identify == model.Identify;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
    }

    public interface IProcedureContext
    {
        event Action<IProcedureContext> OnTaskStart;
        event Action<IProcedureContext> OnTaskStopped;
        event Action<IProcedureContext> OnProcessStart;
        event Action<IProcedureContext> OnProcessCompleted;
        bool IsCancled { get; }
        int CycleCounter { get; }
        Exception Exception { set; get; }
        string ErrCode { set; get; }
        string Message { set; get; }
        string NgMessage { set; get; }
        string KeyMateriaSn { set; get; }
        IProcedureModel Procedure { get; set; }
        int CurrentProcIndex { get; }
        int RecordProcIndex { set; get; }
        string Name { set; get; }

        ProcessModle IProcedureTask { get; }
        BasicModle BasicConfig { get; }
        IProcessModel CurrentProc { get; }
        ProcessStatus Result { get; set; }
        int GetProcessIndexByName(string name);
        StationInfoModle StationInfo { get; }
        Task Task { get; }
        LogMgr Log { get; }
        RfidModle RFID { get; }
        EvtDriver Evt { get; }
        RobotOffsetModle RobotOffset { get; }
        void StartTask();
        void StopTask();
    }

    public class ProcedureContext : IProcedureContext {

        protected int LastProcIndex = -1;
        protected int NextProcIndex = 0;
        private CancellationTokenSource CancelToken { set; get; }
        private string _message = "";
        private string _keymateriasn;     
        private RfidModle rfid = new RfidModle();
        private RobotOffsetModle _robotoffset = new RobotOffsetModle();
        private ProcessModle _proceduretask;
        private BasicModle config = new BasicModle();
        private ProductInfoModel Ui = new ProductInfoModel();
        public event Action<IProcedureContext> OnTaskStart;
        public event Action<IProcedureContext> OnTaskStopped;
        public event Action<IProcedureContext> OnProcessStart;
        public event Action<IProcedureContext> OnProcessCompleted;
        private static StationInfoModle _stationinfo = new StationInfoModle();
        private static LogMgr _log = new LogMgr(LogType.ProcessHandle);
        private EvtDriver _evt = new EvtDriver();
        private UtilsTools Tools = new UtilsTools();
        public string NgMessage { set; get; }

        public RobotOffsetModle RobotOffset { get => _robotoffset; }
        public LogMgr Log {
            get {
                return _log;
            }
        }
        public StationInfoModle StationInfo {
            get => _stationinfo;
        }
        public EvtDriver Evt {
            get => _evt;
        }
        public bool RunStat = false;
        public int CycleCounter { get; private set; }
        public bool IsCancled { set; get; }
        public IProcedureModel Procedure { get; set; }
        public string Name { get; set; }
        public BasicModle BasicConfig {
            get {
                return config;
            }
        }
        public ProcessModle IProcedureTask {
            get {
                return _proceduretask;
            }
        }
        public ProcessStatus Result { get; set; }
        public IProcessModel CurrentProc { get; private set; }
        public Task Task { private set; get; }
        public Exception Exception { get; set; }
        public string ErrCode { get; set; }
        public RfidModle RFID { get => rfid; }
        public string Message {
            get => _message;
            set {
                _message = value;
            }
        }
        public string KeyMateriaSn {
            set {
                _keymateriasn = value;
            }
            get => _keymateriasn;
        }
        public int RecordProcIndex { set; get; }
        public int CurrentProcIndex { private set; get; }
        public int CurrentBaseProcIndex { private set; get; }
        public IProcedureManager ProcedureManager { private set; get; }

        public ProcedureContext(){
            var Manager = new BaseProcessManager();
            Manager.Initilize();
            ProcedureManager = Manager;
        }

        public void StartTask(){

            if (Procedure.Processes?.Count == 0){
                MessageBox.Show($"procedure {Procedure.Identify} process not configured");
                return;
            }

            //注册业务流程
            var lists = new List<string>();
            for (int j = 0; j <  Procedure.Processes.Count;j++) {
                lists.Add(Procedure.Processes[j].Description);
            }

            _proceduretask = new ProcessModle(Procedure.Processes.Identify, lists);

            this.Task = new Task(() => {

                var database = Tools.GetDatabaseDriver();
                OnTaskStart?.Invoke(this);
                NextProcIndex = 0;
                LastProcIndex = -1;

                while (!IsCancled){

                    try {

                        this.CurrentProcIndex = NextProcIndex;
                        this.CurrentProc = this.Procedure.Processes[this.CurrentProcIndex];
                        IProcedureTask.CurrentStep = this.CurrentProcIndex;

                        Thread.Sleep(20);

                        if (_stationinfo.TaskStop) {
 
                            continue;
                        }

                        if (LastProcIndex != this.CurrentProcIndex) {
                            
                            LastProcIndex = CurrentProcIndex;
                            Message = $"{CurrentProc.Description}";
                        }

                        if (StationInfo.DoorUnlock) {

                            var from = new CountdownFrom(5,"门锁未闭合,停止作业","门锁异常");
                            from.ShowDialog();
                            continue;
                        }

                        this.OnProcessStart?.Invoke(this);

                        //Steps 在这里执行                    
                        IProcessResult result;
                        var processHandler = ProcedureManager[CurrentProc.Handler];
                        result = processHandler.Execute(this);

                        if (result.Index != CurrentProcIndex) {

                            #region 记录已经完成步骤
                            //后面再导入 不是所有流程都要记录 数据量太大了
                            //if (!string.IsNullOrEmpty(this.StationInfo.ProductSn)) {
                                
                            //    database.RecordTaskInfo(
                            //        new ParamValue("ProductSN", this.StationInfo.ProductSn),
                            //        new ParamValue("TaskId", CurrentProcIndex.ToString()),
                            //        new ParamValue("TaskName", CurrentProc.Description),
                            //        new ParamValue("TaskParams", CurrentProc.Params.ToString()),
                            //        new ParamValue("TaskFin", "1"),
                            //        new ParamValue("TaskAgain", result.RestartAgain.ToString()),
                            //        new ParamValue("TaskParamsRefresh", result.TaskParamsRefresh.ToString())
                            //        );
                            //}
                            #endregion

                            NextProcIndex = result.Index;
                        }

                        if (result.Index < 0) {

                            NextProcIndex = 0;
                        } else {

                            NextProcIndex = result.Index;
                        }

                    } 
                    catch (Exception except) {

                        MessageBox.Show($"流程异常，请联系工程师,不要点击或者继续作业：{except}");
                        Log.LogInfo($"CurrentProc.Handler:{except.StackTrace};{except.Message}");
                        CurrentProc.Result = ProcessStatus.Error;
                        Exception = except;
                        Message = except.Message;
                        NextProcIndex += 1;

                    } finally {
                        this.OnProcessCompleted?.Invoke(this);
                    }

                    if (NextProcIndex >= Procedure.Processes.Count) {

                        this.CycleCounter++;
                        NextProcIndex = 0;
                    }
                }

                this.StopTask();
                this.CancelToken = null;
                this.OnTaskStopped?.Invoke(this);
            });

            Task.Start();
        }
        public async void StopTask(){

            await Task.Run(() => {
                IsCancled = false;
            });
        }
        public int GetProcessIndexByName(string name){
            try {

                return Procedure.Processes.Index(p => p.Identify == name);
            } 
            catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return -1;
            }
        }
    }

    public interface IProcessResult {
        int Index { get; }
        int RestartAgain {get; }
        int TaskParamsRefresh { get; }
    }
    public class ProcessResult : IProcessResult {
        public int Index { get; private set; }
        public int RestartAgain { private set; get; }
        public int TaskParamsRefresh { private set; get; }

        public ProcessResult(int index,int restartagain = 0,int paramsrefresh = 0) {
            
            this.Index = index;
            this.RestartAgain = restartagain;
            this.TaskParamsRefresh = paramsrefresh;
        }
    }

    public interface IProcessController { }
    public interface IProcessHandler : IProcessController {
        IProcessResult Execute(IProcedureContext context);
    }
    public class ProcessHandler : IProcessHandler {
        public string ControllerName { set; get; }
        public string HandlerName { set; get; }
        public StationType StationType { set; get; }
        public string Namespace => $"{ControllerName}.{HandlerName}";
        public IProcessController Controller { set; get; }
        public MethodInfo Handler { set; get; }
        public ProcessHandler(string controllerName, IProcessController controller, 
            string handlerName, MethodInfo handler, StationType stationType) {
            
            this.ControllerName = controllerName;
            this.Controller = controller;
            this.HandlerName = handlerName;
            this.Handler = handler;
            this.StationType = stationType;
        }

        public IProcessResult Execute(IProcedureContext context){
            return (IProcessResult)Handler.Invoke(Controller, new object[] { context });
        }
    }
}
