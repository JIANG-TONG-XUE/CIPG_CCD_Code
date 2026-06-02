using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Tools
{
    class AlarmMessageUtils
    {
        /// <summary>
        /// 根据报警码获取报警消息
        /// </summary>
        public string GetAlarmMessage(int alarmCode)
        {
            switch (alarmCode)
            {
                case 1000: return "RFID读取NG";
                case 1001: return "检查工作中心NG";
                case 1002: return "过站NG";
                case 1003: return "上传NG";
                case 1004: return "相机拍照/检测NG";
                case 1005: return "扫码NG";
                case 1007: return "取料失败";
                case 1008: return "条码比对NG";
                case 1009: return "发送SN失败";
                case 1010: return "光源打开NG";
                case 1011: return "Pin针检测NG";
                case 1013: return "点检提示";
                case 1101: return "供料器1报警";
                case 1110: return "供料器1缺料";
                case 1151: return "工装比对NG";
                case 1251: return "组装压力超范围";
                default: return $"未知报警({alarmCode})";
            }
        }

        /// <summary>
        /// 获取1004的详细原因
        /// </summary>
        public string GetDetailMessageFor1004(int detailCode)
        {
            switch (detailCode)
            {
                case 1: return "供料器1引导NG";
                case 2: return "供料器2引导NG";
                case 11: return "供料器1检测NG";
                case 12: return "供料器2检测NG";
                case 21: return "下相机引导NG";
                case 31: return "下相机检测NG";
                case 41: return "A面检测NG";
                case 42: return "B面检测NG";
                case 43: return "C面检测NG";
                case 44: return "D面检测NG";
                case 50: return "透气阀检测NG";
                case 51: return "顶面检测NG";
                default: return $"未知详情({detailCode})";
            }
        }

    }


}
