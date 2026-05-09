using HPSocket;
using HPSocket.Base;
using HPSocket.Tcp;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller.Bus {

    public class Hp_Socket_Pack_Client{

        private TcpPackClient _client = new TcpPackClient();

        #region 连接信息
        public string BindAddr {

            get => _client.BindAddress;
            set => _client.BindAddress = value;
        }
        public ushort BindPort {

            get => _client.BindPort;
            set => _client.BindPort = value;
        }
        public string ServerIp {

            get => _client.Address;
            set => _client.Address = value;
        }
        public ushort Port {
            get => _client.Port;
            set => _client.Port = value;
        }
        #endregion

        #region 创建时的设置项
        /// <summary>
        /// 是否异步连接，默认为真
        /// </summary>
        public bool Async {
            get => _client.Async;
            set => _client.Async = value;
        }

        /// <summary>
        /// 读取或设置通信数据缓冲区大小（根据平均通信数据包大小调整设置，通常设置为：(N * 1024) - sizeof(TBufferObj)）
        /// </summary>
        public uint SocketBufferSize {
            get => _client.SocketBufferSize;
            set => _client.SocketBufferSize = value;
        }

        /// <summary>
        /// 连接超时时间, 默认操作系统默认值
        /// 单位: 毫秒
        /// 异常:T:System.InvalidOperationException:同步连接、.NET Framework2.0以及设置小于100毫秒会引发此异常
        /// </summary>
        public int ConnectionTimeout {
            get => _client.ConnectionTimeout;
            set => _client.ConnectionTimeout = value;
        }

        /// <summary>
        /// 附加数据
        /// 赋值：client.ExtraData = myObj;
        /// 取值：var data = ExtraData as MyData;
        /// </summary>
        public object ExtraData {
            get => _client.ExtraData;
            set => _client.ExtraData = value;
        }

        /// <summary>
        /// 获取或设置是否开启 nodelay 模式 (默认: false, 不开启)
        /// </summary>
        public bool NoDelay {
            get => _client.NoDelay;
            set => _client.NoDelay = value;
        }

        #region 心跳
        /// <summary>
        /// 读取或设置心跳包间隔（毫秒，0 则不发送心跳包）
        /// </summary>
        public uint KeepAliveTime {
            get => _client.KeepAliveTime;
            set => _client.KeepAliveTime = value;
        }
        /// <summary>
        /// 读取或设置心跳确认包检测间隔（毫秒，0 不发送心跳包，如果超过若干次 [默认：WinXP 5 次, Win7 10 次] 检测不到心跳确认包则认为已断线）
        /// </summary>
        public uint KeepAliveInterval {
            get => _client.KeepAliveInterval;
            set => _client.KeepAliveInterval = value;
        }
        #endregion 心跳

        /// <summary>
        /// 获取或设置暂停接收状态，设置状态时，不允许设置为ReceiveState.Unknown，
        /// </summary>
        public ReceiveState PauseReceive {
            get => _client.PauseReceive;
            set => _client.PauseReceive = value;
        }

        /// <summary>
        /// 获取或设置地址重用选项
        /// </summary>
        public ReuseAddressPolicy ReuseAddressPolicy {
            get => _client.ReuseAddressPolicy;
            set => _client.ReuseAddressPolicy = value;
        }

        /// <summary>
        /// 代理列表
        /// </summary>
        public List<IProxy> ProxyList {
            get => _client.ProxyList;
            set => _client.ProxyList = value;
        }

        #region 性能优化
        /// <summary>
        /// 读取或设置内存块缓存池大小（通常设置为 -> PUSH 模型：5 - 10；PULL 模型：10 - 20 ）
        /// </summary>
        public uint FreeBufferPoolSize {
            get => _client.FreeBufferPoolSize;
            set => _client.FreeBufferPoolSize = value;
        }

        /// <summary>
        /// 读取或设置内存块缓存池回收阀值（通常设置为内存块缓存池大小的 3 倍）
        /// </summary>
        public uint FreeBufferPoolHold {
            get => _client.FreeBufferPoolHold;
            set => _client.FreeBufferPoolHold = value;
        }
        #endregion 性能优化
        #endregion 创建时的设置项

        #region 常用属性
        /// <summary>
        /// 检查通信组件是否已启动
        /// </summary>
        public bool HasStarted => _client.HasStarted;

        /// <summary>
        /// 状态
        /// </summary>
        public ServiceState State => _client.State;

        /// <summary>
        /// 是否已连接
        /// </summary>
        public bool IsConnected => _client.IsConnected;

        /// <summary>
        /// 是否为安全连接（SSL/HTTPS）
        /// </summary>
        public bool IsSecure => _client.IsSecure;

        /// <summary>
        /// 获取该组件对象的连接Id
        /// </summary>
        public IntPtr ConnectionId => _client.ConnectionId;
        #endregion 常用属性

        #region 注册事件
        public event ClientPrepareConnectEventHandler OnPrepareConnect {
            add {
                _client.OnPrepareConnect += value;
            }
            remove {
                _client.OnPrepareConnect -= value;
            }
        }
        public event ClientHandShakeEventHandler OnHandShake {
            add {
                _client.OnHandShake += value;
            }
            remove {
                _client.OnHandShake -= value;
            }
        }
        public event ClientConnectEventHandler OnConnect {
            add {
                _client.OnConnect += value;
            }
            remove {
                _client.OnConnect -= value;
            }
        }
        public event ClientSendEventHandler OnSend {
            add {
                _client.OnSend += value;
            }
            remove {
                _client.OnSend -= value;
            }
        }
        public event ClientReceiveEventHandler OnReceive {
            add {
                _client.OnReceive += value;
            }
            remove {
                _client.OnReceive -= value;
            }
        }
        public event ClientCloseEventHandler OnClose {
            add {
                _client.OnClose += value;
            }
            remove {
                _client.OnClose -= value;
            }
        }
        #endregion

        #region 开关
        public bool Connect() => _client.Connect();
        public bool Stop() => _client.Stop();
        public bool Send(byte[] bytes, int length) => _client.Send(bytes, length);
        #endregion

        public Hp_Socket_Pack_Client(string SIP, ushort SPort) {

            //远程服务器IP、Port
            this.ServerIp = SIP;
            this.Port = SPort;
        }
    }
    public class Hp_Socket_Pack_Server {

        private TcpPackServer _server = new TcpPackServer();

        #region 信息设置
        public string Address {
            get => _server.Address;
            set => _server.Address = value;
        }
        public ushort Port {
            get => _server.Port;
            set => _server.Port = value;
        }
        private uint MaxConnectionCount {
            get => _server.MaxConnectionCount;
            set => _server.MaxConnectionCount = value;
        }
        private bool IsMarkSilence {
            get => _server.IsMarkSilence;
            set => _server.IsMarkSilence = value;
        }
        private SendPolicy SendPolicy {
            get => _server.SendPolicy;
            set => _server.SendPolicy = value;
        }
        private bool NoDelay {
            get => _server.NoDelay;
            set => _server.NoDelay = value;
        }
        #endregion

        #region 策略设置
        /// <summary>
        /// 获取或设置 OnSend 事件同步策略
        /// </summary>
        private OnSendSyncPolicy OnSendSyncPolicy {
            get => _server.OnSendSyncPolicy;
            set => _server.OnSendSyncPolicy = value;
        }

        /// <summary>
        /// 获取或设置地址重用选项
        /// </summary>
        private ReuseAddressPolicy ReuseAddressPolicy {
            get => _server.ReuseAddressPolicy;
            set => _server.ReuseAddressPolicy = value;
        }
        #endregion

        #region 性能设置
        public uint MaxPackSize {
            get => _server.MaxPackSize;
            set {
                _server.MaxPackSize = value;
            }
        }
        public ushort PackHeaderFlag {
            get => _server.PackHeaderFlag;
            set {
                _server.PackHeaderFlag = value;
            }
        }

        public uint KeepAliveTime {
            get => _server.KeepAliveTime;
            set => _server.KeepAliveTime = value;
        }

        public uint KeepAliveInterval {
            get => _server.KeepAliveInterval;
            set => _server.KeepAliveInterval = value;
        }

        /// <summary>
        /// 读取或设置 Accept 预投递数量（根据负载调整设置，Accept 预投递数量越大则支持的并发连接请求越多）
        /// </summary>
        public uint AcceptSocketCount {
            get => _server.AcceptSocketCount;
            set => _server.AcceptSocketCount = value;
        }


        /// <summary>
        /// 读取或设置通信数据缓冲区大小（根据平均通信数据包大小调整设置，通常设置为 1024 的倍数）
        /// </summary>
        public uint SocketBufferSize {
            get => _server.SocketBufferSize;
            set => _server.SocketBufferSize = value;
        }


        /// <summary>
        /// 读取或设置监听 Socket 的等候队列大小（根据并发连接数量调整设置）
        /// </summary>
        public uint SocketListenQueue {
            get => _server.SocketListenQueue;
            set => _server.SocketListenQueue = value;
        }


        /// <summary>
        /// 读取或设置工作线程数量（通常设置为 2 * CPU + 2）
        /// </summary>
        public uint WorkerThreadCount {
            get => _server.WorkerThreadCount;
            set => _server.WorkerThreadCount = value;
        }


        /// <summary>
        /// 读取或设置 Socket 缓存对象锁定时间（毫秒，在锁定期间该 Socket 缓存对象不能被获取使用）
        /// </summary>
        public uint FreeSocketObjLockTime {
            get => _server.FreeSocketObjLockTime;
            set => _server.FreeSocketObjLockTime = value;
        }


        /// <summary>
        /// 读取或设置 Socket 缓存池大小（通常设置为平均并发连接数量的 1/3 - 1/2）
        /// </summary>
        public uint FreeSocketObjPool {
            get => _server.FreeSocketObjPool;
            set => _server.FreeSocketObjPool = value;
        }


        /// <summary>
        /// 读取或设置内存块缓存池大小（通常设置为 Socket 缓存池大小的 2 - 3 倍）
        /// </summary>
        public uint FreeBufferObjPool {
            get => _server.FreeBufferObjPool;
            set => _server.FreeBufferObjPool = value;
        }

        /// <summary>
        /// 读取或设置内存块缓存池大小（通常设置为 Socket 缓存池大小的 2 - 3 倍）
        /// </summary>
        public uint FreeSocketObjHold {
            get => _server.FreeSocketObjHold;
            set => _server.FreeSocketObjHold = value;
        }

        /// <summary>
        /// 读取或设置内存块缓存池回收阀值（通常设置为内存块缓存池大小的 3 倍）
        /// </summary>
        public uint FreeBufferObjHold {
            get => _server.FreeBufferObjHold;
            set => _server.FreeBufferObjHold = value;
        }
        #endregion

        #region 状态获取
        /// <summary>
        /// 获取是否启动
        /// </summary>
        public bool HasStarted => _server.HasStarted;

        /// <summary>
        /// 获取状态
        /// </summary>
        public ServiceState State => _server.State;

        /// <summary>
        /// 获取连接数
        /// </summary>
        public uint ConnectionCount => _server.ConnectionCount;

        /// <summary>
        /// 是否为安全连接（SSL/HTTPS）
        /// </summary>
        public bool IsSecure => _server.IsSecure;
        #endregion

        #region 开关
        public bool Start() => _server.Start();
        public bool Stop() => _server.Stop();
        #endregion

        #region 附加信息
        /// <summary>
        /// 获取所有附加数据
        /// </summary>
        /// <returns></returns>
        public ConcurrentDictionary<IntPtr, object> GetAllExtra() => _server.GetAllExtra();

        /// <summary>
        /// 获取附加数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="connId"></param>
        /// <returns></returns>
        public T GetExtra<T>(IntPtr connId) => _server.GetExtra<T>(connId);

        /// <summary>
        /// 获取连接附加数据, 非托管版本, hp-socket自带方法；非特殊需求不要使用这个方法, 请直接使用 GetExtra();
        /// </summary>
        /// <param name="connId"></param>
        /// <param name="extra"></param>
        /// <returns></returns>
        public bool NativeGetConnectionExtra(IntPtr connId, out IntPtr extra) => _server.NativeGetConnectionExtra(connId, out extra);

        /// <summary>
        /// 设置附加数据
        /// </summary>
        /// <param name="connId"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        public bool SetExtra(IntPtr connId, object obj) => _server.SetExtra(connId, obj);

        /// <summary>
        /// 设置连接附加数据, 非托管版本, hp-socket自带方法；非特殊需求不要使用这个方法, 请直接使用 SetExtra();
        /// </summary>
        /// <param name="connId"></param>
        /// <param name="extra"></param>
        /// <returns></returns>
        public bool NativeSetConnectionExtra(IntPtr connId, IntPtr extra) => _server.NativeSetConnectionExtra(connId, extra);

        /// <summary>
        /// 删除附加数据
        /// </summary>
        /// <param name="connId"></param>
        /// <returns></returns>
        public bool RemoveExtra(IntPtr connId) => _server.RemoveExtra(connId);
        #endregion 附加信息

        #region 发送数据
        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="connId">连接id</param>
        /// <param name="bytes">数据源</param>
        /// <param name="length">数据长度</param>
        /// <returns></returns>
        public bool Send(IntPtr connId, byte[] bytes, int length) => _server.Send(connId, bytes, length);

        /// <summary>
        /// 发送数据-指针偏移
        /// </summary>
        /// <param name="connId"></param>
        /// <param name="bytes"></param>
        /// <param name="offset">对bytes的偏移</param>
        /// <param name="length">发多大</param>
        /// <returns></returns>
        public bool Send(IntPtr connId, byte[] bytes, int offset, int length) => _server.Send(connId, bytes, offset, length);
        /// <summary>
        /// 发送多组数据 向指定连接发送多组数据 TCP - 顺序发送所有数据包
        /// </summary>
        /// <param name="connId">连接 ID</param>
        /// <param name="buffers">发送缓冲区数组</param>
        /// <returns>true.成功,false.失败，可通过 SYSGetLastError() 获取 Windows 错误代码</returns>
        public bool SendPackets(IntPtr connId, Wsabuf[] buffers) => SendPackets(connId, buffers);
        #endregion 发送数据

        #region 发送本地小文件
        /// <summary>
        /// 发送本地小文件
        /// 向指定连接发送 4096 KB 以下的小文件
        /// </summary>
        /// <param name="connId"></param>
        /// <param name="filePath">文件路径</param>
        /// <param name="head">头部附加数据</param>
        /// <param name="tail">尾部附加数据</param>
        /// <returns>true.成功,false.失败，可通过 SYSGetLastError() 获取 Windows 错误代码</returns>
        public bool SendSmallFile(IntPtr connId, string filePath, ref Wsabuf head, ref Wsabuf tail) => _server.SendSmallFile(connId, filePath, ref head, ref tail);

        /// <summary>
        /// 发送本地小文件
        /// 向指定连接发送 4096 KB 以下的小文件
        /// </summary>
        /// <param name="connId"></param>
        /// <param name="filePath">文件路径</param>
        /// <param name="head">头部附加数据,可以为null</param>
        /// <param name="tail">尾部附加数据,可以为null</param>
        /// <returns>true.成功,false.失败，可通过 SYSGetLastError() 获取 Windows 错误代码</returns>
        public bool SendSmallFile(IntPtr connId, string filePath, byte[] head, byte[] tail) => _server.SendSmallFile(connId, filePath, head, tail);
        #endregion 发送本地小文件

        #region 查询服务器信息
        /// <summary>
        /// 获取监听socket的地址信息
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="port"></param>
        /// <returns></returns>
        public bool GetListenAddress(out string ip, out ushort port) => _server.GetListenAddress(out ip, out port);
        #endregion 查询服务器信息

        #region 查询客户端信息
        /// <summary>
        /// 获取所有连接
        /// </summary>
        /// <returns></returns>
        public List<IntPtr> GetAllConnectionIds() => _server.GetAllConnectionIds();

        /// <summary>
        /// 获取某客户端连接是否有效
        /// </summary>
        /// <param name="connId"></param>
        /// <returns></returns>
        public bool IsConnected(IntPtr connId) => _server.IsConnected(connId);

        /// <summary>
        /// 获取某客户端连接的接收状态
        /// </summary>
        /// <param name="connId"></param>
        /// <returns></returns>
        public ReceiveState GetReceiveState(IntPtr connId) => _server.GetReceiveState(connId);

        /// <summary>
        /// 获取某个连接的本地地址信息
        /// </summary>
        /// <param name="connId"></param>
        /// <param name="ip"></param>
        /// <param name="port"></param>
        /// <returns></returns>
        public bool GetLocalAddress(IntPtr connId, out string ip, out ushort port) => _server.GetLocalAddress(connId, out ip, out port);

        /// <summary>
        /// 获取某个连接的远程地址信息
        /// </summary>
        /// <param name="connId"></param>
        /// <param name="ip"></param>
        /// <param name="port"></param>
        /// <returns></returns>
        public bool GetRemoteAddress(IntPtr connId, out string ip, out ushort port) => _server.GetRemoteAddress(connId, out ip, out port);

        /// <summary>
        /// 获取指定连接的连接时长（毫秒）
        /// </summary>
        /// <param name="connId"></param>
        /// <param name="period"></param>
        /// <returns></returns>
        public bool GetConnectPeriod(IntPtr connId, out uint period) => _server.GetConnectPeriod(connId, out period);

        /// <summary>
        /// 获取某个连接静默时间（毫秒）
        /// </summary>
        /// <param name="connId"></param>
        /// <param name="period"></param>
        /// <returns></returns>
        public bool GetSilencePeriod(IntPtr connId, out uint period) => _server.GetSilencePeriod(connId, out period);

        /// <summary>
        /// 获取连接中未发出数据的长度
        /// </summary>
        /// <param name="connId"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public bool GetPendingDataLength(IntPtr connId, out int length) => _server.GetPendingDataLength(connId, out length);

        #endregion 查询客户端信息

        #region 断开与客户端的连接
        /// <summary>
        /// 断开与某个客户的连接
        /// </summary>
        /// <param name="connId"></param>
        /// <param name="force">是否强制断开</param>
        /// <returns></returns>
        public bool Disconnect(IntPtr connId, bool force = true) => _server.Disconnect(connId, force);

        /// <summary>
        /// 断开超过指定时间的连接
        /// </summary>
        /// <param name="period">毫秒</param>
        /// <param name="force">强制</param>
        /// <returns></returns>
        public bool DisconnectLongConnections(uint period, bool force = true) => _server.DisconnectLongConnections(period, force);

        /// <summary>
        /// 断开超过指定时长的静默连接
        /// </summary>
        /// <param name="period">毫秒</param>
        /// <param name="force">强制</param>
        /// <returns></returns>
        public bool DisconnectSilenceConnections(uint period, bool force = true) => _server.DisconnectSilenceConnections(period, force);
        #endregion 断开与客户端的连接

        #region 暂停/唤醒接收某客户端
        /// <summary>
        /// 暂停接收
        /// </summary>
        /// <param name="connId"></param>
        /// <returns></returns>
        public bool PauseReceive(IntPtr connId) => _server.PauseReceive(connId);

        /// <summary>
        /// 唤醒接收
        /// </summary>
        /// <param name="connId"></param>
        /// <returns></returns>
        public bool ResumeReceive(IntPtr connId) => _server.ResumeReceive(connId);
        #endregion 暂停/唤醒接收某客户端

        #region 注册事件
        public event ServerAcceptEventHandler OnAccept {
            add {
                _server.OnAccept += value;
            }
            remove {
                _server.OnAccept -= value;
            }
        }
        public event ServerHandShakeEventHandler OnHandShake {
            add {
                _server.OnHandShake += value;
            }
            remove {
                _server.OnHandShake -= value;
            }
        }
        public event ServerPrepareListenEventHandler OnPrepareListen {
            add {
                _server.OnPrepareListen += value;
            }
            remove {
                _server.OnPrepareListen -= value;
            }
        }
        public event ServerSendEventHandler OnSend {
            add {
                _server.OnSend += value;
            }
            remove {
                _server.OnSend -= value;
            }
        }
        public event ServerReceiveEventHandler OnReceive {
            add {
                _server.OnReceive += value;
            }
            remove {
                _server.OnReceive -= value;
            }
        }
        public event ServerCloseEventHandler OnClose {
            add {
                _server.OnClose += value;
            }
            remove {
                _server.OnClose -= value;
            }
        }
        public event ServerShutdownEventHandler OnShutdown {
            add {
                _server.OnShutdown += value;
            }
            remove {
                _server.OnShutdown -= value;
            }
        }
        #endregion

        public Hp_Socket_Pack_Server(string ip,ushort port,uint limitclient = 100,uint k = 4) {

            this.Address = ip;
            this.NoDelay = true;
            this.Port = port;
            this.MaxConnectionCount = limitclient;
            _server.SocketBufferSize = 1024 * k;
        }
    }
}
