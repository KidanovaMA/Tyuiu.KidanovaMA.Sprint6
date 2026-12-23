using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.KidanovaMA.Sprint6.Task7.V28.Lib;

namespace Tyuiu.KidanovaMA.Sprint6.Task7.V28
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
            openFileDialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                path = openFileDialog.FileName;
                string[] lines = File.ReadAllLines(path);
                int cols = lines[0].Split(';').Length;

                dataGridViewIn_KMA.Columns.Clear();
                dataGridViewIn_KMA.Rows.Clear();

                for (int j = 0; j < cols; j++)
                {
                    dataGridViewIn_KMA.Columns.Add($"Column{j}", $"Столбец {j + 1}");
                }

                foreach (string line in lines)
                {
                    dataGridViewIn_KMA.Rows.Add(line.Split(';'));
                }
            }
        }

        private void buttonDone_KMA_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(path))
            {
                MessageBox.Show("Сначала выберите файл!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int[,] result = ds.GetMatrix(path);
            int rows = result.GetLength(0);
            int cols = result.GetLength(1);

            dataGridViewOut_KMA.Columns.Clear();
            dataGridViewOut_KMA.Rows.Clear();

            for (int j = 0; j < cols; j++)
            {
                dataGridViewOut_KMA.Columns.Add($"Column{j}", $"Столбец {j + 1}");
            }

            for (int i = 0; i < rows; i++)
            {
                object[] rowValues = new object[cols];
                for (int j = 0; j < cols; j++)
                {
                    rowValues[j] = result[i, j];
                }
                dataGridViewOut_KMA.Rows.Add(rowValues);
            }
        }

        private void buttonSave_KMA_Click(object sender, EventArgs e)
        {
            if (dataGridViewOut_KMA.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для сохранения!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "CSV files (*.csv)|*.csv";
            saveFileDialog.FileName = "OutPutFileTask7.csv";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter writer = new StreamWriter(saveFileDialog.FileName))
                {
                    for (int i = 0; i < dataGridViewOut_KMA.Rows.Count; i++)
                    {
                        for (int j = 0; j < dataGridViewOut_KMA.Columns.Count; j++)
                        {
                            writer.Write(dataGridViewOut_KMA.Rows[i].Cells[j].Value);
                            if (j < dataGridViewOut_KMA.Columns.Count - 1)
                            {
                                writer.Write(";");
                            }
                        }
                        writer.WriteLine();
                    }
                }

                MessageBox.Show($"Файл сохранён: {saveFileDialog.FileName}", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}