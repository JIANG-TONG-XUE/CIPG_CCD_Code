using EvtApp.Common.Config;
using EvtApp.Config;
using EvtApp.Controller.Drivers;
using EvtApp.Execption;
using EvtApp.modle;
using EvtApp.modle.IOModle;
using EvtApp.Tools;
using EvtApp.Ui.Common;
using EvtApp.UI;
using EvtApp.UI.Process;
using hzevt.Public.Model.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Handles {

    [Bean(Type = typeof(IProcessController), Name = nameof(RobotHandle))]
    [StationType(StationType.Robot)]
    [ProcessController("RobotHandle", "机器人流程")]
    public class RobotHandle : BaseDriverManager, IProcessController {

        private static bool FancRobotInit = false;
        private Dictionary<string, bool> LoadProgramStats = new Dictionary<string, bool>();

        public enum RobotStat {

            SetCmd = 0,
            WaitRobotAckCmd = 1,
            WaitRobotFin = 2,
            PcResetRobotCmd = 3,
            PcClearSingnal = 4
        }

        [ProcessHandler("FancRobotMove","发那科机械臂移动")]
        [Param("RobotName", DataType.String, "FancRobot", Description = "The Name of Robot")]
        [Param("Command", DataType.String, "1", Description = "The Command of Robot")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult FancRobotMove(IProcedureContext context) {
            try {

                var DriverName = context.CurrentProc.Param("RobotName");
                var Cmd = ushort.Parse(context.CurrentProc.Param("Command"));
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                var driver = Driver(DriverName) as FanacRobotDriver;
                if (driver == null) {

                    context.Message = $"机械臂{DriverName}：未配置，未找到！！！";
                    ErrHandle.SendWarnMsg(context.Message,context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step1:Set Move Cmd
                var ret = driver.SetOutputUshort( new ParamValue("Channel", 3), new ParamValue("Value", Cmd));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step2:Check Cmd
                for (int i = 0; i < 20; i++) {

                    var channel = new ParamValue("Channel", (ushort)3);
                    ret = driver.ReadInputUshort(channel);
                    if (ret.Success && (ushort.Parse(channel) == Cmd)) {

                        break;
                    }

                    if (i == 19) {

                        context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                        return new ProcessResult(errorProcessIndex);
                    }

                    Thread.Sleep(50);
                }

                //Step3:Start Move
                //context.Log.LogInfo($"机械臂{DriverName}：设置值：{Cmd}；开始移动！！！", logid);
                ret = driver.SetOutPutBit(
                    new ParamValue("Channel", 65),
                    new ParamValue("Value", true));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                    Thread.Sleep(10000);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step4: Reset Cmd
                ret = driver.SetOutputUshort(new ParamValue("Channel", 3),new ParamValue("Value", (ushort)0));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step5:Check Move Is Finished?
                DateTime start = DateTime.Now;
                do {

                    ret = driver.ReadInputBit(new ParamValue("Channel", 65));
                    if (ret.Success && (bool)ret.Obj) {
                        break;
                    }

                    if ((DateTime.Now - start).TotalSeconds > 60) {

                        context.Message = $"机械臂{DriverName}：设置移动{Cmd}超时一分钟！！！";
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                        Thread.Sleep(10000);
                    }

                    Thread.Sleep(10);
                }
                while (true);

                //Step6:Reset Move
                ret = driver.SetOutPutBit(new ParamValue("Channel", 65), new ParamValue("Value", false));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动停止失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }

                ret = driver.SetOutPutBit(new ParamValue("Channel", 66),new ParamValue("Value", true));
                if (!ret.Success) {
                    
                    context.Message = $"机械臂{DriverName}：重置置移动失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }

                Thread.Sleep(100);

                ret = driver.SetOutPutBit( new ParamValue("Channel", 66), new ParamValue("Value", false));
                if (!ret.Success) {
                    context.Message = $"机械臂{DriverName}：重置置移动失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                ErrHandle.ReportWarn(ex);
                Thread.Sleep(10000);
                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("FancRobotMove1", "发那科机械臂移动")]
        [Param("RobotName", DataType.String, "FancRobot", Description = "The Name of Robot")]
        [Param("Command", DataType.String, "1", Description = "The Command of Robot")]
        [Param("SuccessProcess", DataType.String, "next", Description = "next process if fail")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult FancRobotMove1(IProcedureContext context) {
            try {

                var DriverName = context.CurrentProc.Param("RobotName");
                var Cmd = ushort.Parse(context.CurrentProc.Param("Command"));
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }


                var successProcess = context.CurrentProc.Param("SuccessProcess");
                var successProcessIndex = context.GetProcessIndexByName(successProcess.Value);
                if (successProcessIndex < 0) {
                    successProcessIndex = context.CurrentProcIndex + 1;
                }

                var driver = Driver(DriverName) as FanacRobotDriver;
                if (driver == null) {

                    context.Message = $"机械臂{DriverName}：未配置，未找到！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step1:Set Move Cmd
                var ret = driver.SetOutputUshort(new ParamValue("Channel", 3), new ParamValue("Value", Cmd));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step2:Check Cmd
                for (int i = 0; i < 20; i++) {

                    var channel = new ParamValue("Channel", (ushort)3);
                    ret = driver.ReadInputUshort(channel);
                    if (ret.Success && (ushort.Parse(channel) == Cmd)) {

                        break;
                    }

                    if (i == 19) {

                        context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                        return new ProcessResult(errorProcessIndex);
                    }

                    Thread.Sleep(50);
                }

                //Step3:Start Move
                //context.Log.LogInfo($"机械臂{DriverName}：设置值：{Cmd}；开始移动！！！", logid);
                ret = driver.SetOutPutBit(
                    new ParamValue("Channel", 65),
                    new ParamValue("Value", true));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                    Thread.Sleep(10000);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step4: Reset Cmd
                ret = driver.SetOutputUshort(new ParamValue("Channel", 3), new ParamValue("Value", (ushort)0));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step5:Check Move Is Finished?
                DateTime start = DateTime.Now;
                do {

                    ret = driver.ReadInputBit(new ParamValue("Channel", 65));
                    if (ret.Success && (bool)ret.Obj) {
                        break;
                    }

                    if ((DateTime.Now - start).TotalSeconds > 60) {

                        context.Message = $"机械臂{DriverName}：设置移动{Cmd}超时一分钟！！！";
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                        Thread.Sleep(10000);
                    }

                    Thread.Sleep(10);
                }
                while (true);

                //Step6:Reset Move
                ret = driver.SetOutPutBit(new ParamValue("Channel", 65), new ParamValue("Value", false));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动停止失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }

                ret = driver.SetOutPutBit(new ParamValue("Channel", 66), new ParamValue("Value", true));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：重置置移动失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }

                Thread.Sleep(100);

                ret = driver.SetOutPutBit(new ParamValue("Channel", 66), new ParamValue("Value", false));
                if (!ret.Success) {
                    context.Message = $"机械臂{DriverName}：重置置移动失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }

                return new ProcessResult(successProcessIndex);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                ErrHandle.ReportWarn(ex);
                Thread.Sleep(10000);
                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("FancSetProduct","发那科设置机种")]
        [Param("RobotName", DataType.String, "FancRobot", Description = "The Name of Robot")]
        [Param("Product", DataType.String, "2", Description = "1：E28A；2:800V；3：400V")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult FancSetProduct(IProcedureContext context) {
            try {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                var DriverName = context.CurrentProc.Param("RobotName");
                var Value = ushort.Parse(context.CurrentProc.Param("Product"));

                var driver = Driver(DriverName) as FanacRobotDriver;
                if (driver == null) {
                    
                    context.Message = $"机械臂{DriverName}：未配置，未找到！！！";
                    context.CurrentProc.Result = ProcessStatus.Error;

                    return new ProcessResult(errorProcessIndex);
                }

                //设置机种
                var ret = driver.SetOutputUshort(new ParamValue("Channel", 2), new ParamValue("Value", Value));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置产品型号异常{ret.Message}！！！";
                    context.CurrentProc.Result = ProcessStatus.Error;

                    return new ProcessResult(errorProcessIndex);
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            } 
            catch (Exception ex) {
                
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }
                
                ErrHandle.ReportWarn(ex);
                Thread.Sleep(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("FancSetOffset","发那科设置偏移数据")]
        [Param("RobotName", DataType.String, "FancRobot", Description = "The Name of Robot")]
        [Param("RobotProgram", DataType.String, "3", Description = "The Name of Robot")]
        [Param("XOffsetMax", DataType.String, "5.0", Description = "The XOffsetMax of Robot Offset")]
        [Param("YOffsetMax", DataType.String, "5.0", Description = "The YOffsetMax of Robot Offset")]
        [Param("AOffsetMax", DataType.String, "1.0", Description = "The AOffsetMax of Robot Offset")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult FancSetOffset(IProcedureContext context) {
            try {

                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                var RobotName = context.CurrentProc.Param("RobotName");

                var Robot = Driver(RobotName) as FanacRobotDriver;
                if (Robot == null) {

                    context.Message = $"上位机服务端未配置，无法发送偏移数据！！！";
                    context.CurrentProc.Result = ProcessStatus.Error;
                    var errorProcess = context.CurrentProc.Param("ErrorProcess");
                    var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);

                    return new ProcessResult(errorProcessIndex);
                }
            
                var offset = context.RobotOffset;
                var xoffsetmax = double.Parse(context.CurrentProc.Param("XOffsetMax"));
                var yoffsetmax = double.Parse(context.CurrentProc.Param("YOffsetMax"));
                var aoffsetmax = double.Parse(context.CurrentProc.Param("AOffsetMax"));


                if ( Math.Abs(offset.XOffset) > xoffsetmax
                    || Math.Abs(offset.YOffset) > yoffsetmax
                    || Math.Abs(offset.AOffset) > aoffsetmax ) {

                    var Message = 
                        $"视觉引导偏移量超范围：\n\r" +
                        $"设定X-Offst：{xoffsetmax} X-Offst({offset.XOffset})\n\r" +
                        $"设定Y-Offst：{yoffsetmax} Y-Offst({offset.YOffset})\n\r" +
                        $"设定A-Offst：{aoffsetmax} A-Offst({offset.AOffset})\n\r" +
                        $"系统重新偏移标定";

                    //报警
                    ErrHandle.SendWarnMsg(Message,context.BasicConfig.Station);

                    if (failProcessIndex > 0) {

                        var tools = new UtilsTools();
                        
                        tools.SetAlarm(false,false,true,true);
                        var from = new CountdownFrom(5, $"视觉引导偏移超范围，进行下一块获取");
                        from.ShowDialog();
                        tools.SetAlarm(true, false, false, false);

                        return new ProcessResult(failProcessIndex);
                    }

                    AlarmFrom alarm = new AlarmFrom(
                        AlarmType.Visual_Guide_NG,
                        context.StationInfo.Station,
                        "视觉引导偏移超范围,如果配置异常处理会执行异常处理，如无配置会重新获取偏移量并重新设置");
                    alarm.ShowDialog();

                    MessageBoxButtons messButton1 = MessageBoxButtons.OKCancel;
                    DialogResult result1 = MessageBox.Show($"视觉引导NG，请技术员处理排查：\n\r" +
                        $"1、手动重新调整被引导物的位置\n\r" +
                        $"2、查看视觉引导程序是否Mark点未找到\n\r" +
                        $"是 --》 再次引导尝试\n\r" +
                        $"取消--》 打不良", "提示", messButton1);
                    if (result1 == DialogResult.OK)
                    {
                        return new ProcessResult(context.CurrentProcIndex - 1);
                    }
                    else
                    {
                        var mes = new MesDriver();
                        var resss =mes.Sn_Pass_Staion(
                            new ParamValue("ModelNo", context.StationInfo.Mo),
                            new ParamValue("SerialNo", context.StationInfo.ProductSn),
                            new ParamValue("StationSN", context.StationInfo.Station),
                            new ParamValue("ResultStr", "NG"),
                            new ParamValue("Ng_Code", "A08"),
                            new ParamValue("Ng_Info", "引导异常"),
                            new ParamValue("PersonName", context.StationInfo.Worker)
                            );
                        var from = new CountdownFrom(5,$"MES NG过站:{resss.Message}");
                        from.ShowDialog();

                        return new ProcessResult(0);
                    }
                } 
                else {

                    var msg = $"{offset.XOffset + 0.001},{offset.YOffset},{offset.AOffset},0";

                    // 创建TCP监听器
                    var listener = new TcpListener(IPAddress.Any, 6666);
                    listener.Start();

                    context.Log.LogInfo("创建服务端成功");
                    var ret = Robot.SetOutputUshort(new ParamValue("Channel", 3),
                        new ParamValue("Value", int.Parse(context.CurrentProc.Param("RobotProgram").Value)));

                    // 接受客户端连接请求
                    TcpClient client = listener.AcceptTcpClient();
                    context.Log.LogInfo("客户端已经连接");

                    // 获取客户端的网络流
                    NetworkStream stream = client.GetStream();

                    // 读取客户端发送的数据
                    byte[] buffer = new byte[1024];
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    string data = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    context.Log.LogInfo( "接收到客户端数据" + data);

                    context.Log.LogInfo("开始发送偏移数据" + msg);
                    byte[] responseData = Encoding.UTF8.GetBytes(msg);
                    stream.Write(responseData, 0, responseData.Length);
                    context.Log.LogInfo( "已向客户端发送数据" + msg);

                    do {
                        
                        ret = Robot.ReadInputBit(new ParamValue("Command", 81));
                        if (ret.Success && (bool)ret.Obj) {

                            Robot.SetOutputUshort(new ParamValue("Channel", 3), new ParamValue("Value", 0));
                            listener.Stop();

                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }
                    }
                    while (true);
                }

            }
            catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                ErrHandle.ReportWarn(ex);
                Thread.Sleep(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }


        [ProcessHandler("FancSetOffsetV2", "发那科设置偏移数据")]
        [Param("RobotName", DataType.String, "FancRobot", Description = "The Name of Robot")]
        [Param("RobotProgram", DataType.String, "3", Description = "The Name of Robot")]
        [Param("XOffsetMax", DataType.String, "5.0", Description = "The XOffsetMax of Robot Offset")]
        [Param("YOffsetMax", DataType.String, "5.0", Description = "The YOffsetMax of Robot Offset")]
        [Param("AOffsetMax", DataType.String, "1.0", Description = "The AOffsetMax of Robot Offset")]
        [Param("BackProcess", DataType.String, "1.0", Description = "The AOffsetMax of Robot Offset")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult FancSetOffsetV2(IProcedureContext context)
        {
            try
            {

                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                var RobotName = context.CurrentProc.Param("RobotName");
                var backProcess = context.CurrentProc.Param("BackProcess");
                var backProcessIndex = context.GetProcessIndexByName(backProcess.Value);

                var Robot = Driver(RobotName) as FanacRobotDriver;
                if (Robot == null)
                {

                    context.Message = $"上位机服务端未配置，无法发送偏移数据！！！";
                    context.CurrentProc.Result = ProcessStatus.Error;
                    var errorProcess = context.CurrentProc.Param("ErrorProcess");
                    var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);

                    return new ProcessResult(errorProcessIndex);
                }

                var offset = context.RobotOffset;
                var xoffsetmax = double.Parse(context.CurrentProc.Param("XOffsetMax"));
                var yoffsetmax = double.Parse(context.CurrentProc.Param("YOffsetMax"));
                var aoffsetmax = double.Parse(context.CurrentProc.Param("AOffsetMax"));


                if (Math.Abs(offset.XOffset) > xoffsetmax
                    || Math.Abs(offset.YOffset) > yoffsetmax
                    || Math.Abs(offset.AOffset) > aoffsetmax)
                {

                    var Message =
                        $"视觉引导偏移量超范围：\n\r" +
                        $"设定X-Offst：{xoffsetmax} X-Offst({offset.XOffset})\n\r" +
                        $"设定Y-Offst：{yoffsetmax} Y-Offst({offset.YOffset})\n\r" +
                        $"设定A-Offst：{aoffsetmax} A-Offst({offset.AOffset})\n\r" +
                        $"系统重新偏移标定";

                    //报警
                    ErrHandle.SendWarnMsg(Message, context.BasicConfig.Station);

                    if (failProcessIndex > 0)
                    {

                        var tools = new UtilsTools();

                        tools.SetAlarm(false, false, true, true);
                        var from = new CountdownFrom(5, $"视觉引导偏移超范围，进行下一块获取");
                        from.ShowDialog();
                        tools.SetAlarm(true, false, false, false);

                        return new ProcessResult(failProcessIndex);
                    }

                    AlarmFrom alarm = new AlarmFrom(
                        AlarmType.Visual_Guide_NG,
                        context.StationInfo.Station,
                        "视觉引导偏移超范围,如果配置异常处理会执行异常处理，如无配置会重新获取偏移量并重新设置");
                    alarm.ShowDialog();

                    MessageBoxButtons messButton1 = MessageBoxButtons.YesNoCancel;
                    DialogResult result1 = MessageBox.Show($"视觉引导NG，请技术员处理排查：\n\r" +
                        $"1、手动重新调整被引导物的位置\n\r" +
                        $"2、查看视觉引导程序是否Mark点未找到\n\r" +
                        $"是 --》 再次引导尝试\n\r" +
                        $"取消--》 打不良", "提示", messButton1);
                    if (result1 == DialogResult.Yes)
                    {
                        return new ProcessResult(backProcessIndex);
                    }
                    else
                    {
                        var mes = new MesDriver();
                        var resss = mes.Sn_Pass_Staion(
                            new ParamValue("ModelNo", context.StationInfo.Mo),
                            new ParamValue("SerialNo", context.StationInfo.ProductSn),
                            new ParamValue("StationSN", context.StationInfo.Station),
                            new ParamValue("ResultStr", "NG"),
                            new ParamValue("Ng_Code", "A08"),
                            new ParamValue("Ng_Info", "引导异常"),
                            new ParamValue("PersonName", context.StationInfo.Worker)
                            );
                        var from = new CountdownFrom(5, $"MES NG过站:{resss.Message}");
                        from.ShowDialog();

                        return new ProcessResult(0);
                    }
                }
                else
                {

                    var msg = $"{offset.XOffset + 0.001},{offset.YOffset},{offset.AOffset},0";

                    // 创建TCP监听器
                    var listener = new TcpListener(IPAddress.Any, 6666);
                    listener.Start();

                    context.Log.LogInfo("创建服务端成功");
                    var ret = Robot.SetOutputUshort(new ParamValue("Channel", 3),
                        new ParamValue("Value", int.Parse(context.CurrentProc.Param("RobotProgram").Value)));

                    // 接受客户端连接请求
                    TcpClient client = listener.AcceptTcpClient();
                    context.Log.LogInfo("客户端已经连接");

                    // 获取客户端的网络流
                    NetworkStream stream = client.GetStream();

                    // 读取客户端发送的数据
                    byte[] buffer = new byte[1024];
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    string data = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    context.Log.LogInfo("接收到客户端数据" + data);

                    context.Log.LogInfo("开始发送偏移数据" + msg);
                    byte[] responseData = Encoding.UTF8.GetBytes(msg);
                    stream.Write(responseData, 0, responseData.Length);
                    context.Log.LogInfo("已向客户端发送数据" + msg);

                    do
                    {

                        ret = Robot.ReadInputBit(new ParamValue("Command", 81));
                        if (ret.Success && (bool)ret.Obj)
                        {

                            Robot.SetOutputUshort(new ParamValue("Channel", 3), new ParamValue("Value", 0));
                            listener.Stop();

                            return new ProcessResult(context.CurrentProcIndex + 1);
                        }
                    }
                    while (true);
                }

            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0)
                {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                ErrHandle.ReportWarn(ex);
                Thread.Sleep(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("FancSetOffsetV3", "发那科设置偏移数据")]
        [Param("RobotName", DataType.String, "FancRobot", Description = "The Name of Robot")]
        [Param("RobotProgram", DataType.String, "3", Description = "The Name of Robot")]
        [Param("XOffsetMax", DataType.String, "5.0", Description = "The XOffsetMax of Robot Offset")]
        [Param("YOffsetMax", DataType.String, "5.0", Description = "The YOffsetMax of Robot Offset")]
        [Param("AOffsetMax", DataType.String, "1.0", Description = "The AOffsetMax of Robot Offset")]
        [Param("BackProcess", DataType.String, "1.0", Description = "The AOffsetMax of Robot Offset")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult FancSetOffsetV3(IProcedureContext context)
        {
            try
            {

                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                var RobotName = context.CurrentProc.Param("RobotName");
                var backProcess = context.CurrentProc.Param("BackProcess");
                var backProcessIndex = context.GetProcessIndexByName(backProcess.Value);
                if (backProcessIndex < 0) {

                    backProcessIndex = context.CurrentProcIndex;
                }

                var Robot = Driver(RobotName) as FanacRobotDriver;
                if (Robot == null)
                {

                    context.Message = $"上位机服务端未配置，无法发送偏移数据！！！";
                    context.CurrentProc.Result = ProcessStatus.Error;
                    var errorProcess = context.CurrentProc.Param("ErrorProcess");
                    var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);

                    return new ProcessResult(errorProcessIndex);
                }

                var offset = context.RobotOffset;
                var xoffsetmax = double.Parse(context.CurrentProc.Param("XOffsetMax"));
                var yoffsetmax = double.Parse(context.CurrentProc.Param("YOffsetMax"));
                var aoffsetmax = double.Parse(context.CurrentProc.Param("AOffsetMax"));


                if (Math.Abs(offset.XOffset) > xoffsetmax
                    || Math.Abs(offset.YOffset) > yoffsetmax
                    || Math.Abs(offset.AOffset) > aoffsetmax)
                {

                    var Message =
                        $"视觉引导偏移量超范围：\n\r" +
                        $"设定X-Offst：{xoffsetmax} X-Offst({offset.XOffset})\n\r" +
                        $"设定Y-Offst：{yoffsetmax} Y-Offst({offset.YOffset})\n\r" +
                        $"设定A-Offst：{aoffsetmax} A-Offst({offset.AOffset})\n\r" +
                        $"系统重新偏移标定";

                    //报警
                    ErrHandle.SendWarnMsg(Message, context.BasicConfig.Station);

                    if (failProcessIndex > 0)
                    {

                        var tools = new UtilsTools();

                        tools.SetAlarm(false, false, true, true);
                        var from = new CountdownFrom(5, $"视觉引导偏移超范围，进行下一块获取");
                        from.ShowDialog();
                        tools.SetAlarm(true, false, false, false);

                        return new ProcessResult(failProcessIndex);
                    }

                    AlarmFrom alarm = new AlarmFrom(
                        AlarmType.Visual_Guide_NG,
                        context.StationInfo.Station,
                        "视觉引导偏移超范围,如果配置异常处理会执行异常处理，如无配置会重新获取偏移量并重新设置");
                    alarm.ShowDialog();

                    MessageBoxButtons messButton1 = MessageBoxButtons.YesNoCancel;
                    DialogResult result1 = MessageBox.Show($"视觉引导NG，请技术员处理排查：\n\r" +
                        $"1、手动重新调整被引导物的位置\n\r" +
                        $"2、查看视觉引导程序是否Mark点未找到\n\r" +
                        $"是 --》 再次引导尝试\n\r" +
                        $"取消--》 打不良", "提示", messButton1);
                    if (result1 == DialogResult.Yes)
                    {
                        return new ProcessResult(backProcessIndex);
                    }
                    else
                    {
                        var mes = new MesDriver();
                        var resss = mes.Sn_Pass_Staion(
                            new ParamValue("ModelNo", context.StationInfo.Mo),
                            new ParamValue("SerialNo", context.StationInfo.ProductSn),
                            new ParamValue("StationSN", context.StationInfo.Station),
                            new ParamValue("ResultStr", "NG"),
                            new ParamValue("Ng_Code", "A08"),
                            new ParamValue("Ng_Info", "引导异常"),
                            new ParamValue("PersonName", context.StationInfo.Worker)
                            );
                        var from = new CountdownFrom(5, $"MES NG过站:{resss.Message}");
                        from.ShowDialog();

                        return new ProcessResult(0);
                    }
                }
                else
                {

                    var msg = $"{offset.XOffset + 0.001},{offset.YOffset},{offset.AOffset},0";
                    var dir = new Dictionary<ushort, ushort>();

                    //X 正负
                    if (offset.XOffset > 0) {
                        dir.Add(7,1);
                    }
                    else{
                        dir.Add(7, 2);
                    }

                    //Y 正负
                    if (offset.YOffset > 0) {
                        dir.Add(8, 1);
                    }
                    else
                    {
                        dir.Add(8, 2);
                    }

                    //R 正负
                    if (offset.AOffset > 0) {
                        dir.Add(9, 1);
                    }
                    else {
                        dir.Add(9, 2);
                    }
                    
                    //下发偏移量
                    dir.Add(4, (ushort)(offset.XOffset * 1000));
                    dir.Add(5, (ushort)(offset.YOffset * 1000));
                    dir.Add(6, (ushort)(offset.AOffset * 1000));

                    if (!Robot.SetOutputUshortCatch(dir)) {

                        return new ProcessResult(context.CurrentProcIndex);
                    }

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0)
                {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                ErrHandle.ReportWarn(ex);
                Thread.Sleep(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("FancRobotMoveHome","发那科机械臂回原")]
        [Param("RobotName", DataType.String, "FancRobot", Description = "The Name of Robot")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult FancRobotMoveHome(IProcedureContext context) {
            try {
                
                var DriverName = context.CurrentProc.Param("RobotName");
                var driver = Driver(DriverName) as FanacRobotDriver;

                //Step1:Set MoveHome Cmd
                //context.Log.LogInfo($"Set Move Cmd");
                var ret = driver.SetOutPutBit(
                    new ParamValue("Channel", 67),
                    new ParamValue("Value", true));
                if (!ret.Success) {
                    context.Message = $"机械臂{DriverName}：设置回原移动失败{ret.Message}！！！";
                    context.CurrentProc.Result = ProcessStatus.Error;
                    var errorProcess = context.CurrentProc.Param("ErrorProcess");
                    var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);

                    return new ProcessResult(errorProcessIndex);
                }
                //context.Log.LogInfo($"Set Move Cmd");
                ret = driver.SetOutPutBit(
                    new ParamValue("Channel", 67),
                    new ParamValue("Value", false));
                if (!ret.Success) {
                    context.Message = $"机械臂{DriverName}：设置回原移动失败{ret.Message}！！！";
                    context.CurrentProc.Result = ProcessStatus.Error;
                    var errorProcess = context.CurrentProc.Param("ErrorProcess");
                    var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step2:Check MoveHome Is Finished?
                //context.Log.LogInfo($"Check Move Is Finished");
                do {
                    ret = driver.ReadInputBit(new ParamValue("Channel", 66));
                    if (ret.Success && (bool)ret.Obj) {
                        //机械臂到达原点
                        break;
                    }
                }
                while (true);

                return new ProcessResult(context.CurrentProcIndex + 1);
            }
            catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                ErrHandle.ReportWarn(ex);
                Thread.Sleep(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("FancRobotStart", "发那科机械臂启动")]
        [Param("RobotName", DataType.String, "FancRobot", Description = "The Name of Robot")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult FancRobotStart(IProcedureContext context) {
            try {

                if (FancRobotInit) {
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }
                
                var DriverName = context.CurrentProc.Param("RobotName");
                var driver = Driver(DriverName) as FanacRobotDriver;
                if (driver == null) {

                    context.Message = $"机械臂{DriverName}：未配置，未找到！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                    Thread.Sleep(10000);

                    return new ProcessResult(errorProcessIndex);
                }

                var ret = driver.FancRobotStart();
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                    return new ProcessResult(errorProcessIndex);
                }

                Thread.Sleep(10000);

                FancRobotInit = true;

                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                ErrHandle.ReportWarn(ex);
                Thread.Sleep(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("FancRobotReadInput", "发那科机械臂读取特定输入")]
        [Param("RobotName", DataType.String, "FancRobot", Description = "The Name of Robot")]
        [Param("Input", DataType.String, "65", Description = "The Name of Robot")]
        [Param("ExpectStat", DataType.String, "True", Description = "The Name of Robot")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult FancRobotReadInput(IProcedureContext context) {
            try {

                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                if (failProcessIndex < 0) {
                    failProcessIndex = context.CurrentProcIndex;
                }

                var DriverName = context.CurrentProc.Param("RobotName");
                var driver = Driver(DriverName) as FanacRobotDriver;
                if (driver == null) {

                    context.Message = $"机械臂{DriverName}：未配置，未找到！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                    Thread.Sleep(10000);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                var ExpectStat = bool.Parse(context.CurrentProc.Param("ExpectStat"));
                var Input = int.Parse(context.CurrentProc.Param("Input"));
                var ret = driver.ReadInputBit(new ParamValue("Command", Input));
                if (ret.Success && (bool)ret.Obj == true) {
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                return new ProcessResult(failProcessIndex);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                ErrHandle.ReportWarn(ex);
                Thread.Sleep(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("EstunRootInit", "埃斯顿机械臂初始化")]
        [Param("Product", DataType.String, "0")]
        [Param("Programname", DataType.String, "MAIN")]
        [Param("Prjname", DataType.String, "Package")]
        [Param("RobotName", DataType.String, "Estun")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult EstunRootInit(IProcedureContext context) {
            try {

                var DriverName = context.CurrentProc.Param("RobotName");
                if (!LoadProgramStats.ContainsKey(DriverName)) {
                    LoadProgramStats.Add(DriverName,false);
                }
                
                var Programname = context.CurrentProc.Param("Programname");
                var Prjname = context.CurrentProc.Param("Prjname");
                var Product = context.CurrentProc.Param("Product");
                var driver = Driver(DriverName) as EstunDriver;

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);

                if (driver != null) {

                    if (!LoadProgramStats[DriverName]) {

                        //step1 :加载工程
                        if (!driver.LoadProgram(Prjname, Programname).Success) {
                            context.CurrentProc.Result = ProcessStatus.Error;
                            context.Message = $"LoadProgram 失败";

                            return new ProcessResult(errorProcessIndex);
                        }

                        //step2:运行程序
                        if (!driver.ProgControl(new ParamValue("Mode", true)).Success) {
                            context.CurrentProc.Result = ProcessStatus.Error;
                            context.Message = $"运行程序失败失败";

                            return new ProcessResult(errorProcessIndex);
                        }

                        //step3:设置机种
                        if (!driver.SetIntValue(new ParamValue("Name", "model"),
                            new ParamValue("VarScope", 1), 
                            new ParamValue("Value", int.Parse(Product))).Success) {
                            context.CurrentProc.Result = ProcessStatus.Error;
                            context.Message = $"设置机种失败";

                            return new ProcessResult(errorProcessIndex);
                        }

                        //step4:复位信号
                        driver.SetIO(
                            new ParamValue("Index", 1),
                            new ParamValue("Type", 11),
                            new ParamValue("value", 0)
                            );

                        LoadProgramStats[DriverName] = true;
                    }

                    return new ProcessResult(context.CurrentProcIndex + 1);
                } else {
                    context.CurrentProc.Result = ProcessStatus.Error;
                    context.Message = $"Estun机械臂配置异常，检查硬件配置：{DriverName}";

                    return new ProcessResult(errorProcessIndex);
                }

            } catch (Exception ex) {
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("EstunRootModbusInit", "Modbus埃斯顿机械臂初始化")]
        [Param("Program", DataType.String, "0")]
        [Param("RobotName", DataType.String, "Estun")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult EstunRootModbusInit(IProcedureContext context)
        {
            try
            {

                var DriverName = context.CurrentProc.Param("RobotName");
                if (!LoadProgramStats.ContainsKey(DriverName))
                {
                    LoadProgramStats.Add(DriverName, false);
                }

                var Programname = context.CurrentProc.Param("Program");
                var driver = Driver(DriverName) as EstunModbusTCPDriver;

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);

                if (driver != null)
                {

                    if (!LoadProgramStats[DriverName])
                    {
                        var res = driver.SetRobotProgram(Programname);
    
                        if (!res.Success)
                        {                        
                            return new ProcessResult(failProcessIndex);
                        }
                        LoadProgramStats[DriverName] = true;

                        //启动机器人
                        //driver.ProgControlModubus(new ParamValue("Value", true));
                        driver.WriteRegister(new ParamValue("add", 40251), new ParamValue("Value", 0));
                        Thread.Sleep(2000);
                        driver.WriteRegister(new ParamValue("add", 40251), new ParamValue("Value", 4));
                    }

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }
                else
                {
                    context.CurrentProc.Result = ProcessStatus.Error;
                    context.Message = $"Estun机械臂配置异常，检查硬件配置：{DriverName}";

                    return new ProcessResult(errorProcessIndex);
                }

            }
            catch (Exception ex)
            {
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("EstunRootModbusInitV2", "Modbus埃斯顿机械臂初始化")]
        [Param("Program", DataType.String, "0")]
        [Param("RobotName", DataType.String, "Estun")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult EstunRootModbusInitV2(IProcedureContext context)
        {
            try
            {

                var DriverName = context.CurrentProc.Param("RobotName");
                if (!LoadProgramStats.ContainsKey(DriverName))
                {
                    LoadProgramStats.Add(DriverName, false);
                }

                var Programname = context.CurrentProc.Param("Program");
                var driver = Driver(DriverName) as EstunModbusDriver;

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);

                if (driver != null)
                {

                    if (!LoadProgramStats[DriverName])
                    {
                        //启动机器人
                        driver.WriteRegisterV2(new ParamValue("add", 40368), new ParamValue("Value", 17));

                        var res = driver.WriteRegisterV2(new ParamValue("add", 40336), new ParamValue("Value", Programname));

                        if (!res.Success)
                        {
                            return new ProcessResult(failProcessIndex);
                        }
                        LoadProgramStats[DriverName] = true;

                      
                        Thread.Sleep(500);
                        driver.WriteRegisterV2(new ParamValue("add", 40251), new ParamValue("Value", 0));
                        Thread.Sleep(500);
                        driver.WriteRegisterV2(new ParamValue("add", 40251), new ParamValue("Value", 4));
                    }

                    return new ProcessResult(context.CurrentProcIndex + 1);
                }
                else
                {
                    context.CurrentProc.Result = ProcessStatus.Error;
                    context.Message = $"Estun机械臂配置异常，检查硬件配置：{DriverName}";

                    return new ProcessResult(errorProcessIndex);
                }

            }
            catch (Exception ex)
            {
                context.CurrentProc.Result = ProcessStatus.Error;
                context.Exception = ex;
                context.Message = ex.Message;

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                return new ProcessResult(errorProcessIndex);
            }
        }


        [ProcessHandler("EstunMove", "埃斯顿机械臂移动")]
        [Param("Cmd", DataType.String, "1")]
        [Param("RobotName", DataType.String, "Estun")]
        [Param("TimeOut", DataType.String, "10")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult EstunMove(IProcedureContext context) {
            try {

                var DriverName = context.CurrentProc.Param("RobotName");
                var Cmd = context.CurrentProc.Param("Cmd");
                var value = new ParamValue("Value", "0");
                var stat = RobotStat.SetCmd;
                var timeout = int.Parse(context.CurrentProc.Param("TimeOut"));
                var driver = Driver(DriverName) as EstunDriver;

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
             

                if (driver != null) {

                    if (!driver.SetIntValue(
                        new ParamValue("Name", "program"),
                        new ParamValue("VarScope", 1),
                        new ParamValue("Value", int.Parse(Cmd))).Success) {

                        context.CurrentProc.Result = ProcessStatus.Error;
                        context.Message = $"设置程序号失败";

                        return new ProcessResult(errorProcessIndex);
                    }

                    var StartTime = DateTime.Now;
                    do {

                        if (stat == RobotStat.SetCmd) {

                            if (driver.GetIO(
                                new ParamValue("Index", 1),
                                new ParamValue("Type", 12), 
                                new ParamValue("IoNum", 1), 
                                value).Success) {

                                var tmp = value.Value.Split(',');
                                if (tmp.Length > 0 && int.Parse(tmp[0]) == 1) {
                                    stat = RobotStat.WaitRobotAckCmd;
                                }
                            }
                        } 
                        else if (stat == RobotStat.WaitRobotAckCmd) {

                            if (driver.SetIntValue(
                                new ParamValue("Name", "program"),
                                new ParamValue("VarScope", 1),
                                new ParamValue("Value", 0)).Success) {
                                stat = RobotStat.WaitRobotFin;

                            }
                        } 
                        else if (stat == RobotStat.WaitRobotFin) {

                            if (driver.GetIO(
                                new ParamValue("Index", 2),
                                new ParamValue("Type", 12), 
                                new ParamValue("IoNum", 1), 
                                value).Success) {

                                var tmp = value.Value.Split(',');
                                if (tmp.Length > 0 && int.Parse(tmp[0]) == 1) {
                                    stat = RobotStat.PcResetRobotCmd;
                                }
                            }
                        } 
                        else if (stat == RobotStat.PcResetRobotCmd) {

                            if (driver.SetIO(
                                new ParamValue("Index", 1),
                                new ParamValue("Type", 11),
                                new ParamValue("value", 1)).Success) {

                                stat = RobotStat.PcClearSingnal;
                            }
                        } 
                        else if (stat == RobotStat.PcClearSingnal) {

                            if (driver.GetIO(
                                new ParamValue("Index", 1),
                                new ParamValue("Type", 12), 
                                new ParamValue("IoNum", 2), 
                                value).Success) {

                                var tmp = value.Value.Split(',');
                                if (tmp.Length >= 2 && int.Parse(tmp[0]) == 0 && int.Parse(tmp[1]) == 0) {
                                    driver.SetIO(
                                        new ParamValue("Index", 1),
                                        new ParamValue("Type", 11),
                                        new ParamValue("value", 0)
                                     );
                                    break;
                                }
                            }
                        }

                        if ((DateTime.Now - StartTime).TotalSeconds > timeout) {

                            ErrHandle.SendWarnMsg($"Estun机械臂移动超时，当前设备状态{stat}", context.BasicConfig.Station);

                            //return new ProcessResult(errorProcessIndex);
                        }

                        Thread.Sleep(10);
                    }
                    while (true);


                    return new ProcessResult(context.CurrentProcIndex + 1);
                } else {

                    ErrHandle.SendWarnMsg($"Estun机械臂配置异常，检查硬件配置：{DriverName}", context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("EstunMoveModbus", "Modbus埃斯顿机械臂移动")]
        [Param("Cmd", DataType.String, "1")]
        [Param("RobotName", DataType.String, "Estun")]
        [Param("TimeOut", DataType.String, "10000")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult EstunMoveModbus(IProcedureContext context)
        {
            try
            {

                var DriverName = context.CurrentProc.Param("RobotName");
                var Cmd = context.CurrentProc.Param("Cmd");
                var timeout = int.Parse(context.CurrentProc.Param("TimeOut"));
                var driver = Driver(DriverName) as EstunModbusTCPDriver;

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);

                if (driver != null)
                {
                    // 1. 设置点位
                    if (!driver.SetRobotPiont(
                        new ParamValue("Value", int.Parse(Cmd))).Success)
                    {
                        context.CurrentProc.Result = ProcessStatus.Error;
                        context.Message = $"设置程序号{Cmd}失败";
                        //MessageBox.Show(context.Message);
                        return new ProcessResult(context.CurrentProcIndex);
                    }
                    // 2. 等待到位
                    if (!driver.WaitRobotInPlace(
                       new ParamValue("Value", timeout)).Success)
                    {
                        context.CurrentProc.Result = ProcessStatus.Error;
                        context.Message = $"等待机器人到位超时";
                        MessageBox.Show(context.Message);
                        return new ProcessResult(context.CurrentProcIndex);
                    }
                    else
                    {
                        context.Message = $"机械臂移动到点位{Cmd}成功";
                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }
                   
                }
                else
                {
                    ErrHandle.SendWarnMsg($"Estun机械臂配置异常，检查硬件配置：{DriverName}", context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("EstunMoveModbusV2", "Modbus埃斯顿机械臂移动")]
        [Param("Cmd", DataType.String, "1")]
        [Param("RobotName", DataType.String, "Estun")]
        [Param("TimeOut", DataType.String, "10000")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult EstunMoveModbusV2(IProcedureContext context)
        {
            try
            {

                var DriverName = context.CurrentProc.Param("RobotName");
                var Cmd = context.CurrentProc.Param("Cmd");
                var timeout = int.Parse(context.CurrentProc.Param("TimeOut"));
                var driver = Driver(DriverName) as EstunModbusDriver;

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                var failProcess = context.CurrentProc.Param("FailProcess");
                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);

                if (driver != null)
                {
                    // 1. 设置点位
                    if (!driver.SetRobotPiontV2(
                        new ParamValue("Value", int.Parse(Cmd))).Success)
                    {
                        context.CurrentProc.Result = ProcessStatus.Error;
                        context.Message = $"设置程序号{Cmd}失败";
                        //MessageBox.Show(context.Message);
                        return new ProcessResult(context.CurrentProcIndex);
                    }
                    // 2. 等待到位
                    if (!driver.WaitRobotInPlaceV2(
                       new ParamValue("Value", timeout)).Success)
                    {
                        context.CurrentProc.Result = ProcessStatus.Error;
                        context.Message = $"等待机器人到位超时";
                        MessageBox.Show(context.Message);
                        return new ProcessResult(context.CurrentProcIndex);
                    }
                    else
                    {
                        context.Message = $"机械臂移动到点位{Cmd}成功";
                        return new ProcessResult(context.CurrentProcIndex + 1);
                    }

                }
                else
                {
                    ErrHandle.SendWarnMsg($"Estun机械臂配置异常，检查硬件配置：{DriverName}", context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("EstunMoveV2", "埃斯顿机械臂移动,写io信号后，不读写校验")]
        [Param("Cmd", DataType.String, "1")]
        [Param("RobotName", DataType.String, "Estun")]
        [Param("TimeOut", DataType.String, "10")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult EstunMoveV2(IProcedureContext context)
        {
            try
            {

                var DriverName = context.CurrentProc.Param("RobotName");
                var Cmd = context.CurrentProc.Param("Cmd");
                var value = new ParamValue("Value", "0");
                var stat = RobotStat.SetCmd;
                var timeout = int.Parse(context.CurrentProc.Param("TimeOut"));
                var driver = Driver(DriverName) as EstunDriver;

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);


                if (driver != null)
                {

                    if (!driver.SetIntValue(
                        new ParamValue("Name", "program"),
                        new ParamValue("VarScope", 1),
                        new ParamValue("Value", int.Parse(Cmd))).Success)
                    {

                        context.CurrentProc.Result = ProcessStatus.Error;
                        context.Message = $"设置程序号失败";

                        return new ProcessResult(errorProcessIndex);
                    }

                    var StartTime = DateTime.Now;
                    do
                    {

                        if (stat == RobotStat.SetCmd)
                        {

                            if (driver.GetIO(
                                new ParamValue("Index", 1),
                                new ParamValue("Type", 14),
                                new ParamValue("IoNum", 1),
                                value).Success)
                            {

                                var tmp = value.Value.Split(',');
                                if (tmp.Length > 0 && int.Parse(tmp[0]) == 1)
                                {
                                    stat = RobotStat.WaitRobotAckCmd;
                                }
                            }
                        }
                        else if (stat == RobotStat.WaitRobotAckCmd)
                        {

                            if (driver.SetIntValue(
                                new ParamValue("Name", "program"),
                                new ParamValue("VarScope", 1),
                                new ParamValue("Value", 0)).Success)
                            {
                                stat = RobotStat.WaitRobotFin;

                            }
                        }
                        else if (stat == RobotStat.WaitRobotFin)
                        {
                            //context.Log.LogInfo(" try RobotStat.WaitRobotFin");
                            if (driver.GetIO(
                                new ParamValue("Index", 2),
                                new ParamValue("Type", 14),
                                new ParamValue("IoNum", 1),
                                value).Success)
                            {
                                //context.Log.LogInfo("RobotStat.WaitRobotFin success");
                                var tmp = value.Value.Split(',');
                                if (tmp.Length > 0 && int.Parse(tmp[0]) == 1)
                                {
                                    stat = RobotStat.PcResetRobotCmd;
                                    context.Log.LogInfo("RobotStat.WaitRobotFin" + tmp[0]);
                                }
                            }
                        }
                        else if (stat == RobotStat.PcResetRobotCmd)
                        {
                            //context.Log.LogInfo(" try RobotStat.PcResetRobotCmd");
                            if (driver.SetIOV2(
                                new ParamValue("Index", 1),
                                new ParamValue("Type", 11),
                                new ParamValue("value", 1)).Success)
                            {
                                //context.Log.LogInfo("RobotStat.PcResetRobotCmd success");
                                stat = RobotStat.PcClearSingnal;
                            }
                        }
                        else if (stat == RobotStat.PcClearSingnal)
                        {

                            if (driver.GetIO(
                                new ParamValue("Index", 1),
                                new ParamValue("Type", 14),
                                new ParamValue("IoNum", 2),
                                value).Success)
                            {

                                var tmp = value.Value.Split(',');
                                if (tmp.Length >= 2 && int.Parse(tmp[0]) == 0 && int.Parse(tmp[1]) == 0)
                                {
                                    driver.SetIOV2(
                                        new ParamValue("Index", 1),
                                        new ParamValue("Type", 11),
                                        new ParamValue("value", 0)
                                     );
                                    break;
                                }
                            }
                        }

                        if ((DateTime.Now - StartTime).TotalSeconds > timeout)
                        {

                            ErrHandle.SendWarnMsg($"Estun机械臂移动超时，当前设备状态{stat}", context.BasicConfig.Station);

                            //return new ProcessResult(errorProcessIndex);
                        }

                        Thread.Sleep(10);
                    }
                    while (true);


                    return new ProcessResult(context.CurrentProcIndex + 1);
                }
                else
                {

                    ErrHandle.SendWarnMsg($"Estun机械臂配置异常，检查硬件配置：{DriverName}", context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

            }
            catch (Exception ex)
            {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                ErrHandle.ReportWarn(ex);

                return new ProcessResult(errorProcessIndex);
            }
        }
        [ProcessHandler("GetRobotGetMateriaStat", "判断取机械臂取料是否失败")]
        [Param("RobotName", DataType.String, "FancRobot", Description = "The Name of Robot")]
        [Param("RInput", DataType.String, "53", Description = "返回处理逻辑")]
        [Param("BackStep", DataType.String, "GetOffseData", Description = "返回处理逻辑")]
        [Param("FailProcess", DataType.String, "WriteResponse")]
        [Param("ErrorProcess", DataType.String, "Finalize")]
        public IProcessResult GetRobotGetMateriaStat(IProcedureContext context) {
            try {

                var Output = new LabellerOut();
                var driver = Driver(context.CurrentProc.Param("RobotName")) as FanacRobotDriver;
                var RobotInIo = int.Parse(context.CurrentProc.Param("RInput"));

                if (driver == null) {

                    context.Message = $"机械臂未配置！！！";
                    context.CurrentProc.Result = ProcessStatus.Error;
                    var errorProcess = context.CurrentProc.Param("ErrorProcess");
                    var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);

                    return new ProcessResult(context.CurrentProcIndex);
                }

                var result = driver.ReadInputBit(new ParamValue("Command", RobotInIo));
                if (result.Success && (bool)result.Obj) {

                    ErrHandle.SendWarnMsg("取料失败", context.StationInfo.Station);
                    var from = new AlarmFrom(AlarmType.Material_Retrieval_Failed, context.StationInfo.Station);
                    from.ShowDialog();

                    var Process = context.CurrentProc.Param("BackStep");
                    var ProcessIndex = context.GetProcessIndexByName(Process.Value);

                    //清理关键件
                    UtilsTools.ClearKeymateria();

                    return new ProcessResult(ProcessIndex);
                }


                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                ErrHandle.ReportWarn(ex);
                Thread.Sleep(10000);

                return new ProcessResult(errorProcessIndex);
            }
        }

        [ProcessHandler("FancRobotCheckMateria", "发那科机械臂移动")]
        [Param("RInput", DataType.String, "73", Description = "返回处理逻辑")]
        [Param("RobotName", DataType.String, "FancRobot", Description = "The Name of Robot")]
        [Param("Command", DataType.String, "2", Description = "The Command of Robot")]
        [Param("FailProcess", DataType.String, "WriteResponse", Description = "next process if fail")]
        [Param("ErrorProcess", DataType.String, "Finalize", Description = "nest step if process error")]
        public IProcessResult FancRobotCheckMateria(IProcedureContext context) {
            try {

                var DriverName = context.CurrentProc.Param("RobotName");
                var Cmd = ushort.Parse(context.CurrentProc.Param("Command"));
                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var failProcess = context.CurrentProc.Param("FailProcess");
                var RobotInIo = int.Parse(context.CurrentProc.Param("RInput"));

                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                var driver = Driver(DriverName) as FanacRobotDriver;
                if (driver == null) {

                    context.Message = $"机械臂{DriverName}：未配置，未找到！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                var result = driver.ReadInputBit(new ParamValue("Command", RobotInIo));
                if (result.Success && (bool)result.Obj) {

                    //清理关键件
                    UtilsTools.ClearKeymateria();

                    ErrHandle.SendWarnMsg("机械臂有料，执行丢NG料道", context.StationInfo.Station);
                } else { 
                    
                    //机械臂上无料状态执行
                    return new ProcessResult(context.CurrentProcIndex + 1);
                }

                //Step1:Set Move Cmd
                var ret = driver.SetOutputUshort(new ParamValue("Channel", 3), new ParamValue("Value", Cmd));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step2:Check Cmd
                for (int i = 0; i < 20; i++) {

                    var channel = new ParamValue("Channel", (ushort)3);
                    ret = driver.ReadInputUshort(channel);
                    if (ret.Success && (ushort.Parse(channel) == Cmd)) {

                        break;
                    }

                    if (i == 19) {

                        context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                        return new ProcessResult(errorProcessIndex);
                    }

                    Thread.Sleep(50);
                }

                //Step3:Start Move
                //context.Log.LogInfo($"机械臂{DriverName}：设置值：{Cmd}；开始移动！！！", logid);
                ret = driver.SetOutPutBit(
                    new ParamValue("Channel", 65),
                    new ParamValue("Value", true));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：校对设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                    Thread.Sleep(10000);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step4: Reset Cmd
                ret = driver.SetOutputUshort(new ParamValue("Channel", 3), new ParamValue("Value", (ushort)0));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动失败{ret.Message}！！！";
                    ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);

                    return new ProcessResult(errorProcessIndex);
                }

                //Step5:Check Move Is Finished?
                DateTime start = DateTime.Now;
                do {

                    ret = driver.ReadInputBit(new ParamValue("Channel", 65));
                    if (ret.Success && (bool)ret.Obj) {
                        break;
                    }

                    if ((DateTime.Now - start).TotalSeconds > 60) {

                        context.Message = $"机械臂{DriverName}：设置移动{Cmd}超时一分钟！！！";
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                        Thread.Sleep(10000);
                    }

                    Thread.Sleep(10);
                }
                while (true);

                //Step6:Reset Move
                ret = driver.SetOutPutBit(new ParamValue("Channel", 65), new ParamValue("Value", false));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：设置移动停止失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }

                ret = driver.SetOutPutBit(new ParamValue("Channel", 66), new ParamValue("Value", true));
                if (!ret.Success) {

                    context.Message = $"机械臂{DriverName}：重置置移动失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }

                start = DateTime.Now;
                do
                {

                    ret = driver.ReadInputBit(new ParamValue("Channel", 65));
                    if (ret.Success && !(bool)ret.Obj)
                    {
                        break;
                    }

                    if ((DateTime.Now - start).TotalSeconds > 60)
                    {

                        context.Message = $"机械臂{DriverName}：设置移动{Cmd}超时一分钟！！！";
                        ErrHandle.SendWarnMsg(context.Message, context.BasicConfig.Station);
                        Thread.Sleep(10000);
                    }

                    Thread.Sleep(10);
                }
                while (true);

                ret = driver.SetOutPutBit(new ParamValue("Channel", 66), new ParamValue("Value", false));
                if (!ret.Success) {
                    context.Message = $"机械臂{DriverName}：重置置移动失败{ret.Message}！！！";

                    return new ProcessResult(errorProcessIndex);
                }

                var failProcessIndex = context.GetProcessIndexByName(failProcess.Value);
                if (failProcessIndex > 0) {
                    return new ProcessResult(failProcessIndex);
                }

                return new ProcessResult(context.CurrentProcIndex + 1);
            } catch (Exception ex) {

                var errorProcess = context.CurrentProc.Param("ErrorProcess");
                var errorProcessIndex = context.GetProcessIndexByName(errorProcess.Value);
                if (errorProcessIndex < 0) {
                    errorProcessIndex = context.CurrentProcIndex;
                }

                ErrHandle.ReportWarn(ex);
                Thread.Sleep(10000);
                return new ProcessResult(errorProcessIndex);
            }
        }

    }
}
