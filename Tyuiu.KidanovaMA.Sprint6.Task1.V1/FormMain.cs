using System;
using System.Windows.Forms;
using Tyuiu.KidanovaMA.Sprint6.Task1.V1.Lib;

namespace Tyuiu.KidanovaMA.Sprint6.Task1.V1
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

            textBoxResult.Text = "x\tF(x)" + Environment.NewLine;
            textBoxResult.Text += "------------------" + Environment.NewLine;

            for (int i = 0; i < valueArray.Length; i++)
            {
                textBoxResult.Text += $"{startValue + i}\t{valueArray[i]:F2}" + Environment.NewLine;
            }
        }

        private void buttonInfo_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Спринт 6, Таск 1, Вариант 1\n" +
                "Функция: F(x) = cos(2x) + sin(x)/(x+2,5) + 2x\n" +
                "Диапазон: [-5; 5], шаг 1\n" +
                "Разработчик: Киданова М.А.\n" +
                "Группа: ТИУи-23-1",
                "Справка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}