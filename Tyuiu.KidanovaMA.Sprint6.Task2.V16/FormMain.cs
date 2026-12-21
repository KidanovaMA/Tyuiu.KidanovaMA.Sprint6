using System;
using System.Windows.Forms;
using Tyuiu.KidanovaMA.Sprint6.Task2.V16.Lib;

namespace Tyuiu.KidanovaMA.Sprint6.Task2.V16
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
            int startValue = -5;
            int stopValue = 5;

            double[] valueArray = ds.GetMassFunction(startValue, stopValue);

            dataGridViewResult_KMA.Rows.Clear();

            for (int i = 0; i < valueArray.Length; i++)
            {
                dataGridViewResult_KMA.Rows.Add(startValue + i, valueArray[i]);
            }
        }

        private void buttonInfo_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Спринт 6, Таск 2, Вариант 16\n" +
                "Функция: F(x) = cos(x)/(x-0,4) + sin(x)*8x + 2\n" +
                "Диапазон: [-5; 5], шаг 1\n" +
                "Разработчик: Киданова М.А.",
                "Справка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}