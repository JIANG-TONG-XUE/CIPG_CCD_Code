using EvtApp.Controller;
using EvtApp.Controller.Driver;
using EvtApp.Controller.Handles;
using EvtApp.Controller.Register;
using EvtApp.modle;
using EvtApp.modle.IOModle;
using EvtApp.UiModle.SysConfig;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Ui.SysConfig
{
    public partial class SetIo : UserControl{

        List<string> Ins = new List<string>();
        List<string> Outs = new List<string>();
        SetIoModle modle = new SetIoModle();

        private void UpdateIoMsg() {
            try {
                dGv_IoMsg.Rows.Clear();               
                if (!ReferenceEquals(modle.IOMsgs,null)) {
                    for (int i = 0; i < modle.IOMsgs.Count; i++) {
                        object[] rowValues = { 
                            modle.IOMsgs[i].Name, 
                            modle.IOMsgs[i].Mod,
                            modle.IOMsgs[i].Index,
                            modle.IOMsgs[i].IsOutput, 
                            modle.IOMsgs[i].Desc
                        };
                        dGv_IoMsg.Rows.Add(rowValues);
                    }
                }
                else {
                    MessageBox.Show("******本地配置缺失，需添加配置后再重新加载******");
                }
            }
            catch (Exception ex) {
                MessageBox.Show(ex.ToString());
            }
        }
        private void updateNames() {
            cb_Name.Text = "";
            tb_Desc.Text = "";
            cb_Name.Items.Clear();

            for (int i = 0; i < Ins.Count; i++) {
                cb_Name.Items.Add(Ins[i]);
            }

            for (int i = 0; i < Outs.Count; i++) {
                cb_Name.Items.Add(Outs[i]);
            }

            UpdateIoMsg();
        }

        public SetIo(){
            InitializeComponent();
        }

        private void bt_Save_Click(object sender, EventArgs e){
            try {

                modle.Mod = int.Parse(tb_Mod.Text);
                modle.Index = int.Parse(tb_Index.Text);
                modle.Save = true;

            } catch (Exception ex) {
                MessageBox.Show(ex.ToString());
            }
        }
        private void bt_Delete_Click(object sender, EventArgs e) {
            modle.IoName = cb_Name.Text;
            modle.Delete = true;
            UpdateIoMsg();
        }
        private void SetIo_Load(object sender, EventArgs e) {
            
            cb_IoBoard.Items.Add(modle.IoBoard);
            cb_IOClass.Items.Add("机器人工站");
            cb_IOClass.Items.Add("AOI工站");
            cb_IOClass.Items.Add("四线工站");
            cb_IOClass.Items.Add("自动贴标机");
            cb_IOClass.Items.Add("EMI&&MB");
            cb_IOClass.Items.Add("模组锁附");
            cb_IOClass.Items.Add("盖板安装");
            cb_IOClass.Items.Add("自动翻转");
            cb_IOClass.Items.Add("自动抽真空");
            cb_IOClass.Items.Add("自动测气密");
            cb_IOClass.Items.Add("新人工站");
            cb_IOClass.Items.Add("旧CCD");
            cb_IOClass.SelectedIndex = 0;
        }
        
        private void cB_ShowOut_CheckedChanged(object sender, EventArgs e) {
            if (cB_ShowOut.Checked) {
                
                if (cb_IOClass.Text == "机器人工站") {

                    Type type = typeof(IOOutput);
                    PropertyInfo[] properties = type.GetProperties();

                    foreach (PropertyInfo property in properties) {
                        if (property.PropertyType == typeof(bool)) {
                            Outs.Add(property.Name);
                        }
                    }
                }
                else if (cb_IOClass.Text == "自动测气密")
                {

                    Type type = typeof(AutoAirTestIoOut);
                    PropertyInfo[] properties = type.GetProperties();

                    foreach (PropertyInfo property in properties)
                    {
                        if (property.PropertyType == typeof(bool))
                        {
                            Outs.Add(property.Name);
                        }
                    }
                }
                else if (cb_IOClass.Text == "新人工站")
                {

                    Type type = typeof(HumanStationIoOut);
                    PropertyInfo[] properties = type.GetProperties();

                    foreach (PropertyInfo property in properties)
                    {
                        if (property.PropertyType == typeof(bool))
                        {
                            Outs.Add(property.Name);
                        }
                    }
                }
                else if (cb_IOClass.Text == "AOI工站") {
                    
                    Type type = typeof(AOIOutput);
                    PropertyInfo[] properties = type.GetProperties();

                    foreach (PropertyInfo property in properties) {
                        if (property.PropertyType == typeof(bool)) {
                            Outs.Add(property.Name);
                        }
                    }
                }
                else if (cb_IOClass.Text == "四线工站")
                {

                    Type type = typeof(FourOutput);
                    PropertyInfo[] properties = type.GetProperties();

                    foreach (PropertyInfo property in properties)
                    {
                        if (property.PropertyType == typeof(bool))
                        {
                            Outs.Add(property.Name);
                        }
                    }
                } 
                else if (cb_IOClass.Text == "自动贴标机") {

                    Type type = typeof(LabellerOut);
                    PropertyInfo[] properties = type.GetProperties();

                    foreach (PropertyInfo property in properties) {
                        if (property.PropertyType == typeof(bool)) {
                            Outs.Add(property.Name);
                        }
                    }
                } 
                else if (cb_IOClass.Text == "EMI&&MB") {

                    Type type = typeof(EMIMBIoOut);
                    PropertyInfo[] properties = type.GetProperties();

                    foreach (PropertyInfo property in properties) {
                        if (property.PropertyType == typeof(bool)) {
                            Outs.Add(property.Name);
                        }
                    }
                } 
                else if (cb_IOClass.Text == "模组锁附") {

                    Type type = typeof(AixsScrewIoOut);
                    PropertyInfo[] properties = type.GetProperties();

                    foreach (PropertyInfo property in properties) {
                        if (property.PropertyType == typeof(bool)) {
                            Outs.Add(property.Name);
                        }
                    }
                } 
                else if (cb_IOClass.Text == "盖板安装") {

                    Type type = typeof(CoverPlateIoOut);
                    PropertyInfo[] properties = type.GetProperties();

                    foreach (PropertyInfo property in properties) {
                        if (property.PropertyType == typeof(bool)) {
                            Outs.Add(property.Name);
                        }
                    }
                } 
                else if (cb_IOClass.Text == "自动翻转") {

                    Type type = typeof(AutoReverseIoOut);
                    PropertyInfo[] properties = type.GetProperties();

                    foreach (PropertyInfo property in properties) {
                        if (property.PropertyType == typeof(bool)) {
                            Outs.Add(property.Name);
                        }
                    }
                } 
                else if (cb_IOClass.Text == "自动抽真空") {

                    Type type = typeof(PumpingIoOut);
                    PropertyInfo[] properties = type.GetProperties();

                    foreach (PropertyInfo property in properties) {
                        if (property.PropertyType == typeof(bool)) {
                            Outs.Add(property.Name);
                        }
                    }
                }
                else if (cb_IOClass.Text == "旧CCD")
                {

                    Type type = typeof(CcdIoOut);
                    PropertyInfo[] properties = type.GetProperties();

                    foreach (PropertyInfo property in properties)
                    {
                        if (property.PropertyType == typeof(bool))
                        {
                            Outs.Add(property.Name);
                        }
                    }
                }
            } 
            else {
                Outs.Clear();
            }

            modle.ShowOut = cB_ShowOut.Checked;
            updateNames();
        }
        private void cB_ShowIn_CheckedChanged(object sender, EventArgs e) {
            if (cB_ShowIn.Checked) {
                if (cb_IOClass.Text == "机器人工站") {

                    Type type = typeof(IOInput);
                    PropertyInfo[] properties = type.GetProperties();

                    foreach (PropertyInfo property in properties) {
                        if (property.PropertyType == typeof(bool)) {
                            Ins.Add(property.Name);
                        }
                    }
                }
                else if (cb_IOClass.Text == "自动测气密")
                {
                    Type type = typeof(AutoAirTestIoIn);
                    PropertyInfo[] properties = type.GetProperties();

                    foreach (PropertyInfo property in properties)
                    {
                        if (property.PropertyType == typeof(bool))
                        {
                            Ins.Add(property.Name);
                        }
                    }
                }
                else if (cb_IOClass.Text == "新人工站")
                {
                    Type type = typeof(HumanStationIoIn);
                    PropertyInfo[] properties = type.GetProperties();

                    foreach (PropertyInfo property in properties)
                    {
                        if (property.PropertyType == typeof(bool))
                        {
                            Ins.Add(property.Name);
                        }
                    }
                }
                else if (cb_IOClass.Text == "AOI工站") {
                    Type type = typeof(AOIInput);
                    PropertyInfo[] properties = type.GetProperties();

                    foreach (PropertyInfo property in properties) {
                        if (property.PropertyType == typeof(bool)) {
                            Ins.Add(property.Name);
                        }
                    }
                }
                else if (cb_IOClass.Text == "四线工站")
                {

                    Type type = typeof(MultiaxisScrewInput);
                    PropertyInfo[] properties = type.GetProperties();

                    foreach (PropertyInfo property in properties)
                    {
                        if (property.PropertyType == typeof(bool))
                        {
                            Ins.Add(property.Name);
                        }
                    }
                } 
                else if (cb_IOClass.Text == "自动贴标机") {

                    Type type = typeof(LabellerIn);
                    PropertyInfo[] properties = type.GetProperties();

                    foreach (PropertyInfo property in properties) {
                        if (property.PropertyType == typeof(bool)) {
                            Ins.Add(property.Name);
                        }
                    }
                } 
                else if (cb_IOClass.Text == "EMI&&MB") {

                    Type type = typeof(EMIMBIoIn);
                    PropertyInfo[] properties = type.GetProperties();

                    foreach (PropertyInfo property in properties) {
                        if (property.PropertyType == typeof(bool)) {
                            Ins.Add(property.Name);
                        }
                    }
                } 
                else if (cb_IOClass.Text == "模组锁附") {

                    Type type = typeof(AixsScrewIoIn);
                    PropertyInfo[] properties = type.GetProperties();

                    foreach (PropertyInfo property in properties) {
                        if (property.PropertyType == typeof(bool)) {
                            Ins.Add(property.Name);
                        }
                    }
                } 
                else if (cb_IOClass.Text == "盖板安装") {

                    Type type = typeof(CoverPlateIoIn);
                    PropertyInfo[] properties = type.GetProperties();

                    foreach (PropertyInfo property in properties) {
                        if (property.PropertyType == typeof(bool)) {
                            Ins.Add(property.Name);
                        }
                    }
                } 
                else if (cb_IOClass.Text == "自动翻转") {

                    Type type = typeof(AutoReverseIoIn);
                    PropertyInfo[] properties = type.GetProperties();

                    foreach (PropertyInfo property in properties) {
                        if (property.PropertyType == typeof(bool)) {
                            Ins.Add(property.Name);
                        }
                    }
                } 
                else if (cb_IOClass.Text == "自动抽真空") {

                    Type type = typeof(PumpingIoIn);
                    PropertyInfo[] properties = type.GetProperties();

                    foreach (PropertyInfo property in properties) {
                        if (property.PropertyType == typeof(bool)) {
                            Ins.Add(property.Name);
                        }
                    }
                }
                else if (cb_IOClass.Text == "旧CCD")
                {

                    Type type = typeof(CcdIoIn);
                    PropertyInfo[] properties = type.GetProperties();

                    foreach (PropertyInfo property in properties)
                    {
                        if (property.PropertyType == typeof(bool))
                        {
                            Ins.Add(property.Name);
                        }
                    }
                }
            } else {
                Ins.Clear();
            }

            modle.ShowIn = cB_ShowIn.Checked;
            updateNames();
        }
        private void cb_Name_SelectedIndexChanged(object sender, EventArgs e) {
            bool IsOutput = false;
            tb_Desc.Text = "UnKnown Io";

            if (cb_IOClass.Text == "机器人工站") {

                Type type = typeof(IOOutput);
                PropertyInfo property = type.GetProperty(cb_Name.Text);
                if (property != null && property.PropertyType == typeof(bool)) {
                    var descriptionAttribute = property.GetCustomAttribute<DescriptionAttribute>();
                    if (descriptionAttribute != null) {
                        tb_Desc.Text = descriptionAttribute.Description;
                        IsOutput = true;
                    }
                }

                if (!IsOutput) {
                    type = typeof(IOInput);
                    property = type.GetProperty(cb_Name.Text);
                    if (property != null && property.PropertyType == typeof(bool)) {
                        var descriptionAttribute = property.GetCustomAttribute<DescriptionAttribute>();
                        if (descriptionAttribute != null) {
                            tb_Desc.Text = descriptionAttribute.Description;
                        }
                    }
                }
            }
            else if (cb_IOClass.Text == "新人工站")
            {

                Type type = typeof(HumanStationIoOut);
                PropertyInfo property = type.GetProperty(cb_Name.Text);
                if (property != null && property.PropertyType == typeof(bool))
                {
                    var descriptionAttribute = property.GetCustomAttribute<DescriptionAttribute>();
                    if (descriptionAttribute != null)
                    {
                        tb_Desc.Text = descriptionAttribute.Description;
                        IsOutput = true;
                    }
                }

                if (!IsOutput)
                {
                    type = typeof(HumanStationIoIn);
                    property = type.GetProperty(cb_Name.Text);
                    if (property != null && property.PropertyType == typeof(bool))
                    {
                        var descriptionAttribute = property.GetCustomAttribute<DescriptionAttribute>();
                        if (descriptionAttribute != null)
                        {
                            tb_Desc.Text = descriptionAttribute.Description;
                        }
                    }
                }
            }
            else if (cb_IOClass.Text == "自动测气密")
            {

                Type type = typeof(AutoAirTestIoOut);
                PropertyInfo property = type.GetProperty(cb_Name.Text);
                if (property != null && property.PropertyType == typeof(bool))
                {
                    var descriptionAttribute = property.GetCustomAttribute<DescriptionAttribute>();
                    if (descriptionAttribute != null)
                    {
                        tb_Desc.Text = descriptionAttribute.Description;
                        IsOutput = true;
                    }
                }

                if (!IsOutput)
                {
                    type = typeof(AutoAirTestIoIn);
                    property = type.GetProperty(cb_Name.Text);
                    if (property != null && property.PropertyType == typeof(bool))
                    {
                        var descriptionAttribute = property.GetCustomAttribute<DescriptionAttribute>();
                        if (descriptionAttribute != null)
                        {
                            tb_Desc.Text = descriptionAttribute.Description;
                        }
                    }
                }
            }
            else if (cb_IOClass.Text == "AOI工站") {

                Type type = typeof(AOIOutput);
                PropertyInfo property = type.GetProperty(cb_Name.Text);
                if (property != null && property.PropertyType == typeof(bool)) {
                    var descriptionAttribute = property.GetCustomAttribute<DescriptionAttribute>();
                    if (descriptionAttribute != null) {
                        tb_Desc.Text = descriptionAttribute.Description;
                        IsOutput = true;
                    }
                }

                if (!IsOutput) {
                    type = typeof(AOIInput);
                    property = type.GetProperty(cb_Name.Text);
                    if (property != null && property.PropertyType == typeof(bool)) {
                        var descriptionAttribute = property.GetCustomAttribute<DescriptionAttribute>();
                        if (descriptionAttribute != null) {
                            tb_Desc.Text = descriptionAttribute.Description;
                        }
                    }
                }

                tb_Mod.Text = "3";
            } 
            else if (cb_IOClass.Text == "四线工站") {

                Type type = typeof(FourOutput);
                PropertyInfo property = type.GetProperty(cb_Name.Text);
                if (property != null && property.PropertyType == typeof(bool)) {
                    var descriptionAttribute = property.GetCustomAttribute<DescriptionAttribute>();
                    if (descriptionAttribute != null) {
                        tb_Desc.Text = descriptionAttribute.Description;
                        IsOutput = true;
                    }
                }

                if (!IsOutput) {
                    type = typeof(MultiaxisScrewInput);
                    property = type.GetProperty(cb_Name.Text);
                    if (property != null && property.PropertyType == typeof(bool)) {
                        var descriptionAttribute = property.GetCustomAttribute<DescriptionAttribute>();
                        if (descriptionAttribute != null) {
                            tb_Desc.Text = descriptionAttribute.Description;
                        }
                    }
                }
            } 
            else if (cb_IOClass.Text == "自动贴标机") {
                
                Type type = typeof(LabellerOut);
                PropertyInfo property = type.GetProperty(cb_Name.Text);
                if (property != null && property.PropertyType == typeof(bool)) {
                    var descriptionAttribute = property.GetCustomAttribute<DescriptionAttribute>();
                    if (descriptionAttribute != null) {
                        tb_Desc.Text = descriptionAttribute.Description;
                        IsOutput = true;
                    }
                }

                if (!IsOutput) {
                    type = typeof(LabellerIn);
                    property = type.GetProperty(cb_Name.Text);
                    if (property != null && property.PropertyType == typeof(bool)) {
                        var descriptionAttribute = property.GetCustomAttribute<DescriptionAttribute>();
                        if (descriptionAttribute != null) {
                            tb_Desc.Text = descriptionAttribute.Description;
                        }
                    }
                }

                tb_Mod.Text = "3";
            } 
            else if (cb_IOClass.Text == "EMI&&MB") {

                Type type = typeof(EMIMBIoOut);
                PropertyInfo property = type.GetProperty(cb_Name.Text);
                if (property != null && property.PropertyType == typeof(bool)) {
                    var descriptionAttribute = property.GetCustomAttribute<DescriptionAttribute>();
                    if (descriptionAttribute != null) {
                        tb_Desc.Text = descriptionAttribute.Description;
                        IsOutput = true;
                    }
                }

                if (!IsOutput) {
                    type = typeof(EMIMBIoIn);
                    property = type.GetProperty(cb_Name.Text);
                    if (property != null && property.PropertyType == typeof(bool)) {
                        var descriptionAttribute = property.GetCustomAttribute<DescriptionAttribute>();
                        if (descriptionAttribute != null) {
                            tb_Desc.Text = descriptionAttribute.Description;
                        }
                    }
                }
            } 
            else if (cb_IOClass.Text == "模组锁附") {

                Type type = typeof(AixsScrewIoOut);
                PropertyInfo property = type.GetProperty(cb_Name.Text);
                if (property != null && property.PropertyType == typeof(bool)) {
                    var descriptionAttribute = property.GetCustomAttribute<DescriptionAttribute>();
                    if (descriptionAttribute != null) {
                        tb_Desc.Text = descriptionAttribute.Description;
                        IsOutput = true;
                    }
                }

                if (!IsOutput) {

                    type = typeof(AixsScrewIoIn);
                    property = type.GetProperty(cb_Name.Text);
                    if (property != null && property.PropertyType == typeof(bool)) {
                        var descriptionAttribute = property.GetCustomAttribute<DescriptionAttribute>();
                        if (descriptionAttribute != null) {
                            tb_Desc.Text = descriptionAttribute.Description;
                        }
                    }
                }
            } 
            else if (cb_IOClass.Text == "盖板安装") {

                Type type = typeof(CoverPlateIoOut);
                PropertyInfo property = type.GetProperty(cb_Name.Text);
                if (property != null && property.PropertyType == typeof(bool)) {
                    var descriptionAttribute = property.GetCustomAttribute<DescriptionAttribute>();
                    if (descriptionAttribute != null) {
                        tb_Desc.Text = descriptionAttribute.Description;
                        IsOutput = true;
                    }
                }

                if (!IsOutput) {

                    type = typeof(CoverPlateIoIn);
                    property = type.GetProperty(cb_Name.Text);
                    if (property != null && property.PropertyType == typeof(bool)) {
                        var descriptionAttribute = property.GetCustomAttribute<DescriptionAttribute>();
                        if (descriptionAttribute != null) {
                            tb_Desc.Text = descriptionAttribute.Description;
                        }
                    }
                }
            } 
            else if (cb_IOClass.Text == "自动翻转") {

                Type type = typeof(AutoReverseIoOut);
                PropertyInfo property = type.GetProperty(cb_Name.Text);
                if (property != null && property.PropertyType == typeof(bool)) {
                    var descriptionAttribute = property.GetCustomAttribute<DescriptionAttribute>();
                    if (descriptionAttribute != null) {
                        tb_Desc.Text = descriptionAttribute.Description;
                        IsOutput = true;
                    }
                }

                if (!IsOutput) {

                    type = typeof(AutoReverseIoIn);
                    property = type.GetProperty(cb_Name.Text);
                    if (property != null && property.PropertyType == typeof(bool)) {
                        var descriptionAttribute = property.GetCustomAttribute<DescriptionAttribute>();
                        if (descriptionAttribute != null) {
                            tb_Desc.Text = descriptionAttribute.Description;
                        }
                    }
                }
            } 
            else if (cb_IOClass.Text == "自动抽真空") {
                Type type = typeof(PumpingIoOut);
                PropertyInfo property = type.GetProperty(cb_Name.Text);
                if (property != null && property.PropertyType == typeof(bool)) {
                    var descriptionAttribute = property.GetCustomAttribute<DescriptionAttribute>();
                    if (descriptionAttribute != null) {
                        tb_Desc.Text = descriptionAttribute.Description;
                        IsOutput = true;
                    }
                }

                if (!IsOutput) {

                    type = typeof(PumpingIoIn);
                    property = type.GetProperty(cb_Name.Text);
                    if (property != null && property.PropertyType == typeof(bool)) {
                        var descriptionAttribute = property.GetCustomAttribute<DescriptionAttribute>();
                        if (descriptionAttribute != null) {
                            tb_Desc.Text = descriptionAttribute.Description;
                        }
                    }
                }
            }
            else if (cb_IOClass.Text == "旧CCD")
            {
                Type type = typeof(CcdIoOut);
                PropertyInfo property = type.GetProperty(cb_Name.Text);
                if (property != null && property.PropertyType == typeof(bool))
                {
                    var descriptionAttribute = property.GetCustomAttribute<DescriptionAttribute>();
                    if (descriptionAttribute != null)
                    {
                        tb_Desc.Text = descriptionAttribute.Description;
                        IsOutput = true;
                    }
                }

                if (!IsOutput)
                {

                    type = typeof(CcdIoIn);
                    property = type.GetProperty(cb_Name.Text);
                    if (property != null && property.PropertyType == typeof(bool))
                    {
                        var descriptionAttribute = property.GetCustomAttribute<DescriptionAttribute>();
                        if (descriptionAttribute != null)
                        {
                            tb_Desc.Text = descriptionAttribute.Description;
                        }
                    }
                }
            }

            modle.IsOutPut = IsOutput;
            modle.IoName = cb_Name.Text;
            modle.Desc = tb_Desc.Text;
        }
        private void bt_Load_Click(object sender, EventArgs e) {
            modle.LoadIO = true;
            UpdateIoMsg();
        }
    }
}
