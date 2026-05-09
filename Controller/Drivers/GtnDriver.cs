using System;
using GTN;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Windows.Forms;
using EvtApp.Execption;
using EvtApp.modle.GgAxleMotion;

namespace EvtApp.Controller.Drivers {
    
    [Bean(Type = typeof(IDeviceDriver), Name = "GtnDriver", LifeTime = LifeTime.Transient)]
    [Param("AixNumber", DataType.Int32, 3)]
    [Param("Speed", DataType.Int32, 10000)]
    [Param("SetAxisBand", DataType.Bool, true)]
    public class GtnDriver : DeviceDriver {

        private int AixNumber = 3;
        private bool SetAxisBand = false;
        private int Position = 0;
        private int speed = 30000;
        public  int SetSpeed = 0;

        public GtnDriver() {
            base.DriverType = DriverType.EvtServer;
        }

        public override void Initialize(IDriverModel model) {

            base.Initialize(model);
            this.AixNumber = model.Param("AixNumber").Val<int>();
            this.SetAxisBand = model.Param("SetAxisBand").Val<bool>();
            this.speed = model.Param("Speed").Val<int>();

            this.SetSpeed = this.speed;
        }
        public override void Connect() {
            try {

                var sRtn = mc.GtnSingleOpen(5, 1);
                if (sRtn != 0) {
                    MessageBox.Show("固高开卡失败，请重试！！！");
                    throw new Exception("固高开卡失败，请重试！！！");
                }

                sRtn = mc.GTN_InitEcatComm(1);
                if (sRtn != 0) {
                    MessageBox.Show("固高初始化失败，请重试！！！");
                    throw new Exception("连接固高模块失败，请重试！！！");
                }

                short eCATStatus = 0;
                var failtimes = 0;
                var stat = -1;

                do {

                    stat = mc.GTN_IsEcatReady(1, out eCATStatus);
                    if (eCATStatus != 1 || stat != 0) {
                        if (failtimes++ > 300) {
                            throw new Exception($"初始化模组失败：{eCATStatus}！！！");
                        }
                        Thread.Sleep(100);
                    }

                }
                while (eCATStatus != 1 || stat != 0);

                var startecat = mc.GTN_StartEcatComm(1);
                var synch = mc.GTN_EcatIOSynch(1);
                var reser = mc.GTN_Reset(1);
                //var loadcfg = mc.GTN_LoadConfig(1, "gtn_core1.cfg");

                if ((startecat + synch + reser) > 0) {
                    MessageBox.Show($"初始化失败：startecat{startecat};synch{synch};reser{reser}");
                }

                for (int i = 0; i < AixNumber; i++) {

                    if (SetAxisBand) {
                        mc.GTN_SetAxisBand(1, Convert.ToInt16(i + 1), 1000, 10);//设置轴到位误差带  脉冲 250微秒
                    }

                    while (true) {

                        Thread.Sleep(100);
                        var clearstat = mc.GTN_ClrSts(1, Convert.ToInt16(i + 1), 1);
                        var res = mc.GTN_AxisOn(1, Convert.ToInt16(i + 1));
                        if (res != 0) {
                            DialogResult result = MessageBox.Show($"固高初始化（GTN_AxisOn）轴：（{i}） 返回值：{res}, " +
                                $"报警清除返回值：{clearstat}，是否重新尝试？取消结束！", "提示", MessageBoxButtons.OKCancel);
                            if (result != DialogResult.OK) {
                                return;
                            }
                        } else {
                            break;
                        }
                    }

                }


                //RunStat = true;
                Connected = true;

                //轴回原
                if (AixNumber >= 3) {

                    DialogResult ret = MessageBox.Show($"请确认是否需要轴回原,否则无法正常作业", "提示", MessageBoxButtons.OKCancel);
                    if (ret == DialogResult.OK) {

                        //轴先回原
                        GtnMoveHome(
                            new ParamValue("Aix", 2),
                            new ParamValue("MoveVM", 1700000),
                            new ParamValue("MoveVS", 1000000));

                        if (WaitMoveHomeFin(new ParamValue("Aix", 2)).Success) {

                            GtnMoveHome(
                                new ParamValue("Aix", 0),
                                new ParamValue("MoveVM", 1700000),
                                new ParamValue("MoveVS", 1000000));

                            GtnMoveHome(
                                new ParamValue("Aix", 1),
                                new ParamValue("MoveVM", 1700000),
                                new ParamValue("MoveVS", 1000000));

                            WaitMoveHomeFin(new ParamValue("Aix", 0));
                            WaitMoveHomeFin(new ParamValue("Aix", 1));
                        }
                    }
                }

            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                Log.LogError($"GtnDriver Connect Error,{ex}");
                throw ex;
            }
        }
        public override void Disconnect() {
            try {

                for (int i = 0; i < AixNumber; i++) {

                    mc.GTN_ClrSts(1, Convert.ToInt16(i + 1), 1);
                    mc.GTN_AxisOff(1, Convert.ToInt16(i + 1));//轴下使能
                }

                mc.GTN_TerminateEcatComm(1);
                mc.GTN_Close();
                Connected = false;

            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                Log.LogError($"GtnDriver Disconnect Error,{ex}");
            }
        }
        public override void Dispose() {
            try {
                //Do Nothing
            } catch (Exception ex) {
                Log.LogError($"GtnDriver Dispose Error,{ex}");
            }
        }
        public override void EmcStop() {

            for (int i = 0; i < AixNumber; i++) {

                var ret = mc.GTN_Stop(1, 1 << (i), 1 << (i));   // 平滑停止                                      
            }
            //RunStat = false;
        }


