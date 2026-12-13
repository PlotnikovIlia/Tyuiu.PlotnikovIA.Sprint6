namespace Tyuiu.PlotnikovIA.Sprint6.Task3.V17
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
            labelInfoInput_PIA = new Label();
            groupBoxOutput_PIA = new GroupBox();
            dataGridViewOutput_PIA = new DataGridView();
            buttonCalculate_PIA = new Button();
            buttonAbout_PIA = new Button();
            groupBoxInfo_PIA.SuspendLayout();
            groupBoxInput_PIA.SuspendLayout();
            groupBoxOutput_PIA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutput_PIA).BeginInit();
            SuspendLayout();
            // 
            // textBoxTask_PIA
            // 
            textBoxTask_PIA.Location = new Point(23, 22);
            textBoxTask_PIA.Multiline = true;
            textBoxTask_PIA.Name = "textBoxTask_PIA";
            textBoxTask_PIA.ReadOnly = true;
            textBoxTask_PIA.Size = new Size(514, 120);
            textBoxTask_PIA.TabIndex = 2;
            textBoxTask_PIA.Text = "Дан массив 5 на 5 элементов:\r\n 22  32 -16  24  27\r\n  3 -20  24 -20  25\r\n 21  17  -8 -19  17\r\n  8  22  28  27  19\r\n 11  20  12  27  29\r\n\r\nВыполнить сортировку по возрастанию в четвертом столбце.";
            // 
            // groupBoxInfo_PIA
            // 
            groupBoxInfo_PIA.Controls.Add(textBoxTask_PIA);
            groupBoxInfo_PIA.Location = new Point(12, 12);
            groupBoxInfo_PIA.Name = "groupBoxInfo_PIA";
            groupBoxInfo_PIA.Size = new Size(560, 160);
            groupBoxInfo_PIA.TabIndex = 3;
            groupBoxInfo_PIA.TabStop = false;
            groupBoxInfo_PIA.Text = "Условие";
            // 
            // groupBoxInput_PIA
            // 
            groupBoxInput_PIA.Controls.Add(labelInfoInput_PIA);
            groupBoxInput_PIA.Location = new Point(12, 185);
            groupBoxInput_PIA.Name = "groupBoxInput_PIA";
            groupBoxInput_PIA.Size = new Size(200, 100);
            groupBoxInput_PIA.TabIndex = 4;
            groupBoxInput_PIA.TabStop = false;
            groupBoxInput_PIA.Text = "Ввод данных";
            // 
            // labelInfoInput_PIA
            // 
            labelInfoInput_PIA.AutoSize = true;
            labelInfoInput_PIA.Location = new Point(20, 40);
            labelInfoInput_PIA.Name = "labelInfoInput_PIA";
            labelInfoInput_PIA.Size = new Size(158, 30);
            labelInfoInput_PIA.TabIndex = 0;
            labelInfoInput_PIA.Text = "Матрица задана статически.\r\nВвод не требуется.";
            // 
            // groupBoxOutput_PIA
            // 
            groupBoxOutput_PIA.Controls.Add(dataGridViewOutput_PIA);
            groupBoxOutput_PIA.Location = new Point(230, 185);
            groupBoxOutput_PIA.Name = "groupBoxOutput_PIA";
            groupBoxOutput_PIA.Size = new Size(342, 260);
            groupBoxOutput_PIA.TabIndex = 5;
            groupBoxOutput_PIA.TabStop = false;
            groupBoxOutput_PIA.Text = "Вывод данных";
            // 
            // dataGridViewOutput_PIA
            // 
            dataGridViewOutput_PIA.AllowUserToAddRows = false;
            dataGridViewOutput_PIA.AllowUserToDeleteRows = false;
            dataGridViewOutput_PIA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOutput_PIA.ColumnHeadersVisible = false;
            dataGridViewOutput_PIA.Location = new Point(6, 22);
            dataGridViewOutput_PIA.Name = "dataGridViewOutput_PIA";
            dataGridViewOutput_PIA.ReadOnly = true;
            dataGridViewOutput_PIA.RowHeadersVisible = false;
            dataGridViewOutput_PIA.Size = new Size(330, 232);
            dataGridViewOutput_PIA.TabIndex = 0;
            // 
            // buttonCalculate_PIA
            // 
            buttonCalculate_PIA.Location = new Point(473, 460);
            buttonCalculate_PIA.Name = "buttonCalculate_PIA";
            buttonCalculate_PIA.Size = new Size(99, 40);
            buttonCalculate_PIA.TabIndex = 6;
            buttonCalculate_PIA.Text = "Выполнить";
            buttonCalculate_PIA.UseVisualStyleBackColor = true;
            buttonCalculate_PIA.Click += buttonCalculateClick;
            // 
            // buttonAbout_PIA
            // 
            buttonAbout_PIA.Location = new Point(418, 460);
            buttonAbout_PIA.Name = "buttonAbout_PIA";
            buttonAbout_PIA.Size = new Size(49, 40);
            buttonAbout_PIA.TabIndex = 7;
            buttonAbout_PIA.Text = "?";
            buttonAbout_PIA.UseVisualStyleBackColor = true;
            buttonAbout_PIA.Click += buttonAboutClick;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 512);
            Controls.Add(buttonAbout_PIA);
            Controls.Add(buttonCalculate_PIA);
            Controls.Add(groupBoxOutput_PIA);
            Controls.Add(groupBoxInput_PIA);
            Controls.Add(groupBoxInfo_PIA);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 3 | Вариант 17 | Плотников И.А.";
            groupBoxInfo_PIA.ResumeLayout(false);
            groupBoxInfo_PIA.PerformLayout();
            groupBoxInput_PIA.ResumeLayout(false);
            groupBoxInput_PIA.PerformLayout();
            groupBoxOutput_PIA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutput_PIA).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TextBox textBoxTask_PIA;
        private GroupBox groupBoxInfo_PIA;
        private GroupBox groupBoxInput_PIA;
        private GroupBox groupBoxOutput_PIA;
        private Button buttonCalculate_PIA;
        private Button buttonAbout_PIA;
        private Label labelInfoInput_PIA;
        private DataGridView dataGridViewOutput_PIA;
    }
}