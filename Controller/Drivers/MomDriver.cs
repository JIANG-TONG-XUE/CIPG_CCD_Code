using EvtApp.modle.MOMInfoModel;
using EvtApp.Tools;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Drivers
{
    [Bean(Type = typeof(IDeviceDriver), Name = "MomDriver", LifeTime = LifeTime.Transient)]
    [Param("UrlBase", DataType.String, "http://172.19.162.51:8180/", Description = "Mom connection resource")]
    public class MomDriver : DeviceDriver
    {
        public string UrlBase = "http://172.19.162.51:8180/";
        public bool connect = false;

        public MomDriver()
        {
            base.DriverType = DriverType.MesServer;
        }

        public override void Initialize(IDriverModel model)
        {
            base.Initialize(model);
            this.UrlBase = model.Param("UrlBase").Val<string>();
        }
        public override void Connect()
        {
            try
            {
                Connected = true;
            }
            catch (Exception ex)
            {
                Log.LogError($"MOMDriver Connect Error,{ex}");
            }
        }
        public override void Disconnect()
        {
            try
            {
                Connected = false;
            }
            catch (Exception ex)
            {
                Log.LogError($"MOMDriver Disconnect Error,{ex}");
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
                Log.LogError($"MOMDriver Dispose Error,{ex}");
            }
        }
        public override void EmcStop()
        {
            //Do Nothing
        }

        [DriverHandler("LoginVerification","登录检验")]
        [Param("UserName", DataType.String, "admin1", Description = "账号")]
        [Param("Password", DataType.String, "123456", Description = "密码")]
        public IDriverHandlerResult LoginVerification(ParamValue UserName, ParamValue Password)
        {
            string ret = "调用接口失败>>登录检验。";
            try
            {
                // 只发送 grant_type, username, password
                var requestData = new
                {
                    grant_type = "password",
                    username = UserName.Val<string>(),
                    password = Password.Val<string>()
                };

                string jsonData = JsonConvert.SerializeObject(requestData);
                Log.LogInfo("[WebApi]方法（LoginVerification）请求数据：" + jsonData);

                // 调用时传入 client_id 和 client_secret
                string clientId = "7529425e37ac43eaa369437ce43d285d";
                string clientSecret = "aDc1fC7c90A3EDEEfA3fdDFD20af236f";

                var res = UtilsTools.PostOAuthToken(
                    UrlBase + "/admin/oauth/token",
                    clientId,
                    clientSecret,
                    UserName.Val<string>(),
                    Password.Val<string>()
                );

                ret = JsonConvert.SerializeObject(res);
                Log.LogInfo("[WebApi]方法（LoginVerification）结果：" + ret);

                return new DriverHandlerResult(true, ret);
            }
            catch (Exception ex)
            {
                ret += ex.ToString();
                MessageBox.Show("MOM接口LoginVerification调用异常：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }
        }

        [DriverHandler("GetUserInfo", "获取用户信息")]
        [Param("UserName", DataType.String, "admin1", Description = "用户账号")]
        public IDriverHandlerResult GetUserInfo(ParamValue UserName)
        {
            string ret = "调用接口失败>>获取用户信息。";
            try
            {
                var requestData = new
                {
                    emp = UserName.Val<string>(),
                };

                string jsonData = JsonConvert.SerializeObject(requestData);
                Log.LogInfo("[WebApi]方法（GetUserInfo）请求数据：" + jsonData);

 

                var res = UtilsTools.PostApiTokenTLS_12(
                       UrlBase + "n2base-osb/http/interface/dev/device/link/GetUserInfo",
                    jsonData);

                ret = JsonConvert.SerializeObject(res);
                Log.LogInfo("[WebApi]方法（GetUserInfo）结果：" + ret);

                return new DriverHandlerResult(true, ret);
            }
            catch (Exception ex)
            {
                ret += ex.ToString();
                MessageBox.Show("GetUserInfo：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }
        }

        [DriverHandler("GetUserAllInfo", "获取所有账号和名称")]
        [Param("UserName", DataType.String, "", Description = "用户账号(可选，不传则查全部)")]
        public IDriverHandlerResult GetUserAllInfo(ParamValue UserName)
        {
            string ret = "调用接口失败>>获取所有账号和名称。";
            try
            {
                // 1. 构建请求数据
                var requestData = new
                {
                    emp = UserName.Val<string>()  // 若UserName为空，则序列化为 null 或不传，由接口逻辑决定
                };

                string jsonData = JsonConvert.SerializeObject(requestData);
                Log.LogInfo("[WebApi]方法（GetUserAllInfo）请求数据：" + jsonData);

                // 2. 调用接口
                var res = UtilsTools.PostApiTokenTLS_12(
                       UrlBase + "n2base-osb/http/interface/dev/device/link/GetUserAllInfo",
                    jsonData);

                // 3. 序列化返回结果并记录日志
                ret = JsonConvert.SerializeObject(res);
                Log.LogInfo("[WebApi]方法（GetUserAllInfo）结果：" + ret);

                return new DriverHandlerResult(true, ret);
            }
            catch (Exception ex)
            {
                ret += ex.ToString();
                MessageBox.Show("GetUserAllInfo：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }
        }

        [DriverHandler("CheckTechRoute", "流程校验")]
        [Param("DeviceSn", DataType.String, "", Description = "设备编号")]
        [Param("WorkSn", DataType.String, "", Description = "工作中心编码")]
        [Param("ProgramName", DataType.String, "", Description = "程序文件名")]
        [Param("OpTime", DataType.DateTime, "", Description = "操作时间")]
        [Param("OpUser", DataType.String, "", Description = "操作人")]
        [Param("DataAuth", DataType.String, "1001", Description = "组织机构/工厂")]
        [Param("ProSn", DataType.String, "", Description = "产品SN")]
        public IDriverHandlerResult CheckTechRoute(ParamValue DeviceSn, ParamValue WorkSn, ParamValue ProgramName,
                ParamValue OpTime, ParamValue OpUser, ParamValue DataAuth, ParamValue ProSn)
            {
                string ret = "调用接口失败>>流程校验。";
                try
                {
                    var requestData = new
                    {
                        deviceSn = DeviceSn.Val<string>(),
                        workSn = WorkSn.Val<string>(),
                        opTime = DateTime.Now,
                        opUser = OpUser.Val<string>(),
                        programName = ProgramName.Val<string>(),
                        dataAuth = DataAuth.Val<string>(),
                        list = new[]   // 数组
                        {
                            new { proSn = ProSn.Val<string>() }
                        }
                    };

                    string jsonData = JsonConvert.SerializeObject(requestData);
                    Log.LogInfo("[WebApi]方法（CheckTechRoute）请求数据：" + jsonData);

                    var res = UtilsTools.PostApiTokenTLS_12(
                          UrlBase + "n2base-osb/http/interface/dev/device/link/CheckTechRoute",
                        jsonData);

                    ret = JsonConvert.SerializeObject(res);
                    Log.LogInfo("[WebApi]方法（CheckTechRoute）结果：" + ret);

                    return new DriverHandlerResult(true, ret);
                }
                catch (Exception ex)
                {
                    ret += ex.ToString();
                    MessageBox.Show("CheckTechRoute：" + ex.ToString());
                    return new DriverHandlerResult(false, ret);
                }
            }

        [DriverHandler("DevicePassSnAct", "产品过站")]
        [Param("DeviceSn", DataType.String, "", Description = "设备编号")]
        [Param("WorkSn", DataType.String, "", Description = "工作中心编码")]
        [Param("ProgramName", DataType.String, "", Description = "程序文件名")]
        [Param("ProSn", DataType.String, "", Description = "产品SN")]
        [Param("Result", DataType.String, "", Description = "结果")]
        [Param("OpTime", DataType.DateTime, "", Description = "操作时间")]
        [Param("OpUser", DataType.String, "", Description = "操作人")]
        [Param("DataAuth", DataType.String, "1001", Description = "组织机构/工厂")]
      
        public IDriverHandlerResult DevicePassSnAct(ParamValue DeviceSn, ParamValue WorkSn, ParamValue ProgramName,
                ParamValue ProSn, ParamValue Result, ParamValue OpTime, ParamValue OpUser, ParamValue DataAuth)
        {
            string ret = "调用接口失败>>产品过站。";
            try
            {
                var requestData = new
                {
                    deviceSn = DeviceSn.Val<string>(),
                    workSn = WorkSn.Val<string>(),
                    proSn = ProSn.Val<string>(),
                    programName = ProgramName.Val<string>(),
                    result = Result.Val<string>(),
                    opTime = DateTime.Now,
                    opUser = OpUser.Val<string>(),   
                    dataAuth = DataAuth.Val<string>(),
                    list = new[]   // 数组
                    {
                        new 
                        { 
                            seq = 1,
                            proSn = ProSn.Val<string>(),
                            result = Result.Val<string>(),
                        }
                    }
                };

                string jsonData = JsonConvert.SerializeObject(requestData);
                Log.LogInfo("[WebApi]方法（DevicePassSnAct）请求数据：" + jsonData);

                var res = UtilsTools.PostApiTokenTLS_12(
                       UrlBase + "n2base-osb/http/interface/dev/device/link/DevicePassSnAct",
                    jsonData);

                ret = JsonConvert.SerializeObject(res);
                Log.LogInfo("[WebApi]方法（DevicePassSnAct）结果：" + ret);

                return new DriverHandlerResult(true, ret);
            }
            catch (Exception ex)
            {
                ret += ex.ToString();
                MessageBox.Show("DevicePassSnAct：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }
        }

        [DriverHandler("DeviceSaveInfo", "设备上传测试结果")]
        [Param("DeviceSn", DataType.String, "", Description = "设备编号(必填)")]
        [Param("WorkSn", DataType.String, "", Description = "工作中心编码(必填)")]
        [Param("ProgramName", DataType.String, "", Description = "程序文件名(必填)")]
        [Param("DataAuth", DataType.String, "1001", Description = "组织机构/工厂(默认1001)")]
        [Param("SnListJson", DataType.String, "", Description = "条码信息数组(JSON格式，必填)")]
        public IDriverHandlerResult DeviceSaveInfo(
                ParamValue DeviceSn,
                ParamValue WorkSn,
                ParamValue ProgramName,
                ParamValue DataAuth,
                ParamValue SnListJson)
        {
            string ret = "调用接口失败>>设备上传测试结果。";
            try
            {
                // 1. 解析条码信息数组
                var snList = JsonConvert.DeserializeObject<List<TestSnInfo>>(SnListJson.Val<string>());
                if (snList == null || snList.Count == 0)
                {
                    ret = "条码信息列表不能为空";
                    Log.LogError("[WebApi]方法（DeviceSaveInfo）" + ret);
                    MessageBox.Show("DeviceSaveInfo：" + ret);
                    return new DriverHandlerResult(false, ret);
                }

                // 2. 构建请求数据
                var requestData = new
                {
                    deviceSn = DeviceSn.Val<string>(),
                    workSn = WorkSn.Val<string>(),
                    programName = ProgramName.Val<string>(),
                    dataAuth = string.IsNullOrEmpty(DataAuth.Val<string>()) ? "1001" : DataAuth.Val<string>(),
                    snList = snList
                };

                string jsonData = JsonConvert.SerializeObject(requestData);
                Log.LogInfo("[WebApi]方法（DeviceSaveInfo）请求数据：" + jsonData);

                // 3. 调用接口
                var res = UtilsTools.PostApiTokenTLS_12(
                       UrlBase + "n2base-osb/http/interface/dev/device/link/DeviceSaveInfo",
                    jsonData);

                ret = JsonConvert.SerializeObject(res);
                Log.LogInfo("[WebApi]方法（DeviceSaveInfo）结果：" + ret);

                return new DriverHandlerResult(true, ret);
            }
            catch (Exception ex)
            {
                ret += ex.ToString();
                MessageBox.Show("DeviceSaveInfo：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }
        }

        [DriverHandler("UploadCheckData", "设备上传点检数据")]
        [Param("DeviceSn", DataType.String, "", Description = "设备编号(可选)")]
        [Param("CheckType", DataType.String, "", Description = "点检类型(必填)")]
        [Param("WorkSn", DataType.String, "", Description = "工作中心编码(必填)")]
        [Param("ProgramName", DataType.String, "", Description = "程序文件名(可选)")]
        [Param("DataAuth", DataType.String, "1001", Description = "组织机构/工厂(默认1001)")]
        [Param("ItemListJson", DataType.String, "", Description = "测试参数数组(JSON格式，必填)")]
        public IDriverHandlerResult UploadCheckData(
                ParamValue DeviceSn,
                ParamValue CheckType,
                ParamValue WorkSn,
                ParamValue ProgramName,
                ParamValue DataAuth,
                ParamValue ItemListJson)
        {
            string ret = "调用接口失败>>设备上传点检数据。";
            try
            {
                // 1. 解析测试参数数组
                var itemList = JsonConvert.DeserializeObject<List<CheckItem>>(ItemListJson.Val<string>());
                if (itemList == null || itemList.Count == 0)
                {
                    ret = "测试参数列表不能为空";
                    Log.LogError("[WebApi]方法（UploadCheckData）" + ret);
                    MessageBox.Show("UploadCheckData：" + ret);
                    return new DriverHandlerResult(false, ret);
                }

                // 2. 构建请求数据
                var requestData = new
                {
                    deviceSn = DeviceSn.Val<string>(),
                    checkType = CheckType.Val<string>(),
                    workSn = WorkSn.Val<string>(),
                    programName = ProgramName.Val<string>(),
                    dataAuth = string.IsNullOrEmpty(DataAuth.Val<string>()) ? "1001" : DataAuth.Val<string>(),
                    itemList = itemList
                };

                string jsonData = JsonConvert.SerializeObject(requestData);
                Log.LogInfo("[WebApi]方法（UploadCheckData）请求数据：" + jsonData);

                // 3. 调用接口
                var res = UtilsTools.PostApiTokenTLS_12(
                       UrlBase + "n2base-osb/http/interface/dev/device/link/UploadCheckData",
                    jsonData);

                ret = JsonConvert.SerializeObject(res);
                Log.LogInfo("[WebApi]方法（UploadCheckData）结果：" + ret);

                return new DriverHandlerResult(true, ret);
            }
            catch (Exception ex)
            {
                ret += ex.ToString();
                MessageBox.Show("UploadCheckData：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }
        }

        [DriverHandler("SaveTechInfo", "工艺参数上传")]
        [Param("DeviceSn", DataType.String, "", Description = "设备编号(必填)")]
        [Param("WorkSn", DataType.String, "", Description = "工作中心编码(必填)")]
        [Param("ProgramName", DataType.String, "", Description = "程序文件名(可选)")]
        [Param("OpTime", DataType.String, "", Description = "操作时间(必填，格式：yyyy-MM-dd HH:mm:ss)")]
        [Param("OpUser", DataType.String, "", Description = "操作人(必填)")]
        [Param("DataAuth", DataType.String, "1001", Description = "组织机构/工厂(默认1001)")]
        [Param("ProSn", DataType.String, "", Description = "产品SN(必填)")]
        [Param("ItemListJson", DataType.String, "", Description = "工艺参数数组(JSON格式，必填)")]
        public IDriverHandlerResult SaveTechInfo(
                ParamValue DeviceSn,
                ParamValue WorkSn,
                ParamValue ProgramName,
                ParamValue OpTime,
                ParamValue OpUser,
                ParamValue DataAuth,
                ParamValue ProSn,
                ParamValue ItemListJson)
        {
            string ret = "调用接口失败>>工艺参数上传。";
            try
            {
                // 1. 解析工艺参数数组
                var itemList = JsonConvert.DeserializeObject<List<TechItem>>(ItemListJson.Val<string>());
                if (itemList == null || itemList.Count == 0)
                {
                    ret = "工艺参数列表不能为空";
                    Log.LogError("[WebApi]方法（SaveTechInfo）" + ret);
                    MessageBox.Show("SaveTechInfo：" + ret);
                    return new DriverHandlerResult(false, ret);
                }

                // 2. 构建条码信息
                var snList = new[]
                {
            new
            {
                proSn = ProSn.Val<string>(),
                itemList = itemList
            }
        };

                // 3. 构建请求数据
                var requestData = new
                {
                    deviceSn = DeviceSn.Val<string>(),
                    workSn = WorkSn.Val<string>(),
                    programName = ProgramName.Val<string>(),
                    opTime = OpTime.Val<string>(),
                    opUser = OpUser.Val<string>(),
                    dataAuth = string.IsNullOrEmpty(DataAuth.Val<string>()) ? "1001" : DataAuth.Val<string>(),
                    snList = snList
                };

                string jsonData = JsonConvert.SerializeObject(requestData);
                Log.LogInfo("[WebApi]方法（SaveTechInfo）请求数据：" + jsonData);

                // 4. 调用接口
                var res = UtilsTools.PostApiTokenTLS_12(
                       UrlBase + "n2base-osb/http/interface/device/link/SaveTechInfo",
                    jsonData);

                ret = JsonConvert.SerializeObject(res);
                Log.LogInfo("[WebApi]方法（SaveTechInfo）结果：" + ret);

                return new DriverHandlerResult(true, ret);
            }
            catch (Exception ex)
            {
                ret += ex.ToString();
                MessageBox.Show("SaveTechInfo：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }
        }


        [DriverHandler("SaveFixOnline", "工装&治具上线")]
        [Param("OpType", DataType.String, "", Description = "操作类型(必填，1：上治具，2：下治具，3：治具交换)")]
        [Param("DeviceSn", DataType.String, "", Description = "设备编号(必填)")]
        [Param("WorkSn", DataType.String, "", Description = "工作中心编码(必填)")]
        [Param("JigSn", DataType.String, "", Description = "工装&治具SN(必填)")]
        [Param("OpTime", DataType.String, "", Description = "操作时间(必填，格式：yyyy-MM-dd HH:mm:ss)")]
        [Param("OpUser", DataType.String, "", Description = "操作人(必填)")]
        [Param("DataAuth", DataType.String, "1001", Description = "组织机构/工厂(默认1001)")]
        [Param("SnListJson", DataType.String, "", Description = "条码信息数组(JSON格式，必填)")]
        public IDriverHandlerResult SaveFixOnline(
                ParamValue OpType,
                ParamValue DeviceSn,
                ParamValue WorkSn,
                ParamValue JigSn,
                ParamValue OpTime,
                ParamValue OpUser,
                ParamValue DataAuth,
                ParamValue SnListJson)
        {
            string ret = "调用接口失败>>工装&治具上线。";
            try
            {
                // 1. 解析条码信息数组
                var snList = JsonConvert.DeserializeObject<List<FixSnInfo>>(SnListJson);
                if (snList == null || snList.Count == 0)
                {
                    ret = "条码信息列表不能为空";
                    Log.LogError("[WebApi]方法（SaveFixOnline）" + ret);
                    MessageBox.Show("SaveFixOnline：" + ret);
                    return new DriverHandlerResult(false, ret);
                }

                // 2. 构建请求数据
                var requestData = new
                {
                    opType = OpType.Val<string>(),
                    deviceSn = DeviceSn.Val<string>(),
                    workSn = WorkSn.Val<string>(),
                    jigSn = JigSn.Val<string>(),
                    opTime = OpTime.Val<string>(),
                    opUser = OpUser.Val<string>(),
                    dataAuth = string.IsNullOrEmpty(DataAuth.Val<string>()) ? "1001" : DataAuth.Val<string>(),
                    snList = snList
                };

                string jsonData = JsonConvert.SerializeObject(requestData);
                Log.LogInfo("[WebApi]方法（SaveFixOnline）请求数据：" + jsonData);

                // 3. 调用接口
                var res = UtilsTools.PostApiTokenTLS_12(
                       UrlBase + "n2base-osb/http/interface/dev/device/link/SaveFixOnline",
                    jsonData);

                ret = JsonConvert.SerializeObject(res);
                Log.LogInfo("[WebApi]方法（SaveFixOnline）结果：" + ret);

                return new DriverHandlerResult(true, ret);
            }
            catch (Exception ex)
            {
                ret += ex.ToString();
                MessageBox.Show("SaveFixOnline：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }
        }

        [DriverHandler("GetTechItemSubInfo", "获取关键件料号信息")]
        [Param("DeviceSn", DataType.String, "", Description = "设备编号(可选)")]
        [Param("WorkSn", DataType.String, "", Description = "工作中心编码(可选)")]
        [Param("ProSn", DataType.String, "", Description = "产品SN(必填)")]
        [Param("MoNumber", DataType.String, "", Description = "制令单(可选)")]
        [Param("DataAuth", DataType.String, "1001", Description = "组织机构/工厂(默认1001)")]
        public IDriverHandlerResult GetTechItemSubInfo(
                ParamValue DeviceSn,
                ParamValue WorkSn,
                ParamValue ProSn,
                ParamValue MoNumber,
                ParamValue DataAuth)
        {
            string ret = "调用接口失败>>获取关键件料号信息。";
            try
            {
                // 1. 构建请求数据
                var requestData = new
                {
                    deviceSn = DeviceSn.Val<string>(),
                    workSn = WorkSn.Val<string>(),
                    proSn = ProSn.Val<string>(),
                    moNumber = MoNumber.Val<string>(),
                    dataAuth = string.IsNullOrEmpty(DataAuth.Val<string>()) ? "1001" : DataAuth.Val<string>()
                };

                string jsonData = JsonConvert.SerializeObject(requestData);
                Log.LogInfo("[WebApi]方法（GetTechItemSubInfo）请求数据：" + jsonData);

                // 2. 调用接口
                var res = UtilsTools.PostApiTokenTLS_12(
                      UrlBase + "n2base-osb/http/interface/dev/device/link/GetTechItemSubInfo",
                    jsonData);

                ret = JsonConvert.SerializeObject(res);
                Log.LogInfo("[WebApi]方法（GetTechItemSubInfo）结果：" + ret);

                return new DriverHandlerResult(true, ret);
            }
            catch (Exception ex)
            {
                ret += ex.ToString();
                MessageBox.Show("GetTechItemSubInfo：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }
        }

        [DriverHandler("DeviceKeySnBindAct", "关键件绑定")]
        [Param("DeviceSn", DataType.String, "", Description = "设备编号(可选)")]
        [Param("Type", DataType.String, "", Description = "类型(必填，1：校验，2：绑定)")]
        [Param("WorkSn", DataType.String, "", Description = "工作中心编码(必填)")]
        [Param("ProSn", DataType.String, "", Description = "产品SN(必填)")]
        [Param("KeySn", DataType.String, "", Description = "关键件SN(必填)")]
        [Param("OpTime", DataType.String, "", Description = "操作时间(必填，格式：yyyy-MM-dd HH:mm:ss)")]
        [Param("OpUser", DataType.String, "", Description = "操作人(必填)")]
        [Param("DataAuth", DataType.String, "1001", Description = "组织机构/工厂(默认1001)")]
        public IDriverHandlerResult DeviceKeySnBindAct(
                ParamValue DeviceSn,
                ParamValue Type,
                ParamValue WorkSn,
                ParamValue ProSn,
                ParamValue KeySn,
                ParamValue OpTime,
                ParamValue OpUser,
                ParamValue DataAuth)
        {
            string ret = "调用接口失败>>关键件绑定。";
            try
            {
                // 1. 构建请求数据
                var requestData = new
                {
                    deviceSn = DeviceSn.Val<string>(),
                    type = Type.Val<string>(),
                    workSn = WorkSn.Val<string>(),
                    proSn = ProSn.Val<string>(),
                    keySn = KeySn.Val<string>(),
                    opTime = OpTime.Val<string>(),
                    opUser = OpUser.Val<string>(),
                    dataAuth = string.IsNullOrEmpty(DataAuth.Val<string>()) ? "1001" : DataAuth.Val<string>()
                };

                string jsonData = JsonConvert.SerializeObject(requestData);
                Log.LogInfo("[WebApi]方法（DeviceKeySnBindAct）请求数据：" + jsonData);

                // 2. 调用接口
                var res = UtilsTools.PostApiTokenTLS_12(
                       UrlBase + "n2base-osb/http/interface/dev/device/link/DeviceKeySnBindAct",
                    jsonData);

                ret = JsonConvert.SerializeObject(res);
                Log.LogInfo("[WebApi]方法（DeviceKeySnBindAct）结果：" + ret);

                return new DriverHandlerResult(true, ret);
            }
            catch (Exception ex)
            {
                ret += ex.ToString();
                MessageBox.Show("DeviceKeySnBindAct：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }
        }

        [DriverHandler("GetProMoNumberInfo", "根据SN获取制令单")]
        [Param("DeviceSn", DataType.String, "", Description = "设备编号(可选)")]
        [Param("ProSn", DataType.String, "", Description = "产品SN(必填)")]
        [Param("DataAuth", DataType.String, "1001", Description = "组织机构/工厂(默认1001)")]
        public IDriverHandlerResult GetProMoNumberInfo(
                ParamValue DeviceSn,
                ParamValue ProSn,
                ParamValue DataAuth)
        {
            string ret = "调用接口失败>>根据SN获取制令单。";
            try
            {
                // 1. 构建请求数据
                var requestData = new
                {
                    deviceSn = DeviceSn.Val<string>(),
                    proSn = ProSn.Val<string>(),
                    dataAuth = string.IsNullOrEmpty(DataAuth.Val<string>()) ? "1001" : DataAuth.Val<string>()
                };

                string jsonData = JsonConvert.SerializeObject(requestData);
                Log.LogInfo("[WebApi]方法（GetProMoNumberInfo）请求数据：" + jsonData);

                // 2. 调用接口
                var res = UtilsTools.PostApiTokenTLS_12(
                      UrlBase + "n2base-osb/http/interface/dev/device/link/GetProMoNumberInfo",
                    jsonData);

                ret = JsonConvert.SerializeObject(res);
                Log.LogInfo("[WebApi]方法（GetProMoNumberInfo）结果：" + ret);

                return new DriverHandlerResult(true, ret);
            }
            catch (Exception ex)
            {
                ret += ex.ToString();
                MessageBox.Show("GetProMoNumberInfo：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }
        }


        [DriverHandler("GetProTechNextGroupInfo", "获取后续工序")]
        [Param("DeviceSn", DataType.String, "", Description = "设备编号(可选)")]
        [Param("WorkSn", DataType.String, "", Description = "工作中心编码(可选)")]
        [Param("ProSn", DataType.String, "", Description = "产品SN(必填)")]
        [Param("DataAuth", DataType.String, "1001", Description = "组织机构/工厂(默认1001)")]
        public IDriverHandlerResult GetProTechNextGroupInfo(
                ParamValue DeviceSn,
                ParamValue WorkSn,
                ParamValue ProSn,
                ParamValue DataAuth)
        {
            string ret = "调用接口失败>>获取后续工序。";
            try
            {
                // 1. 构建请求数据
                var requestData = new
                {
                    deviceSn = DeviceSn.Val<string>(),
                    workSn = WorkSn.Val<string>(),
                    proSn = ProSn.Val<string>(),
                    dataAuth = string.IsNullOrEmpty(DataAuth.Val<string>()) ? "1001" : DataAuth.Val<string>()
                };

                string jsonData = JsonConvert.SerializeObject(requestData);
                Log.LogInfo("[WebApi]方法（GetProTechNextGroupInfo）请求数据：" + jsonData);

                // 2. 调用接口
                var res = UtilsTools.PostApiTokenTLS_12(
                      UrlBase + "n2base-osb/http/interface/dev/device/link/GetProTechNextGroupInfo",
                    jsonData);

                ret = JsonConvert.SerializeObject(res);
                Log.LogInfo("[WebApi]方法（GetProTechNextGroupInfo）结果：" + ret);

                return new DriverHandlerResult(true, ret);
            }
            catch (Exception ex)
            {
                ret += ex.ToString();
                MessageBox.Show("GetProTechNextGroupInfo：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }
        }

        [DriverHandler("DeviceProOutSnAct", "出厂条码回传给MES")]
        [Param("DeviceSn", DataType.String, "", Description = "设备编号(可选)")]
        [Param("WorkSn", DataType.String, "", Description = "工作中心编码(必填)")]
        [Param("ProSn", DataType.String, "", Description = "产品SN(必填)")]
        [Param("OutSn", DataType.String, "", Description = "出厂条码(必填)")]
        [Param("OpTime", DataType.String, "", Description = "操作时间(必填，格式：yyyy-MM-dd HH:mm:ss)")]
        [Param("OpUser", DataType.String, "", Description = "操作人(必填)")]
        [Param("DataAuth", DataType.String, "1001", Description = "组织机构/工厂(默认1001)")]
        public IDriverHandlerResult DeviceProOutSnAct(
                ParamValue DeviceSn,
                ParamValue WorkSn,
                ParamValue ProSn,
                ParamValue OutSn,
                ParamValue OpTime,
                ParamValue OpUser,
                ParamValue DataAuth)
        {
            string ret = "调用接口失败>>出厂条码回传给MES。";
            try
            {
                // 1. 构建请求数据
                var requestData = new
                {
                    deviceSn = DeviceSn.Val<string>(),
                    workSn = WorkSn.Val<string>(),
                    proSn = ProSn.Val<string>(),
                    outSn = OutSn.Val<string>(),
                    opTime = OpTime.Val<string>(),
                    opUser = OpUser.Val<string>(),
                    dataAuth = string.IsNullOrEmpty(DataAuth.Val<string>()) ? "1001" : DataAuth.Val<string>()
                };

                string jsonData = JsonConvert.SerializeObject(requestData);
                Log.LogInfo("[WebApi]方法（DeviceProOutSnAct）请求数据：" + jsonData);

                // 2. 调用接口
                var res = UtilsTools.PostApiTokenTLS_12(
                       UrlBase + "n2base-osb/http/interface/dev/device/link/DeviceProOutSnAct",
                    jsonData);

                ret = JsonConvert.SerializeObject(res);
                Log.LogInfo("[WebApi]方法（DeviceProOutSnAct）结果：" + ret);

                return new DriverHandlerResult(true, ret);
            }
            catch (Exception ex)
            {
                ret += ex.ToString();
                MessageBox.Show("DeviceProOutSnAct：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }
        }


        [DriverHandler("DeviceProOutSnBindAct", "MES条码转换")]
        [Param("DeviceSn", DataType.String, "", Description = "设备编号(可选)")]
        [Param("WorkSn", DataType.String, "", Description = "工作中心编码(必填)")]
        [Param("ProSn", DataType.String, "", Description = "产品SN(必填)")]
        [Param("OutSn", DataType.String, "", Description = "出厂条码(必填)")]
        [Param("OpTime", DataType.String, "", Description = "操作时间(必填，格式：yyyy-MM-dd HH:mm:ss)")]
        [Param("OpUser", DataType.String, "", Description = "操作人(必填)")]
        [Param("DataAuth", DataType.String, "1001", Description = "组织机构/工厂(默认1001)")]
        public IDriverHandlerResult DeviceProOutSnBindAct(
                ParamValue DeviceSn,
                ParamValue WorkSn,
                ParamValue ProSn,
                ParamValue OutSn,
                ParamValue OpTime,
                ParamValue OpUser,
                ParamValue DataAuth)
        {
            string ret = "调用接口失败>>MES条码转换。";
            try
            {
                // 1. 构建请求数据
                var requestData = new
                {
                    deviceSn = DeviceSn.Val<string>(),
                    workSn = WorkSn.Val<string>(),
                    proSn = ProSn.Val<string>(),
                    outSn = OutSn.Val<string>(),
                    opTime = OpTime.Val<string>(),
                    opUser = OpUser.Val<string>(),
                    dataAuth = string.IsNullOrEmpty(DataAuth.Val<string>()) ? "1001" : DataAuth.Val<string>()
                };

                string jsonData = JsonConvert.SerializeObject(requestData);
                Log.LogInfo("[WebApi]方法（DeviceProOutSnBindAct）请求数据：" + jsonData);

                // 2. 调用接口
                var res = UtilsTools.PostApiTokenTLS_12(
                       UrlBase + "n2base-osb/http/interface/dev/device/link/DeviceProOutSnBindAct",
                    jsonData);

                ret = JsonConvert.SerializeObject(res);
                Log.LogInfo("[WebApi]方法（DeviceProOutSnBindAct）结果：" + ret);

                return new DriverHandlerResult(true, ret);
            }
            catch (Exception ex)
            {
                ret += ex.ToString();
                MessageBox.Show("DeviceProOutSnBindAct：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }
        }


        [DriverHandler("GetProOutBindInfo", "查询出厂条码绑定记录")]
        [Param("DataAuth", DataType.String, "1001", Description = "组织机构/工厂(默认1001)")]
        [Param("ProSn", DataType.String, "", Description = "产品SN(可选，但不能都为空)")]
        [Param("OutSn", DataType.String, "", Description = "出厂条码(可选，但不能都为空)")]
        public IDriverHandlerResult GetProOutBindInfo(
                ParamValue DataAuth,
                ParamValue ProSn,
                ParamValue OutSn)
        {
            string ret = "调用接口失败>>查询出厂条码绑定记录。";
            try
            {
                // 1. 验证查询条件：proSn和outSn不能都为空
                string proSn = ProSn.Val<string>();
                string outSn = OutSn.Val<string>();
                if (string.IsNullOrEmpty(proSn) && string.IsNullOrEmpty(outSn))
                {
                    ret = "产品SN和出厂条码不能都为空，至少提供一个查询条件";
                    Log.LogError("[WebApi]方法（GetProOutBindInfo）" + ret);
                    MessageBox.Show("GetProOutBindInfo：" + ret);
                    return new DriverHandlerResult(false, ret);
                }

                // 2. 构建请求数据
                var requestData = new
                {
                    dataAuth = string.IsNullOrEmpty(DataAuth.Val<string>()) ? "1001" : DataAuth.Val<string>(),
                    proSn = proSn,
                    outSn = outSn
                };

                string jsonData = JsonConvert.SerializeObject(requestData);
                Log.LogInfo("[WebApi]方法（GetProOutBindInfo）请求数据：" + jsonData);

                // 3. 调用接口
                var res = UtilsTools.PostApiTokenTLS_12(
                      UrlBase + "n2base-osb/http/interface/dev/device/link/GetProOutBindInfo",
                    jsonData);

                ret = JsonConvert.SerializeObject(res);
                Log.LogInfo("[WebApi]方法（GetProOutBindInfo）结果：" + ret);

                return new DriverHandlerResult(true, ret);
            }
            catch (Exception ex)
            {
                ret += ex.ToString();
                MessageBox.Show("GetProOutBindInfo：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }
        }

        [DriverHandler("GetEsopFileInfo", "获取ESOP文件路径")]
        [Param("WorkSn", DataType.String, "", Description = "工作中心编码(必填)")]
        [Param("ModelCode", DataType.String, "", Description = "产品料号(必填)")]
        [Param("Face", DataType.String, "", Description = "面别(必填，0:单面，1：正面，2：反面)")]
        [Param("DataAuth", DataType.String, "1001", Description = "组织机构/工厂(默认1001)")]
        public IDriverHandlerResult GetEsopFileInfo(
                ParamValue WorkSn,
                ParamValue ModelCode,
                ParamValue Face,
                ParamValue DataAuth)
        {
            string ret = "调用接口失败>>获取ESOP文件路径。";
            try
            {
                // 1. 构建请求数据
                var requestData = new
                {
                    workSn = WorkSn.Val<string>(),
                    modelCode = ModelCode.Val<string>(),
                    face = Face.Val<string>(),
                    dataAuth = string.IsNullOrEmpty(DataAuth.Val<string>()) ? "1001" : DataAuth.Val<string>()
                };

                string jsonData = JsonConvert.SerializeObject(requestData);
                Log.LogInfo("[WebApi]方法（GetEsopFileInfo）请求数据：" + jsonData);

                // 2. 调用接口
                var res = UtilsTools.PostApiTokenTLS_12(
                      UrlBase + "http://172.19.162.51:8180/n2base-osb/http/interface/dev/device/link/GetEsopFileInfo",
                    jsonData);

                ret = JsonConvert.SerializeObject(res);
                Log.LogInfo("[WebApi]方法（GetEsopFileInfo）结果：" + ret);

                return new DriverHandlerResult(true, ret);
            }
            catch (Exception ex)
            {
                ret += ex.ToString();
                MessageBox.Show("GetEsopFileInfo：" + ex.ToString());
                return new DriverHandlerResult(false, ret);
            }
        }


    }
}
