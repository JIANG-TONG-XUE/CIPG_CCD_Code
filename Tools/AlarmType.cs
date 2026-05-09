using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Tools {
    public enum AlarmType {

        /// <summary>
        /// 屏蔽强制点检
        /// </summary>
        [Description("00532230001")]
        NoSoptCheck,
        /// <summary>
        /// 上传数据校验
        /// </summary>
        [Description("46170200001")]
        UploadDataCheck,
        /// <summary>
        /// IPQC参数确认
        /// </summary>
        [Description("46176230002")]
        IPQCCheck,
        /// <summary>
        /// 门锁异常
        /// </summary>
        [Description("46158130003")]
        AskDoorUnLock,

        /// <summary>
        /// 点检结果确认
        /// </summary>
        [Description("46152130005")]
        SoptCheckResult,

        [Description("00512100001")]
        WeightReset,
        /// <summary>
        /// 教导模式
        /// </summary>
        [Description("0056110004")]
        PositionRemember,
        /// <summary>
        /// 误触
        /// </summary>
        [Description("0054410001")]
        GetWrongMateria,
        /// <summary>
        /// 修改设备参数
        /// </summary>
        [Description("00520150001")]
        ParameterChange,
        /// <summary>
        /// 修改工艺参数
        /// </summary>
        [Description("46176230001")]
        ParamsChange,
        /// <summary>
        /// 气压报警
        /// </summary>
        [Description("46152130002")]
        Air_Pressure_Alarm,
        /// <summary>
        /// 取料失败
        /// </summary>
        [Description("44150230001")]
        Material_Retrieval_Failed,
        /// <summary>
        /// 视觉检测NG
        /// </summary>
        [Description("44150230002")]
        Visual_Inspection_NG,
        /// <summary>
        /// 视觉引导NG 超范围
        /// </summary>
        [Description("46164130001")]
        Visual_Guide_NG,
        /// <summary>
        /// 点激光测量NG
        /// </summary>
        [Description("46152130001")]
        PointLaser_Measurement_NG,
        /// <summary>
        /// 顶升到位
        /// </summary>
        [Description("46154130001")]
        Jacking_In_Place_NG,
        /// <summary>
        /// 锁附NG
        /// </summary>
        [Description("46158230001")]
        ScrewNG,
        /// <summary>
        /// 卡钉
        /// </summary>
        [Description("46156130001")]
        SendNailsFail,
        /// <summary>
        /// 卡板
        /// </summary>
        [Description("46154130002")]
        CarrierBoardBlockage,
        /// <summary>
        /// 缺料报警
        /// </summary>
        [Description("46160100001")]
        MaterialShortage,
        /// <summary>
        /// 作业停留超时报警
        /// </summary>
        [Description("")]
        WorkTimeOut,
        /// <summary>
        /// 磁开光电感应超时
        /// </summary>
        [Description("46156230001")]
        SingnalTimeOut,
        /// <summary>
        /// 螺丝枪发生错误
        /// </summary>
        [Description("46158130001")]
        ScrewGunErr,
        /// <summary>
        /// NG 物料堆满
        /// </summary>
        [Description("46160130001")]
        NgMateriasFull,
        /// <summary>
        /// 产品机种与流程不匹配
        /// </summary>
        [Description("46142230003")]
        ProductIsNotMatch,
        /// <summary>
        /// 扭矩点检不合格
        /// </summary>
        [Description("46162130001")]
        TorqueSpotCheckNG,
        /// <summary>
        /// 视觉引导、检测匹配失败或超时
        /// </summary>
        [Description("46164130002")]
        Visual_Match_NG,
        /// <summary>
        /// 供钉机自身报错，自动复位失败
        /// </summary>
        [Description("46158130002")]
        NailingMachineError,

        /// <summary>
        /// 供钉机自身报错，自动复位失败
        /// </summary>
        [Description("46160130002")]
        NailingMachineShort,
        /// <summary>
        /// 硬盘容量不足
        /// </summary>
        [Description("46142230004")]
        InsufficientHardDiskCapacity,
        /// <summary>
        /// 标签打印异常
        /// </summary>
        [Description("46168130001")]
        LablePrintNG,
        /// <summary>
        /// 安全门打开
        /// </summary>
        [Description("46142230005")]
        DoorIsOpen,
        /// <summary>
        /// 工装使用错误
        /// </summary>
        [Description("46156230002")]
        ToolsUseError,
        /// <summary>
        /// 关键件绑定错误
        /// </summary>
        [Description("46170230001")]
        BindCodeError,
        /// <summary>
        /// 激光测量人工确认
        /// </summary>
        [Description("46152130003")]
        PointLaser_Measurement_Judge,
        /// <summary>
        /// 气密测量人工确认
        /// </summary>
        [Description("46152130004")]
        AirTestNg,
        /// <summary>
        /// 供钉机清异常，人工确认首次锁附
        /// </summary>
        [Description("46160130003")]
        NailingCheck,
        /// <summary>
        /// 产品停留超时
        /// </summary>
        [Description("46142120002")]
        StayTimeOver,
        /// <summary>
        /// 品质工装确认
        /// </summary>
        [Description("46186330001")]
        KeyToolsCheck,
    }
}
