using EstunApiStruct_CLI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Drivers {
    [Bean(Type = typeof(IDeviceDriver), Name = "EstunDriver", LifeTime = LifeTime.Transient)]
    [Param("RobotAddr", DataType.String, "192.168.1.8", Description = "Estun address")]
    public class EstunDriver : DeviceDriver {

        private string Resource = "192.168.1.8";
        private EstunApiFroPublic.EstunApi_CLI api;
        private List<double> lists = new List<double>();

        public EstunDriver() {
            base.DriverType = DriverType.EvtServer;
        }

        public override void Initialize(IDriverModel model) {
            base.Initialize(model);
            this.Resource = model.Param("RobotAddr").Val<string>();
        }
        public override void Connect() {
            try {

                bool ret = false;

                if (api == null) {
                    api = new EstunApiFroPublic.EstunApi_CLI();
                }

                //连接机械臂
                ret = api.connectToServer(this.Resource,true);
                if (!ret)
                {
                    var lastError = api.E_GetErrorId();
                    var errStr = api.E_GetErrorString(lastError);
                    MessageBox.Show($"{ lastError} + {errStr}");
                    throw new Exception($"EstunRobot Connect Failed！");
                }

                //清除错误
                var errs = api.E_GetErrorId();
                var FailTimes = 0;
                if ( errs > 0) {

                    do {
                        if (FailTimes++ >= 3) {
                            throw new Exception($"Clean EstunRobot Failed！");
                        }
                        api.E_ClearError();
                        Thread.Sleep(1000);
                        errs = api.E_GetErrorId();
                    }
                    while (errs > 0);
                }

                Connected = true;
            } catch (Exception ex) {

                Log.LogError($"EstunDriver Connect Error,{ex}");
                throw ex;
            }
        }
        public override void Disconnect() {
            try {

                api?.E_ProgStop();
                api?.E_UnLoadProject();
                api?.disConnect();
            } catch (Exception ex) {
                Log.LogError($"EstunDriver Disconnect Error,{ex}");
            }
        }
        public override void Dispose() {
            try {
                api?.Dispose();
            } catch (Exception ex) {
                Log.LogError($"EstunDriver Dispose Error,{ex}");
            }
        }
        public override void EmcStop() {
            //Do Nothing
        }

        private bool Checklist(List<double> list1, List<double> list2) {
            if (list1.Count != list2.Count) {
                return false;
            }

            for (int i = 0; i < list1.Count; i++) {
                if (list1[i] != list2[i]) {
                    return false;
                }
            }

            return true;
        }

        [DriverHandler("LoadProgram")]
        [Param("Prjname", DataType.String, "Package")]
        [Param("Programname", DataType.String, "MAIN")]
        public IDriverHandlerResult LoadProgram(ParamValue Prjname, ParamValue Programname) {
            try {

                if (api!= null && this.Connected) {
                    var ret = api.E_LoadProgame(Prjname, Programname);
                    return new DriverHandlerResult(ret, $"Load Progrogame {ret}");
                }

                return new DriverHandlerResult(false, "Failed");
            } catch (Exception ex) {


                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("SetSpeed")]
        [Param("Speed", DataType.Int32, 1, Description = "The InPut of Io")]
        public IDriverHandlerResult SetSpeed(ParamValue Speed) {
            try {

                var speed = int.Parse(Speed);

                if (api != null && this.Connected) {
                    var ret = api.E_SetGlobalSpeed(speed);
                    return new DriverHandlerResult(ret, $"Set GlobalSpeed {speed}: {ret}");
                }

                return new DriverHandlerResult(false, "Failed");
            } catch (Exception ex) {


                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("ProgControl")]
        [Param("Mode", DataType.Bool, true, Description = "The InPut of Io")]
        public IDriverHandlerResult ProgControl(ParamValue Mode) {
            try {

                var mode = bool.Parse(Mode);
                var ret = false;

                if (api != null && this.Connected) {

                    if (mode) {
                        ret = api.E_ProgRun();
                    } else {
                        ret = api.E_ProgStop();
                    }

                    return new DriverHandlerResult(ret, $"Set ProgControl {Mode}: {ret}");
                }

                return new DriverHandlerResult(false, "Failed");
            } catch (Exception ex) {


                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("SetIntValue")]
        [Param("Name", DataType.String, "program", Description = "The Value of SetIntValue")]
        [Param("VarScope", DataType.Int32, 1, Description = "The Value of SetIntValue")]
        [Param("Value", DataType.Int32, 99, Description = "The Value of SetIntValue")]
        public IDriverHandlerResult SetIntValue(ParamValue Name, ParamValue VarScope, ParamValue Value) {
            try {

                var value = int.Parse(Value);
                var scope = int.Parse(VarScope);
                var ret = false;

                if (api != null && this.Connected) {

                    ret = api.E_WriteInt(Name, scope, value);

                    return new DriverHandlerResult(ret, $"Set IntValue {Name}-{VarScope}-{Value}: {ret}");
                }

                return new DriverHandlerResult(false, "Failed");
            } catch (Exception ex) {

                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("GetIO")]
        [Param("Index", DataType.Int32, 1, Description = "The Index of Io")]
        [Param("Type", DataType.Int32, 11, Description = "The Type of Io")]
        [Param("IoNum", DataType.Int32, 11, Description = "The Type of Io")]
        [Param("Value", DataType.String, "1,2,3,4", Description = "The Type of Io")]
        public IDriverHandlerResult GetIO(ParamValue Index, ParamValue Type, ParamValue IoNum, ParamValue value) {
            try {
                var index = int.Parse(Index);
                var type = int.Parse(Type);
                var num = int.Parse(IoNum);
                var clitype = E_IOType_CLI.SIM_DI;

                switch (type) {
                    case 11:
                        clitype = E_IOType_CLI.SIM_DI;
                        break;
                    case 12:
                        clitype = E_IOType_CLI.SIM_DO;
                        break;
                    case 13:
                        clitype = E_IOType_CLI.SIM_AI;
                        break;
                    case 14:
                        clitype = E_IOType_CLI.SIM_AO;
                        break;
                    default:
                        break;
                }

                if (api != null && this.Connected) {
                    var ret = api.E_GetIOValue(index, clitype, num,ref lists);
                    var msg = "";
                    for (int i = 0; i < lists.Count; i++) {
                        msg += $"{lists[i]},";
                    }

                    value.Val(msg);

                    return new DriverHandlerResult(ret, $"GetIO {ret}: {msg}");
                }

                return new DriverHandlerResult(false, "Get Failed");
            } catch (Exception ex) {


                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("SetIO")]
        [Param("Index", DataType.Int32, 1, Description = "The Index of Io")]
        [Param("Type", DataType.Int32, 11, Description = "The Type of Io")]
        [Param("Value", DataType.String, "1,1,1,1", Description = "The Type of Io")]
        public IDriverHandlerResult SetIO(ParamValue Index, ParamValue Type, ParamValue Value) {
            try {

                var index = int.Parse(Index);
                var type = int.Parse(Type);
                var temp = Value.Value.Split(',');
                var checklist = new List<double>();

                lists.Clear();

                for (int i = 0; i < temp.Length; i++) {
                    lists.Add(double.Parse(temp[i]));
                }


                if (api != null && this.Connected) {
                    var ret = api.E_SetIOValue(index, (E_IOType_CLI)type,lists);
                    var msg = "";
                    for (int i = 0; i < lists.Count; i++) {
                        msg += $"{lists[i]},";
                    }

                    ret = api.E_GetIOValue(index, (E_IOType_CLI)type, lists.Count, ref checklist);
                    if (ret && Checklist(lists, checklist)) {
                        Log.LogDebug($"设置IO :{Index} - {Type} - {Value} 读写一致");
                        return new DriverHandlerResult(ret, $"SetIO {ret} :{msg}");
                    } 

                    return new DriverHandlerResult(false, $"SetIO {ret} :{msg} 失败");
                }

                return new DriverHandlerResult(false, "Failed");
            } catch (Exception ex) {


                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("SetIOV2")]
        [Param("Index", DataType.Int32, 1, Description = "The Index of Io")]
        [Param("Type", DataType.Int32, 11, Description = "The Type of Io")]
        [Param("Value", DataType.String, "1,1,1,1", Description = "The Type of Io")]
        public IDriverHandlerResult SetIOV2(ParamValue Index, ParamValue Type, ParamValue Value)
        {
            try
            {

                var index = int.Parse(Index);
                var type = int.Parse(Type);
                var temp = Value.Value.Split(',');
                var checklist = new List<double>();
                lists.Clear();

                for (int i = 0; i < temp.Length; i++)
                {
                    lists.Add(double.Parse(temp[i]));
                }

                if (api != null && this.Connected)
                {
                    var ret = api.E_SetIOValue(index, (E_IOType_CLI)type, lists);
                    //var msg = "";
                    //for (int i = 0; i < lists.Count; i++) {
                    //    msg += $"{lists[i]},";
                    //}
                    //Log.LogInfo($"1111111111111111--{msg}");
                    //ret = api.E_GetIOValue(index, (E_IOType_CLI)type, lists.Count, ref checklist);
                    //if (ret && Checklist(lists, checklist)) {
                    //    Log.LogInfo($"设置IO :{Index} - {Type} - {Value} 读写一致");
                    //    return new DriverHandlerResult(ret, $"SetIO {ret} :{msg}");
                    //} 
                    if (ret)
                    {
                        return new DriverHandlerResult(ret, $"SetIO {ret} 成功");
                    }
                    //return new DriverHandlerResult(false, $"SetIO {ret} :{msg} 失败");
                }

                return new DriverHandlerResult(false, "Failed");
            }
            catch (Exception ex)
            {


                return new DriverHandlerResult(false, ex.ToString());
            }
        }
    }
}