        private int GetPosition(int aix) {

            try {

                uint pClock;
                double position = 0;
                short ret = mc.GTN_GetEncPos(1, Convert.ToInt16(aix + 1), out position, 1, out pClock);//读取编码器位置
                return Convert.ToInt32(position / 1000.0);
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return -1;
            }
        }
        private void ReadMotionIO(ref List<AixMotionIO> aixMotionIOs) {
            try {

                aixMotionIOs = new List<AixMotionIO>();

                for (int i = 0; i < AixNumber; i++) {

                    AixMotionIO aixMotionIO = new AixMotionIO();
                    int psts;
                    uint pClock;
                    short ret = mc.GTN_GetSts(1, Convert.ToInt16(i + 1), out psts, 1, out pClock);

                    if ((psts & 0x0002) != 0) {
                        aixMotionIO.ALM = true;
                    }
                    if ((psts & 0x0020) != 0) {
                        aixMotionIO.PEL = true;
                    }
                    if ((psts & 0x0040) != 0) {
                        aixMotionIO.MEL = true;
                    }
                    //if ((psts & 0x0100) != 0)
                    //{
                    //    aixMotionIO.EMG = true;
                    //}
                    if ((psts & 0x0800) != 0) {
                        aixMotionIO.INP = true;
                    }
                    aixMotionIOs.Add(aixMotionIO);
                }
            } catch (Exception ex) {
                ErrHandle.ReportWarn(ex);
            }
        }
        private bool AbsolutePostionMoveV2(int type, int xp, int yp, int zp) {

            try {

                List<double[]> position_Arrays = new List<double[]>();
                double xPosition = Convert.ToDouble(GetPosition(0));
                double yPosition = Convert.ToDouble(GetPosition(1));
                double zPosition = Convert.ToDouble(GetPosition(2));

                if ((type & (1 << 0)) > 0) {
                    xPosition = Convert.ToDouble(xp);
                }

                if ((type & (1 << 1)) > 0) {
                    yPosition = Convert.ToDouble(yp);
                }

                if ((type & (1 << 2)) > 0) {
                    zPosition = Convert.ToDouble(zp);
                }

                double[] XYZposition = { xPosition, yPosition, zPosition };
                position_Arrays.Add(XYZposition);

                short ret = 0;
                for (int i = 0; i < AixNumber; i++) {
                    ret = mc.GTN_ClrSts(1, Convert.ToInt16(i + 1), 1);
                }

                short crd;//坐标系号
                short fifo = 0; //fifo缓存区：0-1
                short coordinate_X;
                short coordinate_Y;
                short coordinate_Z;

                //建立坐标系
                short[] coordinateAxis = new short[8] { 0, 0, 0, 0, 0, 0, 0, 0 };
                crd = 1;
                coordinate_X = 1;
                coordinate_Y = 2;
                coordinate_Z = 3;
                coordinateAxis[coordinate_X - 1] = 1;
                coordinateAxis[coordinate_Y - 1] = 2;
                coordinateAxis[coordinate_Z - 1] = 3;
                double synVel = Convert.ToDouble(32000);//最大合成速度
                double synAcc = Convert.ToDouble(1000);//最大合成加速度
                                                       //坐标系结构体参数
                mc.TCrdPrm tCrdPrm = new mc.TCrdPrm();
                tCrdPrm.dimension = 3;
                tCrdPrm.profile1 = coordinateAxis[0];//profile1-8表示轴号；  1，2，3表示对应X、Y、Z。
                tCrdPrm.profile2 = coordinateAxis[1];//如果XYZ对应456轴，则参数profile4 = 1，profile5 = 2，profile6 = 3；
                tCrdPrm.profile3 = coordinateAxis[2];
                tCrdPrm.profile4 = coordinateAxis[3];
                tCrdPrm.profile5 = coordinateAxis[4];
                tCrdPrm.profile6 = coordinateAxis[5];
                tCrdPrm.profile7 = coordinateAxis[6];
                tCrdPrm.profile8 = coordinateAxis[7];
                tCrdPrm.setOriginFlag = 1;//表示是否需要指定坐标系的原点坐标的规划位置，1：需要指定原点坐标值，坐标系的原点在 originPos指定的规划位置上。
                tCrdPrm.originPos1 = 0;
                tCrdPrm.originPos2 = 0;
                tCrdPrm.originPos3 = 0;
                tCrdPrm.originPos4 = 0;
                tCrdPrm.originPos5 = 0;
                tCrdPrm.originPos6 = 0;
                tCrdPrm.originPos7 = 0;
                tCrdPrm.originPos8 = 0;
                tCrdPrm.evenTime = 0;//插补段最小匀速时间：0-32767
                tCrdPrm.synVelMax = synVel; //pulse/ms
                tCrdPrm.synAccMax = synAcc; //pulse/ms2

                ret = mc.GTN_SetCrdPrm(1, crd, ref tCrdPrm);//设置坐标系参数，确立坐标系映射，建立坐标系。
                ret = mc.GTN_CrdClear(1, 1, 0);//清除插补数据

                Thread.Sleep(10);
                //插入数据
                double[] position_Array = position_Arrays[0];
                double axi1Position = position_Array[0] * 1000;
                double axi2Position = position_Array[1] * 1000;
                double axi3Position = position_Array[2] * 1000;
                
                var res = mc.GTN_LnXYZ(
                    1, 
                    crd, 
                    Convert.ToInt32(axi1Position),
                    Convert.ToInt32(axi2Position), 
                    Convert.ToInt32(axi3Position),
                    speed, 
                    100, 
                    0,
                    0);
                Log.LogDebug($"GTN_LnXYZ:{res}; x:{axi1Position}; y:{axi2Position}; z:{axi3Position}");

                //执行插补
                Thread.Sleep(10);
                //int pSpace; //插补缓存区剩余空间
                //short pRun; //插补运动状态
                //int pSegment;//已完成插补段数，
                int pUnSegment; //插补剩余段数
                short option = 0;

                short prun = 1;
                int pSegment;
                ret = mc.GTN_CrdStart(1, (short)(1 << (crd - 1)), option);//启动插补运动
                Log.LogDebug($"GTN_CrdStart:{ret}");

                while (true) {

                    Thread.Sleep(50);
                    ret = mc.GTN_GetRemainderSegNum(1, crd, out pUnSegment, fifo);//读取未完成的插补段段数。
                    //Log.LogDebug($"GTN_GetRemainderSegNum:{pUnSegment}");
                    if (pUnSegment == 0) {
                        break;
                    }

                    ret = mc.GTN_CrdStatus(1, crd, out prun, out pSegment, fifo);//查询插补运动状态
                    //Log.LogDebug($"GTN_CrdStatus:{ret};{prun}");
                    if (prun == 0) {
                        break;
                    }
                }
                Log.LogDebug($"GTN_CrdStart Finish");

                //停止
                ret = mc.GTN_Stop(1, 1 << (0), 1);
                ret = mc.GTN_Stop(1, 1 << (1), 1 << (1));
                ret = mc.GTN_Stop(1, 1 << (2), 1 << (2));

                return true;
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return false;
            }
        }


