namespace Tyuiu.KidanovaMA.Sprint6.Task4.V26
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox groupBoxTask_KMA;
        private System.Windows.Forms.Label labelTask_KMA;
        private System.Windows.Forms.GroupBox groupBoxResult_KMA;
        private System.Windows.Forms.TextBox textBoxResult_KMA;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartResult_KMA;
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
            this.groupBoxResult_KMA = new System.Windows.Forms.GroupBox();
            this.textBoxResult_KMA = new System.Windows.Forms.TextBox();
            this.chartResult_KMA = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.buttonDone_KMA = new System.Windows.Forms.Button();
            this.buttonSave_KMA = new System.Windows.Forms.Button();

            this.groupBoxTask_KMA.SuspendLayout();
            this.groupBoxResult_KMA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartResult_KMA)).BeginInit();
            this.SuspendLayout();

            this.groupBoxTask_KMA.Controls.Add(this.labelTask_KMA);
            this.groupBoxTask_KMA.Location = new System.Drawing.Point(12, 12);
            this.groupBoxTask_KMA.Name = "groupBoxTask_KMA";
            this.groupBoxTask_KMA.Size = new System.Drawing.Size(450, 380);
            this.groupBoxTask_KMA.TabIndex = 0;
            this.groupBoxTask_KMA.TabStop = false;
            this.groupBoxTask_KMA.Text = "Условие";

            this.labelTask_KMA.AutoSize = true;
            this.labelTask_KMA.Location = new System.Drawing.Point(12, 25);
            this.labelTask_KMA.MaximumSize = new System.Drawing.Size(425, 0);
            this.labelTask_KMA.Name = "labelTask_KMA";
            this.labelTask_KMA.Size = new System.Drawing.Size(420, 300);
            this.labelTask_KMA.TabIndex = 0;
            this.labelTask_KMA.Text = "Написать программу, которая выводит таблицу значений функции:\r\nF(x) = 5 - 3x + (1+sin(x))/(2x-0,5)\r\n\r\n(произвести табулирование) f(x) на заданном диапазоне [-5; 5]\r\nс шагом 1. Произвести проверку деления на ноль.\r\nПри делении на ноль вернуть значение 0.\r\nОкруглить до двух знаков после запятой.\r\nРезультат вывести в TextBox, построить график функции\r\nи сохранить в файл OutPutFileTask4V26.txt по нажатию кнопки.";

            this.groupBoxResult_KMA.Controls.Add(this.textBoxResult_KMA);
            this.groupBoxResult_KMA.Controls.Add(this.chartResult_KMA);
            this.groupBoxResult_KMA.Location = new System.Drawing.Point(475, 12);
            this.groupBoxResult_KMA.Name = "groupBoxResult_KMA";
            this.groupBoxResult_KMA.Size = new System.Drawing.Size(450, 420);
            this.groupBoxResult_KMA.TabIndex = 1;
            this.groupBoxResult_KMA.TabStop = false;
            this.groupBoxResult_KMA.Text = "Вывод данных";

            this.textBoxResult_KMA.Font = new System.Drawing.Font("Consolas", 9.75F);
            this.textBoxResult_KMA.Location = new System.Drawing.Point(10, 25);
            this.textBoxResult_KMA.Multiline = true;
            this.textBoxResult_KMA.Name = "textBoxResult_KMA";
            this.textBoxResult_KMA.ReadOnly = true;
            this.textBoxResult_KMA.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxResult_KMA.Size = new System.Drawing.Size(200, 380);
            this.textBoxResult_KMA.TabIndex = 0;

            this.chartResult_KMA.Location = new System.Drawing.Point(220, 25);
            this.chartResult_KMA.Name = "chartResult_KMA";
            this.chartResult_KMA.Size = new System.Drawing.Size(220, 380);
            this.chartResult_KMA.TabIndex = 1;
            this.chartResult_KMA.Text = "chartResult_KMA";

            this.buttonDone_KMA.Location = new System.Drawing.Point(610, 440);
            this.buttonDone_KMA.Name = "buttonDone_KMA";
            this.buttonDone_KMA.Size = new System.Drawing.Size(165, 35);
            this.buttonDone_KMA.TabIndex = 2;
            this.buttonDone_KMA.Text = "Выполнить";
            this.buttonDone_KMA.UseVisualStyleBackColor = true;
            this.buttonDone_KMA.Click += new System.EventHandler(this.buttonDone_KMA_Click);

            this.buttonSave_KMA.Location = new System.Drawing.Point(475, 440);
            this.buttonSave_KMA.Name = "buttonSave_KMA";
            this.buttonSave_KMA.Size = new System.Drawing.Size(120, 35);
            this.buttonSave_KMA.TabIndex = 3;
            this.buttonSave_KMA.Text = "Сохранить";
            this.buttonSave_KMA.UseVisualStyleBackColor = true;
            this.buttonSave_KMA.Click += new System.EventHandler(this.buttonSave_KMA_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(940, 490);
            this.Controls.Add(this.buttonSave_KMA);
            this.Controls.Add(this.buttonDone_KMA);
            this.Controls.Add(this.groupBoxResult_KMA);
            this.Controls.Add(this.groupBoxTask_KMA);
            this.Name = "FormMain";
            this.Text = "Спринт 6. Таск 4. Вариант 26. Киданова М.А.";

            this.groupBoxTask_KMA.ResumeLayout(false);
            this.groupBoxTask_KMA.PerformLayout();
            this.groupBoxResult_KMA.ResumeLayout(false);
            this.groupBoxResult_KMA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartResult_KMA)).EndInit();
            this.ResumeLayout(false);
        }
    }
}