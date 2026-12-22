using System;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.KidanovaMA.Sprint6.Task4.V26.Lib;

namespace Tyuiu.KidanovaMA.Sprint6.Task4.V26
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();

        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_KMA_Click(object sender, EventArgs e)
        {
            int startValue = -5;
            int stopValue = 5;

            double[] valueArray = ds.GetMassFunction(startValue, stopValue);

            textBoxResult_KMA.Text = "x\tF(x)" + Environment.NewLine;
            textBoxResult_KMA.Text += "------------------" + Environment.NewLine;

            chartResult_KMA.Series.Clear();
            chartResult_KMA.ChartAreas.Clear();

            ChartArea area = new ChartArea("MainArea");
            area.AxisX.Minimum = -5;
            area.AxisX.Maximum = 5;
            chartResult_KMA.ChartAreas.Add(area);

            Series series = new Series("F(x)");
            series.ChartType = SeriesChartType.Line;
            series.ChartArea = "MainArea";
            series.BorderWidth = 2;
            chartResult_KMA.Series.Add(series);

            for (int i = 0; i < valueArray.Length; i++)
            {
                int x = startValue + i;
                textBoxResult_KMA.Text += $"{x}\t{valueArray[i]:F2}" + Environment.NewLine;
                series.Points.AddXY(x, valueArray[i]);
            }
        }

        private void buttonSave_KMA_Click(object sender, EventArgs e)
        {
            string path = Path.Combine(Environment.CurrentDirectory, "OutPutFileTask4V26.txt");
            File.WriteAllText(path, textBoxResult_KMA.Text);
            MessageBox.Show($"Файл сохранён: {path}", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}