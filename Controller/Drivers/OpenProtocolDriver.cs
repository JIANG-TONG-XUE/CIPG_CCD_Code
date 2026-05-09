using EvtApp.modle.ScrewData;
using EvtApp.Tools;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Timers;

namespace EvtApp.Controller.Drivers {

    [Bean(Type = typeof(IDeviceDriver), Name = "OpenProtocolDriver", LifeTime = LifeTime.Transient)]
    [Param("Resource", DataType.String, "192.168.4.4:4545", Description = "Socket tcp connection resource")]
    [Param("Type", DataType.Int32, 0, Description = "Socket tcp connection resource")]
    public class OpenProtocolDriver : DeviceDriver {

        private string Resource;
        private string Ip = "192.168.4.4";
        private int Port = 4545;
        private TcpClient tcpclient = new TcpClient();
        private int CathCount = 1;
        private NetworkStream networkstream = null;
        private string receiveData;
        private int Type = 0;
        private string setPset;
        private List<OpReturnData> datas = new List<OpReturnData>();
        private string SelectPestStr;
        private DateTime GetTime = DateTime.Now;
        private Timer t;
        private bool Alive = false;
        private int distimes = 0;
        private DataDrive_PF4000 DataTriggerEvent;
        private static bool Flag_PF4000 = false;
        private static bool Flag_SelectState = false;
        delegate void DataDrive_PF4000(string ip, string message);

        public int SelectPest = 0;

        public OpenProtocolDriver() {

            base.DriverType = DriverType.ScrewGun_OpenProtocol;
        }

        public override void Initialize(IDriverModel model) {
            
            base.Initialize(model);
            Type = model.Param("Type").Val<int>();
            Resource = model.Param("Resource").Val<string>();
            var temp = Resource.Split(':');
            if (temp.Length >= 2) {
                Ip = temp[0];
                Port = int.Parse(temp[1]);
            }
        }
        public override void Connect() {
            
            try {
                
                if (t == null) {

                    t = new Timer(8000);
                    t.Elapsed += new ElapsedEventHandler(theout);
                    t.AutoReset = true;
                    t.Enabled = true;
                }

                tcpclient.BeginConnect(IPAddress.Parse(Ip), Port, new AsyncCallback(IConnect), tcpclient);
                
                UtilsTools.Delay(100);
                byte[] data = { 0x30, 0x30, 0x32, 0x30, 0x30, 0x30, 0x30, 0x31, 0x30, 0x30, 0x5, 0x30, 
                    0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x00 };
                SendData(data);

                UtilsTools.Delay(100);
                byte[] data1 = { 0x30, 0x30, 0x32, 0x30, 0x30, 0x30, 0x36, 0x30, 0x30, 0x30, 0x32, 
                    0x30, 0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x00 };
                SendData(data1);

                UtilsTools.Delay(100);
                UploadPset();

                UtilsTools.Delay(100);
                SelectedSubscribe();

                if (DataTriggerEvent == null) {

                    DataTriggerEvent += DataDriveEventHandler_PF4000;
                }

                Connected = tcpclient.Connected;
                if (!Connected) {

                    System.Windows.Forms.MessageBox.Show($"控制器({this.Ip})：连接异常！确认后重新尝试自动连接！！！");
                    throw new Exception("螺丝枪控制器连接异常！！！！");
                }
            } catch (Exception ex) {

                Log.LogError($"OpenDriver Connect Error,{ex}");
            }
        }
        public override void Disconnect() {
            try {

                tcpclient?.Close() ;

            } catch (Exception ex) {
                Log.LogError($"OpenDriver Disconnect Error,{ex}");
            }
        }
        public override void Dispose() {
            try {
                //Do Nothing
            } catch (Exception ex) {
                Log.LogError($"OpenDriver Dispose Error,{ex}");
            }
        }
        public override void EmcStop() {
            //Do Nothing
        }

