using EvtApp.Controller.Bus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller.Drivers {
    [Bean(Type = typeof(IDeviceDriver), Name = "StationFeedingDriver", LifeTime = LifeTime.Transient)]
    [Param("LastStationResource", DataType.String, "192.168.1.1:502:255", Description = "Tcp/Ip connection resource")]
    [Param("NextStationResource", DataType.String, "192.168.1.1:502:255", Description = "Tcp/Ip connection resource")]
    [Param("Timeout", DataType.Int32, 1500, Description = "Tcp/Ip timeout(ms)")]
    public class StationFeedingDriver : DeviceDriver {
        private string _lastresource;
        private string _nextresource;
        private IPlcClient _lCLient;
        private IPlcClient _nCLient;

        public StationFeedingDriver() {
            base.DriverType = DriverType.TcpIp;
        }

        public override void Initialize(IDriverModel model) {
            base.Initialize(model);

            _lastresource = model.Param("LastStationResource");
            _nextresource = model.Param("NextStationResource");
            int timeout = model.Param("Timeout");

            if (!string.IsNullOrEmpty(_lastresource)) {
                _lCLient = new TcpSocket(_lastresource, timeout);
            }
            if (!string.IsNullOrEmpty(_nextresource)) {
                _nCLient = new TcpSocket(_nextresource, timeout);
            }
        }

        public override void Connect() {

            if (_lCLient != null) {
                this._lCLient?.Disconnect();
                this._lCLient?.Connect();
                Log.LogInfo($"{_lastresource}, {Name} connected, {_lastresource}");
            }

            if (_lCLient != null) {
                this._nCLient?.Disconnect();
                this._nCLient?.Connect();
                Log.LogInfo($"{_nextresource}, {Name} connected, {_nextresource}");
            }

            this.Connected = true;
        }

        public override void Disconnect() {
            try {
                this._lCLient?.Disconnect();
                this._nCLient?.Disconnect();
                Log.LogInfo($"{_lastresource}{_nextresource}, {Name} disconnected");
            } catch (Exception except) {
                Log.LogError($"{_lastresource}{_nextresource}, {Name} disconnect with error:{except}");
            }


            this.Connected = false;
        }

        public override void Dispose() {
            try {
                this.Disconnect();
                this._lCLient = null;
                this._nCLient = null;
            } catch (Exception except) {
                Log.LogError($"{_lastresource}{_nextresource} driver dispose fail:{except}");
            }
        }
        public override void EmcStop() {
            //Do Nothing
        }

        //[DriverHandler("SyncStat")]
        //[Param("Data", DataType.String, "", Description = "Read register data mapping")]
        //public IDriverHandlerResult SyncStat(ParamValue command) {

        //}

        //[DriverHandler("Write")]
        //[Param("Data", DataType.String, 0, Description = "Write register data mapping")]
        //public IDriverHandlerResult WriteNext(ParamValue command) {

        //}
    }
}
