using EvtApp.Tools;
using EvtApp.UiModle.CommonModle;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace EvtApp.Ui.Common
{
    public partial class ECA : UserControl
    {
        EcaCurveModle modle;
        string _title = "随机曲线";
        string _xname = "x";
        string _yname = "y";
        string ECAName = "";

        int val(double value,int lenth)
        {
            if (value == 0) {
                return 20;
            }

            return (int)(value / lenth);
        }

        bool ReloadCurve(object obj = null)
        {
            bool ret = false;
            try
            {
                if (obj != null)
                {
                    ChatInfo chat = (ChatInfo)obj;
                    _title = chat.Title;
                    _xname = chat.XName;
                    _yname = chat.YName;
                }

                chart.Invoke(new Action(()=>{
                    chart.Series.Clear();
                }));

                ChartHelper.AddSeries(chart, _title, SeriesChartType.SplineRange, Color.FromArgb(100, 46, 199, 201), Color.Red);
                ChartHelper.SetTitle(chart, _title, new Font("微软雅黑", 12), Docking.Bottom, Color.FromArgb(46, 199, 201));
                ChartHelper.SetStyle(chart, Color.White, Color.Black);
                ChartHelper.SetLegend(chart, Docking.Top, StringAlignment.Center,
                    Color.White, Color.Black);
                ChartHelper.SetXY(chart, _xname, _yname, StringAlignment.Far,
                    Color.Black, Color.Black, AxisArrowStyle.SharpTriangle, 1, 1);
                ChartHelper.SetMajorGrid(chart, Color.Black, 20, 1);
                RefreshData();

                ret = true;
            }
            catch (Exception ex)
            {
                ExHandle handle = new ExHandle(
                    ExCode.UIEx,
                    WarnCode.Interface_Run_Err,
                    ex.ToString()
                    );
            }

            return ret;
        }
        bool RefreshData(object obj = null)
        {
            bool ret = false;
            try
            {
                List<double> x = new List<double>();
                List<double> y = new List<double>();

                if (obj == null)
                {
                    List<double> x1 = new List<double>() { 1.1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 };
                    List<double> y1 = new List<double>();
                    Random ra = new Random();
                    y1 = new List<double>() {
                    ra.Next(1, 1000),
                    ra.Next(1, 1000),
                    ra.Next(1, 1000),
                    ra.Next(1, 1000),
                    ra.Next(1, 1000),
                    ra.Next(1, 1000),
                    ra.Next(1, 1000),
                    ra.Next(1, 1000),
                    ra.Next(1, 1000),
                    ra.Next(1, 1000),
                    ra.Next(1, 1000),
                    ra.Next(1, 1000)
                    };

                    x = x1;
                    y = y1;
                }
                else
                {
                    List<Points> points = (List<Points>)obj;

                    for (int i = 0; i < points.Count; i++)
                    {
                        x.Add(points[i].x);
                        y.Add(points[i].y);
                    }
                }


                if (x.Count > 0 && y.Count > 0 && x.Count == y.Count)
                {
                    ChartHelper.SetXY(chart, _xname, _yname, StringAlignment.Far,
                    Color.Black, Color.Black, AxisArrowStyle.SharpTriangle, val(x.Max(), 560), val(y.Max(), 500));
                    ChartHelper.SetMajorGrid(chart, Color.Black, val(x.Max(),560), val(y.Max(), 500));
                    
                    chart.Invoke(new Action(() => {
                        chart.Series[0].Points.DataBindXY(x, y);
                    }));
                }
                ret = true;
            }
            catch (Exception ex)
            {
                ExHandle handle = new ExHandle(
                    ExCode.UIEx,
                    WarnCode.Interface_Run_Err,
                    ex.ToString()
                    );
            }

            return ret;
        }
        private void curve_Load(object sender, EventArgs e)
        {
            ReloadCurve();
            modle = new EcaCurveModle(ECAName + "UpdateCurve", RefreshData);
            modle = new EcaCurveModle(ECAName + "ReloadCurve", ReloadCurve);
            modle.EcaCurveName = ECAName;
        }

        public ECA(string name)
        {
            InitializeComponent();
            this.ECAName = name;
        }
    }
}