        [DriverHandler("GtnMoveHome")]
        [Param("Aix", DataType.Int32, 1, Description = "Position")]
        [Param("MoveVM", DataType.Double, 17000000, Description = "Vel")]
        [Param("MoveVS", DataType.Double, 10000000, Description = "Acc")]
        public DriverHandlerResult GtnMoveHome(ParamValue Aix, ParamValue MoveVM, ParamValue MoveVS) {

            try {

                if (!Connected) {
                    ErrHandle.SetErrStat(ErrorCode.GlinkGtnInitErr);
                    return new DriverHandlerResult(false, "");
                }

                var aix = int.Parse(Aix.Value);
                short ret = 0;
                double mvmax = double.Parse(MoveVM.Value);
                double mvvs = double.Parse(MoveVS.Value);

                for (int i = 0; i < AixNumber; i++) {
                    mc.GTN_ClrSts(1, Convert.ToInt16(i + 1), 1);
                }

                //EtherCat的轴回零是由驱动器本身完成的，主站只是指定回零方式和启动回零，回零状态也是从驱动器读过来的
                //CIA402协议定义的回零模式有36种，不同厂家的驱动器回零模式可能有所不同
                //模式设为回零模式
                ret = GTN.mc.GTN_SetHomingMode(1, Convert.ToInt16(aix + 1), 6);
                //Global.logData.Info(Global.logTypes.Gg, "设置为回零模式返回：" + aix + ret.ToString());
                if (aix == 1) {

                    //设置回零参数
                    ret = GTN.mc.GTN_SetEcatHomingPrm(
                        1,
                        Convert.ToInt16(aix + 1),
                        9,
                        mvmax,
                        mvvs,
                        900000000,
                        0,
                        0);
                } else {

                    //设置回零参数
                    ret = GTN.mc.GTN_SetEcatHomingPrm(
                        1,
                        Convert.ToInt16(aix + 1), 13,
                        mvmax,
                        mvvs,
                        900000000,
                        0,
                        0);//13:回零方式(处于正位置) 第一个0：回零原点偏移
                           // Global.logData.Info(Global.logTypes.Gg, "-9设置回零参数返回：" + aix + ret.ToString());
                }

                //启动回零
                ret = GTN.mc.GTN_StartEcatHoming(1, Convert.ToInt16(aix + 1));
                // Global.logData.Info(Global.logTypes.Gg, "启动回零返回：" + aix + ret.ToString());
                //ushort homeStatus ;
                //do
                //{
                //    GTN.mc.GTN_GetEcatHomingStatus(1, Convert.ToInt16(aix + 1), out homeStatus);
                //} while (3 != homeStatus);	// 等待搜索原点完成
                //Thread.Sleep(1000);//延时等待
                //GTN.mc.GTN_ZeroPos(1, Convert.ToInt16(aix + 1), 1);
                //Global.logData.Info(Global.logTypes.Gg, "清零规划位置和实际位置返回：" + aix + ret.ToString());
                //GTN.mc.GTN_SetHomingMode(1, Convert.ToInt16(aix + 1), 8);   // 切换到位置控制模式
                //Global.logData.Info(Global.logTypes.Gg, "切换到位置控制模式返回：" + aix + ret.ToString());

                return new DriverHandlerResult(true, $"Set GtnMove Succeed!!!");
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                Log.LogError($"GtnMove：{ex.Message}");
                return new DriverHandlerResult(false, $"固高模组[GtnMove]:" + ex.ToString());
            }

        }

