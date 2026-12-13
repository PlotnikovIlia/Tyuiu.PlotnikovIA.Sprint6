namespace Tyuiu.PlotnikovIA.Sprint6.Task6.V6
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            textBoxTask_PIA = new TextBox();
            groupBoxInfo_PIA = new GroupBox();
            groupBoxInput_PIA = new GroupBox();
            textBoxIn_PIA = new TextBox();
            groupBoxOutput_PIA = new GroupBox();
            textBoxOut_PIA = new TextBox();
            buttonCalculate_PIA = new Button();
            buttonAbout_PIA = new Button();
            buttonLoad_PIA = new Button();
            groupBoxInfo_PIA.SuspendLayout();
            groupBoxInput_PIA.SuspendLayout();
            groupBoxOutput_PIA.SuspendLayout();
            SuspendLayout();
            // 
            // textBoxTask_PIA
            // 
            textBoxTask_PIA.Location = new Point(23, 22);
            textBoxTask_PIA.Multiline = true;
            textBoxTask_PIA.Name = "textBoxTask_PIA";
            textBoxTask_PIA.ReadOnly = true;
            textBoxTask_PIA.Size = new Size(684, 80);
            textBoxTask_PIA.TabIndex = 2;
            textBoxTask_PIA.Text = "Дан файл InPutFileTask6V6.txt который может находится в любом месте на диске. \r\nЗагрузить файл в textBoxIn через openFileDialog. Вывести слова в которых встречается b в результирующую строку и вывести ее в textBoxOut.";
            // 
            // groupBoxInfo_PIA
            // 
            groupBoxInfo_PIA.Controls.Add(textBoxTask_PIA);
            groupBoxInfo_PIA.Location = new Point(12, 12);
            groupBoxInfo_PIA.Name = "groupBoxInfo_PIA";
            groupBoxInfo_PIA.Size = new Size(730, 115);
            groupBoxInfo_PIA.TabIndex = 3;
            groupBoxInfo_PIA.TabStop = false;
            groupBoxInfo_PIA.Text = "Условие";
            // 
            // groupBoxInput_PIA
            // 
            groupBoxInput_PIA.Controls.Add(textBoxIn_PIA);
            groupBoxInput_PIA.Location = new Point(12, 135);
            groupBoxInput_PIA.Name = "groupBoxInput_PIA";
            groupBoxInput_PIA.Size = new Size(360, 270);
            groupBoxInput_PIA.TabIndex = 4;
            groupBoxInput_PIA.TabStop = false;
            groupBoxInput_PIA.Text = "Ввод данных (Содержимое файла)";
            // 
            // textBoxIn_PIA
            // 
            textBoxIn_PIA.Location = new Point(6, 22);
            textBoxIn_PIA.Multiline = true;
            textBoxIn_PIA.Name = "textBoxIn_PIA";
            textBoxIn_PIA.ScrollBars = ScrollBars.Vertical;
            textBoxIn_PIA.Size = new Size(348, 242);
            textBoxIn_PIA.TabIndex = 0;
            // 
            // groupBoxOutput_PIA
            // 
            groupBoxOutput_PIA.Controls.Add(textBoxOut_PIA);
            groupBoxOutput_PIA.Location = new Point(382, 135);
            groupBoxOutput_PIA.Name = "groupBoxOutput_PIA";
            groupBoxOutput_PIA.Size = new Size(360, 270);
            groupBoxOutput_PIA.TabIndex = 5;
            groupBoxOutput_PIA.TabStop = false;
            groupBoxOutput_PIA.Text = "Вывод данных (Слова с 'b')";
            // 
            // textBoxOut_PIA
            // 
            textBoxOut_PIA.Location = new Point(6, 22);
            textBoxOut_PIA.Multiline = true;
            textBoxOut_PIA.Name = "textBoxOut_PIA";
            textBoxOut_PIA.ReadOnly = true;
            textBoxOut_PIA.ScrollBars = ScrollBars.Vertical;
            textBoxOut_PIA.Size = new Size(348, 242);
            textBoxOut_PIA.TabIndex = 0;
            // 
            // buttonCalculate_PIA
            // 
            buttonCalculate_PIA.Location = new Point(619, 415);
            buttonCalculate_PIA.Name = "buttonCalculate_PIA";
            buttonCalculate_PIA.Size = new Size(123, 40);
            buttonCalculate_PIA.TabIndex = 6;
            buttonCalculate_PIA.Text = "Выполнить";
            buttonCalculate_PIA.UseVisualStyleBackColor = true;
            buttonCalculate_PIA.Click += buttonCalculateClick;
            // 
            // buttonAbout_PIA
            // 
            buttonAbout_PIA.Location = new Point(564, 415);
            buttonAbout_PIA.Name = "buttonAbout_PIA";
            buttonAbout_PIA.Size = new Size(49, 40);
            buttonAbout_PIA.TabIndex = 7;
            buttonAbout_PIA.Text = "?";
            buttonAbout_PIA.UseVisualStyleBackColor = true;
            buttonAbout_PIA.Click += buttonAboutClick;
            // 
            // buttonLoad_PIA
            // 
            buttonLoad_PIA.Location = new Point(12, 415);
            buttonLoad_PIA.Name = "buttonLoad_PIA";
            buttonLoad_PIA.Size = new Size(123, 40);
            buttonLoad_PIA.TabIndex = 8;
            buttonLoad_PIA.Text = "Загрузить файл";
            buttonLoad_PIA.UseVisualStyleBackColor = true;
            buttonLoad_PIA.Click += buttonLoadClick;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(754, 467);
            Controls.Add(buttonLoad_PIA);
            Controls.Add(buttonAbout_PIA);
            Controls.Add(buttonCalculate_PIA);
            Controls.Add(groupBoxOutput_PIA);
            Controls.Add(groupBoxInput_PIA);
            Controls.Add(groupBoxInfo_PIA);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 6 | Вариант 6 | Плотников И.А.";
            groupBoxInfo_PIA.ResumeLayout(false);
            groupBoxInfo_PIA.PerformLayout();
            groupBoxInput_PIA.ResumeLayout(false);
            groupBoxInput_PIA.PerformLayout();
            groupBoxOutput_PIA.ResumeLayout(false);
            groupBoxOutput_PIA.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox textBoxTask_PIA;
        private GroupBox groupBoxInfo_PIA;
        private GroupBox groupBoxInput_PIA;
        private GroupBox groupBoxOutput_PIA;
        private Button buttonCalculate_PIA;
        private Button buttonAbout_PIA;
        private Button buttonLoad_PIA;
        private TextBox textBoxIn_PIA;
        private TextBox textBoxOut_PIA;
    }
}