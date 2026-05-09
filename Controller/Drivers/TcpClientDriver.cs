using EvtApp.Execption;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Drivers {

    [Bean(Type = typeof(IDeviceDriver), Name = "TcpClientDriver", LifeTime = LifeTime.Transient)]
    [Param("Resource", DataType.String, "127.0.0.1:8899", Description = "Socket tcp connection resource")]
    [Param("Timeout", DataType.Int32, 1500, Description = "modbus command response read timeout(ms)")]
    public class TcpClientDriver : DeviceDriver {

        private string _resource;
        private int _timeout = 0;
        private Thread MainListen;
        TcpClient client;
        List<string> receivedDatas = new List<string>();

        public TcpClientDriver() {
            base.DriverType = DriverType.TcpIp;
        }

        public override void Initialize(IDriverModel model) {

            base.Initialize(model);
            _resource = model.Param("Resource");
            _timeout = model.Param("Timeout");
        }

        public override void Connect() {

            try {
                
                if (client == null) {
                    client = new TcpClient();
                }

                var resources = _resource.Split(':');
                client.Connect(resources[0], int.Parse(resources[1]));

                MainListen = new Thread(listen);
                MainListen.IsBackground = true;
                MainListen.Start();

                Connected = client.Connected;
            } catch (Exception ex) {

                this.Connected = false;
                Log.LogInfo($"{_resource}, {Name} connected  {_resource} Failed: {ex}");
                throw ex;
            }
        }
        public override void Disconnect() {
            try {

                client?.Close();
                client?.Dispose();
                client = null;

                Log.LogInfo($"{_resource}, {Name} disconnected");
            } catch (Exception except) {
                Log.LogError($"{_resource}, {Name} disconnect with error:{except}");
            }
            this.Connected = false;
        }
        public override void Dispose() {
            try {

            } catch (Exception except) {
                Log.LogError($"{_resource} driver dispose fail:{except}");
            }
        }
        public override void EmcStop() {
            //Do Nothing
        }

        private void listen() {
            
            try {

                // 获取网络流
                NetworkStream stream = client.GetStream();

                // 准备接收数据的缓冲区
                byte[] buffer = new byte[1024];


                while (true && client!= null && client.Connected) {

                    // 接收数据
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);

                    // 将接收到的字节数据转换为字符串
                    string receivedData = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    //非空数据
                    if (!string.IsNullOrEmpty(receivedData)) {

                        //记录接收到的数据
                        Log.LogInfo($"上位机接收到服务端({_resource})发送的数据[{receivedData.Length}]：{receivedData}");

                        // 处理接收到的数据
                        receivedDatas.Add(receivedData);
                    }
                }
            } 
            catch (Exception ex) {

                MessageBox.Show($"{ex}");
                Log.LogError($"{ex.Message};{ex.StackTrace}");
            }
        }

        [DriverHandler("TcpClienSendMsg")]
        [Param("Msg", DataType.String, "print;V1.7-EVT-10.81.07.000001232202403290166")]
        public IDriverHandlerResult TcpClienSendMsg(ParamValue Msg) {
            try {

                bool ret = false;
                var msg = "";
                
                if (client.Connected) {

                    NetworkStream stream = client.GetStream();
                    byte[] data = Encoding.UTF8.GetBytes(Msg.Value);
                    stream.Write(data, 0, data.Length);               
                    ret = true;
                    msg = $"发送数据：{Msg} 成功";

                    Log.LogInfo(msg);
                } 
                else {

                    ret = false;
                    msg = $"连接{_resource}异常";
                    Log.LogInfo(msg);
                }
 
                return new DriverHandlerResult(ret, msg);
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        
        }

        [DriverHandler("TcpClientGetMsg")]
        public IDriverHandlerResult TcpClientGetMsg() {

            try {

                if (receivedDatas.Count > 0) {
                    var msg = JsonConvert.SerializeObject(receivedDatas);
                    
                    return new DriverHandlerResult(true, msg);
                }

                return new DriverHandlerResult(false, "");
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("TcpClientDelMsg")]
        [Param("Msg", DataType.String, "Success")]
        public IDriverHandlerResult TcpClientDelMsg(ParamValue Msg) {

            try {

                receivedDatas.Remove(Msg);

                return new DriverHandlerResult(true, Msg);
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("TcpClientCleMsg")]
        public IDriverHandlerResult TcpClientCleMsg() {

            try {

                receivedDatas.Clear() ;

                return new DriverHandlerResult(true, "");
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }
    }
}
