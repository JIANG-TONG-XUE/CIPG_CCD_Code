using Advantech.Adam;
using EvtApp.Controller.Bus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller.Drivers {
    
    [Bean(Type = typeof(IDeviceDriver), Name = "Adam6217Driver", LifeTime = LifeTime.Transient)]
    [Param("Resource", DataType.String, "192.168.1.5:502", Description = "Socket tcp connection resource")]
    public class Adam6217Driver: DeviceDriver {
        
        private AdamSocket adamModbus = new AdamSocket();
        private Adam6000Type m_Adam6000Type;
        private int m_iAiTotal;
        private string Resource;
        private string IP = "192.168.1.5";
        private int Port = 502;
        private ushort[] m_byRange = { 0, 0, 0, 0, 0, 0, 0, 0 };
        private float[] Data;

        public Adam6217Driver() {
            base.DriverType = DriverType.Adam6217;
        }

        public override void Initialize(IDriverModel model) {
            base.Initialize(model);
            Resource = model.Param("Resource").Val<string>();
            
            var temp = Resource.Split(':');
            if (temp.Length >= 2) {
                IP = temp[0];
                Port = int.Parse(temp[1]);
            }
        }
        public override void Connect() {
            try {

                adamModbus.Connect(IP, ProtocolType.Tcp, Port);
                adamModbus.AdamSeriesType = AdamType.Adam6200;
                m_Adam6000Type = Adam6000Type.Adam6217;
                m_iAiTotal = AnalogInput.GetChannelTotal(m_Adam6000Type);

            } catch (Exception ex) {
                
                Log.LogError($"Adam6217Driver Connect Error,{ex}");
                throw ex;
            }
        }
        public override void Disconnect() {
            try {
                adamModbus.Disconnect();
            } catch (Exception ex) {
                Log.LogError($"EvtDriver Disconnect Error,{ex}");
            }
        }
        public override void Dispose() {
            try {
                //Do Nothing
            } catch (Exception ex) {
                Log.LogError($"EvtDriver Dispose Error,{ex}");
            }
        }
        public override void EmcStop() { 
            //Do Nothing
        }

        [DriverHandler("GetData")]
        [Param("Channel", DataType.Int32, 2, Description = "Get Data")]
        [Param("Value", DataType.Double, 80.35, Description = "Get Data")]
        public IDriverHandlerResult GetData(ParamValue Channel, ParamValue Value) {
            int iStart = 1;
            int iIdx = 0;
            int[] iData;
            float[] fValue = new float[m_iAiTotal];
            int i_iChannel = 0;
            ushort usRange;
            float num = 0;
            var Data1 = new double[8];


            try {

                //重新连接
                adamModbus.Disconnect();
                adamModbus.Connect(IP, ProtocolType.Tcp, Port);

                var channel = int.Parse(Channel);
                if (channel >= 0 && channel < 8) {
                    for (int i = 0; i < 8; i++) {
                        adamModbus.AnalogInput().GetInputRange(i_iChannel, out usRange);
                        m_byRange[i_iChannel] = usRange;
                        i_iChannel++;
                    }
                    if (adamModbus.Modbus().ReadInputRegs(iStart, m_iAiTotal, out iData)) {
                        for (iIdx = 0; iIdx < m_iAiTotal; iIdx++) {
                            fValue[iIdx] = AnalogInput.GetScaledValue(
                                m_Adam6000Type, m_byRange[iIdx], (ushort)iData[iIdx]);
                            Data = fValue;
                        }

                        //数据处理
                        for (int i = 0; i < 8; i++) {
                            num = Data[i];
                            Data1[i] = Math.Round(num, 3);
                        }

                        //var covertdata = Data1[channel] * 32 - 80.288;
                        Value.Val(Data1[channel]);

                        return new DriverHandlerResult(true, $"Value:{Value}");
                    }

                    return new DriverHandlerResult(false, Value);
                } 
                else {

                    return new DriverHandlerResult(false, $"选择通道不在范围内");
                }

            } catch (Exception ex) {

                return new DriverHandlerResult(false, $"异常报错：{ex}");
            }
        }
    }
}
