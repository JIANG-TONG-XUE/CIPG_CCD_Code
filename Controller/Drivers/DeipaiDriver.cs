using EvtApp.modle.Common;
using EvtApp.modle.ScrewData;
using EvtApp.Tools;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller.Drivers {
    [Bean(Type = typeof(IDeviceDriver), Name = "ScrewerDriver", LifeTime = LifeTime.Transient)]
    [Param("IP", DataType.String, "192.168.1.4", Description = "screwer ip address")]
    [Param("RetryTimes", DataType.Int32, 5, Description = "screwer request error retry times")]
    [Param("RetryInterval", DataType.Int32, 1000, Description = "screwer reqeust error retry interval")]
    public class ScrewerDriver : DeviceDriver {

        private string _ip;
        private int _retryTimes;
        private int _retryInterval;
        private string _rootUrl;

        public ScrewerDriver() {
            this.DriverType = DriverType.Screwer;
        }

        public override void Initialize(IDriverModel model) {
            base.Initialize(model);

            _ip = model.Param("IP");
            _rootUrl = $"http://{_ip}/cgi-bin/cgiread";
            _retryTimes = model.Param("RetryTimes").Val<int>();
            _retryInterval = model.Param("RetryInterval").Val<int>();
        }

        public override void Connect() {
            Connected = true;
            Log.LogInfo($"screwer driver {Name} connected to {_rootUrl}");
        }
        public override void Disconnect() {
            Connected = false;
            Log.LogInfo($"screwer driver {Name} disconnected");
        }
        public override void Dispose() {
            if (Connected) {
                this.Disconnect();
            }
        }
        public override void EmcStop() {
            //Do Nothing
        }
        
        #region driver handlers
        [DriverHandler("UpdatePset")]
        [Param("Pset", DataType.Int32, 1)]
        [Param("PhaseFirst", DataType.String, "{\"Command\":7,\"Timeout\":1000,\"TorqueValue\":2.0,\"TorqueMin\":0.0,\"TorqueMax\":3.0,\"AngleValue\":4.0,\"AngleMin\":0.0,\"AngleMax\":2.0,\"Speed\":100.0}", Description = "tight first phrase param")]
        [Param("PhaseSecond", DataType.String, "{\"Command\":1,\"Timeout\":1000,\"TorqueValue\":2.0,\"TorqueMin\":0.0,\"TorqueMax\":3.0,\"AngleValue\":4.0,\"AngleMin\":0.0,\"AngleMax\":2.0,\"Speed\":100.0}", Description = "tight second phrase param")]
        public IDriverHandlerResult UpdatePset(ParamValue pset, ParamValue phaseFirst, ParamValue phaseSecond) {
            var firstParam = JsonConvert.DeserializeObject<PsetParamModel>(phaseFirst);
            var secondParam = JsonConvert.DeserializeObject<PsetParamModel>(phaseSecond);
            var str = new StringBuilder(_rootUrl)
                .Append($"?site=p&program={pset}&head_title=Program{pset:d2}&head_dir=0&head_feed=2&torqueunit=0")
                .Append($"&p01_block={firstParam.Command}&p01_num=1&p01_1={firstParam.Timeout}")
                .Append($"&p01_2={firstParam.TorqueValue}&p01_3={firstParam.TorqueMin}&p01_4={firstParam.TorqueMax}")
                .Append($"&p01_6={firstParam.AngleValue}&p01_7={firstParam.AngleMin}&p01_8={firstParam.AngleMax}")
                .Append($"&p01_10={firstParam.Speed}&p01_11=1")
                .Append($"&p02_block={secondParam.Command}&p02_num=1&p02_1={secondParam.Timeout}")
                .Append($"&p02_2={secondParam.TorqueValue}&p02_3={secondParam.TorqueMin}&p02_4={secondParam.TorqueMax}")
                .Append($"&p02_5={secondParam.AngleValue}&p02_7={secondParam.AngleMin}&p02_8={secondParam.AngleMax}")
                .Append($"&p02_10={secondParam.Speed}&p02_9=0&p02variant=2")
                .Append($"&p03_block=25&p03_num=1")
                .Append($"&p04_block=24&p04_num=1")
                .Append($"&p05_block=28&p05_num=1");
            var content = new StringContent(str.ToString());
            content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");

            int retryCount = 0;
            while (true) {
                try {
                    var request = new HttpClient().GetAsync(_rootUrl);
                    var response = request.Result;
                    var responseContent = response.Content.ReadAsStringAsync().Result;
                    if (response.IsSuccessStatusCode) {
                        Log.LogDebug($"update pset request success, {responseContent}");
                    } else {
                        Log.LogError($"update pset request fail, {responseContent}");
                    }
                    return new DriverHandlerResult(response.IsSuccessStatusCode, responseContent);
                } catch (Exception except) {
                    if (retryCount >= _retryTimes) {
                        Log.LogError($"update pset request error {except}");
                        throw except;
                    }
                    Task.Delay(_retryInterval).Wait();
                    retryCount++;
                    continue;
                }
            }
        }

        [DriverHandler("GetScrewResult")]
        public IDriverHandlerResult GetScrewResult() {
            string getUrl = $"{_rootUrl}?site=13&dlfile=/mnt/mmc/finaldata/actual.csv";
            int retryCount = 0;

            while (true) {
                try {
                    var request = new HttpClient().GetAsync(getUrl);
                    var response = request.Result;
                    var responseContent = response.Content.ReadAsStringAsync().Result;
                    if (response.IsSuccessStatusCode) {
                        Log.LogDebug($"screw data request success, {responseContent}");
                    } else {
                        Log.LogError($"screw data request fail, {responseContent}");
                    }

                    return new DriverHandlerResult(response.IsSuccessStatusCode, responseContent);
                } catch (Exception except) {
                    if (retryCount >= _retryTimes) {
                        Log.LogError($"screw data request error {except}");
                        throw except;
                    }
                    Task.Delay(_retryInterval).Wait();
                    retryCount++;
                    continue;
                }
            }
        }

        [DriverHandler("ChangePest")]
        [Param("Pset", DataType.Int32, 1)]
        public IDriverHandlerResult ChangePest(ParamValue pset) {
            try {

                Log.LogInfo($"开始切换程序：{pset}" );
                var ips = _ip.Split('.');
                string str = @"reset=0&" +
                       "pos1=" + ips[0] + "&pos2=" + ips[1] + "&pos3=" + ips[2] + "&pos4=" + ips[3] + "" + 
                       "&netmask1=255&netmask2=255&netmask3=255&netmask4=0" +
                       "&gateway1=" + ips[0] + "&gateway2=" + ips[1] + "&gateway3=" + ips[2] + "&gateway4=1" +
                       "&language=8&torqueunit=0&direction=1&speedreduction=0" +
                       "&freestart=1&beeperactive=0&print=0" +
                       "&WZ_Kalibrierwert=1.00&maintenance_interval=0&transratio=1.00&curvenum=1" +
                       "&efficiency=100&directchange=0&startart=0&loststartsig=3&artprogwahl=0&pchoice=" + pset +
                       "&scanmask=1111111111000000000000000000000&bcprg01from=0000000001&bcprg01to=0000000010&bcprg02from=0000000011" +
                       "&bcprg02to=0000000020&bcprg03from=0000000021&bcprg03to=0000000030&bcprg04from=0000000031&bcprg04to=0000000040" +
                       "&bcprg05from=0000000041&bcprg05to=0000000050&bcprg06from=0000000051&bcprg06to=0000000060&bcprg07from=0000000061" +
                       "&bcprg07to=0000000070&bcprg08from=0000000071&bcprg08to=0000000080&bcprg09from=0000000081&bcprg09to=0000000090" +
                       "&bcprg10from=0000000091&bcprg10to=0000000100&bcprg11from=0000000101&bcprg11to=0000000110&bcprg12from=0000000111" +
                       "&bcprg12to=0000000120&bcprg13from=0000000121&bcprg13to=0000000130&bcprg14from=0000000131&bcprg14to=0000000140" +
                       "&bcprg15from=0000000141&bcprg15to=0000000150&site=2";

                var strTemp = UtilsTools.PostData(string.Format("http://{0}/cgi-bin/cgiread", this._ip), str);
                if (strTemp.Contains("Error")) {
                    Log.LogError("德派螺丝枪切换程序号失败：" + strTemp);
                    return new DriverHandlerResult(false, $"德派螺丝枪切换程序号失败:{strTemp}");
                }

                Log.LogInfo($"切换程序：{pset} 成功");
                return new DriverHandlerResult(true, $"德派螺丝枪切换程序号成功！");
            } catch (Exception ex) {

                Log.LogError($"德派螺丝枪切换程序号失败：{ex.Message}" );
                return new DriverHandlerResult(true, $"德派螺丝枪切换程序号失败:{ex.Message}！");
            }
        }

        [DriverHandler("GetCurveData")]
        public IDriverHandlerResult GetCurveData() {
            try {

                var ScrewData = new ScrewDataModle();
                var Sn = ScrewData.Data.SN;
                var Num = ScrewData.Data.Num;
                var Pest = ScrewData.Data.Pest;

                Log.LogInfo($"开始获取({Sn}):Pest{Pest},Num:{Num} 锁付曲线");
                RestClient client = new RestClient(string.Format("http://{0}/", this._ip));
                var DataPath = Path.Combine("E:\\螺丝拧紧数据", DateTime.Now.ToString("yyyy年MM月dd日"), Sn);
                var req = new RestRequest("cgi-bin/cgiread", Method.POST);

                req.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                req.AddParameter("site", "12");
                req.AddParameter("dlfile", "/mnt/mmc/curvedata/graph.bin");
                req.AddParameter("dltype", "csv");
                var res = client.Execute(req);

                Log.LogInfo($"获取({Sn}):Pest{Pest},Num:{Num} 锁付曲线成功");
                var data1 = res.Content;
                string[] split = new string[] { "\n" };
                string[] arrs = data1.Split(split, StringSplitOptions.RemoveEmptyEntries);
                ScrewData.Data.CurveDatas.Clear();
                
                for (int i = 1; i < arrs.Length; i++) {
                    string[] bb = arrs[i].Split(',');
                    var screwData = new ScrewCurveData();
                    screwData.Time = bb[0];
                    screwData.RPM = bb[1];
                    screwData.Torque = bb[2];
                    screwData.Angle = bb[3];
                    screwData.ProgramStep = bb[4];
                    screwData.ElectricCurrent = bb[5];
                    screwData.Temperature = bb[6];
                    ScrewData.Data.CurveDatas.Add(screwData);
                }

                if (File.Exists(DataPath) == false) {
                    UtilsTools.CreatFile(DataPath);
                }
                
                string filePath = DataPath + "\\" + DateTime.Now.ToString("HH时mm分ss秒") + "-" + Num.ToString("000") + "-" + Pest.ToString("000") + ".csv";
                UtilsTools.CreatExcel(filePath);
                File.WriteAllText(filePath, res.Content);
                
                Log.LogInfo($"锁付曲线数据文件储存完成");

                return new DriverHandlerResult(true, $"锁付曲线数据文件储存完成！");
            } catch (Exception ex) {

                Log.LogError($"德派螺丝枪切换程序号失败：{ex.Message}");
                return new DriverHandlerResult(true, $"锁付曲线数据失败:{ex.Message}！");
            }
        }

        #endregion

    }
}
