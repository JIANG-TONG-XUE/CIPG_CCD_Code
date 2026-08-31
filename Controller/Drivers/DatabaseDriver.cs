using EvtApp.modle;
using EvtApp.modle.Common;
using EvtApp.modle.ScrewData;
using EvtApp.modle.Vision;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Controller.Drivers {

    [Bean(Type = typeof(IDeviceDriver), Name = "DatabaseDriver", LifeTime = LifeTime.Transient)]
    public class DatabaseDriver: DeviceDriver {
        
        static SQLiteConnection db_Main = null;
        static SQLiteConnection db_Cfg = null;
        static SQLiteConnection db_IO = null;
        static bool Con = false;

        private string tableName = "TEST";
        private string checkTable {
            get {            
                return $"SELECT COUNT(*) FROM sqlite_master where type='table' and name = '{tableName}'";
            }
        }
        public DatabaseDriver() {
            base.DriverType = DriverType.Database;
        }

        ~ DatabaseDriver() {
            this.Disconnect();
        }

        public override void Connect()
        {
            try {

                if (!Con) {
                    
                    db_Main = InitDataBase(db_Main, "Main");
                    db_Cfg = InitDataBase(db_Cfg, "Config");
                    db_IO = InitDataBase(db_IO, "IoConfig");

                    if (db_Main != null && db_Cfg != null && db_IO != null) {
                        
                        db_Main.Open();
                        db_Cfg.Open();
                        db_IO.Open();

                        Connected = true;
                        Con = true;
                        Log.LogInfo($"数据库：打开成功！");
                    }
                }
                
            } catch (Exception ex) {
                Log.LogError($"DatabaseDriver Connect Error,{ex}");
            }
        }
        public override void Disconnect() {
            try {

            } catch (Exception ex) {
                Log.LogError($"DatabaseDriver Disconnect Error,{ex}");
            }
        }
        public override void Dispose() {
            try {
                //Do Nothing
            } catch (Exception ex) {

                Log.LogError($"DatabaseDriver Dispose Error,{ex}");
            }
        }
        public override void EmcStop() {
            //Do Nothing
        }

        #region helps
        private SQLiteConnection InitDataBase(SQLiteConnection m_dbConnection,string db_file) {

            if (m_dbConnection == null) {
                string Folder = AppDomain.CurrentDomain.BaseDirectory + @"\数据库文件";
                if (Directory.Exists(Folder) == false) {
                    Directory.CreateDirectory(Folder);
                    Log.LogInfo("创建数据库文件夹:" + Folder);
                }

                string MainDataBase = Folder + $@"\{db_file}.db";
                if (!File.Exists(MainDataBase)) {
                    SQLiteConnection.CreateFile(MainDataBase);
                    Log.LogInfo("创建数据库文件：" + MainDataBase);
                }

                return new SQLiteConnection("Data Source=" + MainDataBase + "; Version=3;");
            } else {
                
                return m_dbConnection;
            }
        }
        private bool CheckTable(SQLiteConnection db,string sql) {
            
            bool ret = false;

            if (db != null && !string.IsNullOrEmpty(sql)) {
                try {

                    SQLiteCommand mDbCmd = db.CreateCommand();
                    mDbCmd.CommandText = checkTable;
                    if (0 == Convert.ToInt32(mDbCmd.ExecuteScalar())) {

                        mDbCmd.CommandText = sql;
                        mDbCmd.ExecuteScalar();
                    }

                    ret = true;
                } catch (Exception ex) {
                    Log.LogError($"CheckTable Failed:{ex}");
                }
            }

            return ret;
        }
        #endregion

        #region Drivices Config
        [DriverHandler("GetProductsInfo")]
        [Param("ProductName", DataType.String, "MS11_400", Description = "ProductName")]
        [Param("ProductCode", DataType.String, "10.90.90.00000128L", Description = "ProductCode")]
        public DriverHandlerResult GetProductsInfo(ParamValue ProductName, ParamValue ProductCode) {
            try {
                List<string> lists = new List<string>();

                //Check Table
                tableName = "ProductsInfo";
                var sql = $"CREATE TABLE ProductsInfo (ProductName varchar(128));";
                if (!CheckTable(db_Cfg,sql)) {
                    return new DriverHandlerResult(false, "Check ProductsInfo Failed");
                }

                //Get ProductCode by ProductCode（if No ProductCode，will return All ProductCode）
                DataTable datatable = new DataTable();
                if (ProductName == "null") {
                    sql = $"SELECT * FROM {tableName}";
                    SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                    SQLiteDataReader reader = command.ExecuteReader();
                    datatable.Load(reader);
                    reader.Close();
                    
                    for (int i = 0; i < datatable.Rows.Count; i++) {
                        lists.Add(datatable.Rows[i][0].ToString());
                    }
                    ProductName.Val(lists.ToArray());

                } 
                else if (ProductCode == "null") {
                    //Check Table
                    tableName = ProductName;
                    sql = $"CREATE TABLE {ProductName} (ProductCode varchar(64)，ProjectTable varchar(64));";
                    if (!CheckTable(db_Cfg, sql)) {
                        return new DriverHandlerResult(false, "Check ProductsInfo Failed");
                    }

                    sql = $"SELECT * FROM {tableName}";
                    SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                    SQLiteDataReader reader = command.ExecuteReader();
                    datatable.Load(reader);
                    reader.Close();

                    for (int i = 0; i < datatable.Rows.Count; i++) {
                        lists.Add(datatable.Rows[i][0].ToString());
                    }
                    ProductCode.Val(lists.ToArray());

                } 
                else {
                    //Check Product Name
                    sql = $"SELECT * FROM ProductsInfo Where ProductName = '{ProductName}'";
                    SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                    SQLiteDataReader reader = command.ExecuteReader();
                    datatable.Load(reader);
                    reader.Close();
                    if (datatable.Rows.Count <= 0) {
                        return new DriverHandlerResult(false, $"Cat'n Find {ProductName}");
                    }
                    
                    //Check Product Code
                    sql = $"SELECT * FROM {ProductName} Where ProductCode = '{ProductCode}'";
                    command = new SQLiteCommand(sql, db_Cfg);
                    reader = command.ExecuteReader();
                    datatable.Load(reader);
                    reader.Close();
                    if (datatable.Rows.Count <= 0) {
                        return new DriverHandlerResult(false, $"Cat'n Find {ProductName}:{ProductCode}");
                    } else {
                        return new DriverHandlerResult(true, $"{datatable.Rows[0][1]}");
                    }

                }

                return new DriverHandlerResult(true, "Get Product Name Or Code Success !!!");
            } 
            catch (Exception ex) {
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("UpdateDevicesInfo")]
        [Param("Drivice", DataType.String, "MES", Description = "Drivice")]
        [Param("DriverType", DataType.String, "MesDriver", Description = "DriverType")]
        [Param("Params", DataType.String, "------", Description = "Json string of ParamModle List")]
        public DriverHandlerResult UpdateDevicesInfo(ParamValue Drivice, ParamValue DriverType, ParamValue Params) {
            try {
                DataTable datatable = new DataTable();

                //Check Table DevicesInfoList
                tableName = "DevicesInfo";
                var sql = $"CREATE TABLE DevicesInfo (Drivice varchar(128),DriverType varchar(64));";
                if (!CheckTable(db_Cfg, sql)) {
                    return new DriverHandlerResult(false, "Check DevicesInfo Failed");
                }

                //Check
                sql = $"SELECT * FROM DevicesInfo Where Drivice = '{Drivice}'";
                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();

                if (datatable.Rows.Count <= 0) {
                    sql = $"Insert into DevicesInfo(Drivice,DriverType)values ('{Drivice}','{DriverType}')";
                    command = new SQLiteCommand(sql, db_Cfg);
                    reader = command.ExecuteReader();
                }

                if (!string.IsNullOrEmpty(Params)) {
                    tableName = Drivice;

                    

                    sql = $"CREATE TABLE {Drivice} (ParamsName varchar(128),ParamsType varchar(128),ParamsValue varchar(128));";
                    if (!CheckTable(db_Cfg, sql)) {
                        return new DriverHandlerResult(false, $"Check {Drivice} Failed");
                    }

                    List <ParamModel> p = JsonConvert.DeserializeObject<List<ParamModel>>(Params);

                    #region 清除表内容
                    sql = $"DELETE FROM {Drivice} ; ";
                    command = new SQLiteCommand(sql, db_Cfg);
                    reader = command.ExecuteReader();
                    #endregion

                    for (int i = 0; i < p.Count; i++) {

                        //sql = $"DELETE FROM {Drivice}  ";
                        sql = $"Insert into {Drivice}(ParamsName,ParamsType,ParamsValue)values ('{p[i].Identify}','{p[i].DataType}','{p[i].Value}');";
                        command = new SQLiteCommand(sql, db_Cfg);
                        reader = command.ExecuteReader();
                    }
                }

                return new DriverHandlerResult(true, $"Update Success");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("GetDevicesList")]
        [Param("Drivices", DataType.String, "---", Description = "The List of Drivices")]
        public DriverHandlerResult GetDevicesList(ParamValue Drivices) {
            try {
                DataTable datatable = new DataTable();
                List<string> lists = new List<string>();
                var sql = $"SELECT * FROM DevicesInfo";

                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();
                
                for (int i = 0; i < datatable.Rows.Count; i++) {
                    lists.Add(datatable.Rows[i][0].ToString());
                }

                Drivices.Val(JsonConvert.SerializeObject(lists));

                return new DriverHandlerResult(true, $"Load Success");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("GetDevicesConfig")]
        [Param("Dev", DataType.String, "---", Description = "The List of Drivices")]
        [Param("Params", DataType.String, "---", Description = "The List of Drivices")]
        public DriverHandlerResult GetDevicesConfig(ParamValue Dev,ParamValue Params) {
            try {
                DataTable datatable = new DataTable();
                List<ParamModel> lists = new List<ParamModel>();
                var sql = $"SELECT * FROM {Dev}";

                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();

                for (int i = 0; i < datatable.Rows.Count; i++) {
                    if (!string.IsNullOrEmpty(datatable.Rows[i][0].ToString()) 
                        && !string.IsNullOrEmpty(datatable.Rows[i][1].ToString()) 
                        && !string.IsNullOrEmpty(datatable.Rows[i][2].ToString())){

                        lists.Add(new ParamModel(datatable.Rows[i][0].ToString(),
                        (DataType)Enum.Parse(typeof(DataType), datatable.Rows[i][1].ToString()),
                        datatable.Rows[i][2].ToString()));
                    }
                }

                Params.Val(JsonConvert.SerializeObject(lists));

                return new DriverHandlerResult(true, $"Load Success");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("DeleteDevice")]
        [Param("Drivices", DataType.String, "Mes", Description = "The List of Drivices")]
        public DriverHandlerResult DeleteDevice(ParamValue Drivices) {
            try {
                var sql = $"DELETE FROM DevicesInfo WHERE Drivice = '{Drivices}';DROP TABLE {Drivices};";
                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();

                return new DriverHandlerResult(true, $"Load Success");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("GetDevDriver")]
        [Param("Drivices", DataType.String, "---", Description = "The List of Drivices")]
        public DriverHandlerResult GetDevDriver(ParamValue Drivices) {
            try {
                DataTable datatable = new DataTable();
                var sql = $"SELECT * FROM DevicesInfo Where Drivice = '{Drivices}'";

                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();
                Drivices.Val(JsonConvert.SerializeObject(datatable.Rows[0][1].ToString()).Replace("\"", "").Replace("\\", ""));

                return new DriverHandlerResult(true, $"Load Success");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }
        #endregion

        #region IO-Config
        [DriverHandler("GetIOBoard")]
        public DriverHandlerResult GetIOBoard() {
            try {
                DataTable datatable = new DataTable();
                var sql = $"SELECT *  From DevicesInfo Where DriverType = 'EvtApp;IoControl';";

                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();
                var name = JsonConvert.SerializeObject(datatable.Rows[0][0].ToString()).Replace("\"", "").Replace("\\", "");
                
                return new DriverHandlerResult(true, name);
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }
        
        [DriverHandler("GetIOConfig")]
        [Param("IOMsg", DataType.String, "---", Description = "The List of Drivices")]
        [Param("Name", DataType.String, "---", Description = "The List of Drivices")]
        [Param("Mod", DataType.Int16, 1, Description = "The List of Drivices")]
        [Param("IsOutput", DataType.Int16, 1, Description = "The List of Drivices")]//0:All;1:Output;2:Input;
        public DriverHandlerResult GetIOConfig(ParamValue IOMsg, ParamValue Name,
            ParamValue Mod, ParamValue IsOutput) {
            try {

                DataTable datatable = new DataTable();
                var sql = $"SELECT * FROM IOCFG";
                List<IoModle> ios = new List<IoModle>();
                
                if (IsOutput == "1") {
                    sql += $" WHERE IsOutput = '{true}' ";
                } else if (IsOutput == "2") {
                    sql += $" WHERE IsOutput = '{false}' ";
                }

                if (Name.Length > 3) {
                    sql += $" WHERE IOName = '{Name}' ";
                }

                if (int.Parse(Mod) >= 0) {
                    sql += $" AND Mod = '{Mod}' ";
                }

                SQLiteCommand command = new SQLiteCommand(sql, db_IO);
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(command);
                adapter.Fill(datatable);

                for (int i = 0; i < datatable.Rows.Count; i++) {
                    
                    IoModle m = new IoModle();
                    m.Name = datatable.Rows[i]["IOName"].ToString();
                    m.IoBoard = datatable.Rows[i]["Board"].ToString();
                    m.Mod = short.Parse(datatable.Rows[i]["Mod"].ToString());
                    m.Index = int.Parse(datatable.Rows[i]["IOIndex"].ToString());
                    m.IsOutput = bool.Parse(datatable.Rows[i]["IsOutPut"].ToString());
                    m.Desc = datatable.Rows[i]["Desc"].ToString();
                    ios.Add(m);
                }

                IOMsg.Val(JsonConvert.SerializeObject(ios));

                return new DriverHandlerResult(true, $"Load Success");
            } 
            catch (Exception ex) {

                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("InsertIO")]
        [Param("IOName", DataType.String, "TowerYellow", Description = "The Name of Io")]
        [Param("Board", DataType.String, "GlinkIo", Description = "The IoBoard Name")]
        [Param("Mod", DataType.Int16, 3, Description = "The Mod of IoBoard")]
        [Param("Index", DataType.Int16, 1, Description = "The Index of IoBoard")]
        [Param("IsOutPut", DataType.Bool, false, Description = "Is OutPut?")]
        [Param("Desc", DataType.String, "灯塔黄灯", Description = "Io Desc")]
        public DriverHandlerResult InsertIO(ParamValue IOName, ParamValue Board,
            ParamValue Mod, ParamValue Index, ParamValue IsOutPut, ParamValue Desc) {
            try {
                //If No Table Will Creat New Table
                tableName = "IOCFG";
                var sql = $"CREATE TABLE IOCFG (IOName varchar(128),Board varchar(32),Mod varchar(16),IOIndex varchar(16),IsOutPut varchar(8),Desc varchar(512));";
                if (!CheckTable(db_IO, sql)) {
                    return new DriverHandlerResult(false, "Check DevicesInfo Failed");
                }

                #region 清除表中重复的内容
                //sql = $"DELETE FROM IOCFG ; ";
                sql = $"DELETE FROM IOCFG WHERE (IOName, IOIndex) IN (SELECT IOName, IOIndex FROM IOCFG GROUP BY IOName, IOIndex HAVING COUNT(*) > 1);";
                SQLiteCommand command = new SQLiteCommand(sql, db_IO);
                SQLiteDataReader reader = command.ExecuteReader();        
                #endregion

                sql = $"Insert into IOCFG(IOName,Board,Mod,IOIndex,IsOutPut,Desc)values('{IOName}'," +
                    $"'{Board}','{Mod}','{Index}','{IsOutPut}','{Desc}')";
                 command = new SQLiteCommand(sql, db_IO);
                 reader = command.ExecuteReader();

                return new DriverHandlerResult(true, $"Insert Success");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("DeleteIO")]
        [Param("IOName", DataType.String, "TowerYellow", Description = "The Name of Io")]
        public DriverHandlerResult DeleteIO(ParamValue IOName) {
            try {
                var sql = $"DELETE FROM IOCFG WHERE IOName = '{IOName}';";
                SQLiteCommand command = new SQLiteCommand(sql, db_IO);
                SQLiteDataReader reader = command.ExecuteReader();

                return new DriverHandlerResult(true, $"Load Success");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }
        #endregion

        #region Process Config
        [DriverHandler("UpdateProcessConfig")]
        [Param("ProductName", DataType.String, "A02", Description = "The ProductCode of Cofig")]
        [Param("ProcessName", DataType.String, "MianProcess", Description = "The ProcessName of Cofig")]
        [Param("Steps", DataType.String, "initialization", Description = "The Steps of Cofig")]
        [Param("StepIndex", DataType.Int32, 1, Description = "The StepIndex of Cofig")]
        [Param("Desc", DataType.String, "Null", Description = "The Drivers of Cofig")]
        [Param("Handle", DataType.String, "initialization", Description = "The Handle of Cofig")]
        [Param("Params", DataType.String, "----", Description = "The Params of Cofig")]
        public DriverHandlerResult UpdateProcessConfig(ParamValue ProductName, ParamValue ProcessName,
            ParamValue Steps, ParamValue StepIndex, ParamValue Desc, ParamValue Handle,ParamValue Params) {
            
            try {
                var stepindex = StepIndex.Val<int>();

                //Product Table
                tableName = ProductName;
                var sql = $"CREATE TABLE {ProductName} (ProcessName varchar(128));";
                if (!CheckTable(db_Cfg, sql)) {
                    return new DriverHandlerResult(false, $"Check {ProductName} Failed");
                }

                sql = $"DELETE FROM {ProductName} WHERE ProcessName = '{ProcessName}';" +
                    $"INSERT INTO  {ProductName}(ProcessName)VALUES('{ProcessName}')";
                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();

                //Process Table
                tableName = ProcessName;
                sql = $"CREATE TABLE {ProcessName} " +
                    $"(StepName varchar(128),StepIndex varchar(8),Desc varchar(512)," +
                    $"Handle varchar(128),Params varchar(2048));";
                if (!CheckTable(db_Cfg, sql)) {
                    return new DriverHandlerResult(false, $"Check {ProcessName} Failed");
                }

                sql = $"DELETE FROM {ProcessName} WHERE StepName = '{Steps}';" +
                    $"INSERT INTO  {ProcessName}(StepName,StepIndex,Desc,Handle,Params)" +
                    $"VALUES('{Steps}','{stepindex}','{Desc}','{Handle}','{Params}')";

                command = new SQLiteCommand(sql, db_Cfg);
                reader = command.ExecuteReader();

                return new DriverHandlerResult(true, "");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("DeleteProduct")]
        [Param("ProductCode", DataType.String, "10.90.90.2284000L", Description = "The ProductCode of Cofig")]
        public DriverHandlerResult DeleteProduct(ParamValue ProductCode) {

            try {
                tableName = "ProductInfo";
                var sql = $"CREATE TABLE ProductInfo (ProductName varchar(128),ProductCode varchar(128));";
                if (!CheckTable(db_Cfg, sql)) {
                    return new DriverHandlerResult(false, $"Check ProductInfo Failed");
                }

                sql = $"DELETE FROM ProductInfo WHERE ProductCode = '{ProductCode}'";
                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();

                return new DriverHandlerResult(true, "");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("DeleteProcess")]
        [Param("ProductName", DataType.String, "A02", Description = "The ProductCode of Cofig")]
        [Param("ProcessName", DataType.String, "MianProcess", Description = "The ProcessName of Cofig")]
        public DriverHandlerResult DeleteProcess(ParamValue ProductName, ParamValue ProcessName) {

            try {

                var sql = $"DELETE FROM {ProductName} WHERE ProcessName = '{ProcessName}'";
                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();

                return new DriverHandlerResult(true, "");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("DeleteSteps")]
        [Param("ProcessName", DataType.String, "MianProcess", Description = "The ProcessName of Cofig")]
        [Param("Steps", DataType.String, "initialization", Description = "The Steps of Cofig")]
        public DriverHandlerResult DeleteSteps(ParamValue ProcessName, ParamValue Steps) {

            try {

                DataTable datatable = new DataTable();

                var sql = $"DELETE FROM {ProcessName} WHERE StepName = '{Steps}'";
                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();

                sql = $"SELECT * FROM {ProcessName};";
                command = new SQLiteCommand(sql, db_Cfg);
                reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();

                for (int i = 0; i < datatable.Rows.Count; i++) {
                    // 更新StepIndex的值为当前索引值
                    datatable.Rows[i]["StepIndex"] = i;

                    // 更新数据库中对应行的StepIndex值
                    sql = $"UPDATE {ProcessName} SET StepIndex = {i} WHERE StepName = '{datatable.Rows[i]["StepName"]}'";
                    command = new SQLiteCommand(sql, db_Cfg);
                    command.ExecuteNonQuery();
                }

                return new DriverHandlerResult(true, "");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("UpdateSteps")]
        [Param("Table", DataType.String, "MianProcess", Description = "The ProcessName of Cofig")]
        [Param("StepIndex", DataType.String, "1", Description = "The Steps of Cofig")]
        public DriverHandlerResult UpdateSteps(ParamValue Table, ParamValue StepIndex) {

            try {

                var sql = $"UPDATE {Table} SET StepIndex = CAST(StepIndex AS Integer) + 1 " +
                    $"WHERE CAST(StepIndex AS Integer) > {StepIndex}; ";

                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();

                return new DriverHandlerResult(true, "");
            } catch (Exception ex) {

                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("CopyTable")]
        [Param("Stable", DataType.String, "")]
        [Param("Dtable", DataType.String, "")]
        public DriverHandlerResult CopyTable(ParamValue Stable, ParamValue Dtable) {

            try {

                tableName = Dtable;
                var sql = $"Drop table {tableName};";
                if (!CheckTable(db_Cfg, sql)) {
                    return new DriverHandlerResult(false, $"Check ProductInfo Failed");
                }

                sql = $"Create table '{Dtable}' As  Select * from '{Stable}' WHERE 1 =0;" +
                    $"";
                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();

                return new DriverHandlerResult(true, "");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("BindProductInfo")]
        [Param("ProductCode", DataType.String, "10.90.90.2284000L", Description = "The ProductCode of Cofig")]
        [Param("ProductName", DataType.String, "10.90.90.2284000L", Description = "The ProcessName of Cofig")]
        public DriverHandlerResult BindProductInfo(ParamValue ProductCode, ParamValue ProductName) {

            try {

                tableName = "ProductInfo";
                var sql = $"CREATE TABLE ProductInfo (ProductName varchar(128),ProductCode varchar(128));";
                if (!CheckTable(db_Cfg, sql)) {
                    return new DriverHandlerResult(false, $"Check ProductInfo Failed");
                }
                
                sql = $"DELETE FROM ProductInfo WHERE ProductCode = '{ProductCode}';" +
                    $"INSERT INTO ProductInfo(ProductName,ProductCode)VALUES('{ProductName}','{ProductCode}') ";
                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();

                return new DriverHandlerResult(true, "");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("LoadProductCode")]
        [Param("ProductCode", DataType.String, "10.90.90.2284000L", Description = "The ProductCode of Cofig")]
        public DriverHandlerResult LoadProductCode(ParamValue ProductCode) {

            try {
                DataTable datatable = new DataTable();
                var sql = $"SELECT * FROM ProductInfo";
                if (ProductCode.Value.Length > 5) {
                    sql += $" WHERE ProductCode = '{ProductCode}'";
                }
                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();

                if (datatable.Rows.Count > 0) {
                    var lists = new List<string>();
                    for (int i = 0; i < datatable.Rows.Count; i++) {
                        lists.Add(datatable.Rows[i][1].ToString());
                    }

                    ProductCode.Val(JsonConvert.SerializeObject(lists));
                    return new DriverHandlerResult(true, datatable.Rows[0][0].ToString());
                }

                return new DriverHandlerResult(true, "NULL");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("LoadProductName")]
        [Param("ProductCode", DataType.String, "10.90.90.2284000L", Description = "The ProductCode of Cofig")]
        [Param("ProductName", DataType.String, "10.90.90.2284000L", Description = "The ProcessName of Cofig")]
        public DriverHandlerResult LoadProductName(ParamValue ProductCode, ParamValue ProductName) {

            try {
                DataTable datatable = new DataTable();
                var sql = $"SELECT * FROM ProductInfo WHERE ProductCode = '{ProductCode}'";
                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();

                if (datatable.Rows.Count > 0) {

                    ProductName.Val(datatable.Rows[0][0].ToString());
                    return new DriverHandlerResult(true, datatable.Rows[0][0].ToString());
                }

                return new DriverHandlerResult(true, "NULL");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("LoadAllProductName")]
        [Param("ProductName", DataType.String, "10.90.90.2284000L", Description = "The ProcessName of Cofig")]
        public DriverHandlerResult LoadAllProductName(ParamValue ProductName) {

            try {
                DataTable datatable = new DataTable();
                var sql = $"SELECT * FROM ProductInfo";
                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();
                var lists = new List<string>();
                datatable.Load(reader);
                reader.Close();
                

                if (datatable.Rows.Count > 0) {

                    for (int i = 0; i < datatable.Rows.Count; i++) {
                        lists.Add(datatable.Rows[i][0].ToString());
                    }
                    
                    ProductName.Val(JsonConvert.SerializeObject(lists));
                    return new DriverHandlerResult(true, "LoadAllProductName Successed");
                }

                return new DriverHandlerResult(false, "ProductName Is Null");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }


        [DriverHandler("LoadProcess")]
        [Param("ProductName", DataType.String, "A20", Description = "The ProductCode of Cofig")]
        [Param("Process", DataType.String, "--", Description = "The Process of Cofig")]
        public DriverHandlerResult LoadProcess(ParamValue ProductName, ParamValue Process) {

            try {
                DataTable datatable = new DataTable();
                var sql = $"SELECT * FROM '{ProductName}'";
                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();

                if (datatable.Rows.Count > 0) {
                    var lists = new List<string>();
                    for (int i =0; i < datatable.Rows.Count; i++) {
                        lists.Add(datatable.Rows[i][0].ToString());
                    }
                    
                    Process.Val(JsonConvert.SerializeObject(lists));
                    return new DriverHandlerResult(true, JsonConvert.SerializeObject(lists));
                }

                return new DriverHandlerResult(true, "");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("LoadSteps")]
        [Param("Process", DataType.String, "--", Description = "The Process of Cofig")]
        [Param("Steps", DataType.String, "--", Description = "The Process of Cofig")]
        public DriverHandlerResult LoadSteps(ParamValue Process, ParamValue Steps) {

            try {

                DataTable datatable = new DataTable();
                var sql = $"SELECT * FROM {Process} ORDER BY CAST(StepIndex AS INTEGER) ASC;";
                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();

                if (datatable.Rows.Count > 0) {
                    var lists = new List<string>();
                    for (int i = 0; i < datatable.Rows.Count; i++) {
                        lists.Add(datatable.Rows[i][0].ToString());
                    }

                    Steps.Val(JsonConvert.SerializeObject(lists));
                    return new DriverHandlerResult(true, JsonConvert.SerializeObject(lists));
                }

                return new DriverHandlerResult(true, "");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("LoadParams")]
        [Param("Process", DataType.String, "--", Description = "The Process of Cofig")]
        [Param("Steps", DataType.String, "--", Description = "The Process of Cofig")]
        [Param("Handle", DataType.String, "--", Description = "The Process of Cofig")]
        [Param("Desc", DataType.String, "--", Description = "The Process of Cofig")]
        [Param("Params", DataType.String, "--", Description = "The Process of Cofig")]
        public DriverHandlerResult LoadParams(ParamValue Process, ParamValue Steps, 
            ParamValue Handle, ParamValue Desc, ParamValue Params) {

            try {

                DataTable datatable = new DataTable();
                var sql = $"SELECT * FROM '{Process}' WHERE StepName = '{Steps}'";
                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();

                if (datatable.Rows.Count > 0) {
                    Handle.Val(datatable.Rows[0]["Handle"].ToString());
                    Params.Val(datatable.Rows[0]["Params"].ToString());
                    Desc.Val(datatable.Rows[0]["Desc"].ToString());
                    return new DriverHandlerResult(true, "Success");
                }

                return new DriverHandlerResult(false, "Not Found");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }
        #endregion

        #region ScrewData
        [DriverHandler("InsertAt12ScrewData")]
        [Param("At12ScrewData", DataType.String, "")]
        public DriverHandlerResult InsertAt12ScrewData(ParamValue At12ScrewData) {

            try {

                tableName = "At12Screw";
                var sql = $"CREATE TABLE At12Screw (At12ScrewData varchar(1024));";
                if (!CheckTable(db_Main, sql)) {
                    return new DriverHandlerResult(false, $"Check At12Screw Failed");
                }

                sql = $"INSERT INTO At12Screw(At12ScrewData)VALUES('{At12ScrewData}') ";
                SQLiteCommand command = new SQLiteCommand(sql, db_Main);
                SQLiteDataReader reader = command.ExecuteReader();

                return new DriverHandlerResult(true, "");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }
        [DriverHandler("GetAt12ScrewDatas")]
        public DriverHandlerResult GetAt12ScrewDatas() {

            try {

                var lists = new List<At12ScrewDataModle>();
                DataTable datatable = new DataTable();
                var sql = $"SELECT * FROM At12Screw";
                SQLiteCommand command = new SQLiteCommand(sql, db_Main);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();

                if (datatable.Rows.Count > 0) {

                    for (int i = 0; i < datatable.Rows.Count; i++) {
                        lists.Add(JsonConvert.DeserializeObject<At12ScrewDataModle>(datatable.Rows[i][0].ToString()));
                    }

                    return new DriverHandlerResult(true, $"{JsonConvert.SerializeObject(lists)}", JsonConvert.SerializeObject(lists));
                }

                return new DriverHandlerResult(false, "Not Found");

            } catch (Exception ex) {

                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("DelAt12ScrewData")]
        [Param("At12ScrewData", DataType.String, "")]
        public DriverHandlerResult DelAt12ScrewData(ParamValue At12ScrewData) {

            try {

                var sql = $"DELETE FROM At12Screw WHERE At12ScrewData = '{At12ScrewData}'";
                SQLiteCommand command = new SQLiteCommand(sql, db_Main);
                SQLiteDataReader reader = command.ExecuteReader();

                return new DriverHandlerResult(true, "Succeed");

            } catch (Exception ex) {

                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("InsertIngersollRandScrewData")]
        [Param("ScrewData", DataType.String, "")]
        public DriverHandlerResult InsertIngersollRandScrewData(ParamValue ScrewData) {

            try {

                Task.Run(()=> {

                    //刷新锁附数据
                    var modle = new ScrewsInfoModle();
                    var data = JsonConvert.DeserializeObject<OpReturnData>(ScrewData.Value);

                    modle.Num = int.Parse(data.Num);
                    modle.screwDatas.Torque = double.Parse(data.Torque);
                    modle.screwDatas.TorqueMax = double.Parse(data.TorqueMax);
                    modle.screwDatas.TorqueMin = double.Parse(data.TorqueMin);                  
                    modle.screwDatas.Angle = double.Parse(data.Angle);
                    modle.screwDatas.AngleMax = double.Parse(data.AngleMax);
                    modle.screwDatas.AngleMin = double.Parse(data.AngleMin);
                    modle.screwDatas.High = double.Parse(data.High);
                    modle.screwDatas.Result = data.Result;
                    modle.screwDatas.Pest = int.Parse(data.PestStr);

                    var mainCore = new MainCore();
                    var hook = mainCore.CallBack("UpdateScrewDatas");
                    if (hook != null) {
                        hook.call(JsonConvert.SerializeObject(modle));
                    }
                });

                tableName = "IngersollRandScrew";
                var sql = $"CREATE TABLE IngersollRandScrew (ScrewData varchar(1024));";
                if (!CheckTable(db_Main, sql)) {
                    return new DriverHandlerResult(false, $"Check IngersollRandScrew Failed");
                }

                sql = $"INSERT INTO IngersollRandScrew(ScrewData)VALUES('{ScrewData}') ";
                SQLiteCommand command = new SQLiteCommand(sql, db_Main);
                SQLiteDataReader reader = command.ExecuteReader();

                return new DriverHandlerResult(true, "");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }
        [DriverHandler("GetIngersollRandScrewDatas")]
        public DriverHandlerResult GetIngersollRandScrewDatas() {

            try {

                var lists = new List<OpReturnData>();
                DataTable datatable = new DataTable();
                var sql = $"SELECT * FROM IngersollRandScrew";
                SQLiteCommand command = new SQLiteCommand(sql, db_Main);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();

                if (datatable.Rows.Count > 0) {

                    
                    for (int i = 0; i < datatable.Rows.Count; i++) {

                        if (i > 99) {

                            break;
                        }

                        lists.Add(JsonConvert.DeserializeObject<OpReturnData>(datatable.Rows[i][0].ToString()));
                    }

                    return new DriverHandlerResult(true, $"{JsonConvert.SerializeObject(lists)}", JsonConvert.SerializeObject(lists));
                }

                return new DriverHandlerResult(false, "Not Found");

            } catch (Exception ex) {

                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("DelIngersollRandScrewData")]
        [Param("ScrewData", DataType.String, "")]
        public DriverHandlerResult DelIngersollRandScrewData(ParamValue ScrewData) {

            try {

                var sql = $"DELETE FROM IngersollRandScrew WHERE ScrewData = '{ScrewData}'";
                SQLiteCommand command = new SQLiteCommand(sql, db_Main);
                SQLiteDataReader reader = command.ExecuteReader();
                
                return new DriverHandlerResult(true, "Succeed");

            } catch (Exception ex) {

                return new DriverHandlerResult(false, ex.ToString());
            }
        }
        #endregion

        #region Aixs Points Info
        [DriverHandler("GetAixsPointsProduct")]
        public DriverHandlerResult GetAixsPointsProduct() {

            try {

                var lists = new List<string>();
                DataTable datatable = new DataTable();
                tableName = "AixsPoints";
                var sql = $"CREATE TABLE AixsPoints(ProductCode varchar(512),PointsID INTEGER, Desc varchar(2048),Xp REAL,Yp REAL,Zp REAL);";
                if (!CheckTable(db_Cfg, sql)) {
                    return new DriverHandlerResult(false, $"Check AixsPoints Failed");
                }

                sql = $"SELECT * FROM AixsPoints";
                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();

                for (int i = 0; i < datatable.Rows.Count; i++) {
                    
                    if (!lists.Contains(datatable.Rows[i]["ProductCode"].ToString())) {
                        lists.Add(datatable.Rows[i]["ProductCode"].ToString());
                    }
                    
                }

                return new DriverHandlerResult(true, JsonConvert.SerializeObject(lists));
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("GetAixsPointsIDs")]
        [Param("ProductCode", DataType.String, "10.81.07.000021215")]
        public DriverHandlerResult GetAixsPointsIDs(ParamValue ProductCode) {

            try {

                var lists = new List<string>();
                DataTable datatable = new DataTable();
                tableName = "AixsPoints";
                var sql = $"CREATE TABLE AixsPoints(ProductCode varchar(512),PointsID INTEGER, Desc varchar(2048),Xp REAL,Yp REAL,Zp REAL);";
                if (!CheckTable(db_Cfg, sql)) {
                    return new DriverHandlerResult(false, $"Check AixsPoints Failed");
                }

                sql = $"SELECT * FROM AixsPoints WHERE ProductCode = '{ProductCode}'";
                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();

                for (int i = 0; i < datatable.Rows.Count; i++) {

                    if (!lists.Contains(datatable.Rows[i]["PointsID"].ToString())) {
                        lists.Add(datatable.Rows[i]["PointsID"].ToString());
                    }

                }

                return new DriverHandlerResult(true, JsonConvert.SerializeObject(lists));
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("GetAixsPointsINFO")]
        [Param("ProductCode", DataType.String, "10.81.07.000021215")]
        [Param("PointsID", DataType.String, "0")]
        public DriverHandlerResult GetAixsPointsINFO(ParamValue ProductCode, ParamValue PointsID) {

            try {
                DataTable datatable = new DataTable();
                tableName = "AixsPoints";
                var sql = $"CREATE TABLE AixsPoints(ProductCode varchar(512),PointsID INTEGER, Desc varchar(2048),Xp REAL,Yp REAL,Zp REAL);";
                if (!CheckTable(db_Cfg, sql)) {
                    return new DriverHandlerResult(false, $"Check AixsPoints Failed");
                }

                sql = $"SELECT * FROM AixsPoints WHERE ProductCode = '{ProductCode}' AND PointsID = {int.Parse(PointsID)}";
                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();

                if (datatable.Rows.Count > 0) {

                    var msg = $"{datatable.Rows[0]["Desc"].ToString()}:{datatable.Rows[0]["Xp"].ToString()};" +
                        $"{datatable.Rows[0]["Yp"].ToString()};{datatable.Rows[0]["Zp"].ToString()}";
                    return new DriverHandlerResult(true, msg);

                }

                return new DriverHandlerResult(false, "");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("UpdateAixsPoints")]
        [Param("ProductCode", DataType.String, "10.81.07.000021215")]
        [Param("PointsID", DataType.String, "1")]
        [Param("Desc", DataType.String, "测试")]
        [Param("Xp", DataType.String, "0")]
        [Param("Yp", DataType.String, "0")]
        [Param("Zp", DataType.String, "0")]
        public DriverHandlerResult UpdateAixsPoints(
            ParamValue ProductCode, ParamValue PointsID, ParamValue Desc,
            ParamValue Xp, ParamValue Yp, ParamValue Zp
            ) {

            try {

                DataTable datatable = new DataTable();

                tableName = "AixsPoints";
                var sql = $"CREATE TABLE AixsPoints(ProductCode varchar(512),PointsID INTEGER, Desc varchar(2048),Xp REAL,Yp REAL,Zp REAL);";
                if (!CheckTable(db_Cfg, sql)) {
                    return new DriverHandlerResult(false, $"Check AixsPoints Failed");
                }

                var id = int.Parse(PointsID);
                sql = $"DELETE FROM AixsPoints WHERE ProductCode = '{ProductCode}' AND PointsID = {id};" +
                    $"INSERT INTO AixsPoints(ProductCode,PointsID,Desc,Xp,Yp,Zp) " +
                    $"VALUES ('{ProductCode}',{PointsID},'{Desc}',{double.Parse(Xp)},{double.Parse(Yp)},{double.Parse(Zp)})";
                
                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();

                return new DriverHandlerResult(true, "");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }
        #endregion

        #region Image And Videos Config

        [DriverHandler("InsertImagePath")]
        [Param("PathMsg", DataType.String, "")]
        public DriverHandlerResult InsertImagePath(ParamValue PathMsg) {

            try {

                tableName = "ImagesRecord";
                var sql = $"CREATE TABLE ImagesRecord (Pathmsg varchar(1024));";
                if (!CheckTable(db_Main, sql)) {
                    return new DriverHandlerResult(false, $"Check ImagesRecord Failed");
                }

                sql = $"INSERT INTO ImagesRecord(Pathmsg)VALUES('{PathMsg}') ";
                SQLiteCommand command = new SQLiteCommand(sql, db_Main);
                SQLiteDataReader reader = command.ExecuteReader();

                return new DriverHandlerResult(true, "");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("GetImagePath")]
        public DriverHandlerResult GetImagePath() {
            
            try {

                var lists = new List<ImagesModle>();
                DataTable datatable = new DataTable();
                var sql = $"SELECT * FROM ImagesRecord LIMIT 1000";
                SQLiteCommand command = new SQLiteCommand(sql, db_Main);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();

                if (datatable.Rows.Count > 0) {

                    int count = 0;
                    for (int i = 0; i< datatable.Rows.Count; i++) {
                        
                        if(count++ > 3)
                        {
                            break;
                        }
                        lists.Add(JsonConvert.DeserializeObject<ImagesModle>(datatable.Rows[i][0].ToString()));
                    }

                    return new DriverHandlerResult(true, $"{JsonConvert.SerializeObject(lists)}", JsonConvert.SerializeObject(lists));
                }

                return new DriverHandlerResult(false, "Not Found");

            } 
            catch (Exception ex) {

                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        [DriverHandler("DelImagePath")]
        [Param("PathMsg", DataType.String, "")]
        public DriverHandlerResult DelImagePath(ParamValue PathMsg) {

            try {

                var sql = $"DELETE FROM ImagesRecord WHERE Pathmsg = '{PathMsg}'";
                SQLiteCommand command = new SQLiteCommand(sql, db_Main);
                SQLiteDataReader reader = command.ExecuteReader();

                return new DriverHandlerResult(true, "Succeed");

            } catch (Exception ex) {

                return new DriverHandlerResult(false, ex.ToString());
            }
        }
        #endregion

        #region Run Stat Config

        #endregion

        #region SpotCheck
        [DriverHandler("RecordSpotCheck")]
        [Param("ProductName", DataType.String, "xxx")]
        [Param("CheckName", DataType.String, "AOISoptCheck")]
        [Param("CheckResult", DataType.String, "OK")]
        public DriverHandlerResult RecordSpotCheck(ParamValue ProductName, ParamValue CheckName, ParamValue CheckResult) {

            try {

                tableName = "SpotCheckRecord";
                var sql = $"CREATE TABLE SpotCheckRecord (ProductName varchar(1024),CheckName varchar(1024),CheckResult varchar(1024),CheckTime varchar(1024));";
                if (!CheckTable(db_Main, sql)) {
                    return new DriverHandlerResult(false, $"Check SpotCheckRecord Failed");
                }

                sql = $"INSERT INTO SpotCheckRecord(ProductName,CheckName,CheckResult,CheckTime)VALUES('{ProductName}','{CheckName}','{CheckResult}','{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}') ";
                SQLiteCommand command = new SQLiteCommand(sql, db_Main);
                SQLiteDataReader reader = command.ExecuteReader();

                return new DriverHandlerResult(true, "");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("GetSpotCheck")]
        [Param("ProductName", DataType.String, "xxx")]
        [Param("CheckName", DataType.String, "xx")]
        public DriverHandlerResult GetSpotCheck(ParamValue ProductName, ParamValue CheckName) {

            try {

                List<SpotCheckModle> spotchecks = new List<SpotCheckModle>();
                DataTable datatable = new DataTable();

                tableName = "SpotCheckRecord";
                var sql = $"CREATE TABLE SpotCheckRecord (ProductName varchar(1024),CheckName varchar(1024),CheckResult varchar(1024),CheckTime varchar(1024));";
                if (!CheckTable(db_Main, sql))
                {
                    return new DriverHandlerResult(false, $"Check SpotCheckRecord Failed");
                }

                sql = $"SELECT * FROM SpotCheckRecord Where ProductName = '{ProductName}' AND CheckName = '{CheckName}'";
                SQLiteCommand command = new SQLiteCommand(sql, db_Main);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();

                if (datatable.Rows.Count > 0) {

                    for (int i = 0; i < datatable.Rows.Count; i++) {

                        spotchecks.Add(new SpotCheckModle(
                            datatable.Rows[i]["ProductName"].ToString(),
                            datatable.Rows[i]["CheckName"].ToString(),
                            datatable.Rows[i]["CheckResult"].ToString(),
                            Convert.ToDateTime(datatable.Rows[i]["CheckTime"].ToString())));
                    }

                    return new DriverHandlerResult(true, $"{JsonConvert.SerializeObject(spotchecks)}", JsonConvert.SerializeObject(spotchecks));
                }

                return new DriverHandlerResult(false, "Not Found");

            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("GetSpotCheck")]
        [Param("ProductName", DataType.String, "xxx")]
        [Param("CheckName", DataType.String, "xx")]
        [Param("Days", DataType.Int32, 10)]  // 新增：查询天数
        public DriverHandlerResult GetSpotCheck(ParamValue ProductName, ParamValue CheckName, ParamValue Days)
        {

            try
            {

                List<SpotCheckModle> spotchecks = new List<SpotCheckModle>();
                DataTable datatable = new DataTable();

                tableName = "SpotCheckRecord";
                var sql = $"CREATE TABLE SpotCheckRecord (ProductName varchar(1024),CheckName varchar(1024),CheckResult varchar(1024),CheckTime varchar(1024));";
                if (!CheckTable(db_Main, sql))
                {
                    return new DriverHandlerResult(false, $"Check SpotCheckRecord Failed");
                }

                // 使用传入的天数参数
                int days = Days.Val<int>();
                if (days <= 0) days = 10; // 默认10天

                sql = $"SELECT * FROM SpotCheckRecord WHERE ProductName = '{ProductName}' AND CheckName = '{CheckName}' " +
                      $"AND datetime(CheckTime) >= datetime('now', '-{days} days') " +
                      $"ORDER BY CheckTime DESC";

                SQLiteCommand command = new SQLiteCommand(sql, db_Main);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();

                if (datatable.Rows.Count > 0)
                {

                    for (int i = 0; i < datatable.Rows.Count; i++)
                    {

                        spotchecks.Add(new SpotCheckModle(
                            datatable.Rows[i]["ProductName"].ToString(),
                            datatable.Rows[i]["CheckName"].ToString(),
                            datatable.Rows[i]["CheckResult"].ToString(),
                            Convert.ToDateTime(datatable.Rows[i]["CheckTime"].ToString())));
                    }

                    return new DriverHandlerResult(true, $"{JsonConvert.SerializeObject(spotchecks)}", JsonConvert.SerializeObject(spotchecks));
                }

                return new DriverHandlerResult(false, "Not Found");

            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        #endregion

        #region MeasureData
        public DriverHandlerResult RecordMeasureData(ParamValue ProductSn, ParamValue Type,
               ParamValue Num, ParamValue Max, ParamValue Min, ParamValue Data)
        {

            try
            {
                var stationInfo = new StationInfoModle();
                tableName = "RecordMeasureData";

                // 1. 检查表是否存在
                var checkTableSql = "SELECT name FROM sqlite_master WHERE type='table' AND name='RecordMeasureData'";
                SQLiteCommand checkCmd = new SQLiteCommand(checkTableSql, db_Main);
                var tableExists = checkCmd.ExecuteScalar() != null;

                if (!tableExists)
                {
                    // 创建新表，UploadTime字段默认值为当前时间
                    string createTableSql = @"CREATE TABLE RecordMeasureData (
                                ProductSn varchar(1024),
                                Type varchar(1024),
                                Num varchar(1024),
                                Max varchar(512),
                                Min varchar(512),
                                Data varchar(512),
                                UploadTime datetime default (datetime('now', 'localtime'))
                            );";
                    if (!CheckTable(db_Main, createTableSql))
                    {
                        return new DriverHandlerResult(false, $"Check RecordMeasureData Failed");
                    }
                }
                else
                {
                    // 检查并添加 UploadTime 字段（如果不存在）
                    var checkColumnSql = "PRAGMA table_info(RecordMeasureData)";
                    SQLiteCommand columnCmd = new SQLiteCommand(checkColumnSql, db_Main);
                    SQLiteDataReader reader = columnCmd.ExecuteReader();
                    bool hasUploadTime = false;
                    while (reader.Read())
                    {
                        if (reader["name"].ToString() == "UploadTime")
                        {
                            hasUploadTime = true;
                            break;
                        }
                    }
                    reader.Close();

                    if (!hasUploadTime)
                    {
                        string alterSql = "ALTER TABLE RecordMeasureData ADD COLUMN UploadTime datetime default (datetime('now', 'localtime'))";
                        SQLiteCommand alterCmd = new SQLiteCommand(alterSql, db_Main);
                        alterCmd.ExecuteNonQuery();
                    }
                }

                // 2. 插入数据（UploadTime会自动填充当前时间）
                string insertSql = @"INSERT INTO RecordMeasureData(ProductSn,Type,Num,Max,Min,Data) 
                        VALUES(@ProductSn,@Type,@Num,@Max,@Min,@Data)";

                SQLiteCommand command = new SQLiteCommand(insertSql, db_Main);
                command.Parameters.AddWithValue("@ProductSn", ProductSn.ToString());
                command.Parameters.AddWithValue("@Type", Type.ToString());
                command.Parameters.AddWithValue("@Num", Num.ToString());
                command.Parameters.AddWithValue("@Max", Max.ToString());
                command.Parameters.AddWithValue("@Min", Min.ToString());
                command.Parameters.AddWithValue("@Data", Data.ToString());

                command.ExecuteNonQuery();
                stationInfo.BackUpConfig = true;

                return new DriverHandlerResult(true, "");
            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        #endregion

        #region TaskRecord
        [DriverHandler("RecordTaskInfo")]
        [Param("ProductSN", DataType.String, "xxxxxxxxx")]
        [Param("TaskId", DataType.String, "1")]
        [Param("TaskName", DataType.String, "xx")]
        [Param("TaskParams", DataType.String, "xxxxx")]
        [Param("TaskFin", DataType.String, "1")]
        [Param("TaskAgain", DataType.String, "1")]
        [Param("TaskParamsRefresh", DataType.String, "1")]
        public DriverHandlerResult RecordTaskInfo(ParamValue ProductSN, ParamValue TaskId, ParamValue TaskName,
            ParamValue TaskParams, ParamValue TaskFin, ParamValue TaskAgain, ParamValue TaskParamsRefresh) {

            try {

                tableName = "RecordTaskInfo";
                var sql = $"CREATE TABLE RecordTaskInfo (ProductSN varchar(64),TaskId varchar(8),TaskName varchar(1024),TaskParams varchar(2048),TaskFin varchar(8)," +
                    $"TaskAgain varchar(8),TaskParamsRefresh varchar(8));";
                if (!CheckTable(db_Main, sql)) {
                    return new DriverHandlerResult(false, $"Check RecordTaskInfo Failed");
                }

                sql = $"INSERT INTO RecordTaskInfo(ProductSN,TaskId,TaskName,TaskParams,TaskFin,TaskAgain,TaskParamsRefresh)" +
                    $"VALUES('{ProductSN}','{TaskId}','{TaskName}','{TaskParams}','{TaskFin}','{TaskAgain}','{TaskParamsRefresh}') ";
                SQLiteCommand command = new SQLiteCommand(sql, db_Main);
                SQLiteDataReader reader = command.ExecuteReader();

                return new DriverHandlerResult(true, "");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("GetTaskInfo")]
        [Param("ProductSN", DataType.String, "xxx")]
        public DriverHandlerResult GetTaskInfo(ParamValue ProductSN) {

            try {

                List<TaskInfoModle> taskinfos = new List<TaskInfoModle>();
                DataTable datatable = new DataTable();
                var sql = $"SELECT * FROM RecordTaskInfo Where ProductSN = '{ProductSN}'";
                SQLiteCommand command = new SQLiteCommand(sql, db_Main);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();

                if (datatable.Rows.Count > 0) {

                    for (int i = 0; i < datatable.Rows.Count; i++) {

                        taskinfos.Add(new TaskInfoModle(
                            datatable.Rows[i]["ProductSN"].ToString(),
                            int.Parse(datatable.Rows[i]["TaskId"].ToString()),
                            datatable.Rows[i]["TaskName"].ToString(),
                            datatable.Rows[i]["TaskParams"].ToString(),
                            int.Parse(datatable.Rows[i]["TaskFin"].ToString()),
                            int.Parse(datatable.Rows[i]["TaskAgain"].ToString()),
                            int.Parse(datatable.Rows[i]["TaskParamsRefresh"].ToString())
                            ));
                    }

                    return new DriverHandlerResult(true, $"{JsonConvert.SerializeObject(taskinfos)}", JsonConvert.SerializeObject(taskinfos));
                }

                return new DriverHandlerResult(false, "Not Found");

            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }
        #endregion

        #region ProductData
        [DriverHandler("RecordProductWorkInfo")]
        [Param("ProductSN", DataType.String, "xxxxxxxxx")]
        [Param("ProductCode", DataType.String, "xxxxxxxxx")]
        [Param("StartTime", DataType.String, "1")]
        [Param("EndTime", DataType.String, "xx")]
        [Param("WorkTime", DataType.String, "xxxxxxxxx")]
        public DriverHandlerResult RecordProductWorkInfo(ParamValue ProductSN, ParamValue ProductCode, 
            ParamValue StartTime, ParamValue EndTime, ParamValue WorkTime) {

            try {

                var stationInfo = new StationInfoModle();
                tableName = "RecordProductWorkInfo";
                var sql = $"CREATE TABLE RecordProductWorkInfo (ProductSN varchar(64),ProductCode varchar(64),StartTime varchar(128),EndTime varchar(128),WorkTime varchar(64));";
                if (!CheckTable(db_Main, sql)) {
                    return new DriverHandlerResult(false, $"Check RecordTaskInfo Failed");
                }

                sql = $"INSERT INTO RecordProductWorkInfo(ProductSN,ProductCode,StartTime,EndTime,WorkTime)" +
                    $"VALUES('{ProductSN}','{ProductCode}','{StartTime}','{EndTime}','{WorkTime}') ";
                SQLiteCommand command = new SQLiteCommand(sql, db_Main);
                SQLiteDataReader reader = command.ExecuteReader();
                stationInfo.BackUpConfig = true;

                return new DriverHandlerResult(true, "");
            } catch (Exception ex) {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("GetPassProduct")]
        [Param("ProductSN", DataType.String, "xxxxxxxxx")]
        public DriverHandlerResult GetPassProduct(ParamValue ProductSN) {
            try {

                var lists = new List<ProductFinInfos>();
                DataTable datatable = new DataTable();
                var sql = $"SELECT * FROM RecordProductWorkInfo WHERE ProductSN = '{ProductSN}';";
                SQLiteCommand command = new SQLiteCommand(sql, db_Main);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();

                if (datatable.Rows.Count > 0) {

                    for (int i = 0; i < datatable.Rows.Count; i++) {

                        var info = new ProductFinInfos(
                            datatable.Rows[i][0].ToString(),
                            datatable.Rows[i][1].ToString(),
                            datatable.Rows[i][2].ToString(),
                            datatable.Rows[i][3].ToString(),
                            double.Parse(datatable.Rows[i][4].ToString())
                            );
                        lists.Add(info);
                    }

                    return new DriverHandlerResult(true, "");
                }

                return new DriverHandlerResult(false, "Not Found");

            } catch (Exception ex) {

                MessageBox.Show($"{ex.Message}");
                return new DriverHandlerResult(false, ex.ToString());
            }
        }
        public DriverHandlerResult GetFiniCount() {

            try {

                var sql = "";
                List<ProductFinInfos> datas = new List<ProductFinInfos>();
                DataTable datatable = new DataTable();

                TimeSpan nowDt = DateTime.Now.TimeOfDay;
                TimeSpan workStartDT = DateTime.Parse("8:30").TimeOfDay;
                TimeSpan workEndDT = DateTime.Parse("20:30").TimeOfDay;
                TimeSpan TadayTime = DateTime.Parse("00:00").TimeOfDay;
                //白班
                if (nowDt >= workStartDT && nowDt <= workEndDT) {
                    sql = $@"SELECT * FROM RecordProductWorkInfo WHERE strftime('%s',EndTime) > strftime('%s','{DateTime.Parse("8:30").ToString("yyyy-MM-dd HH:mm:ss")}') AND strftime('%s',EndTime) <= strftime('%s','{DateTime.Parse("20:30").ToString("yyyy-MM-dd HH:mm:ss")}');";
                } else {
                    if (nowDt >= TadayTime && nowDt <= workStartDT) {
                        sql = $@"SELECT * FROM RecordProductWorkInfo WHERE strftime('%s',EndTime) > strftime('%s','{DateTime.Parse("20:30").AddDays(-1).ToString("yyyy-MM-dd HH:mm:ss")}') AND strftime('%s',EndTime) <= strftime('%s','{DateTime.Parse("8:30").ToString("yyyy-MM-dd HH:mm:ss")}');";
                    } else {
                        sql = $@"SELECT * FROM RecordProductWorkInfo WHERE strftime('%s',EndTime) > strftime('%s','{DateTime.Parse("20:30").ToString("yyyy-MM-dd HH:mm:ss")}') AND strftime('%s',EndTime) <= strftime('%s','{DateTime.Parse("8:30").AddDays(1).ToString("yyyy-MM-dd HH:mm:ss")}');";
                    }
                }

                SQLiteCommand command = new SQLiteCommand(sql, db_Main);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();

                if (datatable.Rows.Count > 0) {

                    for (int i = 0; i < datatable.Rows.Count; i++) {

                        datas.Add(new ProductFinInfos(
                            datatable.Rows[i]["ProductSN"].ToString(),
                            datatable.Rows[i]["ProductCode"].ToString(),
                            datatable.Rows[i]["StartTime"].ToString(),
                            datatable.Rows[i]["EndTime"].ToString(),
                            double.Parse(datatable.Rows[i]["WorkTime"].ToString())
                            ));
                    }

                    Log.LogInfo($"{sql};datatable.Rows.Count:{datatable.Rows.Count}");

                    return new DriverHandlerResult(true, JsonConvert.SerializeObject(datas), JsonConvert.SerializeObject(datas));
                }

              
                return new DriverHandlerResult(true, "");
            } catch (Exception ex) {
                
                Log.LogError($"{ex.Message};{ex.StackTrace}");
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("UpdateFixtureToolsData")]
        [Param("FixtureToolsSn", DataType.String, "xxxxxxxxx")]
        [Param("Counts", DataType.String, "0")]
        public DriverHandlerResult UpdateFixtureToolsData(ParamValue FixtureToolsSn, ParamValue Counts) {
            try {

                var counts = int.Parse(Counts);
                DataTable datatable = new DataTable();

                var sql = $"CREATE TABLE UpdateFixtureToolsData (FixtureToolsSn varchar(64),FixtrueToolsCounts varchar(64));";
                tableName = "UpdateFixtureToolsData";
                if (!CheckTable(db_Main, sql)) {
                    return new DriverHandlerResult(false, $"Check UpdateFixtureToolsData Failed");
                }

                sql = 
                    $"UPDATE UpdateFixtureToolsData " +
                    $"SET FixtrueToolsCounts = CAST(FixtrueToolsCounts AS INT) + 1 " +
                    $"WHERE FixtureToolsSn = '{FixtureToolsSn}';" +
                    $"INSERT INTO UpdateFixtureToolsData (FixtureToolsSn, FixtrueToolsCounts) " +
                    $"SELECT '{FixtureToolsSn}', '{Counts}' " +
                    $"WHERE NOT EXISTS (SELECT FixtureToolsSn FROM UpdateFixtureToolsData " +
                    $"WHERE FixtureToolsSn = '{FixtureToolsSn}');";

                SQLiteCommand command = new SQLiteCommand(sql, db_Main);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();

                return new DriverHandlerResult(true, "");

            } catch (Exception ex) {

                MessageBox.Show($"{ex.Message}");
                return new DriverHandlerResult(false, ex.ToString());
            }
        }

        #endregion

        #region PumpingAir
        //[DriverHandler("GetPumpingAirCfgByProductCode")]
        //[Param("ProductCode", DataType.String, "xxx")]
        //public DriverHandlerResult GetPumpingAirCfgByProductCode(ParamValue ProductCode)
        //{

        //    try
        //    {

        //        tableName = "PumpingAirCfg";
        //        var sql = $"CREATE TABLE PumpingAirCfg (ProductName varchar(1024),CheckName varchar(1024),CheckResult varchar(1024),CheckTime varchar(1024));";
        //        if (!CheckTable(db_Main, sql))
        //        {
        //            return new DriverHandlerResult(false, $"Check SpotCheckRecord Failed");
        //        }

        //        sql = $"INSERT INTO PumpingAirCfg(ProductName,CheckName,CheckResult,CheckTime)VALUES('{ProductName}','{CheckName}','{CheckResult}','{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}') ";
        //        SQLiteCommand command = new SQLiteCommand(sql, db_Main);
        //        SQLiteDataReader reader = command.ExecuteReader();

        //        return new DriverHandlerResult(true, "");
        //    }
        //    catch (Exception ex)
        //    {
        //        return new DriverHandlerResult(false, $"{ex}");
        //    }
        //}
        #endregion

        #region Ateq
        [DriverHandler("RecordAteqParams")]
        [Param("ProductCode", DataType.String, "xxx")]
        [Param("AteqParams", DataType.String, "xxx")]
        public DriverHandlerResult RecordAteqParams(ParamValue ProductCode, ParamValue AteqParams)
        {

            try
            {
                //先插入本地数据库
                tableName = "AteqParams";
                var sql = $"CREATE TABLE AteqParams (ProductCode varchar(1024),AteqParams varchar(4096));";
                if (!CheckTable(db_Cfg, sql))
                {
                    return new DriverHandlerResult(false, $"Check AteqParams Failed");
                }



                sql = $"DELETE FROM AteqParams WHERE ProductCode = '{ProductCode}';" +
                    $"INSERT INTO AteqParams(ProductCode,AteqParams)VALUES('{ProductCode}','{AteqParams}') ";
                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();

                //同步存入数字化车间数据库

                return new DriverHandlerResult(true, "");
            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("GetAteqParams")]
        [Param("ProductCode", DataType.String, "xxx")]
        public DriverHandlerResult GetAteqParams(ParamValue ProductCode)
        {

            try
            {
                //优先从数字化车间拿

                //如果有同步本地配置
                DataTable datatable = new DataTable();
                var sql = $"SELECT * FROM AteqParams Where ProductCode = '{ProductCode}'";
                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();

                if (datatable.Rows.Count > 0)
                {

                    return new DriverHandlerResult(true,  $"{datatable.Rows[0]["AteqParams"]}");
                }

                return new DriverHandlerResult(false, "Not Found");

            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }
        #endregion

        #region ParamsConfig
        [DriverHandler("RecordParamsConfig")]
        [Param("ProductCode", DataType.String, "xxx")]
        [Param("ParamsType", DataType.String, "xxx")]
        [Param("CfgParams", DataType.String, "xxx")]
        public DriverHandlerResult RecordParamsConfig(ParamValue ProductCode, ParamValue ParamsType, ParamValue CfgParams)
        {

            try
            {
                //先插入本地数据库
                tableName = "ParamsConfig";
                var sql = $"CREATE TABLE ParamsConfig (ProductCode varchar(1024),ParamsType varchar(1024),CfgParams varchar(4096));";
                if (!CheckTable(db_Cfg, sql))
                {
                    return new DriverHandlerResult(false, $"Check ParamsConfig Failed");
                }

                sql = $"DELETE FROM ParamsConfig WHERE ProductCode = '{ProductCode}' AND ParamsType = '{ParamsType}';" +
                    $"INSERT INTO ParamsConfig(ProductCode,ParamsType,CfgParams)VALUES('{ProductCode}','{ParamsType}','{CfgParams}') ";
                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();

                //同步存入数字化车间数据库

                return new DriverHandlerResult(true, "");
            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("GetParamsConfig")]
        [Param("ProductCode", DataType.String, "xxx")]
        [Param("ParamsType", DataType.String, "xxx")]
        public DriverHandlerResult GetParamsConfig(ParamValue ProductCode, ParamValue ParamsType)
        {

            try
            {
                //优先从数字化车间拿

                //如果有同步本地配置
                DataTable datatable = new DataTable();
                var sql = $"SELECT * FROM ParamsConfig Where ProductCode = '{ProductCode}' AND ParamsType = '{ParamsType}'";
                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();

                if (datatable.Rows.Count > 0)
                {

                    return new DriverHandlerResult(true, $"{datatable.Rows[0]["CfgParams"]}");
                }

                return new DriverHandlerResult(false, "Not Found");

            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }
        #endregion

        #region KeyTools

        [DriverHandler("RecordKeyTools")]
        [Param("ToolsCode", DataType.String, "xxx")]
        [Param("ToolsInfo", DataType.String, "xxx")]
        public DriverHandlerResult RecordKeyTools(ParamValue ToolsCode, ParamValue ToolsInfo)
        {

            try
            {
                //先插入本地数据库
                tableName = "KeyTools";
                var sql = $"CREATE TABLE KeyTools (ToolsCode varchar(1024),ToolsInfo varchar(4096));";
                if (!CheckTable(db_Cfg, sql))
                {
                    return new DriverHandlerResult(false, $"Check KeyTools Failed");
                }

                sql = $"DELETE FROM KeyTools WHERE ToolsCode = '{ToolsCode}';" +
                    $"INSERT INTO KeyTools(ToolsCode,ToolsInfo)VALUES('{ToolsCode}','{ToolsInfo}') ";

                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();

                //同步存入数字化车间数据库

                return new DriverHandlerResult(true, "");
            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }

        [DriverHandler("GetKeyTools")]
        [Param("ToolsCode", DataType.String, "xxx")]
        public DriverHandlerResult GetKeyTools(ParamValue ToolsCode)
        {

            try
            {
                var lists = new List<string>();
                var tempsql = "";
                //优先从数字化车间拿

                //如果有同步本地配置
                DataTable datatable = new DataTable();

                if (ToolsCode == "All")
                {

                    tempsql = $"SELECT * FROM KeyTools";
                }
                else {
                    tempsql = $"SELECT * FROM KeyTools Where ToolsCode = '{ToolsCode}'";
                }

                var sql = tempsql;
                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();
                datatable.Load(reader);
                reader.Close();

                if (datatable.Rows.Count > 0)
                {
                    for (int i = 0; i< datatable.Rows.Count; i++) {

                        lists.Add(datatable.Rows[i]["ToolsInfo"].ToString());
                    }

                    return new DriverHandlerResult(true, $"{JsonConvert.SerializeObject(lists)}");
                }

                return new DriverHandlerResult(false, "Not Found");

            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }


        [DriverHandler("DelKeyTools")]
        [Param("ToolsCode", DataType.String, "xxx")]
        public DriverHandlerResult DelKeyTools(ParamValue ToolsCode)
        {

            try
            {
                //先插入本地数据库
                tableName = "KeyTools";
                var sql = $"CREATE TABLE KeyTools (ToolsCode varchar(1024),ToolsInfo varchar(4096));";
                if (!CheckTable(db_Cfg, sql))
                {
                    return new DriverHandlerResult(false, $"Check KeyTools Failed");
                }

                sql = $"DELETE FROM KeyTools WHERE ToolsCode = '{ToolsCode}'";

                SQLiteCommand command = new SQLiteCommand(sql, db_Cfg);
                SQLiteDataReader reader = command.ExecuteReader();

                //同步存入数字化车间数据库

                return new DriverHandlerResult(true, "");
            }
            catch (Exception ex)
            {
                return new DriverHandlerResult(false, $"{ex}");
            }
        }
        #endregion
    }
}
