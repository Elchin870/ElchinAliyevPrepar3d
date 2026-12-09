using System.Collections.Generic;
using System.Windows.Forms;
using ScottPlot.WinForms;

namespace ElchinAliyevPrepar3d.Controls
{
    public static class TelemetryPlot
    {
        public static FormsPlot Create(string title)
        {
            var chart = new FormsPlot { Dock = DockStyle.Fill };
            var card = ScottPlot.Color.FromHex("#172539");
            chart.Plot.FigureBackground.Color = card;
            chart.Plot.DataBackground.Color = card;
            chart.Plot.Axes.Color(ScottPlot.Color.FromHex("#8799B1"));
            chart.Plot.Grid.MajorLineColor = ScottPlot.Color.FromHex("#2A3D5A");
            chart.Plot.Title(title);
            return chart;
        }

        public static void Show(FormsPlot chart, IEnumerable<double> values)
        {
            var data = new List<double>(values).ToArray();
            chart.Plot.Clear();
            if (data.Length > 0)
            {
                var line = chart.Plot.Add.Signal(data);
                line.Color = ScottPlot.Color.FromHex("#00C2FF");
                chart.Plot.Axes.AutoScale();
                double min = double.MaxValue, max = double.MinValue;
                foreach (double v in data)
                {
                    if (v < min) min = v;
                    if (v > max) max = v;
                }

                if (max - min < 100)
                {
                    double mid = System.Math.Round((min + max) / 2);
                    chart.Plot.Axes.SetLimitsY(mid - 50, mid + 50);
                }
            }
            chart.Refresh();
        }
    }
}