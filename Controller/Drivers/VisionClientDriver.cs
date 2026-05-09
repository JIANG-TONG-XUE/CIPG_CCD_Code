using EvtApp.Controller.Bus;
using System;
using System.Text;

namespace EvtApp.Controller.Drivers {

    [Bean(Type = typeof(IDeviceDriver), Name = "VisionClientDriver", LifeTime = LifeTime.Transient)]
    [Param("Resource", DataType.String, "192.168.11.6:23", Description = "Socket tcp connection resource")]
    [Param("Timeout", DataType.Int32, 1500, Description = "modbus command response read timeout(ms)")]
    
    public class VisionClientDriver : DeviceDriver {
        private static string _resource;
        private static int _timeout = 0;
        private static TcpSocket _Client;

        public VisionClientDriver()
        {
            base.DriverType = DriverType.TcpIp;
        }
        public override void Initialize(IDriverModel model)
        {
            
            base.Initialize(model);
            _resource = model.Param("Resource");
            _timeout = model.Param("Timeout");
        }
        public override void Connect()
        {
            try
            {
                if (_Client == null) {
                    _Client = new TcpSocket(_resource, _timeout);
                }
                
                _Client?.Disconnect();
                _Client?.Connect();
                this.Connected = _Client.Connected;

                Log.LogInfo($"{_resource}, {Name} connected, {_resource}");

            }
            catch (Exception ex)
            {
                this.Connected = false;
                Log.LogInfo($"{_resource}, {Name} connected  {_resource} Failed: {ex}");
                throw ex;
            }
        }
        public override void Disconnect()
        {
            try
            {
                _Client?.Disconnect();
                Log.LogInfo($"{_resource}, {Name} disconnected");
            }
            catch (Exception except)
            {
                Log.LogError($"{_resource}, {Name} disconnect with error:{except}");
            }
            this.Connected = false;
        }
        public override void Dispose()
        {
            try
            {
                this.Disconnect();
            }
            catch (Exception except)
            {
                Log.LogError($"{_resource} driver dispose fail:{except}");
            }
        }
        public override void EmcStop() {
            //Do Nothing
        }

        #region Driver
        [DriverHandler("LoginCognex")]
        [Param("Command", DataType.String, "admin", Description = "The Command of CognexCamera")]
        public IDriverHandlerResult LoginCognex(ParamValue Command)
        {
            try
            {
                _Client?.Disconnect();
                _Client?.Connect();

                var user = Command + "\r\n";
                var writechannel = new PlcChannel(new ParamValue("User", user));
                var ret = _Client.Read(writechannel);
                if (!writechannel.Value.Contains("Password: ")) {
                    
                    return new DriverHandlerResult(false, $"Login Failed! ---> {writechannel}");
                }

                writechannel = new PlcChannel(new ParamValue("Password", "\r\n"));
                ret = _Client.Read(writechannel);
                if (!writechannel.Value.Contains("User Logged In")) {

                    return new DriverHandlerResult(false, $"Login Failed! ---> {writechannel}");
                }

                return new DriverHandlerResult(true, $"Login Success! ---> {writechannel}");
            }
            catch (Exception ex)
            {
                Log.LogError($"发送康耐视报错：{ex}");
                return new DriverHandlerResult(false, $"Get Failed {ex}!");
            }
        }

        [DriverHandler("VisionGuideSwitch")]
        [Param("Command", DataType.String, "1", Description = "The Command of CognexCamera")]
        public IDriverHandlerResult VisionGuideSwitch(ParamValue Command) {
            try {

                var cmd = $"SIC004{Command}\r\n";
                var writechannel = new PlcChannel(new ParamValue("Cmd", cmd));
                var ret = _Client.Read(writechannel);
                if (!writechannel.Value.Contains("1")) {
                    return new DriverHandlerResult(false, $"VisionGuideSwitch Failed! ---> {writechannel}");
                }

                return new DriverHandlerResult(true, $"VisionGuideSwitch Success! ---> {writechannel}");
            } catch (Exception ex) {
                Log.LogError($"发送康耐视报错：{ex}");
                return new DriverHandlerResult(false, $"Get Failed {ex}!");
            }
        }

        [DriverHandler("Trigger")]
        [Param("Command", DataType.String, "SW8", Description = "The Command of CognexCamera")]
        public IDriverHandlerResult Trigger(ParamValue Command) {
            try {

                var cmd = Command + "\r\n";
                var writechannel = new PlcChannel(new ParamValue("Cmd", cmd));
                var ret = _Client.Read(writechannel);
                if (!writechannel.Value.Contains("1")) {
                    return new DriverHandlerResult(false, $"Trigger Failed! ---> {writechannel}");
                }
                
                return new DriverHandlerResult(true, $"Trigger Success! ---> {writechannel}");
            } catch (Exception ex) {
                Log.LogError($"发送康耐视报错：{ex}");
                return new DriverHandlerResult(false, $"Get Failed {ex}!");
            }
        }

        [DriverHandler("GetOffset")]
        [Param("Command", DataType.String, "GVC005", Description = "The Command of CognexCamera")]
        [Param("XOffset", DataType.String, "11.0", Description = "The XOffset of CognexCamera")]
        [Param("YOffset", DataType.String, "12.0", Description = "The YOffset of CognexCamera")]
        [Param("AOffset", DataType.String, "13.0", Description = "The AOffset of CognexCamera")]
        public IDriverHandlerResult GetOffset(ParamValue Command, ParamValue XOffset, ParamValue YOffset, ParamValue AOffset) {
            try {

                var cmd = Command + "\r\n";
                var writechannel = new PlcChannel(new ParamValue("Cmd", cmd));
                var ret = _Client.Read(writechannel);

                string[] dataStrs = writechannel.Value.Split(',');
                if (dataStrs.Length == 5) {
                    var X = Convert.ToDouble(dataStrs[2]);
                    var Y = Convert.ToDouble(dataStrs[3]);
                    var Angle = Convert.ToDouble(dataStrs[4]);
                    
                    XOffset.Val(X.ToString());
                    YOffset.Val(Y.ToString());
                    AOffset.Val(Angle.ToString());

                    return new DriverHandlerResult(true, $"GetOffset Succeed! ---> XOffset:{XOffset};" +
                        $"YOffset:{YOffset};AOffset:{AOffset};");
                }

                return new DriverHandlerResult(false, $"GetOffset Failed! ---> {writechannel}");
            } catch (Exception ex) {
                Log.LogError($"发送康耐视报错：{ex}");
                return new DriverHandlerResult(false, $"Get Failed {ex}!");
            }
        }
        
        #endregion
    }
}

