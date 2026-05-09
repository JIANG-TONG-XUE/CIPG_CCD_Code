using EvtApp.Controller.Bus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller.Drivers {
    [Bean(Type = typeof(IDeviceDriver), Name = "NiVisionDriver", LifeTime = LifeTime.Transient)]
    [Param("Resource", DataType.String, "192.168.1.10:640", Description = "Socket tcp connection resource")]
    public class NiVisionDriver : DeviceDriver {

        private static string Resource;
        private static TcpSocket _Client;

        public NiVisionDriver() {
            base.DriverType = DriverType.Undefine;
        }

        public override void Initialize(IDriverModel model) {
            base.Initialize(model);
            Resource = model.Param("Resource").Val<string>();
        }

        public override void Connect() {
            try {
                
                if (_Client == null) {
                    _Client = new TcpSocket(Resource);
                }

                _Client?.Disconnect();
                _Client?.Connect();
                this.Connected = _Client.Connected;
            } catch (Exception ex) {
                Log.LogError($"EvtDriver Connect Error,{ex}");
            }
        }
        public override void Disconnect() {
            try {
                
                _Client?.Disconnect();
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

        #region Drivers

        [DriverHandler("SendCheck")]
        [Param("Command", DataType.String, "10.90.90.0001236L,", Description = "Send Check To Ni")]
        public IDriverHandlerResult SendCheck(ParamValue command) {
            try {
                var cmd = new PlcChannel(command);
                var msg = _Client.Read(cmd);

                return new DriverHandlerResult(true, $"SendCheck Success {cmd.Value}!");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, ex.ToString());
            }
        }
        #endregion
    }
}
