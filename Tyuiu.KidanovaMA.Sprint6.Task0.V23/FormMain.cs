using System;
using System.Windows.Forms;
using Tyuiu.KidanovaMA.Sprint6.Task0.V23.Lib;

namespace Tyuiu.KidanovaMA.Sprint6.Task0.V23
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void labelTask_KMA_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                int x = Convert.ToInt32(textBoxVarA_KMA.Text);
                textBoxResult_KMA.Text = Convert.ToString(ds.Calculate(x));
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                int x = Convert.ToInt32(textBoxVarA_KMA.Text);
                textBoxResult_KMA.Text = Convert.ToString(ds.Calculate(x));
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxVarA_KMA_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxVarA_KMA_TextChanged(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 47 || e.KeyChar >= 58) && e.KeyChar != '-' && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }

        private void buttonHelp_KMA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Задачу выполнила студентка группы АСОиУб-26-1 Киданова Мария Александровна", "Сообщение");
        }
    }
}
