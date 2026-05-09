using EvtApp.Tools;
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
    public partial class curve : UserControl
    {
        string Station = "";

        public curve(string station)
        {
            InitializeComponent();
            Station = station;
        }

        void RefreshData(List<double> x = null, List<double> y = null)
        {
            List<double> x1 = new List<double>() { 1.1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 };
            List<double> y1 = new List<double>();
            Random ra = new Random();
            y1 = new List<double>() {
                ra.Next(1, 10),
                ra.Next(1, 10),
                ra.Next(1, 10),
                ra.Next(1, 10),
                ra.Next(1, 10),
                ra.Next(1, 10),
                ra.Next(1, 10),
                ra.Next(1, 10),
                ra.Next(1, 10),
                ra.Next(1, 10),
                ra.Next(1, 10),
                ra.Next(1, 10)
            };

            if (x == null || y == null)
            {
                x = x1;
                y = y1;
            }

            chart.Invoke(new Action(()=> {
                chart.Series[0].Points.DataBindXY(x, y);
            }));
        }

        private void curve_Load(object sender, EventArgs e)
        {
            chart.Series.Clear();
            ChartHelper.AddSeries(chart, "扭矩曲线", SeriesChartType.SplineRange, Color.FromArgb(100, 46, 199, 201), Color.Red);
            ChartHelper.SetTitle(chart, "扭矩曲线", new Font("微软雅黑", 12), Docking.Bottom, Color.FromArgb(46, 199, 201));
            ChartHelper.SetStyle(chart, Color.White, Color.Black);
            ChartHelper.SetLegend(chart, Docking.Top, StringAlignment.Center, 
                Color.White, Color.Black);
            ChartHelper.SetXY(chart, "扭矩", "角度", StringAlignment.Far, 
                Color.Black, Color.Black, AxisArrowStyle.SharpTriangle, 1, 1);
            ChartHelper.SetMajorGrid(chart, Color.Black, 20, 1);

            RefreshData();

            switch (Station)
            {
                case "JPRE05-04":
                    break;
                default:
                    break;
            }
        }
    }
}
