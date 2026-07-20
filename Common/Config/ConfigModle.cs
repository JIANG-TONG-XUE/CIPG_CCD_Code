using EvtApp.Config;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Common.Config
{

    public class NailsConfig {

        /// <summary>
        /// 备料区域螺钉数量
        /// </summary>
        [Description("备料区域螺钉数量")]
        public string PrepAreaNums;
        /// <summary>
        /// 螺钉检测区域数量
        /// </summary>
        [Description("螺钉检测区域数量")]
        public string CheckAreaNums;
        /// <summary>
        /// 清洁区域数量
        /// </summary>
        [Description("清洁区域数量")]
        public string CleanAreaNums;
        /// <summary>
        /// 管内区域数量
        /// </summary>
        [Description("管内区域数量")]
        public string PipeAreaNums;
        /// <summary>
        /// 头部区域数量
        /// </summary>
        [Description("头部区域数量")]
        public string HeadAreaNums;
        /// <summary>
        /// 连续出钉数量（用于保养计算）
        /// </summary>
        [Description("连续出钉数量")]
        public string SendNailsCount;
        /// <summary>
        /// 是否使用长短钉检测逻辑
        /// </summary>
        [Description("是否使用长短钉检测逻辑")]
        public bool ExitCheckArea= true;

        public NailsConfig() {

            ConfigHelps.ReadStr("PrepAreaNums", ref PrepAreaNums);
            ConfigHelps.ReadStr("CheckAreaNums", ref CheckAreaNums);
            ConfigHelps.ReadStr("CleanAreaNums", ref CleanAreaNums);
            ConfigHelps.ReadStr("PipeAreaNums", ref PipeAreaNums);
            ConfigHelps.ReadStr("HeadAreaNums", ref HeadAreaNums);
            ConfigHelps.ReadStr("SendNailsCount", ref SendNailsCount);
            ConfigHelps.ReadBool("ExitCheckArea", ref ExitCheckArea);
        }
    }

    public class BasicModle
    {
        [Description("工站类型")]
        public string StationType;
        [Description("工作线体")]
        public string Line;
        [Description("本站工作中心")]
        public string Station;
        [Description("上站工作中心")]
        public string LastStion;
        [Description("下站工作中心")]
        public string NextStation;
        [Description("工序名称")]
        public string WorkStep;

        [Description("MES-CheckIN")]
        public string CheckIN = true.ToString();
        [Description("MES-CheckOUT")]
        public string CheckOUT = true.ToString();
        [Description("UseNewMes")]
        public string UseNewMes = true.ToString();
        
        [Description("MES-UploadData")]
        public string UploadData;
        [Description("MES-EnableApi")]
        public string EnableApi;
        [Description("MES-WatchDog")]
        public string MesWatchDog;
        [Description("是否首站")]
        public string IsFirst = false.ToString();
        [Description("机种号校验")]
        public bool ProductCheck = true;

        [Description("HikvisionMac")]
        public string HikvisionMac;
        [Description("在线备份")]
        public string OnlineBackup = false.ToString();
        [Description("PipeNail")]
        public bool PipeNail;
        [Description("使用默认工站配置")]
        public string UseDefaultStation = false.ToString();
        [Description("离线工站模式")]
        public string OfflineStation = false.ToString();
        [Description("自动更新设备配置")]
        public string UploadCfg;

        [Description("料盘总数量")]
        public string MateriaToltalNum;
        [Description("供料机总数量")]
        public string FeederCounts;
        [Description("机械臂指令偏移")]
        public string RobotCmdOffset;
        [Description("机械臂料仓偏移")]
        public string RobotCmdFeedOffset;
        [Description("机械臂起始")]
        public string RobotStartCmd;
        [Description("机械臂取料起始程序")]
        public string RobotStartGetMateria;
        [Description("机械臂读码起始程序")]
        public string RobotStartReadQr;

        [Description("供料机ID与所在格位绑定")]
        public string MateriaIndexInfo;
        [Description("当前机械臂指令")]
        public string RobotCmd;
        [Description("当前视觉检测指令")]
        public string VisionCheckCmd;
        [Description("当前供料机")]
        public string FeederID;
        [Description("语言选择")]
        public string Language;
        [Description("CT基准时间")]
        public string BaseCtAddTime = "15";
        
        [Description("X导程")]
        public string ScrewsXLead;
        [Description("Y导程")]
        public string ScrewsYLead;
        [Description("Z导程")]
        public string ScrewsZLead;
        [Description("脉冲数")]
        public string PulseNumber;
        [Description("使能导程脉冲转换")]
        public string EnableScrewsLeadChange = false.ToString();

        public BasicModle()
        {
            ConfigHelps.ReadStr("Line", ref Line);
            ConfigHelps.ReadStr("StationType", ref StationType);
            ConfigHelps.ReadStr("Station", ref Station);
            ConfigHelps.ReadStr("WorkStep", ref WorkStep);
            ConfigHelps.ReadStr("LastStion", ref LastStion);
            ConfigHelps.ReadStr("NextStation", ref NextStation);
            ConfigHelps.ReadStr("CheckIN", ref CheckIN);
            ConfigHelps.ReadStr("CheckOUT", ref CheckOUT);
            ConfigHelps.ReadStr("UseNewMes", ref UseNewMes);
            ConfigHelps.ReadStr("UploadCfg", ref UploadCfg);
            ConfigHelps.ReadStr("HikvisionMac", ref HikvisionMac);
            ConfigHelps.ReadBool("PipeNail", ref PipeNail);
            ConfigHelps.ReadStr("MateriaToltalNum", ref MateriaToltalNum);
            ConfigHelps.ReadStr("FeederCounts", ref FeederCounts);
            ConfigHelps.ReadStr("RobotCmdOffset", ref RobotCmdOffset);
            ConfigHelps.ReadStr("RobotCmdFeedOffset", ref RobotCmdFeedOffset);
            ConfigHelps.ReadStr("RobotStartCmd", ref RobotStartCmd);
            ConfigHelps.ReadStr("RobotStartGetMateria", ref RobotStartGetMateria);
            ConfigHelps.ReadStr("RobotStartReadQr", ref RobotStartReadQr);
            ConfigHelps.ReadStr("MateriaIndexInfo", ref MateriaIndexInfo);
            ConfigHelps.ReadStr("RobotCmd", ref RobotCmd);
            ConfigHelps.ReadStr("VisionCheckCmd", ref VisionCheckCmd);
            ConfigHelps.ReadStr("FeederID", ref FeederID);
            ConfigHelps.ReadStr("BaseCtAddTime", ref BaseCtAddTime);
            ConfigHelps.ReadStr("OnlineBackup",ref OnlineBackup);
            ConfigHelps.ReadStr("UseDefaultStation", ref UseDefaultStation);
            ConfigHelps.ReadStr("IsFirst", ref IsFirst);

            ConfigHelps.ReadBool("ProductCheck", ref ProductCheck);
            ConfigHelps.ReadStr("ScrewsXLead", ref ScrewsXLead);
            ConfigHelps.ReadStr("ScrewsYLead", ref ScrewsYLead);
            ConfigHelps.ReadStr("ScrewsZLead", ref ScrewsZLead);
            ConfigHelps.ReadStr("PulseNumber", ref PulseNumber);
            ConfigHelps.ReadStr("EnableScrewsLeadChange", ref EnableScrewsLeadChange);
        }

    }

    public class HumanConfigModel {

        public string NextStation;
        [Description("螺丝枪1 IP")]
        public string Screw1GunIp;
        [Description("螺丝枪2 IP")]
        public string Screw2GunIp;
        [Description("螺丝枪1 类型")]
        public string Screw1Type;
        [Description("螺丝枪2 类型")]
        public string Screw2Type;
        [Description("螺丝枪1 使能")]
        public bool Screw1Enable = false;
        [Description("螺丝枪2 使能")]
        public bool Screw2Enable = false;
        
        [Description("Rfid 端口")]
        public string RfidCom;
        [Description("Rfid 地址")]
        public string RfidId;

        [Description("Io板卡类型")]
        public string IoBoardType;
        [Description("Io板卡端口")]
        public string IoBoardCom;

        [Description("物料灯端口")]
        public string MateriaLampCom;
        [Description("物料灯数量")]
        public string MateriaLampCounts;
        [Description("物料灯称重绑定")]
        public string MateriaCells;

        [Description("称重端口")]
        public string WeightCom;
        [Description("连续采集数量个数")]
        public string WeightDataCount = "15";
        [Description("称重数据稳定灵敏度")]
        public string WeightDataSensitivity = "0.3";

        [Description("定位力臂端口")]
        public string AngleCom;
        [Description("PCBA定位端口")]
        public string PCBAAngleCom;
        [Description("PCBA定位关系映射")]
        public string PCBAAngleBind;

        [Description("静电仪端口")]
        public string ElecCom;
        [Description("静电仪地址")]
        public string ElecId;

        [Description("相机MAC")]
        public string Cameramac;
        [Description("相机种类")]
        public string CameraType;
        [Description("拍照曝光")]
        public string PhotoExposure = "100000";
        [Description("录像曝光")]
        public string RecordExposure = "100000";

        [Description("光标位置")]
        public string CursorFocus;

        [Description("进入休眠时间")]
        public string Nud_SleepTime;

        [Description("MES-CheckIN")]
        public bool CheckIN = true;
        [Description("MES-CheckOUT")]
        public bool CheckOUT = true;

        [Description("离线工站")]
        public bool OfflineStation = false;
        [Description("首站")]
        public bool FirstStation = false;
        [Description("末站")]
        public bool EndStation = false;

        [Description("下站预校验")]
        public bool PreCheck = false;

        [Description("启用相机")]
        public bool EnableCarmera = false;
        /// <summary>
        /// 镜像工站
        /// </summary>
        [Description("镜像工站")]
        public bool MirrorStation = false;

        public HumanConfigModel()
        {

            // 螺丝枪配置
            ConfigHelps.ReadStr("Screw1GunIp", ref Screw1GunIp);
            ConfigHelps.ReadStr("Screw1Type", ref Screw1Type);
            ConfigHelps.ReadBool("Screw1Enable", ref Screw1Enable);

            ConfigHelps.ReadStr("Screw2GunIp", ref Screw2GunIp);
            ConfigHelps.ReadStr("Screw2Type", ref Screw2Type);
            ConfigHelps.ReadBool("Screw2Enable", ref Screw2Enable);

            // RFID 配置
            ConfigHelps.ReadStr("RfidCom", ref RfidCom);
            ConfigHelps.ReadStr("RfidId", ref RfidId);

            // IO板卡配置
            ConfigHelps.ReadStr("IoBoardType", ref IoBoardType);
            ConfigHelps.ReadStr("IoBoardCom", ref IoBoardCom);

            // 物料灯配置
            ConfigHelps.ReadStr("MateriaLampCom", ref MateriaLampCom);
            ConfigHelps.ReadStr("MateriaLampCounts", ref MateriaLampCounts);
            ConfigHelps.ReadStr("MateriaCells", ref MateriaCells);

            // 称重与定位配置
            ConfigHelps.ReadStr("WeightCom", ref WeightCom);
            ConfigHelps.ReadStr("WeightDataCount",ref WeightDataCount);
            ConfigHelps.ReadStr("WeightDataSensitivity", ref WeightDataSensitivity);
            ConfigHelps.ReadStr("AngleCom", ref AngleCom);
            ConfigHelps.ReadStr("PCBAAngleCom", ref PCBAAngleCom);
            ConfigHelps.ReadStr("PCBAAngleBind", ref PCBAAngleBind);

            // 静电仪配置
            ConfigHelps.ReadStr("ElecCom", ref ElecCom);
            ConfigHelps.ReadStr("ElecId", ref ElecId);

            // 相机配置
            ConfigHelps.ReadStr("Cameramac", ref Cameramac);
            ConfigHelps.ReadStr("CameraType", ref CameraType);
            ConfigHelps.ReadStr("PhotoExposure", ref PhotoExposure);
            ConfigHelps.ReadStr("RecordExposure", ref RecordExposure);
            ConfigHelps.ReadBool("EnableCarmera", ref EnableCarmera);

            // 界面配置
            ConfigHelps.ReadStr("CursorFocus", ref CursorFocus);
            ConfigHelps.ReadStr("Nud_SleepTime", ref Nud_SleepTime);

            // MES 功能配置
            ConfigHelps.ReadBool("CheckIN", ref CheckIN);
            ConfigHelps.ReadBool("CheckOUT", ref CheckOUT);

            // 站别标识
            ConfigHelps.ReadBool("FirstStation", ref FirstStation);
            ConfigHelps.ReadBool("EndStation", ref EndStation);
            ConfigHelps.ReadBool("OfflineStation", ref OfflineStation);
            ConfigHelps.ReadBool("MirrorStation", ref MirrorStation);

            // 校验配置
            ConfigHelps.ReadBool("PreCheck", ref PreCheck);
        }
    }
}
