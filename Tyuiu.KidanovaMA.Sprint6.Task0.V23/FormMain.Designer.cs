namespace Tyuiu.KidanovaMA.Sprint6.Task0.V23
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            labelTask_KMA = new Label();
            pictureBox1 = new PictureBox();
            labelVarX_KMA = new Label();
            textBoxVarA_KMA = new TextBox();
            textBoxResult_KMA = new TextBox();
            buttonDone = new Button();
            buttonHelp_KMA = new Button();
            labelResult_KMA = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // labelTask_KMA
            // 
            labelTask_KMA.AutoSize = true;
            labelTask_KMA.Location = new Point(12, 9);
            labelTask_KMA.Name = "labelTask_KMA";
            labelTask_KMA.Size = new Size(458, 90);
            labelTask_KMA.TabIndex = 1;
            labelTask_KMA.Text = "Условие\r\n\r\n\r\nДано выражение вычислить его значение при x = 3, результат вывести в TextBox. \r\nОкруглить до трёх знаков после запятой.\r\nГрафический интерфейс оформить по шаблону из лекции.";
            labelTask_KMA.Click += labelTask_KMA_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(644, 35);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(122, 60);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // labelVarX_KMA
            // 
            labelVarX_KMA.AutoSize = true;
            labelVarX_KMA.Location = new Point(32, 335);
            labelVarX_KMA.Name = "labelVarX_KMA";
            labelVarX_KMA.Size = new Size(63, 15);
            labelVarX_KMA.TabIndex = 3;
            labelVarX_KMA.Text = "Введите X:";
            // 
            // textBoxVarA_KMA
            // 
            textBoxVarA_KMA.Location = new Point(32, 365);
            textBoxVarA_KMA.Name = "textBoxVarA_KMA";
            textBoxVarA_KMA.Size = new Size(104, 23);
            textBoxVarA_KMA.TabIndex = 4;
            textBoxVarA_KMA.KeyPress += textBoxVarA_KMA_TextChanged;
            // 
            // textBoxResult_KMA
            // 
            textBoxResult_KMA.Location = new Point(635, 365);
            textBoxResult_KMA.Name = "textBoxResult_KMA";
            textBoxResult_KMA.ReadOnly = true;
            textBoxResult_KMA.Size = new Size(131, 23);
            textBoxResult_KMA.TabIndex = 5;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(635, 394);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(131, 45);
            buttonDone.TabIndex = 6;
            buttonDone.Text = "Вычислить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // buttonHelp_KMA
            // 
            buttonHelp_KMA.Location = new Point(579, 394);
            buttonHelp_KMA.Name = "buttonHelp_KMA";
            buttonHelp_KMA.Size = new Size(50, 46);
            buttonHelp_KMA.TabIndex = 7;
            buttonHelp_KMA.Text = "?";
            buttonHelp_KMA.UseVisualStyleBackColor = true;
            buttonHelp_KMA.Click += buttonHelp_KMA_Click;
            // 
            // labelResult_KMA
            // 
            labelResult_KMA.AutoSize = true;
            labelResult_KMA.Location = new Point(666, 335);
            labelResult_KMA.Name = "labelResult_KMA";
            labelResult_KMA.Size = new Size(63, 15);
            labelResult_KMA.TabIndex = 8;
            labelResult_KMA.Text = "Результат:";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelResult_KMA);
            Controls.Add(buttonHelp_KMA);
            Controls.Add(buttonDone);
            Controls.Add(textBoxResult_KMA);
            Controls.Add(textBoxVarA_KMA);
            Controls.Add(labelVarX_KMA);
            Controls.Add(pictureBox1);
            Controls.Add(labelTask_KMA);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6. Задание 0. Вариант 23";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label labelTask_KMA;
        private PictureBox pictureBox1;
        private Label labelVarX_KMA;
        private TextBox textBoxVarA_KMA;
        private TextBox textBoxResult_KMA;
        private Button buttonDone;
        private Button buttonHelp_KMA;
        private Label labelResult_KMA;
    }
}