        [DriverHandler("GtnPointMove")]
        [Param("AxisID", DataType.Int32, 0, Description = "AxisID")]
        [Param("Direction", DataType.Bool, false, Description = "Direction")]
        [Param("Vel", DataType.Double, 20, Description = "Vel")]
        [Param("Acc", DataType.Double, 20, Description = "Acc")]
        [Param("Dec", DataType.Double, 20, Description = "Acc")]
        public DriverHandlerResult GtnPointMove(ParamValue AxisID, ParamValue Direction,
            ParamValue Vel, ParamValue Acc, ParamValue Dec) {

            try {

                var direction = bool.Parse(Direction);
                var vel = double.Parse(Vel);
                var acc = double.Parse(Acc);
                var dec = double.Parse(Dec);
                var Axis_ID = int.Parse(AxisID);
                var ret = 0;

                if (vel > speed) {
                    vel = speed;
                }

                mc.GTN_ClrSts(1, Convert.ToInt16(Axis_ID + 1), 1);
                Thread.Sleep(10);

                mc.TJogPrm tJogPrm = new mc.TJogPrm();
                tJogPrm.acc = acc;
                tJogPrm.dec = dec;
                tJogPrm.smooth = Convert.ToDouble(0);//取值范围：[0, 1)。平滑系数的数值越大，加减速过程越平稳

                ret = mc.GTN_PrfJog(1, Convert.ToInt16(Axis_ID + 1)); // 设置为Jog运动模式
                ret = mc.GTN_SetJogPrm(1, Convert.ToInt16(Axis_ID + 1), ref tJogPrm); // 设置Jog运动参数        
                if (direction == true) {
                    ret = mc.GTN_SetVel(1, Convert.ToInt16(Axis_ID + 1), vel);  // 设置目标速度                                                           
                } else {
                    ret = mc.GTN_SetVel(1, Convert.ToInt16(Axis_ID + 1), -vel);  // 设置目标速度                                                                
                }

                ret = mc.GTN_Update(1, 1 << (Axis_ID));// 启动点位运动或JOG运动
                Thread.Sleep(10);

                return new DriverHandlerResult(true, $"Set GtnMove Succeed!!!");
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                Log.LogError($"GtnMove：{ex.Message}");
                return new DriverHandlerResult(false, $"固高模组[GtnMove]:" + ex.ToString());
            }

        }

