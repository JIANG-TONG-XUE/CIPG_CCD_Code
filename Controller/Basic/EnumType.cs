using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EvtApp.Controller
{

    public enum DataType
    {
        Bool,
        Byte,
        Int16,
        UInt16,
        Int32,
        UInt32,
        Int64,
        UInt64,
        Single,
        Double,
        String,
        DateTime
    }

    public enum DriverType
    {
        Undefine,
        Controller,
        TcpIp,
        UpdServer,
        Modbus,
        IoBoard,
        Screwer,
        RFID,
        EvtServer,
        MesServer,
        Adam6217,
        Atfeq,
        Database,
        HalconClient,
        HalconServer,
        Mdpw,
        ScrewGun,
        GtnDriver,
        PLC,
        Scanner,
        KeyenceDLEN,
        MateriaLamp,
        Spotcheck,
        Printer,
        FrequencyTransformer,
        WeightContrller,
        ScrewGun_OpenProtocol,
        Barometer,
        Electricity,
        HIK,
        AngleDriver
    }

    public enum StationType {
        
        Unknow = 0,
        Common = 1 << 0,
        RobotScrew = 1<<1,
        AOI = 1 << 2,
        MultiAxesScrew = 1 << 3,
        LeakTest = 1 << 4,
        Mes = 1 << 5,
        ScrewData = 1 << 6,
        H5uPlc = 1 << 7,
        Glink = 1 << 8,
        Robot = 1 << 9,
        Labeling = 1<<10,
        EmiMb = 1 << 11,
        DannyColeNailsSupply = 1<<12,
        MultiaxisScrew = 1<< 13,
        CoverPlate = 1 << 14,
        HumanStation = 1 << 15,
        AutoReverseStation = 1 << 16,
        PumpingStation = 1<< 17,
        SmtHandle = 1 << 18,
    }

    public enum ProcessStatus
    {
        Unknow,
        Found,
        NoFound,
        Error,
        Fail,
        NG,
        FailPass,
        Pass,
        PassFail
    }
}
