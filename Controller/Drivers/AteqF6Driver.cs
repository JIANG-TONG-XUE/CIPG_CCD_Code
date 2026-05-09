using EvtApp.Controller.Bus;
using EvtApp.modle.Atfeq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EvtApp.Controller.Drivers {

    [Bean(Type = typeof(IDeviceDriver), Name = "AteqF6Driver", LifeTime = LifeTime.Transient)]
    [Param("Port", DataType.String, "COM1", Description = "serial port name")]
    [Param("BaudRate", DataType.Int32, 9600, Description = "serial port communication baudrate")]
    [Param("UnitCode", DataType.Int32, 1, "modbus device unit code")]
    [Param("Encode", DataType.String, "utf-8", "string encoding format")]
    [Param("Timeout", DataType.Int32, 1500, Description = "modbus command response read timeout(ms)")]
    public class AteqF6Driver : DeviceDriver {

        private IPlcClient _serialClient;
        private string _port;
        private int _baudrate;
        private int _unitCode;
        private Encoding _encode;
        private double _refleak = -40.0;

        public AteqF6Driver() {
            
            base.DriverType = DriverType.Atfeq;
        }

        public override void Initialize(IDriverModel model) {
            
            base.Initialize(model);

            _port = model.Param("Port").Val<string>();
            _baudrate = model.Param("BaudRate").Val<int>();
            _unitCode = model.Param("UnitCode").Val<int>();
            _encode = Encoding.GetEncoding(model.Param("Encode").Val<string>());
            int _timeout = model.Param("Timeout");

            _serialClient = new ModbusRtuClient(_port, _baudrate, _unitCode, 8, StopBits.One, Parity.Even , "utf-8", _timeout);
        }
        public override void Connect() {
            
            try {

                this._serialClient?.Disconnect();
                this._serialClient?.Connect();
                if (!_serialClient.Connected) {
                    throw new Exception($"AteqF6Driver tester {Name} connect fail, {_port}:{_unitCode}");
                }
                Connected = true;
            } 
            catch (Exception ex) {

                Log.LogError($"AteqF6Driver Connect Error,{ex}");
                throw ex;
            }
        }
        public override void Disconnect() {
            try {

                this._serialClient?.Disconnect();
                Connected = false;
            } 
            catch (Exception ex) {
                Log.LogError($"AteqF6Driver Disconnect Error,{ex}");
            }
        }
        public override void Dispose() {
            try {
                
                //Do Nothing
            } 
            catch (Exception ex) {
                Log.LogError($"AteqF6Driver Dispose Error,{ex}");
            }
        }
        public override void EmcStop() {

            //Do Nothing
        }


        #region driver handler
        [DriverHandler("SetProgramParam")]
        [Param("TestProgram", DataType.Int16, 1, Description = "test program sequence, must be 1 to 15")]
        [Param("PressureValue", DataType.Int32, 250, Description = "fill pressure value")]
        [Param("PressureMax", DataType.Int32, 253, Description = "fill pressure max value")]
        [Param("PressureMin", DataType.Int32, 247, Description = "fill pressure min value")]
        [Param("PressureUnit", DataType.String, "kpa", Description = "pressure unit, pa, kpa, mpa")]
        [Param("LeakValue", DataType.Int32, 160, Description = "test pressure leak max value")]
        [Param("RefLeakValue", DataType.Int32, 40, Description = "test pressure leak max value")]
        [Param("LeakUnit", DataType.String, "pa", Description = "test pressure leak value unit, pa, kpa, mpa")]
        public IDriverHandlerResult SetProgramParam(ParamValue program, ParamValue pressure, ParamValue pressureMax, 
            ParamValue pressureMin, ParamValue pressureUnit, ParamValue leakValue, ParamValue refleakValue, ParamValue leakUnit) {
            
            try {
                
                var programCh = new PlcChannel("H12292", short.Parse(program) - 1, true);
                var pressureUnitCh = new PlcChannel("H24629", GetUnitValue(pressureUnit), true);
                var leakUnitCh = new PlcChannel("H24703", GetUnitValue(leakUnit), true);
                
                var pressurech = new PlcChannel("H24642", int.Parse(pressure), true);
                var pressureMaxCh = new PlcChannel("H24627", int.Parse(pressureMax), true);
                var pressureMinCh = new PlcChannel("H24626", int.Parse(pressureMin), true);
                var leakValueCh = new PlcChannel("H24636", int.Parse(leakValue), true);
                var leakRefCh = new PlcChannel("H24638", int.Parse(refleakValue), true);

                _refleak = 1000.0;
                _refleak = (0 - int.Parse(refleakValue))/ _refleak;

                var result = this._serialClient.Write(programCh, pressureUnitCh, leakUnitCh, pressureMaxCh, pressurech, pressureMinCh, leakValueCh, leakRefCh);
                Log.LogInfo($"program {program} test params setted\nfill pressure params {pressureMin},{pressure},{pressureMax},{pressureUnit}\nleak test params {leakValue},{leakUnit}");
                return new DriverHandlerResult(true, result.Message);
            } 
            catch (Exception ex) {

                try
                {
                    var programCh = new PlcChannel("H12292", short.Parse(program) - 1, true);
                    var pressureUnitCh = new PlcChannel("H24629", GetUnitValue(pressureUnit), true);
                    var leakUnitCh = new PlcChannel("H24703", GetUnitValue(leakUnit), true);

                    var pressurech = new PlcChannel("H24642", int.Parse(pressure), true);
                    var pressureMaxCh = new PlcChannel("H24627", int.Parse(pressureMax), true);
                    var pressureMinCh = new PlcChannel("H24626", int.Parse(pressureMin), true);
                    var leakValueCh = new PlcChannel("H24636", int.Parse(leakValue), true);
                    var leakRefCh = new PlcChannel("H24638", int.Parse(refleakValue), true);

                    _refleak = 1000.0;
                    _refleak = (0 - int.Parse(refleakValue)) / _refleak;

                    var result = this._serialClient.Write(programCh, pressureUnitCh, leakUnitCh, pressureMinCh, pressureMaxCh, pressurech, leakValueCh, leakRefCh);
                    Log.LogDebug($"program {program} test params setted\nfill pressure params {pressureMin},{pressure},{pressureMax},{pressureUnit}\nleak test params {leakValue},{leakUnit}");
                }
                catch (Exception e) { 
                
                }

                Log.LogError($"SetProgramParam: {ex}");

                return new DriverHandlerResult(false, $"{ex}");
            }
        }


        [DriverHandler("SetCycleParam")]
        [Param("TestProgram", DataType.Int16, 1, Description = "test program sequence, must be 1 to 15")]
        [Param("FillTime", DataType.Int32, 10, Description = "air fill time(s)")]
        [Param("HoldTime", DataType.Int32, 30, Description = "pressure hold time(s)")]
        [Param("TestTime", DataType.Int32, 60, Description = "leak test time(s)")]
        [Param("DumpTime", DataType.Int32, 2, Description = "pressure release time(s)")]
        public IDriverHandlerResult SetCycleParam(ParamValue program, ParamValue fillTime, ParamValue holdTime, ParamValue testTime, ParamValue dumpTime) {
            try {

                
                var programCh = new PlcChannel("H12292", short.Parse(program) - 1, true);
                var fillTimech = new PlcChannel("H24577", int.Parse(fillTime), true);
                var holdTimeCh = new PlcChannel("H24578", int.Parse(holdTime), true);
                var testTimeCh = new PlcChannel("H24579", int.Parse(testTime), true);
                var dumpTimeCh = new PlcChannel("H24585", int.Parse(dumpTime), true);

                var result = this._serialClient.Write(programCh, dumpTimeCh, fillTimech, holdTimeCh, testTimeCh);
                Log.LogDebug($"program {program} cycle params setted\nFillTime:{fillTime}, HoldTime:{holdTime}, TestTime:{testTime}, DumpTime:{dumpTime}");
                
                return new DriverHandlerResult(true, result.Message);
            }
            catch (Exception ex) {

                Log.LogError($"SetCycleParam: {ex}");
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("SetSizeparams")]
        [Param("TestProgram", DataType.Int16, 1, Description = "test program sequence, must be 1 to 15")]
        [Param("Size", DataType.Int16, 2, Description = "pressure release time(s)")]
        public IDriverHandlerResult SetSizeparams(ParamValue program,  ParamValue size)
        {
            try
            {

                var programCh = new PlcChannel("H12292", short.Parse(program) - 1, true); 

                //容积单位 cm3
                var sizeUint = new PlcChannel("H8353", 56000, true);

                //容积体积
                var sizeCh = new PlcChannel("H8212", int.Parse(size), true);
              
                //下发指令
                var result = this._serialClient.Write(programCh,sizeUint, sizeCh);

                return new DriverHandlerResult(result.Success, result.Message);
            }
            catch (Exception ex)
            {

                Log.LogError($"SetCycleParam: {ex}");
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("StartCycle")]
        [Param("TestProgram", DataType.Int16, 1, Description = "test program sequence, must be 1 to 15")]
        public IDriverHandlerResult StartCycle(ParamValue program) {
            
            try {

                var programCh = new PlcChannel("H512", (short)(short.Parse(program) - 1), true);
                var startCh = new PlcChannel("C1", (short)255, true);
                var request = this._serialClient.Write(programCh, startCh);
                Log.LogDebug($"test cycle started with program {program}");
                return new DriverHandlerResult(request.Success, request.Message);
            }
            catch (Exception ex) {

                Log.LogDebug($"StartCycle: {ex}");
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("StopCycle")]
        public IDriverHandlerResult StopCycle() {
            try {
                var stopCh = new PlcChannel("C0", (short)255, true);
                var request = this._serialClient.Write(stopCh);
                return new DriverHandlerResult(request.Success, request.Message);
            } 
            catch (Exception ex) {

                Log.LogDebug($"StopCycle: {ex}");
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("IsFinished")]
        public IDriverHandlerResult IsFinished() {
            try {
                var resultCh = new PlcChannel("H8708", (short)0, true);
                var request = this._serialClient.Read(resultCh);
                var result = resultCh.Val<short>() & 0x002F;
                if (result >= 0x20) {
                    return new DriverHandlerResult(true, request.Message);
                } else {
                    return new DriverHandlerResult(false, request.Message);
                }
            } 
            catch (Exception ex) {

                Log.LogDebug($"IsFinished: {ex}");
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("LoadTestItemResult")]
        [Param("ItemName", DataType.String, "PressureFill", Description = "name of test item, only PressureFill or LeakTest")]
        public IDriverHandlerResult LoadTestItemResult(ParamValue itemName) {
            try {

                double dunit = 1000.0;
                var resultCh = new PlcChannel("H8963", (short)0, true);
                var testItem = new TestItemModel() { ItemName = itemName };
                if (itemName == "PressureFill") {
                    
                    var pressureCh = new PlcChannel("H8965", 0, true);
                    var pressureMinCh = new PlcChannel("H8242", 0, true);
                    var pressureMaxCh = new PlcChannel("H8243", 0, true);
                    var pressureUnitCh = new PlcChannel("H8245", 0, true);
                    this._serialClient.Read(resultCh, pressureCh, pressureMinCh, pressureMaxCh, pressureUnitCh);

                    testItem.Result = (resultCh.Val<short>() & 0x01) == 1 ? "OK" : "NG";
                    testItem.Value = $"{pressureCh.Val<int>() / dunit}";
                    testItem.LimitMin = $"{pressureMinCh.Val<int>() / dunit}";
                    testItem.LimitMax = $"{pressureMaxCh.Val<int>() / dunit}";
                    testItem.Unit = $"{(Unit)pressureUnitCh.Val<int>()}";
                    testItem.DateTime = $"{DateTime.Now:yyyyMMddHHmmss}";

                } 
                else if (itemName == "LeakTest") {

                    var leakValueCh = new PlcChannel("H8969", 0, true);
                    var leakMaxCh = new PlcChannel("H8252", 0, true);
                    var leakUnitCh = new PlcChannel("H8971", 0, true);
                    this._serialClient.Read(resultCh, leakValueCh, leakMaxCh, leakUnitCh);

                    testItem.Result = (resultCh.Val<short>() & 0x0F) > 1 ? "NG" : "OK";
                    testItem.Value = $"{leakValueCh.Val<int>() / dunit}";
                    testItem.LimitMin = $"{_refleak}";
                    testItem.LimitMax = $"{leakMaxCh.Val<int>() / dunit}";
                    testItem.Unit = $"{(Unit)leakUnitCh.Val<int>()}";
                    testItem.DateTime = $"{DateTime.Now:yyyyMMddHHmmss}";

                } 
                else {
                    throw new ArgumentException($"test item {itemName} invalid");
                }

                return new DriverHandlerResult(true, JsonConvert.SerializeObject(testItem));
            } catch (Exception ex) {

                Log.LogDebug($"LoadTestItemResult: {ex}");
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        #endregion

        private int GetUnitValue(string unit) {

            return (int)Enum.Parse(typeof(Unit), unit, true);
        }

        private enum Unit {

            MlMin = 51000,
            Pa = 6000,
            Kpa = 12000,
            Mpa = 15000
        }
    }

}
