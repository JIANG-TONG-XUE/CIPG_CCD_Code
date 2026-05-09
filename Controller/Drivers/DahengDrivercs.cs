using EvtApp.Controller.Bus;
using EvtApp.Tools;
using GxIAPINET;
using GxIAPINET.Sample.Common;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Drivers {

    [Bean(Type = typeof(IDeviceDriver), Name = "DahengDrivercs", LifeTime = LifeTime.Transient)]
    [Param("Type", DataType.Int32, 1, Description = "0:工业相机；1：智能相机：2：全具备")]
    [Param("Resource", DataType.String, "192.168.1.10:8080", Description = "")]
    [Param("Timeout", DataType.Int32, 1500, Description = "")]
    public class DahengDrivercs : DeviceDriver {

        private int _type = 1;
        private string _resource;
        private int _timeout = 0;
        private TcpSocket _Client;
        private byte[] ReceiveData;
        private Socket _LClient;

        private List<CCamerInfo> m_listCCamerInfo = new List<CCamerInfo>();           ///<相机参数状态列表
        private IGXFactory m_objIGXFactory = null;                             ///<Factory对像
        private List<IGXDeviceInfo> m_listIGXDeviceInfo = new List<IGXDeviceInfo>();        ///<设备信息列表

        public DahengDrivercs() {
            base.DriverType = DriverType.EvtServer;
        }

        private void ServerHandle(byte[] data, Socket client) {
            
            try {

                _LClient = client;
                ReceiveData = data;
                string message = Encoding.UTF8.GetString(data);
                Log.LogDebug($"接收数据{message}");

            } catch (Exception ex) {

                Log.LogError($"接收数据处理错误：{ex.Message}");
            }
        }

        public override void Initialize(IDriverModel model) {
            
            base.Initialize(model);
            _resource = model.Param("Resource").Val<string>();
            _timeout = model.Param("Timeout").Val<int>();
            _type = model.Param("Type").Val<int>();
        }
        public override void Connect() {
            try {
                if (_type ==  1) {
                    if (_Client == null) {
                        _Client = new TcpSocket(_resource, _timeout);
                    }

                    _Client.StartListen();
                    _Client.OnReceive += ServerHandle;

                } else {

                    if (_type == 2) {
                        if (_Client == null) {
                            _Client = new TcpSocket(_resource, _timeout);
                        }

                        _Client.StartListen();
                        _Client.OnReceive += ServerHandle;
                    }

                    m_objIGXFactory = IGXFactory.GetInstance();
                    m_objIGXFactory.Init();
                    __EnumDevice();
                }

                Connected = true;
                Log.LogInfo($"{_resource}, {Name} connected, {_resource}");

            } catch (Exception ex) {

                Log.LogError($"DahengDrivercs Connect Error,{ex}");
                throw ex;
            }
        }
        public override void Disconnect() {
            try {
                if (_Client != null) {
                    _Client.Disconnect();
                }

            } catch (Exception ex) {
                Log.LogError($"DahengDrivercs Disconnect Error,{ex}");
            }
        }
        public override void Dispose() {
            try {
                //Do Nothing
            } catch (Exception ex) {
                Log.LogError($"DahengDrivercs Dispose Error,{ex}");
            }
        }
        public override void EmcStop() {
            //Do Nothing
        }

        #region  SDK
        private void __CaptureCallbackPro(object objUserParam, IFrameData objIFrameData) {
            try {


                CCamerInfo objGxSingleCam = objUserParam as CCamerInfo;
                objGxSingleCam.m_objGxBitmap.Show(objIFrameData);
                objGxSingleCam.m_objGxBitmap.SaveJpeg(objIFrameData, objGxSingleCam.m_strPath);
            } catch (Exception ex) {

                throw ex;
            }
        }

        private void __InitParam(int index) {
            if (null != m_listCCamerInfo[index].m_objIGXFeatureControl) {
                //设置采集模式连续采集
                m_listCCamerInfo[index].m_objIGXFeatureControl.GetEnumFeature("AcquisitionMode").SetValue("Continuous");

                //设置触发模式为关
                m_listCCamerInfo[index].m_objIGXFeatureControl.GetEnumFeature("TriggerMode").SetValue("Off");
            }
        }
        private void __EnumDevice() {
           
            m_listIGXDeviceInfo.Clear();
            if (null != m_objIGXFactory) {
                m_objIGXFactory.UpdateDeviceList(200, m_listIGXDeviceInfo);
            }

            if (m_listIGXDeviceInfo.Count <= 0) {
                MessageBox.Show("未检测到大恒相机设备,请确保设备正常连接然后重启程序!");
                throw new Exception("Not Found Drivices");
            }

            for (int i = 0; i < m_listIGXDeviceInfo.Count; i++) {

                CCamerInfo objCCamerInfo = new CCamerInfo();
                objCCamerInfo.m_strDisplayName = m_listIGXDeviceInfo[i].GetDisplayName();
                objCCamerInfo.m_strSN = m_listIGXDeviceInfo[i].GetSN();
                objCCamerInfo.m_emDeviceType = m_listIGXDeviceInfo[i].GetDeviceClass();
                objCCamerInfo.m_strIP = m_listIGXDeviceInfo[i].GetIP();
                objCCamerInfo.m_strMac = m_listIGXDeviceInfo[i].GetMAC();
                m_listCCamerInfo.Add(objCCamerInfo);
            }
        }
        #endregion


        [DriverHandler("SendData")]
        [Param("Command", DataType.String, "Msg", Description = "The Command of CognexCamera")]
        public IDriverHandlerResult SendData(ParamValue Command) {
            
            try {

                if (_LClient != null) {
                    var user = Command;
                    var writechannel = new PlcChannel(new ParamValue("Msg", user));
                    var ret = _Client.Read(writechannel);
                    return new DriverHandlerResult(true, $"SendData Success! ---> {writechannel}");
                }

                return new DriverHandlerResult(false, $"No Client!");
            } catch (Exception ex) {
                Log.LogError($"SendData：{ex}");
                return new DriverHandlerResult(false, $"Get Failed {ex}!");
            }
        }

        [DriverHandler("DHSavePicture")]
        [Param("Path", DataType.String, @"E:\Temp\1.jpeg")]
        [Param("Ip", DataType.String, @"192.168.1.4")]
        [Param("EsposeTime", DataType.String, "1000")]
        public IDriverHandlerResult DHSavePicture(ParamValue Path, ParamValue IP,ParamValue EsposeTime) {
            
            try {

                var esposetime = double.Parse(EsposeTime.Value);

                if (File.Exists(Path)) {
                    File.Delete(Path);
                }

                for (int j = 0; j < m_listCCamerInfo.Count; j++) {

                    if (m_listCCamerInfo[j].m_strIP == IP) {

                        if (null != m_listCCamerInfo[j].m_objIGXStream) {

                            m_listCCamerInfo[j].m_objIGXStream.Close();
                            m_listCCamerInfo[j].m_objIGXStream = null;

                        }

                        // 如果设备已经打开则关闭，保证相机在初始化出错情况下能再次打开
                        if (null != m_listCCamerInfo[j].m_objIGXDevice) {
                            m_listCCamerInfo[j].m_objIGXDevice.Close();
                            m_listCCamerInfo[j].m_objIGXDevice = null;
                        }

                        //打开列表选中的设备
                        var SN = m_listIGXDeviceInfo[j].GetSN();
                        m_listCCamerInfo[j].m_objIGXDevice = m_objIGXFactory.OpenDeviceBySN(SN, GX_ACCESS_MODE.GX_ACCESS_EXCLUSIVE);
                        m_listCCamerInfo[j].m_objIGXFeatureControl = m_listCCamerInfo[j].m_objIGXDevice.GetRemoteFeatureControl();
                        m_listCCamerInfo[j].m_objIGXStream = m_listCCamerInfo[j].m_objIGXDevice.OpenStream(0);
                        m_listCCamerInfo[j].m_objIGXFeatureControl = m_listCCamerInfo[j].m_objIGXDevice.GetRemoteFeatureControl();
                        m_listCCamerInfo[j].m_objIGXStreamFeatureControl = m_listCCamerInfo[j].m_objIGXStream.GetFeatureControl();

                        // 建议用户在打开网络相机之后，根据当前网络环境设置相机的流通道包长值，
                        // 以提高网络相机的采集性能,设置方法参考以下代码。
                        GX_DEVICE_CLASS_LIST objDeviceClass = m_listCCamerInfo[j].m_objIGXDevice.GetDeviceInfo().GetDeviceClass();
                        if (GX_DEVICE_CLASS_LIST.GX_DEVICE_CLASS_GEV == objDeviceClass) {
                            // 判断设备是否支持流通道数据包功能
                            if (true == m_listCCamerInfo[j].m_objIGXFeatureControl.IsImplemented("GevSCPSPacketSize")) {
                                // 获取当前网络环境的最优包长值
                                uint nPacketSize = m_listCCamerInfo[j].m_objIGXStream.GetOptimalPacketSize();
                                // 将最优包长值设置为当前设备的流通道包长值
                                m_listCCamerInfo[j].m_objIGXFeatureControl.GetIntFeature("GevSCPSPacketSize").SetValue(nPacketSize);
                            }
                        }

                        __InitParam(j);

                        //设置曝光
                        m_listCCamerInfo[j].m_objIGXFeatureControl.GetFloatFeature("ExposureTime").SetValue(esposetime);

                        if (MainCore.MainPicture != null && m_listCCamerInfo[j].m_objGxBitmap == null) {
                            m_listCCamerInfo[j].m_objGxBitmap = new GxBitmap(m_listCCamerInfo[j].m_objIGXDevice, MainCore.MainPicture);
                        }
                        
                        m_listCCamerInfo[j].m_strPath = Path.Value;
                        m_listCCamerInfo[j].m_objIGXStreamFeatureControl.GetEnumFeature("StreamBufferHandlingMode").SetValue("OldestFirst");

                        //开启采集流通道
                        if (null != m_listCCamerInfo[j].m_objIGXStream) {
                            
                            //RegisterCaptureCallback第一个参数属于用户自定参数(类型必须为引用
                            //类型)，若用户想用这个参数可以在委托函数中进行使用
                            m_listCCamerInfo[j].m_objIGXStream.RegisterCaptureCallback(m_listCCamerInfo[j], __CaptureCallbackPro);
                            m_listCCamerInfo[j].m_objIGXStream.StartGrab();
                        }

                        //发送开采命令
                        if (null != m_listCCamerInfo[j].m_objIGXFeatureControl) {
                            m_listCCamerInfo[j].m_objIGXFeatureControl.GetCommandFeature("AcquisitionStart").Execute();
                        }

                        var Failtimes = 0;
                        do {
                            
                            if (File.Exists(m_listCCamerInfo[j].m_strPath)) {
                                
                                //关闭采集流通道
                                m_listCCamerInfo[j].m_objIGXFeatureControl.GetCommandFeature("AcquisitionStop").Execute();
                                if (null != m_listCCamerInfo[j].m_objIGXStream) {
                                    m_listCCamerInfo[j].m_objIGXStream.StopGrab();
                                    
                                    //注销采集回调函数
                                    m_listCCamerInfo[j].m_objIGXStream.UnregisterCaptureCallback();
                                    m_listCCamerInfo[j].m_objIGXStream.Close();
                                    m_listCCamerInfo[j].m_objIGXStream = null;
                                    m_listCCamerInfo[j].m_objIGXStreamFeatureControl = null;
                                }

                                m_listCCamerInfo[j].m_objIGXDevice.Close();
                                m_listCCamerInfo[j].m_objIGXDevice = null;

                                break;
                            }

                            Thread.Sleep(100);
                            Failtimes++;
                        }
                        while (Failtimes < 20);
                    }
                }


                return new DriverHandlerResult(true, $"SavePicture Succeed!");
            } catch (Exception ex) {

                Log.LogError($"SendData：{ex}");
                return new DriverHandlerResult(false, $"SavePicture Failed {ex}!");
            }
        }
    }
}
