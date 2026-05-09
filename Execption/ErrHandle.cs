using EvtApp.Common.Config;
using EvtApp.Controller;
using EvtApp.Controller.Drivers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Execption {

    /// <summary>
    /// 软件异常异常 -1 ~ -100
    /// 硬件异常 -100 ~ -200
    /// 配置异常 -200 ~ -300
    /// 网络异常 -300 ~ -400
    /// </summary>
    public enum ErrorCode { 
        
        SystemError = -1,
        [Description("46142230001")]
        MemoryException = -2,
        [Description("46142230002")]
        CPUException = -3,

        DrivicesError = -100,
        [Description("46142130001")]
        GlinkGtnInitErr = -101,
        [Description("46142130001")]
        GlinkGtnRuntErr = -102,

        GlinkGtnNoMatch = -103,

        RobotInitErr = -104,
        RobotRunErr = -105,
        GlinkIOInitErr = -106,
        CameraInitErr = -107,
        CameraRunErr = -108,
        ScrewGunInitErr = -109,
        ScrewRunErr = -110,
        NailerErr = -111,//供钉机器异常

        PlcInitErr = -112,
        ReadPlcErr = -113,

        ConfigErr = -200,
        DriverMismatch = -201,
        TypeUnMatch = -202,

        NetError = -300,
        [Description("46142220001")]
        MesError = -301,
    }

    public class ErrHandle {

        static EvtDriver Evt = new EvtDriver();
        static BasicModle Config = new BasicModle();

        private static string GetEnumDescription(Enum value) {
            var fieldInfo = value.GetType().GetField(value.ToString());
            var descriptionAttribute = (DescriptionAttribute)Attribute.GetCustomAttribute(fieldInfo, typeof(DescriptionAttribute));
            return descriptionAttribute != null ? descriptionAttribute.Description : "";
        }

        public static void SetErrStat(ErrorCode code) {
            
            var station = new ParamValue(
                "Station", 
                string.IsNullOrEmpty(Config.Station) ? "UnknowStation" : Config.Station);
            try {
                
                var errcode = GetEnumDescription(code);
                
                if (!string.IsNullOrEmpty(errcode)) {

                    var Code = new ParamValue("Code", errcode);
                    Evt.SendErrMsg(station, Code);
                }
            } 
            catch (Exception ex) {

                Evt.SendMsg(station, new ParamValue("Msg",$"触发异常上报错误，请关注：{ex.StackTrace}；{ex.Message}"));
            }
        }
        public static void ReportWarn(Exception ex, string addmsg = "", bool onlysoft = true) {
            
            try {

                MessageBox.Show($"此处程序可能存在异常：{ex.StackTrace}；{ex.Message}");
                var softmsg = $"请软件开发人员关注(非软件人员可忽略)，" +
                    $"此处程序可能存在异常：{ex.StackTrace}；{ex.Message};{addmsg}\n\n\r。" +
                    $"虽非致命错误，请尽快完善,争取做到软件0异常提示。";
                var msg = $"请注意{addmsg}:{ex.StackTrace};{ex.Message}";
                var station = new ParamValue("Station", string.IsNullOrEmpty(Config.Station) ? "UnknowStation" : Config.Station);

                if (onlysoft) {
                    Evt.SendMsg(station, new ParamValue("Msg",$"{softmsg}"));
                } 
                else {
                    Evt.SendMsg(station, new ParamValue("Msg", $"{msg}"));
                }
                
            } catch (Exception) {

            }
        }
        public static void SendWarnMsg(string Msg,string Station) {

            try {

                var station = new ParamValue("Station", Station);
                Evt.SendMsg(station, new ParamValue("Msg", $"{Msg}"));

            } catch (Exception) {

            }
        }
        public static void SetCoreDump() { 
        
        }
    }
}
