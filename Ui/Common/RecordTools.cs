using EvtApp.Controller;
using EvtApp.modle.Common;
using EvtApp.Tools;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EvtApp.Ui.Common
{
    public partial class RecordTools : Form
    {

        List<KeyToolsModle> tools = new List<KeyToolsModle>();
        UtilsTools Tools = new UtilsTools();

        public RecordTools()
        {
            InitializeComponent();
        }

        private void UpdateTools() {

            try
            {
                var database = Tools.GetDatabaseDriver();

                var res = database.GetKeyTools(new ParamValue("ToolsCode","All"));
                if (res.Success) {

                    var lists = JsonConvert.DeserializeObject<List<string>>(res.Message);
                    tools.Clear();
                    for (int i = 0; i< lists.Count; i++){

                        tools.Add(JsonConvert.DeserializeObject<KeyToolsModle>(lists[i]));
                    }
                }

                for (int i =0; i< tools.Count; i++) {

                    cb_ToolsCode.Items.Add(tools[i].KeyToolsCode);
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show($"{ex}");
            }
        }

        private void bt_Delete_Click(object sender, EventArgs e)
        {

            try
            {
                if (!string.IsNullOrEmpty(cb_ToolsCode.Text.Trim())) {

                    var database = Tools.GetDatabaseDriver();
                    var res = database.DelKeyTools(new ParamValue("ToolsCode", cb_ToolsCode.Text.Trim()));
                    if (res.Success)
                    {

                        MessageBox.Show($"删除{cb_ToolsCode.Text}:成功！");
                    }
                }
            }
            catch (Exception ex) {

                MessageBox.Show($"{ex}");
            }

            UpdateTools();
        }
        private void bt_Save_Click(object sender, EventArgs e)
        {
            try
            {
                var newtools = new KeyToolsModle();
                var database = Tools.GetDatabaseDriver();

                if (!string.IsNullOrEmpty(tb_ToolsDesc.Text.Trim())
                    && !string.IsNullOrEmpty(cb_ToolsCode.Text.Trim())) {

                    newtools.KeyToolsCode = cb_ToolsCode.Text.Trim();
                    newtools.KeyToolsDesc = tb_ToolsDesc.Text.Trim();
                    newtools.KeyToolsUseTimes = 0;
                    newtools.LastUseTime = DateTime.Now;
                    newtools.OneProductUseTimes = int.Parse(tb_OneProductUseTimes.Text.Trim());

                    var res = database.RecordKeyTools(
                        new ParamValue("ToolsCode", newtools.KeyToolsCode),
                        new ParamValue("ToolsInfo",JsonConvert.SerializeObject(newtools)));
                    if (res.Success) {

                        MessageBox.Show("保存成功！");
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show($"{ex}");
            }

            UpdateTools();
        }
        private void RecordTools_Load(object sender, EventArgs e)
        {
            UpdateTools();
        }

        private void cb_ToolsCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (var it in tools) {

                if (it.KeyToolsCode == cb_ToolsCode.Text) {

                    tb_ToolsDesc.Text = it.KeyToolsDesc;
                    tb_OneProductUseTimes.Text = it.OneProductUseTimes.ToString();
                }
            }
        }
    }
}
