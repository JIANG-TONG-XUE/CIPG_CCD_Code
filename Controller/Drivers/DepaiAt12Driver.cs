using EvtApp.modle.ScrewData;
using EvtApp.Tools;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller.Drivers {

    [Bean(Type = typeof(IDeviceDriver), Name = "DepaiAt12Driver", LifeTime = LifeTime.Transient)]
    [Param("IP", DataType.String, "192.168.1.4", Description = "screwer ip address")]
    [Param("RetryTimes", DataType.Int32, 5, Description = "screwer request error retry times")]
    [Param("RetryInterval", DataType.Int32, 1000, Description = "screwer reqeust error retry interval")]
    public class DepaiAt12Driver : DeviceDriver {

        private string _ip;
        private int _retryTimes;
        private int _retryInterval;
        private string _rootUrl;

        private string _screwdataUrl;
        public int linenum = 0;


        public DepaiAt12Driver() {
            this.DriverType = DriverType.Screwer;
        }
        public override void Initialize(IDriverModel model) {
            base.Initialize(model);

            _ip = model.Param("IP");
            _rootUrl = $"http://{_ip}/cgi-bin/cgiread";
            _retryTimes = model.Param("RetryTimes").Val<int>();
            _retryInterval = model.Param("RetryInterval").Val<int>();
            _screwdataUrl = $"https://{_ip}/ProcessData/FinalValuesDownload/Download?fileName={DateTime.Now.ToString("yyyy-MM-dd")}.csv";
        }

        public override void Connect() {

            linenum = GetLineNum();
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

        private int GetLineNum() {

            try {

                var ret = 0;
                using (HttpClient client = new HttpClient()) {

                    try {

                        var ScrewDatas = new List<At12ScrewDataModle>();

                        ServicePointManager.ServerCertificateValidationCallback =
                            new RemoteCertificateValidationCallback(
                            (sender, cert, chain, sslPolicyErrors) => {
                                return true;
                            }
                        );

                        HttpResponseMessage response = client.GetAsync(_screwdataUrl).GetAwaiter().GetResult();
                        string responseBody = response.IsSuccessStatusCode ? response.Content.ReadAsStringAsync().GetAwaiter().GetResult() : "请求发生错误";

                        var lines = responseBody.Split('\n');
                        for (int i = 0; i< lines.Length; i++) {
                            
                            if (!string.IsNullOrEmpty(lines[i])) {
                                ret++;
                            }
                        }

                    } catch (HttpRequestException ex) {

                        Log.LogError($"请求发生错误: {ex.Message}");
                        throw ex;
                    }
                }

                return ret;
            } catch (Exception e) {

                Log.LogError($"请求发生错误: {e.Message}，{e.StackTrace}");
                return 0;
            }
        }

        [DriverHandler("GetAt12ScrewData")]
        [Param("Sn", DataType.String, "xccdfopdvjondsf")]
        [Param("Num", DataType.String, "1")]
        public IDriverHandlerResult GetAt12ScrewData(ParamValue Sn, ParamValue Num) {

            try {

                using (HttpClient client = new HttpClient()) {

                    try {

                        //证书校验
                        ServicePointManager.ServerCertificateValidationCallback =
                            new RemoteCertificateValidationCallback(
                            (sender, cert, chain, sslPolicyErrors) => {
                                return true;
                            }
                        );

                        HttpResponseMessage response = client.GetAsync(_screwdataUrl).GetAwaiter().GetResult();
                        string responseBody = response.IsSuccessStatusCode ? response.Content.ReadAsStringAsync().GetAwaiter().GetResult() : "请求发生错误";

                        var lines = responseBody.Split('\n');
                        if (lines.Length > linenum && !string.IsNullOrEmpty(lines[linenum])) {

                            var Data = new At12ScrewDataModle();
                            var temp = lines[linenum].Split(';');
                            int lenth = temp.Length - 1;

                            Data.SN = Sn;
                            Data.PestStr = temp[2];
                            Data.Num = Num;
                            Data.ScrewIp = _ip;

                            Data.Time = temp[5];
                            Data.TorqueMax = temp[21];
                            Data.TorqueMin = temp[20];

                            Data.AngleMax = temp[24];
                            Data.AngleMin = temp[23];

                            Data.Url = _screwdataUrl;
                            Data.PestStr = temp[2];
                            Data.LineNum = linenum;
                            Data.CurveUrl = $"http://{_ip}/ProcessData/MeasurementsDownload/Download?fileName={temp[0]}_{temp[1].Replace(":", "-")}.rff";

                            if (!string.IsNullOrEmpty(temp[lenth - 1]) && double.Parse(temp[lenth - 1]) > 0
                                || !string.IsNullOrEmpty(temp[lenth - 2]) && double.Parse(temp[lenth - 2]) > 0) {

                                Data.Result = "NG";
                                Data.Torque = temp[lenth - 2];
                                Data.Angle = temp[lenth - 1];
                                Log.LogDebug($"读取数据成功，状态：{Data.Result }，扭矩：{Data.Torque}，角度：{Data.Angle }");
                            } else {

                                Data.Result = "OK";
                                Data.Torque = temp[22];
                                Data.Angle = temp[25];
                                Log.LogDebug($"读取数据成功，状态：{Data.Result }，扭矩：{Data.Torque}，角度：{Data.Angle }");
                            }

                            return new DriverHandlerResult(true, JsonConvert.SerializeObject(Data));
                        } else {

                            return new DriverHandlerResult(false, "未刷新出最新数据");
                        }

                    } catch (HttpRequestException ex) {

                        Log.LogError($"请求发生错误: {ex.Message}");
                        throw ex;
                    }
                }

            } catch (Exception ex) {

                return new DriverHandlerResult(false, $"锁付数据加载失败:{ex.Message}！");
            }
        }

        [DriverHandler("GetAt12Curve", "获取曲线")]
        [Param("Station", DataType.String, "xccdfopdvjondsf")]
        [Param("Num", DataType.String, "1")]
        [Param("Sn", DataType.String, "xccdfopdvjondsf")]
        [Param("Url", DataType.String, "xccdfopdvjondsf")]
        public IDriverHandlerResult GetAt12Curve(ParamValue Station, ParamValue Sn, ParamValue Num, ParamValue Url) {
            try {

                List<Points> points = new List<Points>();
                var date = DateTime.Today.ToString("yyyy-MM-dd");
                string fileFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Record");
                string filePath = "";

                if (!Directory.Exists(fileFolder)) {
                    Directory.CreateDirectory(fileFolder);
                }
                if (!Directory.Exists(Path.Combine(fileFolder, date))) {
                    
                    fileFolder = Path.Combine(fileFolder, date);
                    Directory.CreateDirectory(fileFolder);

                    if (!Directory.Exists(Path.Combine(fileFolder, Sn))) {
                        Directory.CreateDirectory(Path.Combine(fileFolder, Sn));
                    }
                }
                if (!string.IsNullOrEmpty(Station)) {
                    
                    if (!Directory.Exists(Path.Combine(fileFolder, Sn, Station)))
                        Directory.CreateDirectory(Path.Combine(fileFolder, Sn, Station));
                    
                    fileFolder = Path.Combine(fileFolder, Sn, Station);
                } 
                else {
                    fileFolder = Path.Combine(fileFolder, Sn);
                }

                filePath = Path.Combine(fileFolder, Num + ".rff");

                using (HttpClient client = new HttpClient()) {
                    try {

                        ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(
                            (sender, cert, chain, sslPolicyErrors) => {
                                return true;
                            }
                        );

                        HttpResponseMessage response = client.GetAsync(Url).Result;
                        response.EnsureSuccessStatusCode();
                        Stream stream = response.Content.ReadAsStreamAsync().Result;
                        using (FileStream fileStream = new FileStream(filePath, FileMode.Create)) {
                            stream.CopyTo(fileStream);
                        }

                        //if (File.Exists(filePath))
                        //{
                        //    string temp = convertrff.tocsv(filePath);
                        //    var test = temp.Split('\n');
                        //    for (int i = 1; i < test.Length; i++)
                        //    {
                        //        try
                        //        {
                        //            var msg = test[i].Split(',');
                        //            Points point = new Points();
                        //            if (msg.Length >= 5 && !string.IsNullOrEmpty(msg[3]) && !string.IsNullOrEmpty(msg[2])
                        //                && double.Parse(msg[2]) > 0 && double.Parse(msg[3]) > 0)
                        //            {
                        //                point.x = double.Parse(msg[3]);
                        //                point.y = double.Parse(msg[2]);
                        //                points.Add(point);
                        //            }
                        //        }
                        //        catch (Exception er)
                        //        {
                        //            ExHandle handle = new ExHandle(
                        //            ExCode.DevicesEx,
                        //            WarnCode.Interface_Run_Err,
                        //            er.ToString()
                        //            );
                        //        }
                        //    }
                        //}

                    } catch (HttpRequestException ex) {
                        Log.LogError($"请求发生错误: {ex.Message}");
                        //MessageBox.Show($"请求发生错误: {ex.Message}");
                    }
                }


                return new DriverHandlerResult(true, $"锁付曲线数据文件储存完成！");
            } catch (Exception ex) {

                return new DriverHandlerResult(false, $"锁付曲线数据失败:{ex.Message}！");
            }
        }

        [DriverHandler("SysAt12PcTime", "存在防伪认证，这个方法不行")]
        public IDriverHandlerResult SysAt12PcTime() {
            try {

                string url = $"http://{_ip}/Settings/DateTime/Edit";
                string systemDate = DateTime.Now.ToString("M/d/yyyy");
                string systemTime = DateTime.Now.ToString("h:mm tt");

                using (var client = new HttpClient()) {
                    var payload = new FormUrlEncodedContent(new[]
                    {
                        new KeyValuePair<string, string>("SystemDate", systemDate),
                        new KeyValuePair<string, string>("SystemTime", systemTime),
                        //new KeyValuePair<string, string>("__RequestVerificationToken", "CfDJ8ClCf5P1-sVNkUeozELwr3lkI7yKtfVYP8gwh4_UrFyo5vuAi6yAa4V8GAlBz3w32LSpJMeLg503byNMnqOfHpSzHU0h8vzUFNfZwO3jZ7t7YtoVbU6J61WXQz1w0gQn1XW-R74lC3XIeTTH4Sk6Gw7nqRrLErxIXggASUmZMSXrI9S_4_ThWaDI2HjFhIee_Q"),
                        new KeyValuePair<string, string>("X-Requested-With", "XMLHttpRequest")
                    });

                    var request = new HttpRequestMessage(HttpMethod.Post, url);
                    request.Headers.Add("Accept", "*/*");
                    request.Headers.Add("Accept-Encoding", "gzip, deflate");
                    request.Headers.Add("Accept-Language", "zh-CN,zh;q=0.9");
                    //request.Headers.Add("Cookie", ".AspNetCore.Antiforgery.mo_rl6zKPWo=CfDJ8NXnP1X5vC5IqpHlOOJhBfrMXdQvovhJqh53v5IepbV1oYygI3gLqPj1yN-ylvcgdHxhiSnA7Y9anAvg9tWHSZG3RNn6cU6BpPbd2BRme7uG8Nzu_MksSYCe5LFggsI_kKNP7c40rgaaOt06cf1YBBQ; .AspNetCore.DepragSecurityScheme=CfDJ8NXnP1X5vC5IqpHlOOJhBfr8pCbcEMvR5QHN1IZ2VYtU8D4nO2OP0zckIlUdoOcmECNsP9DG-X7RJ5TUmtS1lG10bNpDKjEx3GIcaqeSFv_1dhQSu7vtsrJv6yEZzGKIdv7IbKZzXO9Y596RdUjsSl64xQ5bKixKL0mpDtiYfPlhiiQJJqmGDB72Oa7p64KRycqZd-u75U0C_G_dbnbXtkJUgX6TLtpdIZIsFJZWrxrQzdYxQVYR81gUpRBzKwEv99A90Cukz5-GPHPfctBV56Z7DGE35TurTyB_uMV8kZ7bOkRbAnvH4UC9u-FCL77FHZk9Wj-ZjOmFOALpflGGjPRhd3XfCjZjFhkm0Vn9h4fRjenOSxUwowyI6AdBY0P_lcLFteg_N9vFVoqf0OC0OolsCsprEBmRU4IKE9bJkAXQXIMOXpUFLtTxwnnqoe9GwZ86PfLlLZ5sECk3NuOMn_ewaR9vqx9ZoeilLvE0oNE6eoA9o0V3eMM8MafGhZXczy-cGqus9crKkRN27cdo1Jk");
                    request.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/122.0.0.0 Safari/537.36");

                    var response = client.PostAsync(url, payload).Result;
                    return new DriverHandlerResult(true, $"同步时间成功:{response}！");
                }

            } catch (Exception ex) {

                return new DriverHandlerResult(false, $"同步时间成功失败:{ex.Message}！");
            }
        }

        [DriverHandler("SyncLines", "刷新当天数据行数")]
        public IDriverHandlerResult SyncLines() {
            try {

                linenum = GetLineNum();
                return new DriverHandlerResult(true, $"刷新当天数据行数完成！");
            } catch (Exception ex) {

                return new DriverHandlerResult(false, $"锁付曲线数据失败:{ex.Message}！");
            }
        }

    }
}


