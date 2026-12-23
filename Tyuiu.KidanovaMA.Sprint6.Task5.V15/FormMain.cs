using System;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.KidanovaMA.Sprint6.Task5.V15.Lib;

namespace Tyuiu.KidanovaMA.Sprint6.Task5.V15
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
            string path = Path.Combine(Environment.CurrentDirectory, "InPutDataFileTask5V15.txt");
            double[] values = ds.LoadFromDataFile(path);

            dataGridViewResult_KMA.Rows.Clear();
            dataGridViewResult_KMA.Columns.Clear();
            dataGridViewResult_KMA.Columns.Add("ColumnValue_KMA", "Значение");

            chartResult_KMA.Series.Clear();
            chartResult_KMA.ChartAreas.Clear();

            ChartArea area = new ChartArea("MainArea");
            chartResult_KMA.ChartAreas.Add(area);

            Series series = new Series("Values");
            series.ChartType = SeriesChartType.Pie;
            series.ChartArea = "MainArea";
            chartResult_KMA.Series.Add(series);

            for (int i = 0; i < values.Length; i++)
            {
                dataGridViewResult_KMA.Rows.Add(values[i].ToString("F3"));
                series.Points.AddXY($"#{i + 1}", values[i]);
            }
        }

        private void buttonInfo_KMA_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Спринт 6, Таск 5, Вариант 15\n" +
                "Чтение данных из файла InPutDataFileTask5V15.txt\n" +
                "Вывод чисел от 2 до 7 в DataGridView и построение диаграммы.\n" +
                "Разработчик: Киданова М.А.",
                "Справка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}