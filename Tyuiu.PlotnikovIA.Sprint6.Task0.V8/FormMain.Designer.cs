namespace Tyuiu.PlotnikovIA.Sprint6.Task0.V8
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
            textBoxInputX_PIA = new TextBox();
            textBoxTask_PIA = new TextBox();
            groupBoxInfo_PIA = new GroupBox();
            pictureBoxFormula_PIA = new PictureBox();
            groupBoxInput_PIA = new GroupBox();
            labelInputX_PIA = new Label();
            groupBoxOutput_PIA = new GroupBox();
            labelOutputResult_PIA = new Label();
            textBoxOutputResult_PIA = new TextBox();
            buttonCalculate_PIA = new Button();
            buttonAbout_PIA = new Button();
            groupBoxInfo_PIA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_PIA).BeginInit();
            groupBoxInput_PIA.SuspendLayout();
            groupBoxOutput_PIA.SuspendLayout();
            SuspendLayout();
            // 
            // textBoxInputX_PIA
            // 
            textBoxInputX_PIA.Location = new Point(225, 95);
            textBoxInputX_PIA.Name = "textBoxInputX_PIA";
            textBoxInputX_PIA.Size = new Size(100, 23);
            textBoxInputX_PIA.TabIndex = 0;
            textBoxInputX_PIA.KeyPress += textBoxVarX_KeyPress;
            // 
            // textBoxTask_PIA
            // 
            textBoxTask_PIA.Location = new Point(23, 22);
            textBoxTask_PIA.Multiline = true;
            textBoxTask_PIA.Name = "textBoxTask_PIA";
            textBoxTask_PIA.ReadOnly = true;
            textBoxTask_PIA.Size = new Size(514, 209);
            textBoxTask_PIA.TabIndex = 2;
            textBoxTask_PIA.Text = "Дано выражение y(x) = (2x^2 - 1) / sqrt(x^2 - 2). Вычислить его значение при x = 3, результат вывести в TextBox. Округлить до трёх знаков после запятой.";
            // 
            // groupBoxInfo_PIA
            // 
            groupBoxInfo_PIA.Controls.Add(pictureBoxFormula_PIA);
            groupBoxInfo_PIA.Controls.Add(textBoxTask_PIA);
            groupBoxInfo_PIA.Location = new Point(12, 12);
            groupBoxInfo_PIA.Name = "groupBoxInfo_PIA";
            groupBoxInfo_PIA.Size = new Size(776, 277);
            groupBoxInfo_PIA.TabIndex = 3;
            groupBoxInfo_PIA.TabStop = false;
            groupBoxInfo_PIA.Text = "Условие";
            // 
            // pictureBoxFormula_PIA
            // 
            pictureBoxFormula_PIA.Image = Properties.Resources.FormulaImageTask0;
            pictureBoxFormula_PIA.ImageLocation = "";
            pictureBoxFormula_PIA.Location = new Point(579, 22);
            pictureBoxFormula_PIA.Name = "pictureBoxFormula_PIA";
            pictureBoxFormula_PIA.Size = new Size(160, 40);
            pictureBoxFormula_PIA.TabIndex = 3;
            pictureBoxFormula_PIA.TabStop = false;
            // 
            // groupBoxInput_PIA
            // 
            groupBoxInput_PIA.Controls.Add(labelInputX_PIA);
            groupBoxInput_PIA.Controls.Add(textBoxInputX_PIA);
            groupBoxInput_PIA.Location = new Point(12, 295);
            groupBoxInput_PIA.Name = "groupBoxInput_PIA";
            groupBoxInput_PIA.Size = new Size(537, 143);
            groupBoxInput_PIA.TabIndex = 4;
            groupBoxInput_PIA.TabStop = false;
            groupBoxInput_PIA.Text = "Ввод данных";
            // 
            // labelInputX_PIA
            // 
            labelInputX_PIA.AutoSize = true;
            labelInputX_PIA.Location = new Point(225, 77);
            labelInputX_PIA.Name = "labelInputX_PIA";
            labelInputX_PIA.Size = new Size(89, 15);
            labelInputX_PIA.TabIndex = 1;
            labelInputX_PIA.Text = "Переменная X:";
            // 
            // groupBoxOutput_PIA
            // 
            groupBoxOutput_PIA.Controls.Add(labelOutputResult_PIA);
            groupBoxOutput_PIA.Controls.Add(textBoxOutputResult_PIA);
            groupBoxOutput_PIA.Location = new Point(555, 295);
            groupBoxOutput_PIA.Name = "groupBoxOutput_PIA";
            groupBoxOutput_PIA.Size = new Size(233, 143);
            groupBoxOutput_PIA.TabIndex = 5;
            groupBoxOutput_PIA.TabStop = false;
            groupBoxOutput_PIA.Text = "Вывод данных";
            // 
            // labelOutputResult_PIA
            // 
            labelOutputResult_PIA.AutoSize = true;
            labelOutputResult_PIA.Location = new Point(6, 77);
            labelOutputResult_PIA.Name = "labelOutputResult_PIA";
            labelOutputResult_PIA.Size = new Size(63, 15);
            labelOutputResult_PIA.TabIndex = 1;
            labelOutputResult_PIA.Text = "Результат:";
            labelOutputResult_PIA.TextAlign = ContentAlignment.TopCenter;
            // 
            // textBoxOutputResult_PIA
            // 
            textBoxOutputResult_PIA.Location = new Point(6, 95);
            textBoxOutputResult_PIA.Name = "textBoxOutputResult_PIA";
            textBoxOutputResult_PIA.ReadOnly = true;
            textBoxOutputResult_PIA.Size = new Size(100, 23);
            textBoxOutputResult_PIA.TabIndex = 0;
            // 
            // buttonCalculate_PIA
            // 
            buttonCalculate_PIA.Location = new Point(695, 444);
            buttonCalculate_PIA.Name = "buttonCalculate_PIA";
            buttonCalculate_PIA.Size = new Size(93, 47);
            buttonCalculate_PIA.TabIndex = 6;
            buttonCalculate_PIA.Text = "Выполнить";
            buttonCalculate_PIA.UseVisualStyleBackColor = true;
            buttonCalculate_PIA.Click += buttonCalculateClick;
            // 
            // buttonAbout_PIA
            // 
            buttonAbout_PIA.Location = new Point(640, 444);
            buttonAbout_PIA.Name = "buttonAbout_PIA";
            buttonAbout_PIA.Size = new Size(49, 47);
            buttonAbout_PIA.TabIndex = 7;
            buttonAbout_PIA.Text = "?";
            buttonAbout_PIA.UseVisualStyleBackColor = true;
            buttonAbout_PIA.Click += buttonAboutClick;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 503);
            Controls.Add(buttonAbout_PIA);
            Controls.Add(buttonCalculate_PIA);
            Controls.Add(groupBoxOutput_PIA);
            Controls.Add(groupBoxInput_PIA);
            Controls.Add(groupBoxInfo_PIA);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 0 | Вариант 8 | Плотников И.А.";
            groupBoxInfo_PIA.ResumeLayout(false);
            groupBoxInfo_PIA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_PIA).EndInit();
            groupBoxInput_PIA.ResumeLayout(false);
            groupBoxInput_PIA.PerformLayout();
            groupBoxOutput_PIA.ResumeLayout(false);
            groupBoxOutput_PIA.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox textBoxInputX_PIA;
        private TextBox textBoxTask_PIA;
        private GroupBox groupBoxInfo_PIA;
        private PictureBox pictureBoxFormula_PIA;
        private GroupBox groupBoxInput_PIA;
        private GroupBox groupBoxOutput_PIA;
        private Button buttonCalculate_PIA;
        private TextBox textBoxOutputResult_PIA;
        private Label labelOutputResult_PIA;
        private Label labelInputX_PIA;
        private Button buttonAbout_PIA;
    }
}