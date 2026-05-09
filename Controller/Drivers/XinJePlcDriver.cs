using EvtApp.Controller.Bus;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller.Drivers
{
    [Bean(Type = typeof(IDeviceDriver), Name = "XinJePlcDriver", LifeTime = LifeTime.Transient)]
    [Param("Port", DataType.String, "COM1", Description = "serial port name")]
    [Param("BaudRate", DataType.Int32, 9600, Description = "serial port communication baudrate")]
    [Param("UnitCode", DataType.Int32, 1, "modbus device unit code")]
    [Param("Encode", DataType.String, "utf-8", "string encoding format")]
    [Param("Timeout", DataType.Int32, 1500, Description = "modbus command response read timeout(ms)")]
    public class XinJePlcDriver : DeviceDriver
    {
        private IPlcClient _serialClient;
        private string _port;
        private int _baudrate;
        private int _unitCode;
        private Encoding _encode;

        public XinJePlcDriver()
        {
            base.DriverType = DriverType.EvtServer;
        }

        public override void Initialize(IDriverModel model)
        {
            base.Initialize(model);
            _port = model.Param("Port").Val<string>();
            _baudrate = model.Param("BaudRate").Val<int>();
            _unitCode = model.Param("UnitCode").Val<int>();
            _encode = Encoding.GetEncoding(model.Param("Encode").Val<string>());
            int _timeout = model.Param("Timeout");
            _serialClient = new ModbusRtuClient(_port, _baudrate, _unitCode, 8, StopBits.One, Parity.Even, "utf-8", _timeout);
        }
        public override void Connect()
        {
            try
            {
                this._serialClient?.Disconnect();
                this._serialClient?.Connect();
                if (!_serialClient.Connected)
                {
                    throw new Exception($"XinJePlcDriver  connect fail, {_port}:{_unitCode}");
                }
                Connected = true;
            }
            catch (Exception ex)
            {
                Log.LogError($"XinJePlcDriver Connect Error,{ex}");
                throw ex;
            }
        }
        public override void Disconnect()
        {
            try
            {
                this._serialClient?.Disconnect();
                Connected = false;
            }
            catch (Exception ex)
            {
                Log.LogError($"XinJePlcDriver Disconnect Error,{ex}");
            }
        }
        public override void Dispose()
        {
            try
            {
                //Do Nothing
            }
            catch (Exception ex)
            {
                Log.LogError($"XinJePlcDriver Dispose Error,{ex}");
            }
        }
        public override void EmcStop()
        {
            //Do Nothing
        }

        [DriverHandler("WirteRegister")]
        [Param("Address", DataType.String, "72")]
        [Param("Value", DataType.Int16, 1)]
        public IDriverHandlerResult WirteRegister(ParamValue Address, ParamValue Value)
        {
            try
            {
                var resultCh = new PlcChannel($"I{Address}", short.Parse(Value.Value), false);
                var request = this._serialClient.Write(resultCh);

                return new DriverHandlerResult(request.Success, request.Message);
            }
            catch (Exception ex)
            {

                Log.LogError($"WirteRegister: {ex}");
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("ReadRegister")]
        [Param("Address", DataType.String, "70")]
        public IDriverHandlerResult ReadRegister(ParamValue Address)
        {
            try
            {
                var resultCh = new PlcChannel($"H{Address}", (short)0, false);
                var request = this._serialClient.Read(resultCh);
                var result = resultCh.Val<short>();

                return new DriverHandlerResult(request.Success, result.ToString());
            }
            catch (Exception ex)
            {

                Log.LogError($"ReadRegister: {ex}");
                return new DriverHandlerResult(false, $"{ex}");
            }
        }
    }
}
