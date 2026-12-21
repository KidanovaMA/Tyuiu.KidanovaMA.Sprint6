namespace Tyuiu.KidanovaMA.Sprint6.Task2.V16
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox groupBoxTask_KMA;
        private System.Windows.Forms.Label labelTask_KMA;
        private System.Windows.Forms.GroupBox groupBoxResult_KMA;
        private System.Windows.Forms.DataGridView dataGridViewResult_KMA;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnX_KMA;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnY_KMA;
        private System.Windows.Forms.Button buttonDone_KMA;
        private System.Windows.Forms.Button buttonInfo_KMA;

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
            this.groupBoxResult_KMA = new System.Windows.Forms.GroupBox();
            this.dataGridViewResult_KMA = new System.Windows.Forms.DataGridView();
            this.ColumnX_KMA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnY_KMA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.buttonDone_KMA = new System.Windows.Forms.Button();
            this.buttonInfo_KMA = new System.Windows.Forms.Button();

            this.groupBoxTask_KMA.SuspendLayout();
            this.groupBoxResult_KMA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResult_KMA)).BeginInit();
            this.SuspendLayout();

            // groupBoxTask_KMA
            this.groupBoxTask_KMA.Controls.Add(this.labelTask_KMA);
            this.groupBoxTask_KMA.Location = new System.Drawing.Point(12, 12);
            this.groupBoxTask_KMA.Name = "groupBoxTask_KMA";
            this.groupBoxTask_KMA.Size = new System.Drawing.Size(450, 380);
            this.groupBoxTask_KMA.TabIndex = 0;
            this.groupBoxTask_KMA.TabStop = false;
            this.groupBoxTask_KMA.Text = "Условие";

            // labelTask_KMA
            this.labelTask_KMA.AutoSize = true;
            this.labelTask_KMA.Location = new System.Drawing.Point(12, 25);
            this.labelTask_KMA.MaximumSize = new System.Drawing.Size(425, 0);
            this.labelTask_KMA.Name = "labelTask_KMA";
            this.labelTask_KMA.Size = new System.Drawing.Size(420, 300);
            this.labelTask_KMA.TabIndex = 0;
            this.labelTask_KMA.Text = "Написать программу, которая выводит таблицу значений функции:\r\nF(x) = cos(x)/(x-0,4) + sin(x) * 8x + 2\r\n\r\n(произвести табулирование) f(x) на заданном диапазоне [-5; 5]\r\nс шагом 1. Произвести проверку деления на ноль.\r\nПри делении на ноль вернуть значение 0.\r\nЗначения занести в DataGridView.\r\nЗначения округлить до двух знаков после запятой.";

            // groupBoxResult_KMA
            this.groupBoxResult_KMA.Controls.Add(this.dataGridViewResult_KMA);
            this.groupBoxResult_KMA.Location = new System.Drawing.Point(475, 12);
            this.groupBoxResult_KMA.Name = "groupBoxResult_KMA";
            this.groupBoxResult_KMA.Size = new System.Drawing.Size(300, 420);
            this.groupBoxResult_KMA.TabIndex = 1;
            this.groupBoxResult_KMA.TabStop = false;
            this.groupBoxResult_KMA.Text = "Вывод данных";

            // dataGridViewResult_KMA
            this.dataGridViewResult_KMA.AllowUserToAddRows = false;
            this.dataGridViewResult_KMA.AllowUserToDeleteRows = false;
            this.dataGridViewResult_KMA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewResult_KMA.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.ColumnX_KMA,
                this.ColumnY_KMA});
            this.dataGridViewResult_KMA.Location = new System.Drawing.Point(10, 25);
            this.dataGridViewResult_KMA.Name = "dataGridViewResult_KMA";
            this.dataGridViewResult_KMA.ReadOnly = true;
            this.dataGridViewResult_KMA.RowHeadersVisible = false;
            this.dataGridViewResult_KMA.Size = new System.Drawing.Size(280, 380);
            this.dataGridViewResult_KMA.TabIndex = 0;

            // ColumnX_KMA
            this.ColumnX_KMA.HeaderText = "X";
            this.ColumnX_KMA.Name = "ColumnX_KMA";
            this.ColumnX_KMA.ReadOnly = true;
            this.ColumnX_KMA.Width = 130;

            // ColumnY_KMA
            this.ColumnY_KMA.HeaderText = "F(x)";
            this.ColumnY_KMA.Name = "ColumnY_KMA";
            this.ColumnY_KMA.ReadOnly = true;
            this.ColumnY_KMA.Width = 130;

            // buttonDone_KMA
            this.buttonDone_KMA.Location = new System.Drawing.Point(610, 440);
            this.buttonDone_KMA.Name = "buttonDone_KMA";
            this.buttonDone_KMA.Size = new System.Drawing.Size(165, 35);
            this.buttonDone_KMA.TabIndex = 2;
            this.buttonDone_KMA.Text = "Выполнить";
            this.buttonDone_KMA.UseVisualStyleBackColor = true;
            this.buttonDone_KMA.Click += new System.EventHandler(this.buttonDone_Click);

            // buttonInfo_KMA
            this.buttonInfo_KMA.Location = new System.Drawing.Point(475, 440);
            this.buttonInfo_KMA.Name = "buttonInfo_KMA";
            this.buttonInfo_KMA.Size = new System.Drawing.Size(120, 35);
            this.buttonInfo_KMA.TabIndex = 3;
            this.buttonInfo_KMA.Text = "Справка";
            this.buttonInfo_KMA.UseVisualStyleBackColor = true;
            this.buttonInfo_KMA.Click += new System.EventHandler(this.buttonInfo_Click);

            // FormMain
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(790, 490);
            this.Controls.Add(this.buttonInfo_KMA);
            this.Controls.Add(this.buttonDone_KMA);
            this.Controls.Add(this.groupBoxResult_KMA);
            this.Controls.Add(this.groupBoxTask_KMA);
            this.Name = "FormMain";
            this.Text = "Спринт 6. Таск 2. Вариант 16. Киданова М.А.";

            this.groupBoxTask_KMA.ResumeLayout(false);
            this.groupBoxTask_KMA.PerformLayout();
            this.groupBoxResult_KMA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResult_KMA)).EndInit();
            this.ResumeLayout(false);
        }
    }
}