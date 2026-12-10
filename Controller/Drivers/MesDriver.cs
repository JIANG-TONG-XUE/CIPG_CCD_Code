using EvtApp.modle.AOI;
using EvtApp.modle.Atfeq;
using EvtApp.Tools;
using hzevt.Public.Base;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Sunny.UI.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core.Metadata.Edm;
using System.Linq;
using System.Net.Http;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Drivers {

    [Bean(Type = typeof(IDeviceDriver), Name = "MesDriver", LifeTime = LifeTime.Transient)]
    [Param("UrlBase", DataType.String, "http://192.168.102.114:8090/actionapi/MesFrameWork/", Description = "Mes connection resource")]
    public class MesDriver : DeviceDriver
    {

        public string UrlBase = "http://192.168.102.114:8090/actionapi/MesFrameWork/";
        public bool connect = false;    
        public MES.MesFrameWorkSoapClient WebServer = new MES.MesFrameWorkSoapClient("MesFrameWorkSoap");

        private int _retryInterval = 10;
        private int _retryTimes = 3;
        private List<string[]> upload_datas = new List<string[]>();

        public MesDriver() {
            base.DriverType = DriverType.MesServer;
        }

        public override void Initialize(IDriverModel model) {
            base.Initialize(model);
            this.UrlBase = model.Param("UrlBase").Val<string>();
        }
        public override void Connect() {
            try {
                connect = true;
            } catch (Exception ex) {
                Log.LogError($"EvtDriver Connect Error,{ex}");
            }
        }
        public override void Disconnect() {
            try {
                connect = false;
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

        [DriverHandler("Test_Upload_Lable", "一厂使用")]
        [Param("data", DataType.String, " ")]
        public IDriverHandlerResult Test_Upload_Lable(ParamValue data)
        {

            string ret = "调用接口失败，上传二维码数据";
            try
            {
                string Url = "http://192.168.105.76:9000/api/DataUpload";
                Log.LogInfo("[测试工程部]方法（DataUpload）请求：" + Url + $"参数：{data}");
                var resstr2 = HttpHelper.HttpPost(Url, data.Value);
                ret = resstr2.Trim('\"').Replace("\\", "");
                Log.LogInfo("[测试工程部]方法（DataUpload）结果：" + ret);

                var ress = JsonConvert.DeserializeObject<ResponseResult>(ret);
                
                return new DriverHandlerResult(ress.Success, ret);
            }
            catch (Exception ex)
            {
                ret += ex.ToString();
                MessageBox.Show("校验二维码规则接口（DataUpload）异常：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }
        }
        [DriverHandler("Test_Upload_Lable2", "二厂使用")]
        [Param("data", DataType.String, " ")]
        public IDriverHandlerResult Test_Upload_Lable2(ParamValue data)
        {

            string ret = "调用接口失败，上传二维码数据";
            try
            {
                string Url = "http://192.168.50.76:9000/api/DataUpload";
                Log.LogInfo("[测试工程部]方法（DataUpload）请求：" + Url + $"参数：{data}");
                var resstr2 = HttpHelper.HttpPost(Url, data.Value);
                ret = resstr2.Trim('\"').Replace("\\", "");
                Log.LogInfo("[测试工程部]方法（DataUpload）结果：" + ret);

                var ress = JsonConvert.DeserializeObject<ResponseResult>(ret);

                return new DriverHandlerResult(ress.Success, ret);
            }
            catch (Exception ex)
            {
                ret += ex.ToString();
                MessageBox.Show("校验二维码规则接口（DataUpload）异常：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }
        }

        [DriverHandler("GetBlacklist", "获取测试黑名单")]
        [Param("process", DataType.String, " ")]
        [Param("sn", DataType.String, " ")]
        public IDriverHandlerResult GetBlacklist(ParamValue process, ParamValue sn)
        {

            string ret = "调用接口失败，获取测试黑名单";
            try
            {
                string Url = $"http://192.168.50.76:9000/api/BlackList/" + process + "/"+ sn;
                Log.LogInfo("[测试工程部]方法（GetBlacklist）请求：" + Url);
                var resstr = HttpHelper.HttpGet(Url,"");
                ret = resstr.Trim('\"').Replace("\\", "");
                Log.LogInfo("[测试工程部]方法（GetBlacklist）结果：" + ret);

                var ress = JsonConvert.DeserializeObject<ResponseResult>(ret);

                return new DriverHandlerResult(ress.Success, ret);
            }
            catch (Exception ex)
            {
                ret += ex.ToString();
                MessageBox.Show("获取测试黑名单（GetBlacklist）异常：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }
        }


        [DriverHandler("UploadTestResult","上传气密数据")]
        [Param("StationCode", DataType.String, "A3A2001", Description = "device identify")]
        [Param("UserAccount", DataType.String, "Operator", Description = "operator identify")]
        [Param("WorkNo", DataType.String, "WORK015877A01", Description = "dut workno")]
        [Param("SerialNo", DataType.String, "V1.0-EVT-22.81.06.00006000002202207180079", Description = "dut serialno")]
        [Param("TestData", DataType.String, "{\"ItemName\":\"Test1\",\"Result\":\"OK\",\"Value\":\"1.0\",\"Unit\":\"Par\",\"LimitMin\":\"0.8\",\"LimitMax\":\"1.2\",\"DateTime\":\"20221211111111\"}", Description = "json object of test item data")]
        public IDriverHandlerResult UploadTestResult(ParamValue stationCode, ParamValue operatorId, 
            ParamValue workNo, ParamValue serialNo, ParamValue testData) {
            int retryCount = 0;
            MES.MesFrameWorkSoapClient WebServerv2 = new MES.MesFrameWorkSoapClient("MesFrameWorkSoap",
                "http://192.168.102.8:8113/MesFrameWork.asmx");

            while (true) {
                
                try {
                    
                    var testItem = JsonConvert.DeserializeObject<TestItemModel>(testData);
                    var items = new string[] {
                        serialNo,workNo,stationCode,
                        testItem.ItemName, testItem.Result,
                        testItem.Value, testItem.Unit,
                        testItem.LimitMax,testItem.LimitMin,
                        testItem.DateTime,
                        operatorId
                    };

                    Log.LogInfo($"mes Upload_TestResult_Data request, {JsonConvert.SerializeObject(items)}");
                    var respText = WebServerv2.Upload_TestResult_Data(new string[][] { items });
                    Log.LogInfo($"mes Upload_TestResult_Data response, {respText}");

                    return new DriverHandlerResult(respText.StartsWith("OK"), respText);
                } catch (Exception except) {

                    if (retryCount >= _retryTimes) {

                        return new DriverHandlerResult(false, $"MES上传异常，接口 Upload_TestResult_Data;{except.Message}");
                    }

                    Task.Delay(_retryInterval).Wait();
                    retryCount++;
                    continue;
                }
            }
        }

        [DriverHandler("IS_WORKSTATION_ROUTE")]
        [Param("SerialNo", DataType.String, "V1.0-EVT-22.81.06.00006000002202207180079", Description = "dut serialno")]
        [Param("StationSN", DataType.String, "JASS01-01", Description = "stationsn")]
        public IDriverHandlerResult IS_WORKSTATION_ROUTE(ParamValue SerialNo, ParamValue StationSN) {
            
            string ret = "调用接口失败，校验产品在该工作中心是否有使能";
            try
            {
                string Url = UrlBase + "IS_WORKSTATION_ROUTE?" + "WORKSTATIONSN=" + StationSN + "&SN=" + SerialNo;
                Log.LogInfo("[WebApi]方法（IS_WORKSTATION_ROUTE）请求：" + Url);
                var resstr2 = HttpHelper.HttpGet(Url, "");
                ret = resstr2.Trim('\"').Replace("\\", "");
                Log.LogInfo("[WebApi]方法（IS_WORKSTATION_ROUTE）结果：" + ret);

            }
            catch (Exception ex)
            {
                ret += ex.ToString();
                MessageBox.Show("MES新接口webapi调用校验产品在该工作中心是否有使能（IS_WORKSTATION_ROUTE）异常：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }

            return new DriverHandlerResult(true, ret);
        }

        [DriverHandler("EVT_GET_MO")]
        [Param("SerialNo", DataType.String, "V1.0-EVT-22.81.06.00006000002202207180079", Description = "dut serialno")]
        public IDriverHandlerResult EVT_GET_MO(ParamValue SerialNo) {
            
            string ret = "调用接口失败，获取制令单号NG";
            try {
                
                string Url = UrlBase + "EVT_GET_MO?" + "SERIALNUMBER=" + SerialNo;
                Log.LogInfo("[WebApi]方法（EVT_GET_MO）请求：" + Url);
                var resstr2 = HttpHelper.HttpGet(Url, "");
                ret = resstr2.Trim('\"').Replace("\\", "");
                Log.LogInfo("[WebApi]方法（EVT_GET_MO）结果：" + ret);
            
            } catch (Exception ex) {
                ret += ex.ToString();
                MessageBox.Show("MES新接口webapi调用制令单号（EVT_GET_MO）异常：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }

            return new DriverHandlerResult(true,ret);
        }

        [DriverHandler("EVT_PASS_CHECK_G2")]
        [Param("StationSN", DataType.String, "JASS01-01", Description = "stationsn")]
        [Param("ModelNo", DataType.String, "null", Description = "modelno")]
        [Param("SerialNo", DataType.String, "V1.0-EVT-22.81.06.00006000002202207180079", Description = "dut serialno")]
        [Param("PersonName", DataType.String, "202102006", Description = "personname")]
        public IDriverHandlerResult EVT_PASS_CHECK_G2(ParamValue StationSN, ParamValue ModelNo, ParamValue SerialNo, ParamValue PersonName ){
            
            string ret = "调用接口失败，校验产品是否可以作业NG";
            try
            {
                string Url = UrlBase + "EVT_PASS_CHECK_G2?" + "WORKSTATION_SN=" + StationSN
                    + "&MO=" + ModelNo
                    + "&SERIALNUMBER=" + SerialNo
                    + "&FIXTURE_SN=" + "null"
                    + "&EMP_NO=" + PersonName;
                Log.LogInfo("[WebApi]方法（EVT_PASS_CHECK_G2）请求：" + Url);
                var resstr2 = HttpHelper.HttpGet(Url, "");
                ret = resstr2.Trim('\"').Replace("\\", "");
                Log.LogInfo("[WebApi]方法（EVT_PASS_CHECK_G2）结果：" + ret);

            }
            catch (Exception ex)
            {
                ret += ex.ToString();
                MessageBox.Show("MES新接口webapi调用校验产品是否可以作业（EVT_PASS_CHECK_G2）异常：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }

            return new DriverHandlerResult(true, ret);
        }

        [DriverHandler("GET_MES_WORKOR_INFO")]
        [Param("MES_USER", DataType.String, "202102006", Description = "MES USER")]
        public IDriverHandlerResult GET_MES_WORKOR_INFO(ParamValue MES_USER) {
            string ret = "调用接口失败，获取员工信息NG";

            try {
                string Url = UrlBase + "GET_MES_WORKOR_INFO?" + "MES_USER=" + MES_USER;
                Log.LogInfo("[WebApi]方法（GET_MES_WORKOR_INFO）请求：" + Url);
                var resstr2 = HttpHelper.HttpGet(Url, "");
                ret = resstr2.Trim('\"').Replace("\\", "");
                Log.LogInfo("[WebApi]方法（GET_MES_WORKOR_INFO）结果：" + ret);

            } catch (Exception ex) {
                ret += ex.ToString();
                MessageBox.Show("MES新接口webapi调用获取员工信息（GET_MES_WORKOR_INFO）异常：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }

            return new DriverHandlerResult(true, ret);
        }

        [DriverHandler("GET_MES_WORKOR_POWER")]
        [Param("MES_USER", DataType.String, "202102006", Description = "MES USER")]
        public IDriverHandlerResult GET_MES_WORKOR_POWER(ParamValue MES_USER) {
            
            string ret = "调用接口失败，获取员工技能NG";

            try {
                string Url = UrlBase + "GET_MES_WORKOR_POWER?" + "MES_USER=" + MES_USER;

                Log.LogInfo("[WebApi]方法（GET_MES_WORKOR_POWER）请求：" + Url);
                var resstr2 = HttpHelper.HttpGet(Url, "");
                ret = resstr2.Trim('\"').Replace("\\", "");
                Log.LogInfo("[WebApi]方法（GET_MES_WORKOR_POWER）结果：" + ret);

            } catch (Exception ex) {
                ret += ex.ToString();
                MessageBox.Show("MES新接口webapi调用获取员工技能（GET_MES_WORKOR_POWER）异常：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }

            return new DriverHandlerResult(true, ret);
        }

        [DriverHandler("SetMESPHOTO")]
        [Param("MES_USER", DataType.String, "202102006", Description = "MES USER")]
        public DriverHandlerResult SetMESPHOTO(ParamValue MES_USER) {
            
            string ret = "调用接口失败，获取员工图片NG";
            try {
                string Url = UrlBase + "SetMESPHOTO?" + "mesuser=" + MES_USER;

                //Log.LogInfo("[WebApi]方法（SetMESPHOTO）请求：" + Url);
                var resstr2 = HttpHelper.HttpGet(Url, "");
                ret = resstr2.Trim('\"').Replace("\\", "");
                //Log.LogInfo("[WebApi]方法（SetMESPHOTO）结果：" + ret);
            } catch (Exception ex) {
                ret += ex.ToString();
                MessageBox.Show("MES新接口webapi调用获取员工图片（SetMESPHOTO）异常：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }

            return new DriverHandlerResult(true, ret);
        }

        [DriverHandler("CheckStationEmp")]
        [Param("MES_USER", DataType.String, "202102006", Description = "MES USER")]
        [Param("PassWord", DataType.String, "123456", Description = "PassWord")]
        [Param("StationSN", DataType.String, "JASS01-01", Description = "StationSN")]
        [Param("ModelNo", DataType.String, "null", Description = "StationSN")]
        public DriverHandlerResult CheckStationEmp(ParamValue MES_USER, ParamValue PassWord, 
            ParamValue StationSN, ParamValue ModelNo) {
            
            string ret = "调用接口失败，校验账户NG";
            try {
                string Url = UrlBase + "CheckStationEmp?" + "EmpNo=" + MES_USER
                + "&PassWord=" + PassWord
                + "&StationSN=" + StationSN
                + "&ModelNo=" + ModelNo;

                Log.LogInfo("[WebApi]方法（CheckStationEmp）请求：" + Url);
                var resstr2 = HttpHelper.HttpGet(Url, "");
                ret = resstr2.Trim('\"').Replace("\\", "");
                Log.LogInfo("[WebApi]方法（CheckStationEmp）结果：" + ret);

            } catch (Exception ex) {
                ret += ex.ToString();
                MessageBox.Show("MES新接口webapi调用获取校验账户密码（CheckStationEmp）异常：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }

            return new DriverHandlerResult(true, ret);
        }

        [DriverHandler("UploadScrewData")]
        [Param("SN", DataType.String, "V1.7-EVT-10.81.07.0000012322004081058", Description = "MES SN")]
        [Param("MO", DataType.String, "AJWORK063822A", Description = "MES Mo")]
        [Param("Station", DataType.String, "JASS09-20", Description = "MES Station")]
        [Param("PointNum", DataType.String, "9", Description = "MES PointNum")]
        [Param("ToolSn", DataType.String, "4.218", Description = "MES ToolSn")]
        [Param("TorqueMax", DataType.String, "2.4", Description = "MES TorqueMax")]
        [Param("TorqueMin", DataType.String, "2", Description = "MES TorqueMin")]
        [Param("Torque", DataType.String, "2.36", Description = "MES Torque")]
        [Param("AngleMax", DataType.String, "100", Description = "MES AngleMax")]
        [Param("AngleMin", DataType.String, "10", Description = "MES AngleMin")]
        [Param("Angle", DataType.String, "75", Description = "MES Angle")]
        [Param("RunDownAngle", DataType.String, "0", Description = "MES RunDownAngle")]
        [Param("Result", DataType.String, "OK", Description = "MES Result")]
        [Param("MesNumber", DataType.String, "201806004", Description = "MES MesNumber")]
        [Param("NuzzleSn", DataType.String, "1", Description = "MES NuzzleSn")]
        [Param("ProName", DataType.String, "MS11", Description = "MES ProName")]
        [Param("DateTime", DataType.String, "20240412051359", Description = "MES ProName")]
        [Param("Pest", DataType.String, "2", Description = "MES ProName")]
        public DriverHandlerResult UploadScrewData(
            ParamValue SN, ParamValue MO,
            ParamValue Station, ParamValue PointNum, 
            ParamValue ToolSn,ParamValue TorqueMax, 
            ParamValue TorqueMin, ParamValue Torque,
            ParamValue AngleMax, ParamValue AngleMin, 
            ParamValue Angle, ParamValue RunDownAngle,
            ParamValue Result, ParamValue MesNumber,
            ParamValue NuzzleSn, ParamValue ProName, 
            ParamValue DateTime, ParamValue Pest
            ) {
            try {
                
                //Step1: Get Data
                string[]  data = new string[] {
                    SN, MO, Station, PointNum, ToolSn, TorqueMax, TorqueMin,
                    "N.m", "0", Torque, AngleMax, AngleMin, "°", RunDownAngle,Angle,
                    Result, MesNumber, DateTime, NuzzleSn,
                    ProName, Pest
                };

                string[][] uploadDatas = { data };

                
                var ret = WebServer.Upload_Screw_Data_New2(uploadDatas,"0");
                Log.LogInfo($"WebServer:{WebServer.Endpoint.Address}(Upload_Screw_Data_New2);{ret}");
                if (ret.Contains("OK"))
                {
                    
                    return new DriverHandlerResult(true, "Record Screw Data Success!!!");
                }

                return new DriverHandlerResult(false, $"{ret}");
            } catch (Exception ex) {

                Log.LogError($"{ex.StackTrace}{ex.Message}");
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("RecordUploadScrewData")]
        [Param("SN", DataType.String, "V1.7-EVT-10.81.07.0000012322004081058", Description = "MES SN")]
        [Param("MO", DataType.String, "AJWORK063822A", Description = "MES Mo")]
        [Param("Station", DataType.String, "JASS09-20", Description = "MES Station")]
        [Param("PointNum", DataType.String, "9", Description = "MES PointNum")]
        [Param("ToolSn", DataType.String, "4.218", Description = "MES ToolSn")]
        [Param("TorqueMax", DataType.String, "2.4", Description = "MES TorqueMax")]
        [Param("TorqueMin", DataType.String, "2", Description = "MES TorqueMin")]
        [Param("Torque", DataType.String, "2.36", Description = "MES Torque")]
        [Param("AngleMax", DataType.String, "100", Description = "MES AngleMax")]
        [Param("AngleMin", DataType.String, "10", Description = "MES AngleMin")]
        [Param("Angle", DataType.String, "75", Description = "MES Angle")]
        [Param("RunDownAngle", DataType.String, "0", Description = "MES RunDownAngle")]
        [Param("Result", DataType.String, "OK", Description = "MES Result")]
        [Param("MesNumber", DataType.String, "201806004", Description = "MES MesNumber")]
        [Param("NuzzleSn", DataType.String, "1", Description = "MES NuzzleSn")]
        [Param("ProName", DataType.String, "MS11", Description = "MES ProName")]
        [Param("DateTime", DataType.String, "20240412051359", Description = "MES ProName")]
        [Param("Pest", DataType.String, "2", Description = "MES ProName")]
        public DriverHandlerResult RecordUploadScrewData(
            ParamValue SN, ParamValue MO,
            ParamValue Station, ParamValue PointNum,
            ParamValue ToolSn, ParamValue TorqueMax,
            ParamValue TorqueMin, ParamValue Torque,
            ParamValue AngleMax, ParamValue AngleMin,
            ParamValue Angle, ParamValue RunDownAngle,
            ParamValue Result, ParamValue MesNumber,
            ParamValue NuzzleSn, ParamValue ProName,
            ParamValue DateTime, ParamValue Pest
            )
        {
            try
            {

                //Step1: Get Data
                string[] data = new string[] {
                    SN, MO, Station, PointNum, ToolSn, TorqueMax, TorqueMin,
                    "N.m", "0", Torque, AngleMax, AngleMin, "°", RunDownAngle,Angle,
                    Result, MesNumber, DateTime, NuzzleSn,
                    ProName, Pest
                };

                upload_datas.Add(data);

                return new DriverHandlerResult(true, "Record Screw Data Success!!!");
            }
            catch (Exception ex)
            {

                Log.LogError($"{ex.StackTrace}{ex.Message}");
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        public DriverHandlerResult UploadRecordUploadScrewData() {

            try
            {
                if (upload_datas.Count > 0) {

                    MES.MesFrameWorkSoapClient WebServerv2 = new MES.MesFrameWorkSoapClient("MesFrameWorkSoap",
                        "http://192.168.102.185:8113/MesFrameWork.asmx");

                    var ret = WebServerv2.Upload_Screw_Data_New2(upload_datas.ToArray(), "0");
                    
                    Log.LogInfo($"上传数据：\n{JsonConvert.SerializeObject(upload_datas)}\n结果：{ret}");
                    if (ret.Contains("OK"))
                    {

                        return new DriverHandlerResult(true, "Upload Record Screw Data Success!!!");
                    }

                    upload_datas.Clear();
                }
                

                return new DriverHandlerResult(false, "No Data!!!");
            }
            catch (Exception ex)
            {

                Log.LogError($"{ex.StackTrace}{ex.Message}");
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("Sn_Pass_Staion")]
        [Param("ModelNo", DataType.String, "null", Description = "modelno")]
        [Param("SerialNo", DataType.String, "V1.0-EVT-22.81.06.00006000002202207180079", Description = "dut serialno")]
        [Param("StationSN", DataType.String, "JASS01-01", Description = "stationsn")]
        [Param("ResultStr", DataType.String, "true", Description = "resultStr")]
        [Param("Ng_Code", DataType.String, "null", Description = "ng_code")]
        [Param("Ng_Info", DataType.String, "null", Description = "ng_info")]
        [Param("PersonName", DataType.String, "202102006", Description = "personname")]
        public IDriverHandlerResult Sn_Pass_Staion(ParamValue ModelNo, ParamValue SerialNo, ParamValue StationSN, 
            ParamValue ResultStr, ParamValue Ng_Code, ParamValue Ng_Info, ParamValue PersonName)
        {
            string ret = "调用接口失败，产品过站NG";
            try
            {
                string Url = UrlBase + "Sn_Pass_Staion?" + "M_MO=" + ModelNo
                + "&M_SN=" + SerialNo
                + "&M_WORKSTATION_SN=" + StationSN
                + "&M_RESULT=" + ResultStr
                + "&M_ERROR_CODE=" + Ng_Code
                + "&M_ERROR_DEC=" + Ng_Info
                + "&M_EMP=" + PersonName;
                Log.LogInfo("[WebApi]方法（Sn_Pass_Staion）请求：" + Url);
                var resstr2 = HttpHelper.HttpGet(Url, "");
                ret = resstr2.Trim('\"').Replace("\\", "");
                Log.LogInfo("[WebApi]方法（Sn_Pass_Staion）结果：" + ret);

            }
            catch (Exception ex)
            {
                ret += ex.ToString();
                MessageBox.Show("MES新接口webapi调用产品过站（Sn_Pass_Staion）异常：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }

            return new DriverHandlerResult(true, ret);
        }

        [DriverHandler("Upload_CCD_Data")]
        [Param("SerialNo", DataType.String, "V1.0-EVT-22.81.06.00006000002202207180079", Description = "dut serialno")]
        [Param("ModelNo", DataType.String, "null", Description = "modelno")]
        [Param("StationSN", DataType.String, "JASS01-01", Description = "stationsn")]
        [Param("TestName", DataType.String, "线激光检测", Description = "testname")]
        [Param("Max", DataType.String, "0", Description = "max")]
        [Param("Min", DataType.String, "0", Description = "min")]
        [Param("Value", DataType.String, "0", Description = "value")]
        [Param("Unit", DataType.String, "mm", Description = "unit")]
        [Param("Result", DataType.String, "true", Description = "result")]
        [Param("PersonName", DataType.String, "202102006", Description = "personname")]
        [Param("Time", DataType.DateTime, "20211210111111", Description = "time")]
        public IDriverHandlerResult Upload_CCD_Data(ParamValue SerialNo, ParamValue ModelNo, ParamValue StationSN, ParamValue TestName,
            ParamValue Max, ParamValue Min, ParamValue Value, ParamValue Unit, ParamValue Result, ParamValue PersonName, ParamValue Time)
        {
            string ret = "调用接口失败，上传CCD检测数据到MESNG";
            try
            {
                string[] uploadData =
                {
                SerialNo,
                ModelNo,
                StationSN,
                TestName,
                Max.ToString(),
                Min.ToString(),
                Value.ToString(),
                Unit,
                Result.ToString(),
                PersonName,
                DateTime.Parse(Time).ToString("yyyyMMddHHmmss")
                };
                string[][] uploadDatas = { uploadData };
                
                var jimCCDdata = new { WORKS = uploadDatas };
                string jimdata = JsonConvert.SerializeObject(jimCCDdata);
                Log.LogInfo("[WebApi]方法（Upload_CCD_Data）请求：" + jimdata);
                var resstr2 = UtilsTools.PostApiToken("http://192.168.102.9:8085/actionapi/MesFrameWork/Upload_CCD_Data", jimdata);
                ret = JsonConvert.SerializeObject(resstr2);
                //var resstr2 = HttpHelper.HttpGet(Url, "");
                //ret = resstr2.Trim('\"').Replace("\\", "");
                Log.LogInfo("[WebApi]方法（Upload_CCD_Data）结果：" + ret);

            }
            catch (Exception ex)
            {
                ret += ex.ToString();
                MessageBox.Show("MES新接口webapi调用产品过站（Upload_CCD_Data）异常：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }

            return new DriverHandlerResult(true, ret);
        }

        [DriverHandler("UploadAirTestResult")]
        [Param("SN", DataType.String, "V1.0-EVT-22.81.06.00006000002202207180079")]
        [Param("Mo", DataType.String, "null")]
        [Param("Station", DataType.String, "JASS01-01")]
        [Param("Result", DataType.String, "OK")]
        [Param("Value", DataType.String, "17")]
        [Param("MaxValue", DataType.String, "20")]
        [Param("MinValue", DataType.String, "-40")]
        [Param("UserNumber", DataType.String, "17")]
        public IDriverHandlerResult UploadAirTestResult(ParamValue SN, ParamValue Mo, ParamValue Station, ParamValue Result,
                ParamValue Value, ParamValue MaxValue, ParamValue MinValue, ParamValue UserNumber) {
            
            string ret = "调用接口失败，上传CCD检测数据到MESNG";
            try {

                string date = DateTime.Now.ToString("yyyyMMddHHmmss");
                Log.LogInfo("上传气密数据");
                string[] data = { SN, Mo, Station, "水道气密测试", Result, Value, "Pa", MaxValue, MinValue, date, UserNumber };
                string[][] datas = { data };
                ret = this.WebServer.Upload_TestResult_Data(datas);

                Log.LogInfo($"上传气密数据{JsonConvert.SerializeObject(datas)}.成功：{ret}");
            } catch (Exception ex) {

                ret += ex.ToString();
                MessageBox.Show("MES新接口webapi调用产品过站（Upload_CCD_Data）异常：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }

            return new DriverHandlerResult(true, ret);
        }

        [DriverHandler("BindRelationSn")]
        [Param("SerialNo", DataType.String, "V1.0-EVT-22.81.06.00006000002202207180079")]
        public DriverHandlerResult BindRelationSn(ParamValue SerialNo) {

            string ret = "调用接口失败，条码转换失败";
            string Url = UrlBase + "GetFacsnByRelationSn?" + "RelationSn=" + SerialNo;
            string RelationSn = "";

            //Step1:获取场外SN
            try
            {

                Log.LogInfo("[WebApi]方法（GetFacsnByRelationSn）请求：" + Url);
                var resstr2 = HttpHelper.HttpGet(Url, "");
                Log.LogInfo("[WebApi]方法（GetFacsnByRelationSn）结果：" + RelationSn);
                if (resstr2.Contains("OK"))
                {
                    RelationSn = resstr2.Trim('\"').Replace("\\", "").Substring(3);
                   
                    //Step2:条码转换
                    var res = WebServer.BIND_FACSN_RELATION(SerialNo.Value, RelationSn, "202405001");
                    Log.LogInfo($"[WebApi]方法（BIND_FACSN_RELATION）;{SerialNo.Value}-> {RelationSn}结果：" + res);
                    if (res.Contains("OK"))
                    {

                        return new DriverHandlerResult(true, "条码转换成功");
                    }
                }
                
            }
            catch (Exception ex)
            {

                Log.LogError($"MES新接口webapi调用制令单号（GetFacsnByRelationSn）异常：{ex};{Url}");
                ret += ex.ToString();
                MessageBox.Show("MES新接口webapi调用制令单号（GetFacsnByRelationSn）异常：" + ex.ToString());
                
                return new DriverHandlerResult(false, ret);
            }

            return new DriverHandlerResult(false, ret);
        }

        [DriverHandler("EVT_GET_REALSE_SN")]
        [Param("SerialNo", DataType.String, "V1.0-EVT-22.81.06.00006000002202207180079", Description = "dut serialno")]
        public IDriverHandlerResult EVT_GET_REALSE_SN(ParamValue SerialNo) {
            
            string ret = "调用接口失败，获取厂外码NG";
            string Url = UrlBase + "GetFacsnByRelationSn?" + "RelationSn=" + SerialNo;

            try {

                
                Log.LogInfo("[WebApi]方法（GetFacsnByRelationSn）请求：" + Url);
                var resstr2 = HttpHelper.HttpGet(Url, "");
                ret = resstr2.Trim('\"').Replace("\\", "");
                Log.LogInfo("[WebApi]方法（GetFacsnByRelationSn）结果：" + ret);

                return new DriverHandlerResult(true, ret);

            } catch (Exception ex) {

                Log.LogError($"MES新接口webapi调用制令单号（GetFacsnByRelationSn）异常：{ex};{Url}");
                ret += ex.ToString();
                MessageBox.Show("MES新接口webapi调用制令单号（GetFacsnByRelationSn）异常：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }
        }

        [DriverHandler("Check_Keyitem_Sn_Mode")]
        [Param("PRODUCT_MODE", DataType.String, "22.81.06.00006000002", Description = "dut serialno")]
        [Param("WORKSTATION_SN", DataType.String, "JASS04A-13", Description = "dut serialno")]
        [Param("M_MO", DataType.String, "22.81.06.00006000002", Description = "dut serialno")]
        [Param("KEY_ITEM_SN", DataType.String, "22.81.06.00006000002", Description = "dut serialno")]
        [Param("Product_SN", DataType.String, "22.81.06.00006000002", Description = "dut serialno")]
        [Param("M_EMP_NO", DataType.String, "202102006", Description = "dut serialno")]
        public IDriverHandlerResult Check_Keyitem_Sn_Mode(
            ParamValue PRODUCT_MODE, ParamValue WORKSTATION_SN,
            ParamValue M_MO,ParamValue KEY_ITEM_SN, 
            ParamValue Product_SN, ParamValue M_EMP_NO) {
            
            string ret = "调用接口失败，绑定关键件NG";
            try {
                string Url = UrlBase + "Check_Keyitem_Sn_Mode?"
                + "PRODUCT_MODE=" + PRODUCT_MODE
                + "&WORKSTATION_SN=" + WORKSTATION_SN
                + "&M_MO=" + M_MO
                + "&KEY_ITEM_SN=" + KEY_ITEM_SN
                + "&Product_SN=" + Product_SN
                + "&M_EMP_NO=" + M_EMP_NO;

                Log.LogInfo("[WebApi]方法（Check_Keyitem_Sn_Mode）请求：" + Url);
                var resstr2 = HttpHelper.HttpGet(Url, "");
                ret = resstr2.Trim('\"').Replace("\\", "");
                Log.LogInfo("[WebApi]方法（Check_Keyitem_Sn_Mode）结果：" + ret);

                return new DriverHandlerResult(true, ret);
            } catch (Exception ex) {
                
                ret += ex.ToString();
                MessageBox.Show("MES新接口webapi调用绑定关键件（Check_Keyitem_Sn_Mode）异常：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }
        }

        [DriverHandler("GetMoCounts")]
        [Param("Mo", DataType.String, "1100000232A01")]
        public DriverHandlerResult GetMoCounts(ParamValue Mo) {
           
            try {

                string[] moo = WebServer.GetMoNumberInfoByMoNumber(Mo).Split(',');

                if (moo.Length < 25) {
                    return new DriverHandlerResult(false, "Unknow");
                }

                string str = moo[20];
                string[] data = str.Split(':');
                string str1 = moo[22];
                string[] data1 = str1.Split(':');
                string num = data[1];
                string Pass = data1[1];
                var ret = Pass + "/" + num;

                return new DriverHandlerResult(false, ret);

            } catch (Exception ex) {

                Log.LogError($"{ex.Message};{ex.StackTrace}");
            }

            return new DriverHandlerResult(false, "Unknow");
        }

        [DriverHandler("GetStationKeyItems")]
        [Param("MoNumber", DataType.String, "1100000232A01")]
        [Param("WorkStationSN", DataType.String, "1100000232A01")]
        public DriverHandlerResult GetStationKeyItems(ParamValue MoNumber, ParamValue WorkStationSN)
        {
            DataTable ret = new DataTable();
            try
            {
                string Url = UrlBase + "GetStationKeyItems?" + "MoNumber=" + MoNumber
                + "&WorkStationSN=" + WorkStationSN;
                var resstr2 = HttpHelper.HttpGet(Url, "");
                ret = JsonConvert.DeserializeObject<DataTable>(resstr2);
                var retstr = ret.Rows.Count.ToString();

                return new DriverHandlerResult(true,$"{retstr}");
            }
            catch (Exception ex)
            {
                ret = null;
                MessageBox.Show("MES新接口webapi调用获取关键件数量（GetStationKeyItems）异常：" + ex.ToString());
            }

            return new DriverHandlerResult(false, $"0");
        }


        #region 定义响应数据模型
        public class SuccessResponse
        {
            public List<HeadItem> HEAD { get; set; }
        }
        public class HeadItem
        {
            public string fixSn { get; set; }
            public string projectSN { get; set; }
            public int qty { get; set; }
        }
        public class ErrorResponse
        {
            public int id { get; set; }
            public bool success { get; set; }
            public string message { get; set; }
            public string status { get; set; }
            public string code { get; set; }
            public string msg { get; set; }
            public object data { get; set; }
            public long timestamp { get; set; }
        }
        private string GetErrorMessage(ErrorResponse errorResponse)
        {
            if (!string.IsNullOrEmpty(errorResponse.message))
            {
                return errorResponse.message;
            }
            else if (!string.IsNullOrEmpty(errorResponse.msg))
            {
                return errorResponse.msg;
            }
            else if (errorResponse.data != null)
            {
                return errorResponse.data.ToString();
            }

            return $"错误代码: {errorResponse.code}";
        }


        #endregion
        [DriverHandler("Add_FixTools")]
        [Param("projectSN", DataType.String, "V1.0-EVT-070000000100500436202511071677", Description = "dut serialno")]
        [Param("fixSn", DataType.String, "EVT-B-A03-07-003", Description = "dut serialno")]
        [Param("qty", DataType.String, "1", Description = "time")]
        public IDriverHandlerResult Add_FixTools(ParamValue projectSN, ParamValue fixSn, ParamValue qty)
        {
            string ret = "调用接口失败，绑定治具NG";
            try
            {

                var jimCCDdata = new {

                      HEAD = new[]
                        {
                            new
                            {
                                fixSn = fixSn.Value,
                                projectSN = projectSN.Value,
                                qty = int.Parse(qty.ToString())
                            }
                        }
                };
                string jimdata = JsonConvert.SerializeObject(jimCCDdata);
                Log.LogInfo("[WebApi]方法（fixTotal/add）请求：" + jimdata);
                var resstr2 = UtilsTools.PostApiToken("http://192.168.102.9:8089/FixtureMgr/fixTotal/add", jimdata);
                Log.LogInfo("[WebApi]方法（fixTotal/add）响应：" + resstr2);

                // 解析返回值
                if (string.IsNullOrEmpty(resstr2))
                {
                    ret = "Mes 接口返回为空";
                    return new DriverHandlerResult(false, ret);
                }

                // 尝试解析为成功响应
                try
                {
                    var successResponse = JsonConvert.DeserializeObject<SuccessResponse>(resstr2);
                    if (successResponse != null && successResponse.HEAD != null)
                    {
                        ret = "调用成功";
                       
                        return new DriverHandlerResult(true, ret);
                    }
                }
                catch
                {
                    // 不是成功响应格式，继续检查失败响应
                }

                try
                {
                    var errorResponse = JsonConvert.DeserializeObject<ErrorResponse>(resstr2);
                    if (errorResponse != null)
                    {
                        if (errorResponse.success == false)
                        {
                            // 根据不同的错误码和消息返回具体错误信息
                            string errorMsg = GetErrorMessage(errorResponse);
                            ret = $"调用失败: {errorMsg}";

                            if (!errorResponse.success && errorResponse.code == "200") {

                                return new DriverHandlerResult(true, ret,errorResponse.message);
                            }

                            return new DriverHandlerResult(false, ret);
                        }
                        else if (errorResponse.success == true)
                        {
                            ret = "调用成功";
                            return new DriverHandlerResult(true, ret);
                        }
                    }
                }
                catch (Exception jsonEx)
                {
                    ret = $"解析响应JSON失败: {jsonEx.Message}，原始响应: {resstr2}";
                    Log.LogError($"[WebApi]解析响应失败: {jsonEx}");
                    return new DriverHandlerResult(false, ret);
                }

                ret = $"未知响应格式: {resstr2}";

                return new DriverHandlerResult(false, ret);
            }
            catch (Exception ex)
            {
                ret += ex.ToString();
                MessageBox.Show("MES新接口webapi调用产品过站（fixTotal/add）异常：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }
        }
     

        [DriverHandler("GetQueryParames")]
        [Param("MoNumber", DataType.String, "1600000731A01")]
        [Param("Sn", DataType.String, "V1.0-AND-480100598202504030012")]
        public DriverHandlerResult GetQueryParames(ParamValue MoNumber, ParamValue Sn)
        {
            try
            {
                QueryParames parames = new QueryParames("BMWBANGDINGSN", MoNumber, Sn);
                string Url = UrlBase + "GetQueryData?" + 
                    $"strQueryParames={JsonConvert.SerializeObject(parames)}";
                var resstr2 = HttpHelper.HttpGet(Url, "");

                Log.LogInfo($"MES新接口webapi调用绑定壳体SN（GetQueryParames）:{resstr2}");
                var ret = JsonConvert.DeserializeObject<MesResult>(resstr2);
                if (ret.Res.Contains("NG")) {

                    return new DriverHandlerResult(false, $"{ret.Message}");
                }

                return new DriverHandlerResult(true, $"{ret.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("MES新接口webapi调用绑定壳体SN（GetQueryParames）异常：" + ex.ToString());
            }

            return new DriverHandlerResult(false, $"0");
        }

        [DriverHandler("UnBindKeys")]
        [Param("MoNumber", DataType.String, "1600000731A01")]
        [Param("Sn", DataType.String, "V1.0-AND-480100598202504030012")]
        [Param("Station", DataType.String, "J2-ASS04-07")]
        public DriverHandlerResult UnBindKeys(ParamValue MoNumber, ParamValue Sn, ParamValue Station)
        {
            try
            {
                QueryParames parames = new QueryParames("UNBINDKEYSN", MoNumber, Sn,Station);
                string Url = UrlBase + "GetQueryData?" +
                    $"strQueryParames={JsonConvert.SerializeObject(parames)}";
                Log.LogInfo($"MES新接口webapi调用解绑关键件（UNBINDKEYSN）:{Url}");
                var resstr2 = HttpHelper.HttpGet(Url, "");

                Log.LogInfo($"MES新接口webapi调用解绑关键件（UNBINDKEYSN）:{resstr2}");
                var ret = JsonConvert.DeserializeObject<MesResult>(resstr2);
                if (ret.Res.Contains("NG"))
                {
                    return new DriverHandlerResult(false, $"{ret.Message}");
                }

                return new DriverHandlerResult(true, $"{ret.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("MES新接口webapi调用解绑关键件（UNBINDKEYSN）异常：" + ex.ToString());
            }

            return new DriverHandlerResult(false, $"0");
        }

        [DriverHandler("BMW_FIX_LINK_SN")]
        [Param("Sn", DataType.String, "V1.0-EVT-010000000110400924202502260016")]
        [Param("ToolSn", DataType.String, "B-EVT-BWM-MB-04-V4.0-007")]
        [Param("EMP_NO", DataType.String, "003057C")]
        [Param("SEQ", DataType.String, "2")]
        public DriverHandlerResult BMW_FIX_LINK_SN( ParamValue Sn, ParamValue ToolSn, ParamValue EMP_NO, ParamValue SEQ)
        {
            try
            {
                var Extension = $"FIX_SN={ToolSn},EMP_NO={EMP_NO},SEQ={int.Parse(SEQ)}";
                QueryParames parames = new QueryParames("BMW_FIX_LINK_SN", "", Sn,"","","", Extension);
                string Url = UrlBase + "GetQueryData?" +
                    $"strQueryParames={JsonConvert.SerializeObject(parames)}";
                Log.LogInfo($"MES新接口webapi调用（BMW_FIX_LINK_SN）:{Url}");
                var resstr2 = HttpHelper.HttpGet(Url, "");

                Log.LogInfo($"MES新接口webapi调用（BMW_FIX_LINK_SN）:{resstr2}");
                var ret = JsonConvert.DeserializeObject<MesResult>(resstr2);
                if (ret.Res.Contains("NG"))
                {
                    return new DriverHandlerResult(false, $"{ret.Message}");
                }

                return new DriverHandlerResult(true, $"{ret.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("MES新接口webapi调用（BMW_FIX_LINK_SN）异常：" + ex.ToString());
            }

            return new DriverHandlerResult(false, $"0");
        }

        [DriverHandler("F_GET_BMW_LINK_SN")]
        [Param("Sn", DataType.String, "V1.0-EVT-010000000110400924202502260016")]
        public DriverHandlerResult F_GET_BMW_LINK_SN(ParamValue Sn)
        {
            try
            {
                QueryParames parames = new QueryParames("F_GET_BMW_LINK_SN", "", Sn);
                string Url = UrlBase + "GetQueryTableData?" +
                    $"strQueryParames={JsonConvert.SerializeObject(parames)}";
                Log.LogInfo($"MES新接口webapi调用（F_GET_BMW_LINK_SN）:{Url}");
                var resstr2 = HttpHelper.HttpGet(Url, "");

                Log.LogInfo($"MES新接口webapi调用（F_GET_BMW_LINK_SN）:{resstr2}");
                var ret = JsonConvert.DeserializeObject<MesResultV1>(resstr2);
                if (ret.Res.Contains("NG"))
                {
                    return new DriverHandlerResult(false, $"{ret.Message}");
                }


                return new DriverHandlerResult(true, $"{ret.Message}",ret.sDt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("MES新接口webapi调用（F_GET_BMW_LINK_SN）异常：" + ex.ToString());
            }

            return new DriverHandlerResult(false, $"0");
        }

        [DriverHandler("F_GET_JIG_SN_RES")]
        [Param("Sn", DataType.String, "V1.0-EVT-010000000110400924202502260016")]
        public DriverHandlerResult F_GET_JIG_SN_RES(ParamValue Sn)
        {
            try
            {
                QueryParames parames = new QueryParames("F_GET_JIG_SN_RES", "", Sn);
                string Url = UrlBase + "GetQueryTableData?" +
                    $"strQueryParames={JsonConvert.SerializeObject(parames)}";
                
                Log.LogInfo($"MES新接口webapi调用（F_GET_JIG_SN_RES）:{Url}");
                var resstr2 = HttpHelper.HttpGet(Url, "");

                Log.LogInfo($"MES新接口webapi调用（F_GET_JIG_SN_RES）:{resstr2}");
                var ret = JsonConvert.DeserializeObject<MesResponse>(resstr2);
                if (ret.Res.Contains("NG"))
                {
                    return new DriverHandlerResult(false, $"{ret.Message}");
                }

                if (ret.sDt.Count <= 0) {
                    return new DriverHandlerResult(false, $"获取治具数量小于1");
                }

                return new DriverHandlerResult(true, $"{ret.Message}",ret);
            }
            catch (Exception ex)
            {
                MessageBox.Show("MES新接口webapi调用（F_GET_JIG_SN_RES）异常：" + ex.ToString());
            }

            return new DriverHandlerResult(false, $"0");
        }

        [DriverHandler("GetSwjGroupInfo")]
        [Param("Sn", DataType.String, "V1.0-EVT-010000000110400924202502260016")]
        public DriverHandlerResult GetSwjGroupInfo(ParamValue Sn)
        {
            try
            {
                // 1. 构建请求参数
                var requestData = new
                {
                    productSn = Sn.Value?.ToString() ?? string.Empty,
                    stationSn = ""
                };

                string jsonData = JsonConvert.SerializeObject(requestData);

                // 2. 记录请求日志
                Log.LogInfo($"MES新接口调用[GetSwjGroupInfo] - URL: http://192.168.102.9:8089/SwjProduct/getSwjGroupInfo/get");
                Log.LogInfo($"MES新接口调用[GetSwjGroupInfo] - 请求参数: {jsonData}");

                // 3. 发送请求
                var responseStr = HttpHelper.HttpPost("http://192.168.102.9:8089/SwjProduct/getSwjGroupInfo/get", jsonData);

                if (string.IsNullOrEmpty(responseStr))
                {
                    Log.LogError($"MES新接口调用[GetSwjGroupInfo] - 响应为空");
                    return new DriverHandlerResult(false, "MES接口响应为空");
                }

                Log.LogInfo($"MES新接口调用[GetSwjGroupInfo] - 响应: {responseStr}");

                // 4. 解析响应
                var response = JsonConvert.DeserializeObject<MesApiResponse<GroupInfoData>>(responseStr);

                if (response == null)
                {
                    Log.LogError($"MES新接口调用[GetSwjGroupInfo] - 响应解析失败");
                    return new DriverHandlerResult(false, "MES响应解析失败");
                }

                // 5. 根据响应状态处理
                if (response.Success && response.Code == "200")
                {
                    // 成功情况
                    if (response.Data != null)
                    {
                        Log.LogInfo($"MES新接口调用[GetSwjGroupInfo] - 成功获取组信息: {response.Data.GroupName}");
                        return new DriverHandlerResult(true, $"{response.Message}:{JsonConvert.SerializeObject(response.Data)}", response.Data);
                    }
                    else
                    {
                        Log.LogInfo($"MES新接口调用[GetSwjGroupInfo] - 成功但数据为空");
                        return new DriverHandlerResult(false, "获取的数据为空");
                    }
                }
                else
                {
                    // 失败情况
                    var errorMsg = response.Message ?? response.Msg ?? "获取数据失败";
                    Log.LogError($"MES新接口调用[GetSwjGroupInfo] - 失败: {errorMsg}, Code: {response.Code}");
                    return new DriverHandlerResult(false, errorMsg);
                }
            }
            catch (JsonException jsonEx)
            {
                var errorMsg = $"JSON解析异常: {jsonEx.Message}";
                Log.LogError($"MES新接口调用[GetSwjGroupInfo] - {errorMsg}");
                return new DriverHandlerResult(false, errorMsg);
            }
            catch (HttpRequestException httpEx)
            {
                var errorMsg = $"HTTP请求异常: {httpEx.Message}";
                Log.LogError($"MES新接口调用[GetSwjGroupInfo] - {errorMsg}");
                return new DriverHandlerResult(false, errorMsg);
            }
            catch (Exception ex)
            {
                var errorMsg = $"系统异常: {ex.Message}";
                Log.LogError($"MES新接口调用[GetSwjGroupInfo] - {errorMsg}");
                Log.LogError($"MES新接口调用[GetSwjGroupInfo] - 异常堆栈: {ex.StackTrace}");

                // 避免在生产环境使用MessageBox，改为日志记录
                // MessageBox.Show("MES接口调用异常，请查看日志详情");

                return new DriverHandlerResult(false, $"系统异常: {ex.Message}");
            }
        }

        [DriverHandler("GetProductSnByKeySn")]
        [Param("KeySn", DataType.String, "V1.0-EVT-010000000110400924202502260016")]
        public DriverHandlerResult GetProductSnByKeySn(ParamValue KeySn)
        {
            try
            {
                string Url = UrlBase + "GetProductSnByKeySn?" +
                    $"KeySn={KeySn.Value}";

                Log.LogInfo($"MES新接口webapi调用（GetProductSnByKeySn）:{Url}");
                var resstr2 = HttpHelper.HttpGet(Url, "");

                Log.LogInfo($"MES新接口webapi调用（GetProductSnByKeySn）返回结果:{resstr2}");

                // 用冒号分割
                string[] parts = resstr2.Split(':');
                if (parts.Length >= 2)
                {
                    string status = parts[0].Trim('"'); // 获取状态 "NG" 或 "OK"
                    string message = parts[1].Trim('"'); // 获取消息内容

                    if (status == "NG")
                    {
                        return new DriverHandlerResult(false, message);
                    }
                    else if (status == "OK")
                    {
                        return new DriverHandlerResult(true, message);
                    }
                }

                return new DriverHandlerResult(false, $"未知响应格式: {resstr2}");
            }
            catch (Exception ex)
            {
                Log.LogError($"MES新接口webapi调用（GetProductSnByKeySn）异常：{ex}");
                MessageBox.Show("MES新接口webapi调用（GetProductSnByKeySn）异常：" + ex.ToString());
                return new DriverHandlerResult(false, $"调用异常: {ex.Message}");
            }
        }
    }

#region 定义响应模型
    public class MesApiResponse<T>
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("msg")]
        public string Msg { get; set; }

        [JsonProperty("data")]
        public T Data { get; set; }

        [JsonProperty("timestamp")]
        public long Timestamp { get; set; }
    }

    // 定义组信息数据模型
    public class GroupInfoData
    {
        [JsonProperty("productSn")]
        public string ProductSn { get; set; }

        [JsonProperty("moNumber")]
        public string MoNumber { get; set; }

        [JsonProperty("groupName")]
        public string GroupName { get; set; }

        [JsonProperty("inStationTime")]
        public string InStationTime { get; set; }
    }

    public class MesResponse
    {
        public string Res { get; set; }
        public string Message { get; set; }
        public List<SDtItems> sDt { get; set; }
    }

    public class SDtItems
    {
        public string sn { get; set; }
        public string Model_code { get; set; }
        public int MAXUSERNUm { get; set; }
        public int ThresholdNUm { get; set; }
    }

    public class SDtItem
    {

        public string FCT_NO { set; get; }
        public string SERIAL_NUMBER { set; get; }
        public double SEQ { set; get; }
    }

    class QueryParames
    {

        public string cmd { set; get; }
        public string work_order { set; get; }
        public string mo_number { set; get; }
        public string workstation_sn { set; get; }
        public string sn { set; get; }
        public string model { set; get; }
        public string extension { set; get; }

        public QueryParames(string Cmd, string Mo, string Sn, string Station = "", string WorkOrder = "",
            string Model = "", string Extension = "")
        {

            this.cmd = Cmd;
            this.work_order = WorkOrder;
            this.mo_number = Mo;
            this.workstation_sn = Station;
            this.sn = Sn;
            this.model = Model;
            this.extension = Extension;
        }
    }
    class MesResult
    {
        public string Res { set; get; }
        public string Message { set; get; }
        public string ResData { set; get; }
    }
    class MesResultV1
    {
        public string Res { set; get; }
        public string Message { set; get; }
        public List<SDtItem> sDt { get; set; }
    }

#endregion
}
