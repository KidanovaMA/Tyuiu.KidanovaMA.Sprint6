namespace Tyuiu.KidanovaMA.Sprint6.Task6.V23
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox groupBoxTask_KMA;
        private System.Windows.Forms.Label labelTask_KMA;
        private System.Windows.Forms.GroupBox groupBoxIn_KMA;
        private System.Windows.Forms.TextBox textBoxIn_KMA;
        private System.Windows.Forms.GroupBox groupBoxOut_KMA;
        private System.Windows.Forms.TextBox textBoxOut_KMA;
        private System.Windows.Forms.Button buttonOpenFile_KMA;
        private System.Windows.Forms.Button buttonDone_KMA;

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
            this.textBoxIn_KMA = new System.Windows.Forms.TextBox();
            this.groupBoxOut_KMA = new System.Windows.Forms.GroupBox();
            this.textBoxOut_KMA = new System.Windows.Forms.TextBox();
            this.buttonOpenFile_KMA = new System.Windows.Forms.Button();
            this.buttonDone_KMA = new System.Windows.Forms.Button();

            this.groupBoxTask_KMA.SuspendLayout();
            this.groupBoxIn_KMA.SuspendLayout();
            this.groupBoxOut_KMA.SuspendLayout();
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
            this.labelTask_KMA.Text = "Дан файл InPutFileTask6V23.txt, который может находиться в любом месте на диске.\r\nЗагрузить файл в textBoxIn через openFileDialog.\r\nВывести слова, в которых встречается s, в результирующую строку и вывести её в textBoxOut.";

            this.groupBoxIn_KMA.Controls.Add(this.textBoxIn_KMA);
            this.groupBoxIn_KMA.Location = new System.Drawing.Point(12, 120);
            this.groupBoxIn_KMA.Name = "groupBoxIn_KMA";
            this.groupBoxIn_KMA.Size = new System.Drawing.Size(370, 300);
            this.groupBoxIn_KMA.TabIndex = 1;
            this.groupBoxIn_KMA.TabStop = false;
            this.groupBoxIn_KMA.Text = "Входные данные";

            this.textBoxIn_KMA.Font = new System.Drawing.Font("Consolas", 9.75F);
            this.textBoxIn_KMA.Location = new System.Drawing.Point(10, 25);
            this.textBoxIn_KMA.Multiline = true;
            this.textBoxIn_KMA.Name = "textBoxIn_KMA";
            this.textBoxIn_KMA.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxIn_KMA.Size = new System.Drawing.Size(350, 265);
            this.textBoxIn_KMA.TabIndex = 0;

            this.groupBoxOut_KMA.Controls.Add(this.textBoxOut_KMA);
            this.groupBoxOut_KMA.Location = new System.Drawing.Point(400, 120);
            this.groupBoxOut_KMA.Name = "groupBoxOut_KMA";
            this.groupBoxOut_KMA.Size = new System.Drawing.Size(370, 300);
            this.groupBoxOut_KMA.TabIndex = 2;
            this.groupBoxOut_KMA.TabStop = false;
            this.groupBoxOut_KMA.Text = "Выходные данные";

            this.textBoxOut_KMA.Font = new System.Drawing.Font("Consolas", 9.75F);
            this.textBoxOut_KMA.Location = new System.Drawing.Point(10, 25);
            this.textBoxOut_KMA.Multiline = true;
            this.textBoxOut_KMA.Name = "textBoxOut_KMA";
            this.textBoxOut_KMA.ReadOnly = true;
            this.textBoxOut_KMA.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxOut_KMA.Size = new System.Drawing.Size(350, 265);
            this.textBoxOut_KMA.TabIndex = 0;

            this.buttonOpenFile_KMA.Location = new System.Drawing.Point(12, 430);
            this.buttonOpenFile_KMA.Name = "buttonOpenFile_KMA";
            this.buttonOpenFile_KMA.Size = new System.Drawing.Size(180, 35);
            this.buttonOpenFile_KMA.TabIndex = 3;
            this.buttonOpenFile_KMA.Text = "Открыть файл";
            this.buttonOpenFile_KMA.UseVisualStyleBackColor = true;
            this.buttonOpenFile_KMA.Click += new System.EventHandler(this.buttonOpenFile_KMA_Click);

            this.buttonDone_KMA.Location = new System.Drawing.Point(592, 430);
            this.buttonDone_KMA.Name = "buttonDone_KMA";
            this.buttonDone_KMA.Size = new System.Drawing.Size(180, 35);
            this.buttonDone_KMA.TabIndex = 4;
            this.buttonDone_KMA.Text = "Выполнить";
            this.buttonDone_KMA.UseVisualStyleBackColor = true;
            this.buttonDone_KMA.Click += new System.EventHandler(this.buttonDone_KMA_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 481);
            this.Controls.Add(this.buttonDone_KMA);
            this.Controls.Add(this.buttonOpenFile_KMA);
            this.Controls.Add(this.groupBoxOut_KMA);
            this.Controls.Add(this.groupBoxIn_KMA);
            this.Controls.Add(this.groupBoxTask_KMA);
            this.Name = "FormMain";
            this.Text = "Спринт 6. Таск 6. Вариант 23. Киданова М.А.";

            this.groupBoxTask_KMA.ResumeLayout(false);
            this.groupBoxTask_KMA.PerformLayout();
            this.groupBoxIn_KMA.ResumeLayout(false);
            this.groupBoxIn_KMA.PerformLayout();
            this.groupBoxOut_KMA.ResumeLayout(false);
            this.groupBoxOut_KMA.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}