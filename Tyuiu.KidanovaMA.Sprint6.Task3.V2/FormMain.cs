using System;
using System.Windows.Forms;
using Tyuiu.KidanovaMA.Sprint6.Task3.V2.Lib;

namespace Tyuiu.KidanovaMA.Sprint6.Task3.V2
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();

        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            int[,] matrix = new int[,]
            {
                { -12, -4, -20, 5, -5 },
                { 2, 15, 1, -20, 7 },
                { 15, -15, 2, 11, 5 },
                { -19, -9, 16, 0, 1 },
                { 17, 16, 5, 12, -8 }
            };

            int[,] result = ds.Calculate(matrix);

            dataGridViewResult_KMA.Rows.Clear();
            dataGridViewResult_KMA.Columns.Clear();

            int cols = result.GetLength(1);
            int rows = result.GetLength(0);

            for (int j = 0; j < cols; j++)
            {
                dataGridViewResult_KMA.Columns.Add($"Column{j}", $"Столбец {j + 1}");
            }

            for (int i = 0; i < rows; i++)
            {
                object[] rowValues = new object[cols];
                for (int j = 0; j < cols; j++)
                {
                    rowValues[j] = result[i, j];
                }
                dataGridViewResult_KMA.Rows.Add(rowValues);
            }
        }

        private void buttonInfo_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Спринт 6, Таск 3, Вариант 2\n" +
                "Дан массив 5 на 5 элементов.\n" +
                "Заменить четные значения в первой строке на 0.\n" +
                "Разработчик: Киданова М.А.",
                "Справка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}