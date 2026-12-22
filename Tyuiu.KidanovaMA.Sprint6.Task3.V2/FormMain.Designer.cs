namespace Tyuiu.KidanovaMA.Sprint6.Task3.V2
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox groupBoxTask_KMA;
        private System.Windows.Forms.Label labelTask_KMA;
        private System.Windows.Forms.GroupBox groupBoxResult_KMA;
        private System.Windows.Forms.DataGridView dataGridViewResult_KMA;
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
            this.buttonDone_KMA = new System.Windows.Forms.Button();
            this.buttonInfo_KMA = new System.Windows.Forms.Button();

            this.groupBoxTask_KMA.SuspendLayout();
            this.groupBoxResult_KMA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResult_KMA)).BeginInit();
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
            this.labelTask_KMA.Text = "Дан массив 5 на 5 элементов. Заменить четные значения в первой строке на 0.\r\n\r\nРезультат вывести в DataGridView.";

            this.groupBoxResult_KMA.Controls.Add(this.dataGridViewResult_KMA);
            this.groupBoxResult_KMA.Location = new System.Drawing.Point(475, 12);
            this.groupBoxResult_KMA.Name = "groupBoxResult_KMA";
            this.groupBoxResult_KMA.Size = new System.Drawing.Size(450, 420);
            this.groupBoxResult_KMA.TabIndex = 1;
            this.groupBoxResult_KMA.TabStop = false;
            this.groupBoxResult_KMA.Text = "Вывод данных";

            this.dataGridViewResult_KMA.AllowUserToAddRows = false;
            this.dataGridViewResult_KMA.AllowUserToDeleteRows = false;
            this.dataGridViewResult_KMA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewResult_KMA.Location = new System.Drawing.Point(10, 25);
            this.dataGridViewResult_KMA.Name = "dataGridViewResult_KMA";
            this.dataGridViewResult_KMA.ReadOnly = true;
            this.dataGridViewResult_KMA.RowHeadersVisible = false;
            this.dataGridViewResult_KMA.Size = new System.Drawing.Size(430, 380);
            this.dataGridViewResult_KMA.TabIndex = 0;

            this.buttonDone_KMA.Location = new System.Drawing.Point(700, 440);
            this.buttonDone_KMA.Name = "buttonDone_KMA";
            this.buttonDone_KMA.Size = new System.Drawing.Size(165, 35);
            this.buttonDone_KMA.TabIndex = 2;
            this.buttonDone_KMA.Text = "Выполнить";
            this.buttonDone_KMA.UseVisualStyleBackColor = true;
            this.buttonDone_KMA.Click += new System.EventHandler(this.buttonDone_Click);

            this.buttonInfo_KMA.Location = new System.Drawing.Point(565, 440);
            this.buttonInfo_KMA.Name = "buttonInfo_KMA";
            this.buttonInfo_KMA.Size = new System.Drawing.Size(120, 35);
            this.buttonInfo_KMA.TabIndex = 3;
            this.buttonInfo_KMA.Text = "Справка";
            this.buttonInfo_KMA.UseVisualStyleBackColor = true;
            this.buttonInfo_KMA.Click += new System.EventHandler(this.buttonInfo_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(940, 490);
            this.Controls.Add(this.buttonInfo_KMA);
            this.Controls.Add(this.buttonDone_KMA);
            this.Controls.Add(this.groupBoxResult_KMA);
            this.Controls.Add(this.groupBoxTask_KMA);
            this.Name = "FormMain";
            this.Text = "Спринт 6. Таск 3. Вариант 2. Киданова М.А.";

            this.groupBoxTask_KMA.ResumeLayout(false);
            this.groupBoxTask_KMA.PerformLayout();
            this.groupBoxResult_KMA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResult_KMA)).EndInit();
            this.ResumeLayout(false);
        }
    }
}