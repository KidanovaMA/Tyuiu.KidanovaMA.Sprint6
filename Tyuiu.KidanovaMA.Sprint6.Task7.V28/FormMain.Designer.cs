namespace Tyuiu.KidanovaMA.Sprint6.Task7.V28
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox groupBoxTask_KMA;
        private System.Windows.Forms.Label labelTask_KMA;
        private System.Windows.Forms.GroupBox groupBoxIn_KMA;
        private System.Windows.Forms.DataGridView dataGridViewIn_KMA;
        private System.Windows.Forms.GroupBox groupBoxOut_KMA;
        private System.Windows.Forms.DataGridView dataGridViewOut_KMA;
        private System.Windows.Forms.Button buttonOpenFile_KMA;
        private System.Windows.Forms.Button buttonDone_KMA;
        private System.Windows.Forms.Button buttonSave_KMA;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.groupBoxTask_KMA = new System.Windows.Forms.GroupBox();
            this.labelTask_KMA = new System.Windows.Forms.Label();
            this.groupBoxIn_KMA = new System.Windows.Forms.GroupBox();
            this.dataGridViewIn_KMA = new System.Windows.Forms.DataGridView();
            this.groupBoxOut_KMA = new System.Windows.Forms.GroupBox();
            this.dataGridViewOut_KMA = new System.Windows.Forms.DataGridView();
            this.buttonOpenFile_KMA = new System.Windows.Forms.Button();
            this.buttonDone_KMA = new System.Windows.Forms.Button();
            this.buttonSave_KMA = new System.Windows.Forms.Button();

            this.groupBoxTask_KMA.SuspendLayout();
            this.groupBoxIn_KMA.SuspendLayout();
            this.groupBoxOut_KMA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIn_KMA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOut_KMA)).BeginInit();
            this.SuspendLayout();

            this.groupBoxTask_KMA.Controls.Add(this.labelTask_KMA);
            this.groupBoxTask_KMA.Location = new System.Drawing.Point(12, 12);
            this.groupBoxTask_KMA.Name = "groupBoxTask_KMA";
            this.groupBoxTask_KMA.Size = new System.Drawing.Size(760, 100);
            this.groupBoxTask_KMA.TabIndex = 0;
            this.groupBoxTask_KMA.TabStop = false;
            this.groupBoxTask_KMA.Text = "Условие";

            this.labelTask_KMA.AutoSize = true;
            this.labelTask_KMA.Location = new System.Drawing.Point(12, 25);
            this.labelTask_KMA.MaximumSize = new System.Drawing.Size(735, 0);
            this.labelTask_KMA.Name = "labelTask_KMA";
            this.labelTask_KMA.Size = new System.Drawing.Size(730, 65);
            this.labelTask_KMA.TabIndex = 0;
            this.labelTask_KMA.Text = "Дан файл InPutFileTask7V28.csv, в котором хранится матрица целочисленных значений. Загрузить файл через openFileDialog в объект dataGridViewIn. Изменить в седьмой строке числа не равные 13 на 0. Результат вывести в объект dataGridViewOut. Сохранить результат в файл OutPutFileTask7.csv через saveFileDialog.";

            this.groupBoxIn_KMA.Controls.Add(this.dataGridViewIn_KMA);
            this.groupBoxIn_KMA.Location = new System.Drawing.Point(12, 120);
            this.groupBoxIn_KMA.Name = "groupBoxIn_KMA";
            this.groupBoxIn_KMA.Size = new System.Drawing.Size(370, 300);
            this.groupBoxIn_KMA.TabIndex = 1;
            this.groupBoxIn_KMA.TabStop = false;
            this.groupBoxIn_KMA.Text = "Входные данные";

            this.dataGridViewIn_KMA.AllowUserToAddRows = false;
            this.dataGridViewIn_KMA.AllowUserToDeleteRows = false;
            this.dataGridViewIn_KMA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewIn_KMA.Location = new System.Drawing.Point(10, 25);
            this.dataGridViewIn_KMA.Name = "dataGridViewIn_KMA";
            this.dataGridViewIn_KMA.ReadOnly = true;
            this.dataGridViewIn_KMA.RowHeadersVisible = false;
            this.dataGridViewIn_KMA.Size = new System.Drawing.Size(350, 265);
            this.dataGridViewIn_KMA.TabIndex = 0;

            this.groupBoxOut_KMA.Controls.Add(this.dataGridViewOut_KMA);
            this.groupBoxOut_KMA.Location = new System.Drawing.Point(400, 120);
            this.groupBoxOut_KMA.Name = "groupBoxOut_KMA";
            this.groupBoxOut_KMA.Size = new System.Drawing.Size(370, 300);
            this.groupBoxOut_KMA.TabIndex = 2;
            this.groupBoxOut_KMA.TabStop = false;
            this.groupBoxOut_KMA.Text = "Выходные данные";

            this.dataGridViewOut_KMA.AllowUserToAddRows = false;
            this.dataGridViewOut_KMA.AllowUserToDeleteRows = false;
            this.dataGridViewOut_KMA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewOut_KMA.Location = new System.Drawing.Point(10, 25);
            this.dataGridViewOut_KMA.Name = "dataGridViewOut_KMA";
            this.dataGridViewOut_KMA.ReadOnly = true;
            this.dataGridViewOut_KMA.RowHeadersVisible = false;
            this.dataGridViewOut_KMA.Size = new System.Drawing.Size(350, 265);
            this.dataGridViewOut_KMA.TabIndex = 0;

            this.buttonOpenFile_KMA.Location = new System.Drawing.Point(12, 430);
            this.buttonOpenFile_KMA.Name = "buttonOpenFile_KMA";
            this.buttonOpenFile_KMA.Size = new System.Drawing.Size(180, 35);
            this.buttonOpenFile_KMA.TabIndex = 3;
            this.buttonOpenFile_KMA.Text = "Открыть файл";
            this.buttonOpenFile_KMA.UseVisualStyleBackColor = true;
            this.buttonOpenFile_KMA.Click += new System.EventHandler(this.buttonOpenFile_KMA_Click);

            this.buttonDone_KMA.Location = new System.Drawing.Point(300, 430);
            this.buttonDone_KMA.Name = "buttonDone_KMA";
            this.buttonDone_KMA.Size = new System.Drawing.Size(180, 35);
            this.buttonDone_KMA.TabIndex = 4;
            this.buttonDone_KMA.Text = "Выполнить";
            this.buttonDone_KMA.UseVisualStyleBackColor = true;
            this.buttonDone_KMA.Click += new System.EventHandler(this.buttonDone_KMA_Click);

            this.buttonSave_KMA.Location = new System.Drawing.Point(592, 430);
            this.buttonSave_KMA.Name = "buttonSave_KMA";
            this.buttonSave_KMA.Size = new System.Drawing.Size(180, 35);
            this.buttonSave_KMA.TabIndex = 5;
            this.buttonSave_KMA.Text = "Сохранить";
            this.buttonSave_KMA.UseVisualStyleBackColor = true;
            this.buttonSave_KMA.Click += new System.EventHandler(this.buttonSave_KMA_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 481);
            this.Controls.Add(this.buttonSave_KMA);
            this.Controls.Add(this.buttonDone_KMA);
            this.Controls.Add(this.buttonOpenFile_KMA);
            this.Controls.Add(this.groupBoxOut_KMA);
            this.Controls.Add(this.groupBoxIn_KMA);
            this.Controls.Add(this.groupBoxTask_KMA);
            this.Name = "FormMain";
            this.Text = "Спринт 6. Таск 7. Вариант 28. Киданова М.А.";

            this.groupBoxTask_KMA.ResumeLayout(false);
            this.groupBoxTask_KMA.PerformLayout();
            this.groupBoxIn_KMA.ResumeLayout(false);
            this.groupBoxOut_KMA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIn_KMA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOut_KMA)).EndInit();
            this.ResumeLayout(false);
        }
    }
}