        #region 内部方法
        private void UploadPset() {
            string sendtxt = "002000100010    01  \0";
            byte[] data = new ASCIIEncoding().GetBytes(sendtxt);
            SendData(data);
        }
        private void theout(object source, ElapsedEventArgs e) {
 
            if (tcpclient.Connected) {

                if (Alive) {

                    distimes = 0;
                    Alive = false;
                } 
                else {
                    
                    if (distimes++ > 5) {

                        distimes = 0;
                        System.Windows.Forms.MessageBox.Show(
                            $"上位机&&控制器({Ip})：连接正常！" +
                            $"却丢失保活心跳，建议检查控制器状态。\r\n" +
                            $"必要时请重启控制器与软件。"
                            );
                    }
                }

                byte[] data = { 0x30, 0x30, 0x32, 0x30, 0x39, 0x39, 0x39, 0x39, 0x30,
                    0x30, 0x31, 0x30, 0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x00 };

                if (networkstream != null) {
                    networkstream.Write(data, 0, data.Length);
                } 
                else {
                    System.Windows.Forms.MessageBox.Show($"连接异常networkstream为空");
                }

            } 
            else {

                if (DataTriggerEvent != null) {
                    DataTriggerEvent.Invoke(Ip, "尝试连接...");
                }
            }
        }
        private void SelectPset(string pset) {
            
            setPset = Convert.ToInt16(pset).ToString("000"); ;
            SelectPestStr = setPset;
            string sendtxt = "002300180010    00  " + setPset + "\0";
            byte[] data = new ASCIIEncoding().GetBytes(sendtxt);

            Log.LogInfo($"目标程序号：{pset} 螺丝枪发送切换程序命令：{sendtxt}");
            SendData(data);
        }
        private void DataDriveEventHandler_PF4000(string ip, string message) {
            try {

                //重连尝试
                if (!tcpclient.Connected) {

                    this.Disconnect();
                    tcpclient = new TcpClient();
                    this.Connect();
                } 

            } catch (Exception ex) {
                
                Log.LogError($"DataDriveEventHandler_PF4000({ip},{message}):{ex.Message}");
            }
        }
        private bool SendData(byte[] data) {

            var ret = false;
            try {

                if (networkstream != null) {

                    networkstream.Write(data, 0, data.Length);  //向服务器发送数据  
                    string svalue = "";
                    for (int i = 0; i < data.Length; i++) {
                        string alpha = ((char)Convert.ToInt16(data[i])).ToString();
                        svalue = svalue + alpha;
                    }

                    Log.LogInfo($"发送数据：{svalue}");
                    return true;
                } 
                else {
                    Log.LogInfo($"发送失败，networkstream未实例化成功");
                }

                return ret;
            } catch (Exception ex) {

                Log.LogError($"SendData:{ex.Message}");
                return ret;
            }
        }
        private void SelectedSubscribe() {
            
            byte[] data = { 0x30, 0x30, 0x32, 0x30, 0x30, 0x30, 0x31, 0x34, 0x30, 0x30,
                0x31, 0x30, 0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x00 };
            SendData(data);
        }
        private void SelectPset_acknowledge() {
            
            byte[] data = { 0x30, 0x30, 0x32, 0x30, 0x30, 0x30, 0x31, 0x36, 0x30, 0x30, 
                0x31, 0x30, 0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x00 };
            SendData(data);
        }
        public void result_acknowledge() {
            
            byte[] data = { 0x30, 0x30, 0x32, 0x30, 0x30, 0x30, 0x36, 0x32, 0x30, 0x30,
                0x32, 0x30, 0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x20, 0x00 };
            SendData(data);
        }
        private bool Enable(bool stat) {
            
            try {
                
                if (true) {

                    string enabletxt = "002000430010    00  \0";
                    string disablesendtxt = "002000420010    00  \0";
                    var sendtxt = disablesendtxt;
                    if (stat)
                    {
                        sendtxt = enabletxt;
                    }
                    byte[] data = new ASCIIEncoding().GetBytes(sendtxt);

                    return SendData(data);
                }

                return false; 
            } catch (Exception err) {

                Log.LogError($"控制电批使能异常：{err.Message}");
                return false;
            }
        }
        private void IConnect(IAsyncResult result) {

            if (tcpclient.Connected) {
                
                TcpClient tcpclt = (TcpClient)result.AsyncState;
                networkstream = tcpclt.GetStream();
                byte[] data = new byte[1024 * CathCount];
                networkstream.BeginRead(data, 0, 1024 * CathCount, new AsyncCallback(DataRec), data);
            } else {

                DataTriggerEvent.Invoke(Ip, "尝试连接...");
            }
        }
        private void DataRec(IAsyncResult result) {
            
            try {

                int length = networkstream.EndRead(result); 
                List<byte> data = new List<byte>(); 
                data.AddRange((byte[])result.AsyncState);
                data.RemoveRange(length, data.Count - length); 

                byte[] temp = new byte[data.Count];
                for (int i = 0; i < length; i++) {
                    temp[i] = data[i];
                }

                byte[] data2 = new byte[1024 * CathCount];
                networkstream.BeginRead(data2, 0, 1024 * CathCount, new AsyncCallback(DataRec), data2);

                if (length > 3) {
                    
                    string svalue = "";
                    for (int i = 0; i < length; i++) {
                        string alpha = ((char)Convert.ToInt16(data[i])).ToString();
                        svalue = svalue + alpha;
                    }
                    DoGUIStatus(svalue, temp);

                } else if (length == 0) {

                    Connected = false;             
                }

            } catch (Exception err) {
                
                if (Connected == false) {
                    Log.LogError($"PF400接收数据出错:{err}");
                }
                Connected = false;
            }
        }
        private void DoGUIStatus(string paramString, byte[] t = null) {
            try {

                Alive = true;
                receiveData = paramString; 
                
                if (paramString.Trim().Substring(4, 4) != "0900") {
                    
                }
                if (paramString.Trim().Substring(4, 4) == "0061") {

                    Log.LogInfo($"螺丝枪返回数据：{receiveData}");

                    Flag_SelectState = false;
                    var mydata = new OpReturnData();
                    result_acknowledge();

                    if (Type == 1) {

                        if (Convert.ToSingle(paramString.Substring(183, 6)) / 100 == 0 
                            && Convert.ToSingle(paramString.Substring(212, 5)) == 0) {
                            SelectPset(SelectPestStr);
                            
                            return;
                        }
                    }

                    Single torqueMin = Convert.ToSingle(paramString.Substring(159, 6)) / 10;
                    Single torqueMax = Convert.ToSingle(paramString.Substring(167, 6)) / 10;
                    Single torqueFinal = Convert.ToSingle(paramString.Substring(175, 6)) / 10;

                    mydata.Result = paramString.Substring(120, 1);
                    mydata.Torque = (Convert.ToSingle(paramString.Substring(183, 6)) / 100).ToString();
                    mydata.Angle = Convert.ToSingle(paramString.Substring(212, 5)).ToString();
                    mydata.TorqueMin = (Math.Round(torqueMin) / 10).ToString();
                    mydata.TorqueMax = (Math.Round(torqueMax) / 10).ToString();
                    mydata.TargetTorque = (Math.Round(torqueFinal) / 10).ToString();
                    mydata.AngleMin = Convert.ToSingle(paramString.Substring(191, 5)).ToString();
                    mydata.AngleMax = Convert.ToSingle(paramString.Substring(198, 5)).ToString();
                    mydata.AngleTarget = Convert.ToSingle(paramString.Substring(205, 5)).ToString();
                    mydata.RunDownAngle = Convert.ToSingle(paramString.Substring(233, 5)).ToString();
                    mydata.RunDownAngleMin = Convert.ToSingle(paramString.Substring(219, 5)).ToString();
                    mydata.RunDownAngleMax = Convert.ToSingle(paramString.Substring(226, 5)).ToString();

                    if (Type == 1) {

                        mydata.PestStr = Convert.ToSingle(paramString.Substring(87, 3)).ToString("000");
                    } 
                    else {
                        mydata.PestStr = Convert.ToSingle(paramString.Substring(92, 3)).ToString("000");
                    }

                    if (mydata.Result == "1") {

                        mydata.Result = "OK";
                    } 
                    else {                       
                        mydata.Result = "NOK";
                    }

                    if (mydata.PestStr != SelectPestStr) {

                        Log.LogInfo($"设置程序号：{SelectPestStr} 实际锁付程序号:{mydata.PestStr} 系统判定该颗NG,需要重打");
                        mydata.Result = "NOK";
                    }

                    datas.Add(mydata);
                } 
                else if (paramString.Trim().Substring(4, 4) == "0011") {
                    
                    
                } 
                else if (paramString.Trim().Substring(4, 4) == "0015") {

                    if (paramString.Trim().Substring(20, 3) == setPset) {
                        Flag_SelectState = true;
                        setPset = "000";
                    } 
                    else {

                        if (setPset != "000") {
                            SelectPset(setPset);
                        }
                    }

                    SelectPset_acknowledge();
                } 
                else if (paramString.Trim().Substring(4, 4) == "0004") {

                    if (paramString.Trim().Substring(20, 4) == "0042") {

                        Log.LogInfo($"螺丝枪已收到上位机使能命令，开始使能,使能异常");
                    }

                } 
                else if (paramString.Trim().Substring(4, 4) == "0005") {
                    
                    if (paramString.Trim().Substring(20, 4) == "0042") {

                        //使能成功
                        Flag_PF4000 = true;
                        Log.LogInfo($"螺丝枪已收到上位机使能命令，开始使能");
                    }
                    else if (paramString.Trim().Substring(20, 4) == "0043")
                    {

                        //使能成功
                        Flag_PF4000 = false;
                        Log.LogInfo($"螺丝枪已收到上位机断使能命令，开始断使能");
                    }

                } 
                else if (paramString.Trim().Substring(4, 4) == "0002") {
                }
                else if (paramString.Trim().Substring(4, 4) == "0900") {

                } 
                else {

                }

            } catch (Exception ex) {

                Log.LogError($"获取到异常数据：{ex}");
            }
        }
        #endregion

