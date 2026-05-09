using Lib.Base;
using log4net;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EvtApp.Controller.Bus {

    public abstract class RpcSerialBase {

        private readonly LogMgr logger = new LogMgr(LogType.RpcLog);
        protected SerialPort device;

        public string Port { protected set; get; }
        public int BaudRate { protected set; get; } = 9600;
        public int DataBits { set; get; } = 8;
        public StopBits StopBits { set; get; } = StopBits.One;
        public Parity Parity { set; get; } = Parity.None;
        public Encoding Encode { set; get; } = Encoding.UTF8;
        public int Timeout { set; get; }

        protected virtual bool Available => (device?.BytesToRead ?? 0) > 0;
        protected bool Opened => device?.IsOpen ?? false;

        protected void Open() {

            try {

                if (!SerialPort.GetPortNames().Contains(Port)) {
                    throw new ArgumentException($"resource({Port}) not exist:请检查是否插入{Port}");
                }

                if (device?.IsOpen ?? false) {
                    device?.Close();
                }

                device = new SerialPort();
                device.PortName = Port;
                device.BaudRate = BaudRate;
                device.DataBits = DataBits;
                device.StopBits = StopBits;
                device.Parity = Parity;
                device.Encoding = Encode;
                device.ReadTimeout = Timeout;
                device.WriteTimeout = Timeout;
                device.Open();
            } 
            catch (Exception except) {

                logger.LogDebug($"connet to device({device}) fail:{except}");
                if (device?.IsOpen ?? false) {
                    device?.Close();
                }
                throw except;
            }
        }
        protected void Close() {
            try {

                if (device?.IsOpen ?? false) {
                    device?.Close();
                }
                device = null;
            } 
            catch (Exception ex) {

                logger.LogDebug($"Close to device({device}) fail:{ex}");
            }
        }
        protected void Send(byte[] data) {
            device.Write(data, 0, data.Length);
        }
        protected byte[] Read() {
            
            DateTime beginTime = DateTime.Now;

            while (!Available) {

                if (!Opened) {
                    throw new ObjectDisposedException(this.GetType().Name, $"serial port {Port} disposed");
                }

                if (DateTime.Now - beginTime <= TimeSpan.FromMilliseconds(Timeout)) {
                    throw new TimeoutException($"read timeouted({Timeout})");
                }

                Task.Delay(20).Wait();
            }

            var available = device.BytesToRead;
            byte[] buffer = new byte[available];
            var readSize = 0;
            while (readSize < available) {
                var readLeng = device.Read(buffer, readSize, buffer.Length);
                if (readLeng == 0) {
                    break;
                }
                readSize += readLeng;
            }
            return buffer;
        }
    }
    public abstract class RpcSerialClient : RpcSerialBase, IPlcClient {

        private readonly LogMgr logger = new LogMgr(LogType.RpcLog);
        public string Version { protected set; get; }

        public bool Connected => Opened;

        public RpcSerialClient() : this("COM0", 9600) { }

        public RpcSerialClient(string port, int baudrate) {
            base.Port = port;
            base.BaudRate = baudrate;
        }

        public void Connect() {
            base.Open();
        }
        public void Disconnect() {
            base.Close();
        }


        public IRpcRequest Read(params IPlcChannel[] channels) {
            if (channels.Length == 0)
                throw new ArgumentException("read channels can't be empty");

            if (channels.Length == 1)
                return DoRead(channels[0]);

            return DoRead(channels);
        }
        public IRpcRequest Write(params IPlcChannel[] channels) {
            if (channels.Length == 0)
                throw new ArgumentException("read channels can't be empty");

            if (channels.Length == 1)
                return DoWrite(channels[0]);

            return DoWrite(channels);
        }
        protected abstract IRpcRequest DoRead(IPlcChannel channel);
        protected abstract IRpcRequest DoWrite(IPlcChannel channel);
        protected abstract IRpcRequest DoRead(IPlcChannel[] channels);
        protected abstract IRpcRequest DoWrite(IPlcChannel[] channels);
        public virtual IRpcResponse SendRequest(IRpcRequest request) {
            
            lock (this) {
                if (device.BytesToRead > 0) {
                    device.ReadExisting();
                }

                // send request to server
                var data = string.Join(" ", request.Bytes.Select(t => t.ToString("X2")));
                logger.LogInfo($"send request to net server  {Port}, {data}");
                base.Send(request.Bytes);

                var startTime = DateTime.Now;
                while (Opened && !Available) {
                    if (DateTime.Now - startTime > TimeSpan.FromMilliseconds(Timeout)) {
                        throw new TimeoutException($"request timed out({Timeout})");
                    }
                    Task.Delay(20).Wait();
                }

                // read response from server
                var response = ReadResponse(request);
                data = string.Join(" ", response.Bytes.Select(t => t.ToString("X2")));
                logger.LogInfo($"receive response from net server {Port}, {data}");
                return response;
            }
        }
        protected virtual IRpcResponse ReadResponse(IRpcRequest request) {
            throw new NotImplementedException();
        }

    }

    public abstract class RpcNetClient : IRpcClient {

        private readonly LogMgr logger = new LogMgr(LogType.RpcLog);

        protected Socket Socket { private set; get; }
        private byte[] receiveBuffer;
        private List<Socket> clients;
        private object lockObj = new object();
        private ArrayPool<byte> arrayPool;
        public delegate void ReceiveCallback(byte[] data,Socket client);
        public event ReceiveCallback OnReceive;

        public string Ip { set; get; }
        public int Port { set; get; }
        public int Timeout { set; get; }
        public bool Connected => Socket?.Connected ?? false;

        protected virtual bool Available => (Socket?.Available ?? 0) > 0;

        private void ProcessData(object state) {
            // 处理数据
            DataPacket packet = (DataPacket)state;
            byte[] data = packet.Data;
            try {
                OnReceive.Invoke(data, packet.Handler);

            } finally {
                // 释放内存
                arrayPool.Return(data);
                // 关闭连接
                packet.Handler.Close();
            }
        }
        private class DataPacket {
            public Socket Handler { get; }
            public byte[] Data { get; }

            public DataPacket(Socket handler, byte[] data) {
                Handler = handler;
                Data = data;
            }
        }
        private void AcceptCallback(IAsyncResult result) {
            Socket handler = Socket.EndAccept(result);
            logger.LogDebug($"New client connected from {handler.RemoteEndPoint}:{handler.ReceiveBufferSize}");

            // 添加到客户端列表
            lock (lockObj) {
                clients.Add(handler);
            }

            receiveBuffer = new byte[handler.ReceiveBufferSize];

            handler.BeginReceive(receiveBuffer, 0, receiveBuffer.Length, SocketFlags.None, ReceiveCall, handler);
            Socket.BeginAccept(AcceptCallback, null);
        }

        private void ReceiveCall(IAsyncResult result) {

            // 处理接收到的数据
            Socket handler = (Socket)result.AsyncState;

            int bytesRead = handler.EndReceive(result);
            if (bytesRead > 0) {
                
                logger.LogDebug($"Received {bytesRead} bytes of data from {handler.RemoteEndPoint}");

                // 将数据保存到数组池中
                byte[] data = arrayPool.Rent(bytesRead);
                Buffer.BlockCopy(receiveBuffer, 0, data, 0, bytesRead);
                
                // 在线程池中处理数据
                ThreadPool.QueueUserWorkItem(ProcessData, new DataPacket(handler, data));
                
                // 继续异步接收数据
                handler.BeginReceive(
                    receiveBuffer, 0, receiveBuffer.Length,
                    SocketFlags.None, ReceiveCall, handler
                    );

            } else {
                // 连接已关闭
                logger.LogDebug($"Connection closed by {handler.RemoteEndPoint}");

                // 从客户端列表中移除
                if (clients.Count > 5) {
                    lock (lockObj) {
                        clients.RemoveAt(0);
                    }
                }

                handler.Close();
            }
        }

        public void Connect() {

            logger.LogInfo($"connect to net server {Ip}:{Port}");
            Socket?.Close();
            Socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            
            try {

                Socket.SendTimeout = Timeout;
                Socket.ReceiveTimeout = Timeout;
                var address = new IPEndPoint(IPAddress.Parse(Ip), Port);
                Socket.Connect(address);

                Handshake();
            } catch (Exception except) {
                logger.LogError($"connet to net server {Ip}:{Port} fail {except}");
                Socket?.Close();
                throw except;
            }
        }

        protected virtual void Handshake() { }

        public IRpcResponse SendRequest(IRpcRequest request) {
            lock (this) {

                // send request to server
                var data = string.Join(" ", request.Bytes.Select(t => t.ToString("X2")));
                logger.LogInfo($"send request to net server  {Ip}:{Port}, {data}");
                Socket.Send(request.Bytes);

                // read response from server
                var startTime = DateTime.Now;
                while (Connected && !Available) {
                    if (DateTime.Now - startTime > TimeSpan.FromMilliseconds(Timeout)) {
                        throw new TimeoutException($"request timed out({Timeout})");
                    }

                    Thread.Sleep(50) ;
                }

                var response = ReadResponse(request);
                data = string.Join(" ", response.Bytes.Select(t => t.ToString("X2")));
                
                logger.LogInfo($"receive response from net server {Ip}:{Port}, {data}");
                
                return response;
            }
        }

        protected virtual IRpcResponse ReadResponse(IRpcRequest request) {
            throw new NotImplementedException();
        }

        public void Disconnect() {
            Socket?.Close();
            Socket = null;
        }

        public void StartListen() {

            logger.LogInfo($"Start listen net server {Ip}:{Port}");
            try {
                Socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                Socket.Bind(new IPEndPoint(IPAddress.Any, this.Port));
                Socket.Listen(100);

                // 初始化客户端列表
                clients = new List<Socket>(5);

                // 初始化ArrayPool
                int maxBufferSize = clients.Capacity * 4 * 1024;
                arrayPool = ArrayPool<byte>.Create(maxBufferSize, 20);
                Socket.BeginAccept(AcceptCallback, null);

            } catch (Exception ex) {
                logger.LogError($"Start listen net server {Ip}:{Port} fail {ex}");
                Socket?.Close();
                throw ex;
            }
        }
    }
    public class ModbusRtuResponse : IRpcResponse {
        public byte[] Bytes { private set; get; }

        public int ByteCount => Bytes?.Length ?? 0;

        public byte UnitCode {
            get => Bytes[0];
        }

        public byte FunCode {
            get => Bytes[1];
        }

        public byte Length {
            get => Bytes[2];
        }

        public ModbusRtuResponse(byte[] bytes) {
            this.Bytes = bytes;
        }
    }

    public interface IRpcServer {
        bool Running { get; }

        void Start();

        void Stop();
    }
    public interface IRpcClient {

        bool Connected { get; }

        void Connect();

        void Disconnect();

        IRpcResponse SendRequest(IRpcRequest request);
    }
    public interface IRpcTransport {
        byte[] Bytes { get; }

        int ByteCount { get; }
    }
    public interface IRpcRequest : IRpcTransport {

        bool Success { get; }

        string Message { set; get; }

        byte[] Response { get; }

    }
    public interface IRpcResponse : IRpcTransport {

    }
}
