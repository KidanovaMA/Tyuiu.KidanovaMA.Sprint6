using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.KidanovaMA.Sprint6.Task6.V23.Lib;

namespace Tyuiu.KidanovaMA.Sprint6.Task6.V23
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();
        string path = "";

        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonOpenFile_KMA_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                path = openFileDialog.FileName;
                textBoxIn_KMA.Text = File.ReadAllText(path);
            }
        }

        private void buttonDone_KMA_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(path))
            {
                MessageBox.Show("Сначала выберите файл!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            textBoxOut_KMA.Text = ds.CollectTextFromFile(path);
        }
    }
}