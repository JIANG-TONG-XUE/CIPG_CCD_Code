using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller.Drivers {

    [Bean(Type = typeof(IDeviceDriver), Name = "IPCServerDriver", LifeTime = LifeTime.Transient)]
    [Param("Port", DataType.Int32, 1500, Description = "Listen Port")]
    public class IPCServerDriver : DeviceDriver {
        public IPCServerDriver() {
            base.DriverType = DriverType.Controller;
        }

        public override void Initialize(IDriverModel model) {
            base.Initialize(model);
        }

        public override void Connect() {
            try {


            } catch (Exception ex) {

                Log.LogError($"IPCServerDriver Connect Error,{ex}");
                throw ex;
            }
        }
        
        public override void Disconnect() {
            try {

            } catch (Exception ex) {
                Log.LogError($"IPCServerDriver Disconnect Error,{ex}");
            }
        }
        
        public override void Dispose() {
            try {
                //Do Nothing
            } catch (Exception ex) {
                Log.LogError($"IPCServerDriver Dispose Error,{ex}");
            }
        }

        public override void EmcStop() {
            //Do Nothing
        }
    }
}
