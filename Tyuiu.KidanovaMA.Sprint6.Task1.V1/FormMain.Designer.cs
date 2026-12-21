namespace Tyuiu.KidanovaMA.Sprint6.Task1.V1
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox groupBoxTask;
        private System.Windows.Forms.Label labelTask;
        private System.Windows.Forms.GroupBox groupBoxResult;
        private System.Windows.Forms.TextBox textBoxResult;
        private System.Windows.Forms.Button buttonDone;
        private System.Windows.Forms.Button buttonInfo;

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
            this.groupBoxTask = new System.Windows.Forms.GroupBox();
            this.labelTask = new System.Windows.Forms.Label();
            this.groupBoxResult = new System.Windows.Forms.GroupBox();
            this.textBoxResult = new System.Windows.Forms.TextBox();
            this.buttonDone = new System.Windows.Forms.Button();
            this.buttonInfo = new System.Windows.Forms.Button();
            this.groupBoxTask.SuspendLayout();
            this.groupBoxResult.SuspendLayout();
            this.SuspendLayout();

            // groupBoxTask
            this.groupBoxTask.Controls.Add(this.labelTask);
            this.groupBoxTask.Location = new System.Drawing.Point(12, 12);
            this.groupBoxTask.Name = "groupBoxTask";
            this.groupBoxTask.Size = new System.Drawing.Size(450, 380);
            this.groupBoxTask.TabIndex = 0;
            this.groupBoxTask.TabStop = false;
            this.groupBoxTask.Text = "Условие";

            // labelTask
            this.labelTask.AutoSize = true;
            this.labelTask.Location = new System.Drawing.Point(12, 25);
            this.labelTask.MaximumSize = new System.Drawing.Size(425, 0);
            this.labelTask.Name = "labelTask";
            this.labelTask.Size = new System.Drawing.Size(420, 300);
            this.labelTask.TabIndex = 0;
            this.labelTask.Text = "Написать программу, которая выводит таблицу значений функции:\r\n" +
                                  "F(x) = cos(2x) + sin(x)/(x+2,5) + 2x\r\n\r\n" +
                                  "(произвести табулирование) f(x) на заданном диапазоне [-5; 5]\r\n" +
                                  "с шагом 1. Произвести проверку деления на ноль.\r\n" +
                                  "При делении на ноль вернуть значение 0.\r\n" +
                                  "Результат вывести в TextBox.\r\n" +
                                  "Значения округлить до двух знаков после запятой.";

            // groupBoxResult
            this.groupBoxResult.Controls.Add(this.textBoxResult);
            this.groupBoxResult.Location = new System.Drawing.Point(475, 12);
            this.groupBoxResult.Name = "groupBoxResult";
            this.groupBoxResult.Size = new System.Drawing.Size(300, 420);
            this.groupBoxResult.TabIndex = 1;
            this.groupBoxResult.TabStop = false;
            this.groupBoxResult.Text = "Вывод данных";

            // textBoxResult
            this.textBoxResult.Font = new System.Drawing.Font("Consolas", 9.75F);
            this.textBoxResult.Location = new System.Drawing.Point(10, 25);
            this.textBoxResult.Multiline = true;
            this.textBoxResult.Name = "textBoxResult";
            this.textBoxResult.ReadOnly = true;
            this.textBoxResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxResult.Size = new System.Drawing.Size(280, 380);
            this.textBoxResult.TabIndex = 0;

            // buttonDone
            this.buttonDone.Location = new System.Drawing.Point(610, 440);
            this.buttonDone.Name = "buttonDone";
            this.buttonDone.Size = new System.Drawing.Size(165, 35);
            this.buttonDone.TabIndex = 2;
            this.buttonDone.Text = "Выполнить";
            this.buttonDone.UseVisualStyleBackColor = true;
            this.buttonDone.Click += new System.EventHandler(this.buttonDone_Click);

            // buttonInfo
            this.buttonInfo.Location = new System.Drawing.Point(475, 440);
            this.buttonInfo.Name = "buttonInfo";
            this.buttonInfo.Size = new System.Drawing.Size(120, 35);
            this.buttonInfo.TabIndex = 3;
            this.buttonInfo.Text = "Справка";
            this.buttonInfo.UseVisualStyleBackColor = true;
            this.buttonInfo.Click += new System.EventHandler(this.buttonInfo_Click);

            // FormMain
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(790, 490);
            this.Controls.Add(this.buttonInfo);
            this.Controls.Add(this.buttonDone);
            this.Controls.Add(this.groupBoxResult);
            this.Controls.Add(this.groupBoxTask);
            this.Name = "FormMain";
            this.Text = "Спринт 6. Таск 1. Вариант 1. Киданова М.А.";
            this.groupBoxTask.ResumeLayout(false);
            this.groupBoxTask.PerformLayout();
            this.groupBoxResult.ResumeLayout(false);
            this.groupBoxResult.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}