using EvtApp.Controller.Bus;
using EvtApp.Execption;
using HPSocket;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EvtApp.Controller.Drivers {

    [Bean(Type = typeof(IDeviceDriver), Name = "TcpServerDriver", LifeTime = LifeTime.Transient)]
    [Param("Resource", DataType.String, "192.168.1.10:8080", Description = "Socket tcp connection resource")]
    [Param("Timeout", DataType.Int32, 1500, Description = "modbus command response read timeout(ms)")]
    public class TcpServerDriver : DeviceDriver {
        
        private  string _resource;
        private Socket serverSocket;
        private object lockclient = new object();
        private object lockmsg = new object();
        private ManualResetEvent mre = new ManualResetEvent(false);
        private Dictionary<string, Socket> _clients = new Dictionary<string, Socket>();
        private Dictionary<string, string> _msgs = new Dictionary<string, string>();

        public TcpServerDriver() {
            base.DriverType = DriverType.TcpIp;
        }

        public override void Initialize(IDriverModel model) {

            base.Initialize(model);
            _resource = model.Param("Resource");
            //_timeout = model.Param("Timeout");
        }

        public override void Connect() {
            
            try {

                var Resource = _resource.Split(':');
                serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                serverSocket.Bind(new IPEndPoint(IPAddress.Parse(Resource[0]), int.Parse(Resource[1])));
                serverSocket.Listen(10); // Listen for incoming connections, backlog set to 10
                this.Connected = true;

                Task.Run(()=> {
                    while (this.Connected) {

                        mre.Reset(); // Reset the event
                        serverSocket.BeginAccept(new AsyncCallback(AcceptCallback), serverSocket); // Start accepting connections asynchronously
                        mre.WaitOne(); // Wait until a connection is accepted
                    }
                });


            } catch (Exception ex) {

                this.Connected = false;
                Log.LogInfo($"{_resource}, {Name} connected  {_resource} Failed: {ex}");
                throw ex;
            }
        }
        public override void Disconnect() {
            try {


                this.Connected = false;
               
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


        #region TCP事件
        private void AcceptCallback(IAsyncResult ar) {

            mre.Set(); // Set the event
            Socket listener = (Socket)ar.AsyncState;
            Socket clientSocket = listener.EndAccept(ar);

            // Handle the connection in a new thread
            ThreadPool.QueueUserWorkItem(HandleClientRequest, clientSocket);
        }

        private void HandleClientRequest(object obj) {

            Task.Run(()=> {
                Socket clientSocket = (Socket)obj;

                try {

                    IPEndPoint clientEndPoint = (IPEndPoint)clientSocket.RemoteEndPoint;
                    string clientIP = clientEndPoint.Address.ToString();
                    int clientPort = clientEndPoint.Port;

                    var clientinfo = $"{clientIP}:{clientPort}";

                    lock (lockclient) {
                        if (!_clients.ContainsKey(clientinfo)) {
                            _clients.Add(clientinfo, clientSocket);
                        } else {
                            _clients[clientinfo] = clientSocket;
                        }
                    }
                    

                    byte[] buffer = new byte[1024];
                    int bytesRead;

                    while (true) {

                        bytesRead = clientSocket.Receive(buffer); // Receive data from the client
                        if (bytesRead > 0) {

                            string message = Encoding.ASCII.GetString(buffer, 0, bytesRead);

                            lock (lockmsg) {
                                _msgs.Add(message, clientinfo);
                            }
                            
                            Log.LogInfo($"Received message from client({clientinfo}): {message}");

                            // Echo back the message to the client
                            //clientSocket.Send(Encoding.ASCII.GetBytes("Message received by server: " + message));
                        }
                    }
                } catch (Exception ex) {
                    Log.LogError($"Error handling client request: {ex.Message}");
                } finally {
                    clientSocket.Close();
                    Log.LogError($"Client disconnected: {clientSocket.RemoteEndPoint}");
                }
            });
        }
        #endregion

        [DriverHandler("TcpServerGetClients")]
        public IDriverHandlerResult TcpServerGetClients() {
            try {
                var msg = "客户端:";
                foreach (KeyValuePair<string, Socket> kvp in _clients) {
                    msg += $"{kvp.Key}\n\r";
                }

                return new DriverHandlerResult(true, msg, _clients);
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("TcpServerGetMsg")]
        public IDriverHandlerResult TcpServerGetMsg() {
            
            try {

                var msg = "";
                lock (lockmsg) {
                    msg = JsonConvert.SerializeObject(_msgs);
                }

                Log.LogInfo($"获取信息：{msg}");
                //_msgs.Clear();

                return new DriverHandlerResult(true, msg, _msgs);
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("TcpServerClearMsg")]
        public IDriverHandlerResult TcpServerClearMsg() {

            try {

                lock (_msgs) {
                    _msgs.Clear();
                }

                return new DriverHandlerResult(true);
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("TcpServerRemoveMsg")]
        [Param("Msg", DataType.String, "cccccc")]
        public IDriverHandlerResult TcpServerRemoveMsg(ParamValue Msg) {
            
            try {

                bool ret = false;
                lock (lockmsg) {
                    ret = _msgs.Remove(Msg.Value);
                }
                
                return new DriverHandlerResult(ret, Msg);
            } 
            catch (Exception ex) {

                ErrHandle.ReportWarn(ex);

                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("TcpServerSendMsg")]
        [Param("Client", DataType.String, "192.168.114.90:80")]
        [Param("Msg", DataType.String, "---")]
        public IDriverHandlerResult TcpServerSendMsg(ParamValue Client, ParamValue Msg) {
            
            try {

                lock (lockclient) {

                    if (_clients.ContainsKey(Client.Value)) {

                        var clien = _clients[Client.Value];
                        if (clien.Connected) {

                            clien.Send(Encoding.ASCII.GetBytes(Msg));
                            Log.LogInfo($"->{Client.Value}:{Msg}");

                        } else {

                            _clients.Remove($"{Client.Value}");
                            Log.LogInfo($"{Client.Value}客户端已断开连接");
                            return new DriverHandlerResult(true, $"{Client.Value}客户端已断开连接");
                        }
                    }
                }       
                
                return new DriverHandlerResult(true, Msg);
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, ex.ToString());
            }
        }
    }
}