        [DriverHandler("GtnMoveStop")]
        public DriverHandlerResult GtnMoveStop() {
            try {

                for (int i = 0; i < AixNumber; i++) {
                    var ret = mc.GTN_Stop(1, 1 << (i), 1 << (i));
                    if (ret != 0) {
                        Log.LogInfo($"轴{i}停止失败");
                    }
                }
                return new DriverHandlerResult(true, $"GtnMoveStop Succeed!");
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, $"{ex.StackTrace};{ex.Message}");
            }
        }

        [DriverHandler("GetMoveDone")]
        public DriverHandlerResult GetMoveDone() {

            try {

                List<AixMotionIO> aixMotionIOs = new List<AixMotionIO>();
                ReadMotionIO(ref aixMotionIOs);
                if (aixMotionIOs.Count != 3) {
                    return new DriverHandlerResult(true, "读取轴状态异常!", false);
                }
                for (int i = 0; i < aixMotionIOs.Count; i++) {
                    if (aixMotionIOs[i].INP == false) {
                        return new DriverHandlerResult(true, "GetMoveDone Succeed!", false);
                    }
                }

                Thread.Sleep(20);
                return new DriverHandlerResult(true, "GetMoveDone Succeed!", true);
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, $"{ex.StackTrace};{ex.Message}");
            }
        }

        [DriverHandler("GetPosition")]
        [Param("Aix", DataType.Int32, 0, Description = "Position")]
        public DriverHandlerResult GetPosition(ParamValue Aix) {
            try {

                var position = GetPosition(int.Parse(Aix));
                return new DriverHandlerResult(true, $"GetPosition Succeed:{position}!", position);
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, $"{ex.StackTrace};{ex.Message}");
            }
        }

        [DriverHandler("WaitMoveHomeFin")]
        [Param("Aix", DataType.Int32, 0, Description = "Position")]
        public DriverHandlerResult WaitMoveHomeFin(ParamValue Aix) {
            try {

                DateTime dateTime = DateTime.Now;
                int spanTime = 120;
                Thread.Sleep(20);
                var aix = int.Parse(Aix);

                short ret;
                ushort homeStatus;
                do {

                    GTN.mc.GTN_GetEcatHomingStatus(1, Convert.ToInt16(aix + 1), out homeStatus);
                    if ((DateTime.Now - dateTime).TotalSeconds > spanTime) {

                        //RunStat = false;
                        MessageBox.Show("等待三轴回原结束超时，设备急停");
                        return new DriverHandlerResult(false, "等待三轴回原结束超时，设备急停");
                    }
                    Thread.Sleep(20);
                } 
                while (3 != homeStatus);  // 等待搜索原点完成

                Thread.Sleep(800);//延时等待
                ret = GTN.mc.GTN_ZeroPos(1, Convert.ToInt16(aix + 1), 1);
                ret = GTN.mc.GTN_SetHomingMode(1, Convert.ToInt16(aix + 1), 8);   // 切换到位置控制模式
                GTN.mc.GTN_ClrSts(1, Convert.ToInt16(aix + 1), 1);

                return new DriverHandlerResult(true, "WaitMoveHomeFin Succeed!");
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, $"{ex.StackTrace};{ex.Message}");
            }
        }

        [DriverHandler("GetMove")]
        [Param("XPosition", DataType.Int32, 0)]
        [Param("YPosition", DataType.Int32, 0)]
        [Param("ZPosition", DataType.Int32, 0)]
        public DriverHandlerResult GetMove(ParamValue XPosition, ParamValue YPosition, ParamValue ZPosition) {
            try {

                var xp = int.Parse(XPosition);
                var yp = int.Parse(YPosition);
                var zp = int.Parse(ZPosition);

                //Step1：先移动Z
                AbsolutePostionMoveV2(1 << 2, xp, yp, zp);

                //Step2：再动X,Y
                AbsolutePostionMoveV2((1<<1| 1<<0), xp, yp, zp);

                return new DriverHandlerResult(true, "GetMove Succeed!");
            } 
            catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, $"{ex.StackTrace};{ex.Message}");
            }
        }

        [DriverHandler("GetSafeMove")]
        [Param("XPosition", DataType.Int32, 0)]
        [Param("YPosition", DataType.Int32, 0)]
        [Param("ZPosition", DataType.Int32, 0)]
        public DriverHandlerResult GetSafeMove(ParamValue XPosition, ParamValue YPosition, ParamValue ZPosition) {
            try {

                var xp = int.Parse(XPosition);
                var yp = int.Parse(YPosition);
                var zp = int.Parse(ZPosition);

                //Step0:Z拉升到原点
                AbsolutePostionMoveV2(1 << 2, xp, yp, 0);

                //Step1：再动X,Y
                AbsolutePostionMoveV2((1 << 1 | 1 << 0), xp, yp, zp);

                //Step2：先移动Z
                AbsolutePostionMoveV2(1 << 2, xp, yp, zp);

                return new DriverHandlerResult(true, "GetMove Succeed!");
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, $"{ex.StackTrace};{ex.Message}");
            }
        }

        [DriverHandler("GtnMoveOneAix")]
        [Param("Profile", DataType.Int32, 1,"轴")]
        [Param("Acc", DataType.Double, 50.0)]
        [Param("Dec", DataType.Double, 50.0)]
        [Param("V", DataType.Double, 50.0)]
        [Param("P", DataType.Int32, 500,"旋转角度，0：代表回原")]
        [Param("SmoothTime", DataType.Int32, 50)]
        [Param("VelStart", DataType.Int32, 50)]
        public DriverHandlerResult GtnMoveOneAix(ParamValue Profile, ParamValue Acc, ParamValue Dec,
            ParamValue V, ParamValue P, ParamValue SmoothTime, ParamValue VelStart) {
            try {

                double prfp;
                uint pClock;
                var position = int.Parse(P.Value);

                if (position > 0) {

                    Position += int.Parse(P.Value);
                } 
                else if(position == 0) {

                    var remainder = Position % 360000;
                    if (remainder >= 180000) {
                        position = Position + (360000 - remainder);
                    } else {
                        position = Position - remainder;
                    }

                    //回原
                    Position = position;
                }

                mc.TTrapPrm pPrm = default(mc.TTrapPrm);
                pPrm.acc = double.Parse(Acc.Value);
                pPrm.dec = double.Parse(Dec.Value);
                pPrm.smoothTime = short.Parse(SmoothTime.Value);
                pPrm.velStart = short.Parse(VelStart.Value);
                mc.GTN_PrfTrap(1, short.Parse(Profile.Value));
                mc.GTN_SetTrapPrm(1, short.Parse(Profile.Value), ref pPrm);
                mc.GTN_SetVel(1, short.Parse(Profile.Value), double.Parse(V.Value));
                mc.GTN_SetPos(1, short.Parse(Profile.Value), Position);
                mc.GTN_Update(1, 1 << short.Parse(Profile.Value) - 1);

                do {

                    mc.GTN_GetPrfPos(1, short.Parse(Profile.Value), out prfp, 1, out pClock);
                    if (prfp == Position) {
                        break;
                    }
                    Thread.Sleep(10);
                } 
                while (true);
                       
                return new DriverHandlerResult(true, "GtnMoveOneAix Succeed!");
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, $"{ex.StackTrace};{ex.Message}");
            }
        }
       
        [DriverHandler("GetMoveOneAixDone")]
        [Param("Profile", DataType.Int32, 1, "轴")]
        public DriverHandlerResult GetMoveOneAixDone(ParamValue Profile)
        {
            try
            {
                var profile = int.Parse(Profile);
                AixMotionIO aixMotionIO = new AixMotionIO();
                int psts;
                uint pClock;
                do
                {
                    var ret = mc.GTN_GetSts(1, Convert.ToInt16(short.Parse(Profile.Value)), out psts, 1, out pClock);
                    if ((psts & 0x0800) != 0)
                    {
                        break;
                    }

                    Thread.Sleep(10);
                }
                while (true);

                return new DriverHandlerResult(true, "GtnMoveOneAixLine finished!");
            }
            catch (Exception ex)
            {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, $"{ex.StackTrace};{ex.Message}");
            }
        }
        [DriverHandler("SetMoveSpeed")]
        [Param("Speed", DataType.Int32, 0)]
        public DriverHandlerResult SetMoveSpeed(ParamValue Speed) {
            try {

                var data = int.Parse(Speed);
                if (data >  0 && data <32000) {
                    speed = data;
                }

                return new DriverHandlerResult(true, "SetSpeed Succeed!");
            } 
            catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, $"{ex.StackTrace};{ex.Message}");
            }
        }

        [DriverHandler("GetMoveSpeed")]
        public DriverHandlerResult GetMoveSpeed() {
            try {

                return new DriverHandlerResult(true, "SetSpeed Succeed!", speed);
            } catch (Exception ex) {

                ErrHandle.ReportWarn(ex);
                return new DriverHandlerResult(false, $"{ex.StackTrace};{ex.Message}");
            }
        }
    }
}
