using EvtApp.Common.Config;
using EvtApp.Config;
using MvCamCtrl.NET;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Drivers {
    [Bean(Type = typeof(IDeviceDriver), Name = "HikvisionDriver", LifeTime = LifeTime.Transient)]
    [Param("Mac", DataType.String, "192.168.52.81:65")]
    public class HikvisionDriver : DeviceDriver {

        MyCamera.MV_CC_DEVICE_INFO_LIST m_stDeviceList = new MyCamera.MV_CC_DEVICE_INFO_LIST();
        MyCamera m_MyCamera = new MyCamera();
        MyCamera.MV_FRAME_OUT_INFO_EX m_stFrameInfo = new MyCamera.MV_FRAME_OUT_INFO_EX();
        UInt32 m_nBufSizeForDriver = 0;
        IntPtr m_BufForDriver;
        Object BufForDriverLock = new Object();
        UInt32 m_nBufSizeForSaveImage = 0;
        IntPtr m_BufForSaveImage;
        bool cameraOpen = false;
        Thread hReceiveImageThreadHandle = null;
        static bool g_bExit = false;
        BasicModle BasicCfg = new BasicModle();
        string MacAdress = "";

        public HikvisionDriver() {
            base.DriverType = DriverType.HIK;
        }

        public override void Initialize(IDriverModel model) {
            base.Initialize(model);
            try
            {
                this.MacAdress = model.Param("Mac").Val<string>();
            }
            catch (Exception ex) { 
            
            }
        }
        public override void Connect() {
            try {

                CloseCamera();
                var ret = OpenCamera(0);
                if (!ret) {
                    throw new Exception("HikvisionDriver Connect Error");
                }
            } catch (Exception ex) {

                Log.LogError($"HikvisionDriver Connect Error,{ex}");
                throw ex;
            }
        }
        public override void Disconnect() {
            try {
                CloseCamera();
            } catch (Exception ex) {
                Log.LogError($"HikvisionDriver Disconnect Error,{ex}");
            }
        }
        public override void Dispose() {
            try {
                //Do Nothing
            } catch (Exception ex) {
                Log.LogError($"HikvisionDriver Dispose Error,{ex}");
            }
        }
        public override void EmcStop() {
            //Do Nothing
        }
        
        #region 海康SDK
        private void DeviceListAcq() {
            // ch:创建设备列表 | en:Create Device List
            System.GC.Collect();
            m_stDeviceList.nDeviceNum = 0;
            int nRet = MyCamera.MV_CC_EnumDevices_NET(MyCamera.MV_GIGE_DEVICE | MyCamera.MV_USB_DEVICE, ref m_stDeviceList);
            if (0 != nRet) {
                ShowErrorMsg("Enumerate devices fail!", 0);
                return;
            }

        }
        private bool OpenCamera(int index) {
            if (cameraOpen) {
                return cameraOpen;
            }

            DeviceListAcq();
            if (m_stDeviceList.nDeviceNum == 0) {
                return false;
            } else {
                Log.LogInfo($"局域网相机数量：{m_stDeviceList.nDeviceNum}");
            }

            MyCamera.MV_CC_DEVICE_INFO device;
            bool OpenStat = false;
            do {

                device = (MyCamera.MV_CC_DEVICE_INFO)Marshal.PtrToStructure(m_stDeviceList.pDeviceInfo[index],
                                                                  typeof(MyCamera.MV_CC_DEVICE_INFO));
                try {
                    string strmac = "";
                    byte[] hmac = BitConverter.GetBytes(device.nMacAddrHigh);
                    byte[] lmac = BitConverter.GetBytes(device.nMacAddrLow);


                    for (int i = 0; i < hmac.Length; i++) {
                        strmac += hmac[i].ToString("X2");
                        strmac += ":";
                    }

                    for (int i = 0; i < lmac.Length; i++) {
                        strmac += lmac[i].ToString("X2");
                        if (i < lmac.Length - 1) {
                            strmac += ":";
                        }
                    }

                    Log.LogInfo($"探测局域网相机：{strmac}");

                    //配置相机mac优先
                    if (!string.IsNullOrEmpty(MacAdress)) {

                        BasicCfg.HikvisionMac = MacAdress;
                    }

                    if (string.IsNullOrEmpty(BasicCfg.HikvisionMac)) {
                        //系统配置文件没有MAC地址，首次记录
                        BasicCfg.HikvisionMac = strmac;
                        //记录MAC地址
                        CfgHandle.write(BasicCfg);
                        break;

                    } else {
                        //系统存在MAC地址进行校验
                        if (string.IsNullOrEmpty(strmac) == false 
                            && BasicCfg.HikvisionMac != strmac) {
                            //MessageBox.Show("公网中存在其他相机，本次尝试打开默认相机，后续请联系设备安排及时排查，谢谢！！！");
                            index++;
                        } else {
                            if (BasicCfg.HikvisionMac == strmac) {
                                OpenStat = true;
                                break;
                            }

                            index++;
                        }
                    }
                } catch (Exception ex) {
                    MessageBox.Show("打开相机失败：" + ex.ToString());
                }
            }
            while (index < m_stDeviceList.nDeviceNum);

            if (!OpenStat) {
                MessageBox.Show("打开预设相机(" + BasicCfg.HikvisionMac + ") 失败，请立即联系设备进行处理，否则异常自行承担！！！");
            }

            // ch:打开设备 | en:Open device
            if (null == m_MyCamera) {
                m_MyCamera = new MyCamera();
                if (null == m_MyCamera) {
                    return false;
                }
            }

            int nRet = m_MyCamera.MV_CC_CreateDevice_NET(ref device);
            if (MyCamera.MV_OK != nRet) {
                return false;
            }

            nRet = m_MyCamera.MV_CC_OpenDevice_NET();
            if (MyCamera.MV_OK != nRet) {
                m_MyCamera.MV_CC_DestroyDevice_NET();
                ShowErrorMsg("Device open fail!", nRet);
                return false;
            }

            // ch:探测网络最佳包大小(只对GigE相机有效) | en:Detection network optimal package size(It only works for the GigE camera)
            if (device.nTLayerType == MyCamera.MV_GIGE_DEVICE) {
                int nPacketSize = m_MyCamera.MV_CC_GetOptimalPacketSize_NET();
                if (nPacketSize > 0) {
                    nRet = m_MyCamera.MV_CC_SetIntValue_NET("GevSCPSPacketSize", (uint)nPacketSize);
                    if (nRet != MyCamera.MV_OK) {
                        ShowErrorMsg("Set Packet Size failed!", nRet);
                    }
                } else {
                    ShowErrorMsg("Get Packet Size failed!", nPacketSize);
                }
            }

            // ch:设置采集连续模式 | en:Set Continues Aquisition Mode
            m_MyCamera.MV_CC_SetEnumValue_NET("AcquisitionMode", (uint)MyCamera.MV_CAM_ACQUISITION_MODE.MV_ACQ_MODE_SINGLE);
            m_MyCamera.MV_CC_SetEnumValue_NET("TriggerMode", (uint)MyCamera.MV_CAM_TRIGGER_MODE.MV_TRIGGER_MODE_OFF);

            cameraOpen = true;

            return cameraOpen;
        }
        private void CloseCamera() {
            if (cameraOpen == false) {
                return;
            }
            if (m_BufForDriver != IntPtr.Zero) {
                Marshal.Release(m_BufForDriver);
            }
            if (m_BufForSaveImage != IntPtr.Zero) {
                Marshal.Release(m_BufForSaveImage);
            }

            // ch:关闭设备 | en:Close Device
            m_MyCamera.MV_CC_CloseDevice_NET();
            m_MyCamera.MV_CC_DestroyDevice_NET();
            cameraOpen = false;
        }
        private void SetParameter(int exposureTime) {
            if (cameraOpen == false) {
                return;
            }
            m_MyCamera.MV_CC_SetEnumValue_NET("TriggerMode", (uint)MyCamera.MV_CAM_TRIGGER_MODE.MV_TRIGGER_MODE_OFF);
            m_MyCamera.MV_CC_SetEnumValue_NET("ExposureAuto", 0);
            int nRet = m_MyCamera.MV_CC_SetFloatValue_NET("ExposureTime", exposureTime);

            if (nRet != MyCamera.MV_OK) {
                ShowErrorMsg("Set Exposure Time Fail!", nRet);
            }

        }
        private void GetPicture(PictureBox pictureBox = null) {
            if (cameraOpen == false) {
                return;
            }
            m_stFrameInfo.nFrameLen = 0;//取流之前先清除帧长度
            m_stFrameInfo.enPixelType = MyCamera.MvGvspPixelType.PixelType_Gvsp_Undefined;
            int nRet = 0;
            // ch:开始采集 | en:Start Grabbing
            nRet = m_MyCamera.MV_CC_StartGrabbing_NET();
            if (MyCamera.MV_OK != nRet) {
                return;
            }

            MyCamera.MVCC_INTVALUE stParam = new MyCamera.MVCC_INTVALUE();
            nRet = m_MyCamera.MV_CC_GetIntValue_NET("PayloadSize", ref stParam);
            if (MyCamera.MV_OK != nRet) {
                ShowErrorMsg("Get PayloadSize failed", nRet);
                return;
            }

            UInt32 nPayloadSize = stParam.nCurValue;
            if (nPayloadSize > m_nBufSizeForDriver) {
                if (m_BufForDriver != IntPtr.Zero) {
                    Marshal.Release(m_BufForDriver);
                }
                m_nBufSizeForDriver = nPayloadSize;
                m_BufForDriver = Marshal.AllocHGlobal((Int32)m_nBufSizeForDriver);
            }

            if (m_BufForDriver == IntPtr.Zero) {
                return;
            }

            MyCamera.MV_FRAME_OUT_INFO_EX stFrameInfo = new MyCamera.MV_FRAME_OUT_INFO_EX();
            MyCamera.MV_DISPLAY_FRAME_INFO stDisplayInfo = new MyCamera.MV_DISPLAY_FRAME_INFO();

            lock (BufForDriverLock) {
                nRet = m_MyCamera.MV_CC_GetOneFrameTimeout_NET(m_BufForDriver, nPayloadSize, ref stFrameInfo, 3000);
                if (nRet == MyCamera.MV_OK) {
                    m_stFrameInfo = stFrameInfo;
                }
            }

            if (nRet == MyCamera.MV_OK) {
                if (RemoveCustomPixelFormats(stFrameInfo.enPixelType)) {
                    return;
                }
                
                if (pictureBox != null) { 
                    stDisplayInfo.hWnd = pictureBox.Handle;
                }
                stDisplayInfo.pData = m_BufForDriver;
                stDisplayInfo.nDataLen = stFrameInfo.nFrameLen;
                stDisplayInfo.nWidth = stFrameInfo.nWidth;
                stDisplayInfo.nHeight = stFrameInfo.nHeight;
                stDisplayInfo.enPixelType = stFrameInfo.enPixelType;
                m_MyCamera.MV_CC_DisplayOneFrame_NET(ref stDisplayInfo);
            }

            // ch:停止采集 | en:Start Grabbing
            nRet = m_MyCamera.MV_CC_StopGrabbing_NET();
            if (MyCamera.MV_OK != nRet) {
                return;
            }
        }
        private bool CheckRecordAndImage(string FilePath) {
            bool ret = true;

            //检测文件夹下是否有文件

            if (!File.Exists(FilePath)) {
                ret = false;
            }

            return ret;
        }
        private bool SaveImage(int imageIndex, ref string Path) {
            Path = "";

            if (cameraOpen == false) {
                return false;
            }

            if (RemoveCustomPixelFormats(m_stFrameInfo.enPixelType)) {
                ShowErrorMsg("Not Support!", 0);
                return false;
            }

            UInt32 nSaveImageNeedSize = m_nBufSizeForDriver * 3 + 2048;
            if (m_nBufSizeForSaveImage < nSaveImageNeedSize) {
                if (m_BufForSaveImage != IntPtr.Zero) {
                    Marshal.Release(m_BufForSaveImage);
                }
                m_nBufSizeForSaveImage = nSaveImageNeedSize;
                m_BufForSaveImage = Marshal.AllocHGlobal((Int32)m_nBufSizeForSaveImage);
            }

            MyCamera.MV_SAVE_IMAGE_PARAM_EX stSaveParam = new MyCamera.MV_SAVE_IMAGE_PARAM_EX();

            lock (BufForDriverLock) {
                if (m_stFrameInfo.nFrameLen == 0) {
                    ShowErrorMsg("照片保存失败，请联系设备检查相机与设备内部网络!", 0);
                    return false;
                }

                IntPtr pJpgImage = m_BufForSaveImage;
                stSaveParam.enImageType = MyCamera.MV_SAVE_IAMGE_TYPE.MV_Image_Jpeg;
                stSaveParam.enPixelType = m_stFrameInfo.enPixelType;
                stSaveParam.pData = m_BufForDriver;
                stSaveParam.nDataLen = m_stFrameInfo.nFrameLen;
                stSaveParam.nHeight = m_stFrameInfo.nHeight;
                stSaveParam.nWidth = m_stFrameInfo.nWidth;
                stSaveParam.pImageBuffer = pJpgImage;
                stSaveParam.nBufferSize = m_nBufSizeForSaveImage;
                stSaveParam.nJpgQuality = 99;

                int nRet = m_MyCamera.MV_CC_SaveImageEx_NET(ref stSaveParam);
                if (MyCamera.MV_OK != nRet) {
                    ShowErrorMsg("照片保存失败，请联系设备检查相机与设备内部网络!"
                        , nRet);
                    return false;
                }
            }

            Byte[] bArrSaveImage = new Byte[stSaveParam.nImageLen];
            Marshal.Copy(m_BufForSaveImage, bArrSaveImage, 0, (int)stSaveParam.nImageLen);
            
            try {
                
                string path = @"E:\Image\Temp1\" + imageIndex.ToString() + ".jpg";
                string floderPath = @"E:\Image\Temp1";
                //如果目标路径不存在,则创建目标路径
                if (!Directory.Exists(floderPath)) {
                    Directory.CreateDirectory(floderPath);
                }

                using (FileStream file = new FileStream(path, FileMode.Create, FileAccess.Write)) {
                    file.Write(bArrSaveImage, 0, (int)stSaveParam.nImageLen);
                    file.Close();
                }

                if (CheckRecordAndImage(path) == false) {
                    ShowErrorMsg("照片保存失败，请联系设备查看硬盘，存档失败！！", 0);
                    return false;
                }

                Path = path;
                return true;
            } 
            catch (Exception ex) {
                throw ex;
            }

            //ShowErrorMsg("Save Succeed!", 0);
        }
        private bool RemoveCustomPixelFormats(MyCamera.MvGvspPixelType enPixelFormat) {
            Int64 nResult = ((int)enPixelFormat) & (unchecked((Int32)0x80000000));
            if (0x80000000 == nResult) {
                return true;
            } else {
                return false;
            }
        }
        private void ShowErrorMsg(string csMessage, int nErrorNum) {
            string errorMsg;
            if (nErrorNum == 0) {
                errorMsg = csMessage;
            } else {
                errorMsg = csMessage + ": Error =" + String.Format("{0:X}", nErrorNum);
            }

            switch (nErrorNum) {
                case MyCamera.MV_E_HANDLE: errorMsg += " Error or invalid handle "; break;
                case MyCamera.MV_E_SUPPORT: errorMsg += " Not supported function "; break;
                case MyCamera.MV_E_BUFOVER: errorMsg += " Cache is full "; break;
                case MyCamera.MV_E_CALLORDER: errorMsg += " Function calling order error "; break;
                case MyCamera.MV_E_PARAMETER: errorMsg += " Incorrect parameter "; break;
                case MyCamera.MV_E_RESOURCE: errorMsg += " Applying resource failed "; break;
                case MyCamera.MV_E_NODATA: errorMsg += " No data "; break;
                case MyCamera.MV_E_PRECONDITION: errorMsg += " Precondition error, or running environment changed "; break;
                case MyCamera.MV_E_VERSION: errorMsg += " Version mismatches "; break;
                case MyCamera.MV_E_NOENOUGH_BUF: errorMsg += " Insufficient memory "; break;
                case MyCamera.MV_E_UNKNOW: errorMsg += " Unknown error "; break;
                case MyCamera.MV_E_GC_GENERIC: errorMsg += " General error "; break;
                case MyCamera.MV_E_GC_ACCESS: errorMsg += " Node accessing condition error "; break;
                case MyCamera.MV_E_ACCESS_DENIED: errorMsg += " No permission "; break;
                case MyCamera.MV_E_BUSY: errorMsg += " Device is busy, or network disconnected "; break;
                case MyCamera.MV_E_NETER: errorMsg += " Network error "; break;
            }

            MessageBox.Show(errorMsg, "PROMPT");
        }
        private void ReceiveImageWorkThread(object obj) {

            int nRet = MyCamera.MV_OK;
            MyCamera device = obj as MyCamera;
            MyCamera.MV_FRAME_OUT stImageOut = new MyCamera.MV_FRAME_OUT();
            MyCamera.MV_CC_INPUT_FRAME_INFO stInputFrameInfo = new MyCamera.MV_CC_INPUT_FRAME_INFO();

            while (true) {

                nRet = device.MV_CC_GetImageBuffer_NET(ref stImageOut, 1000);
                if (nRet == MyCamera.MV_OK) {
                    stInputFrameInfo.pData = stImageOut.pBufAddr;
                    stInputFrameInfo.nDataLen = stImageOut.stFrameInfo.nFrameLen;
                    nRet = device.MV_CC_InputOneFrame_NET(ref stInputFrameInfo);
                    if (MyCamera.MV_OK != nRet) {
                        //Console.WriteLine("Input one frame failed: nRet {0:x8}", nRet);
                    }
                    device.MV_CC_FreeImageBuffer_NET(ref stImageOut);
                } else {
                    //Console.WriteLine("Get Image failed:{0:x8}", nRet);
                }
                if (g_bExit) {
                    break;
                }
            }
        }
        private void StartRecord(int RecordExposure,string FilePath) {
            try {
                //step1 检测相机是否开启（N:开启相机）
                if (cameraOpen == false) {
                    OpenCamera(0);
                }

                //step2 正确设置相机模式
                m_MyCamera.MV_CC_SetEnumValue_NET("AcquisitionMode", (uint)MyCamera.MV_CAM_ACQUISITION_MODE.MV_ACQ_MODE_CONTINUOUS);
                m_MyCamera.MV_CC_SetEnumValue_NET("TriggerMode", (uint)MyCamera.MV_CAM_TRIGGER_MODE.MV_TRIGGER_MODE_OFF);

                //step3 设置录像曝光
                m_MyCamera.MV_CC_SetFloatValue_NET("ExposureTime", RecordExposure);

                //step4 开始采集影像
                MyCamera.MV_CC_RECORD_PARAM stRecordPar = new MyCamera.MV_CC_RECORD_PARAM();
                MyCamera.MVCC_INTVALUE stParam = new MyCamera.MVCC_INTVALUE();

                var TestnRet = m_MyCamera.MV_CC_GetIntValue_NET("Width", ref stParam);
                if (MyCamera.MV_OK != TestnRet) {
                    ShowErrorMsg("Get Width failed: nRet {0:x8}", TestnRet);
                }
                stRecordPar.nWidth = (ushort)stParam.nCurValue;

                TestnRet = m_MyCamera.MV_CC_GetIntValue_NET("Height", ref stParam);
                if (MyCamera.MV_OK != TestnRet) {
                    ShowErrorMsg("Get Height failed: nRet {0:x8}", TestnRet);
                }
                stRecordPar.nHeight = (ushort)stParam.nCurValue;

                MyCamera.MVCC_ENUMVALUE stEnumValue = new MyCamera.MVCC_ENUMVALUE();
                TestnRet = m_MyCamera.MV_CC_GetEnumValue_NET("PixelFormat", ref stEnumValue);
                if (MyCamera.MV_OK != TestnRet) {
                    ShowErrorMsg("Get Width failed: nRet {0:x8}", TestnRet);
                }
                stRecordPar.enPixelType = (MyCamera.MvGvspPixelType)stEnumValue.nCurValue;

                MyCamera.MVCC_FLOATVALUE stFloatValue = new MyCamera.MVCC_FLOATVALUE();
                TestnRet = m_MyCamera.MV_CC_GetFloatValue_NET("ResultingFrameRate", ref stFloatValue);
                if (MyCamera.MV_OK != TestnRet) {
                    ShowErrorMsg("Get Float value failed: nRet {0:x8}", TestnRet);
                }
                
                // ch:帧率(大于1/16)fps | en:Frame Rate (>1/16)fps
                stRecordPar.fFrameRate = stFloatValue.fCurValue;
                
                // ch:码率kbps(128kbps-16Mbps) | en:Bitrate kbps(128kbps-16Mbps)
                stRecordPar.nBitRate = 1000;

                // ch:录像格式(仅支持AVI) | en:Record Format(AVI is only supported)
                stRecordPar.enRecordFmtType = MyCamera.MV_RECORD_FORMAT_TYPE.MV_FormatType_AVI;
                stRecordPar.strFilePath = FilePath;

                TestnRet = m_MyCamera.MV_CC_StartRecord_NET(ref stRecordPar);
                if (MyCamera.MV_OK != TestnRet) {
                    ShowErrorMsg("Start Record failed: nRet {0:x8}", TestnRet);
                }

                // ch:开启抓图 | en:start grab
                TestnRet = m_MyCamera.MV_CC_StartGrabbing_NET();
                if (MyCamera.MV_OK != TestnRet) {
                    ShowErrorMsg("Start grabbing failed:{0:x8}", TestnRet);
                }

                g_bExit = false;
                hReceiveImageThreadHandle = new Thread(ReceiveImageWorkThread);
                hReceiveImageThreadHandle.Start(m_MyCamera);
            } 
            catch (Exception ex) {
                throw  ex;
            }
        }
        #endregion

        [DriverHandler("SavePicture")]
        [Param("Index", DataType.Int32, 1, Description = "Index")]
        [Param("ExposureTime", DataType.Int32, 100000, Description = "ExposureTime")]
        public IDriverHandlerResult SavePicture(ParamValue Index, ParamValue ExposureTime) {
            
            try {
                
                var exposureTime = int.Parse(ExposureTime);
                var index = int.Parse(Index);
                var path = "";

                SetParameter(exposureTime);
                GetPicture();
                SaveImage(index,ref path);

                if (string.IsNullOrEmpty(path)) { 
                    return new DriverHandlerResult(false, $"保存图片失败");
                }


                return new DriverHandlerResult(true, path);
            } catch (Exception ex) {

                return new DriverHandlerResult(false, $"保存图片错误：{ex}");
            }
        }

        [DriverHandler("StartRecord")]
        [Param("Path", DataType.String, @"E:\Image\Temp\1.avi", Description = "Index")]
        [Param("ExposureTime", DataType.Int32, 100000, Description = "ExposureTime")]
        public IDriverHandlerResult StartRecord(ParamValue Path, ParamValue ExposureTime) {

            try {

                var exposureTime = int.Parse(ExposureTime);

                if (File.Exists(Path)) {
                    File.Delete(Path);
                }

                StartRecord(exposureTime, Path);

                return new DriverHandlerResult(true, "开始录像");
            } 
            catch (Exception ex) {

                return new DriverHandlerResult(false, $"保存图片错误：{ex}");
            }
        }

        [DriverHandler("EndRecord")]
        public IDriverHandlerResult EndRecord() {
            try {

                if (!g_bExit && hReceiveImageThreadHandle != null) {

                    g_bExit = true;
                    hReceiveImageThreadHandle.Join();

                    // ch:停止抓图 | en:Stop grab image
                    var TestnRet = m_MyCamera.MV_CC_StopGrabbing_NET();
                    if (MyCamera.MV_OK != TestnRet) {
                        ShowErrorMsg("Stop grabbing failed:{0:x8}", TestnRet);
                    }

                    // ch:停止录像 | en:Stop record
                    TestnRet = m_MyCamera.MV_CC_StopRecord_NET();
                    if (MyCamera.MV_OK != TestnRet) {
                        ShowErrorMsg("Stop Record failed:{0:x8}", TestnRet);
                    }

                    // ch:关闭设备 | en:Close device
                    //CloseCamera();

                }

                return new DriverHandlerResult(true, $"停止录像成功");
            } 
            catch (Exception ex) {
                return new DriverHandlerResult(false, $"停止录像错误：{ex}");
            }
        }
    }
}