        #region 驱动方法
        [DriverHandler("ChangeOpPest")]
        [Param("Pest", DataType.Int32, 1)]
        public IDriverHandlerResult ChangeOpPest(ParamValue Pest) {

            try {

                this.SelectPest = int.Parse(Pest.Value);
                SelectPset(Pest.Value);

                return new DriverHandlerResult(true, $"Change Pest:{setPset}");
            } catch (Exception ex) {

                return new DriverHandlerResult(false, $"异常报错：{ex}");
            }
        }

        [DriverHandler("ControlGun")]
        [Param("Stat", DataType.Bool, false)]
        public IDriverHandlerResult ControlGun(ParamValue Stat) {

            try {

                var GunEnable = bool.Parse(Stat.Value);
                var ret = false;
                var msg = "控制螺丝枪通断失败！！！";
                var times = 0;
                GetTime = DateTime.Now;

                do
                {
                    
                    ret = Enable(GunEnable);
                    UtilsTools.Delay(100);
                    if (times++ >= 3)
                    {
                        return new DriverHandlerResult(ret, msg);
                    }
                }
                while (!ret);

                return new DriverHandlerResult(ret);
            } catch (Exception ex) {

                return new DriverHandlerResult(false, $"异常报错：{ex}");
            }
        }

        [DriverHandler("GetScrewResult")]
        public IDriverHandlerResult GetScrewResult() {

            try {

                if (datas.Count == 0) {
                    return new DriverHandlerResult(false, "数据未接收到");
                }

                return new DriverHandlerResult(true, $"获取成功:{JsonConvert.SerializeObject(datas)}", datas);
            } catch (Exception ex) {

                return new DriverHandlerResult(false, $"异常报错：{ex}");
            }
        }

        [DriverHandler("ClearData")]
        public IDriverHandlerResult ClearData() {

            try {

                lock (datas) {

                    datas.Clear();
                }

                return new DriverHandlerResult(true, $"清理成功");
            } catch (Exception ex) {

                return new DriverHandlerResult(false, $"异常报错：{ex}");
            }
        }

        [DriverHandler("RemoveData")]
        public IDriverHandlerResult RemoveData(OpReturnData data)
        {

            try
            {

                lock (datas)
                {

                    datas.Remove(data);
                }

                return new DriverHandlerResult(true, $"清理成功");
            }
            catch (Exception ex)
            {

                return new DriverHandlerResult(false, $"异常报错：{ex}");
            }
        }
        #endregion
    }
}
