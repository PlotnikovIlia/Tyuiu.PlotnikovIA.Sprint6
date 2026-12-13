namespace Tyuiu.PlotnikovIA.Sprint6.Task4.V2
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            textBoxStart_PIA = new TextBox();
            textBoxStop_PIA = new TextBox();
            textBoxTask_PIA = new TextBox();
            groupBoxInfo_PIA = new GroupBox();
            groupBoxInput_PIA = new GroupBox();
            labelInputStop_PIA = new Label();
            labelInputStart_PIA = new Label();
            groupBoxOutput_PIA = new GroupBox();
            textBoxOutput_PIA = new TextBox();
            buttonCalculate_PIA = new Button();
            buttonAbout_PIA = new Button();
            buttonSave_PIA = new Button();
            chartOutput_PIA = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxInfo_PIA.SuspendLayout();
            groupBoxInput_PIA.SuspendLayout();
            groupBoxOutput_PIA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartOutput_PIA).BeginInit();
            SuspendLayout();
            // 
            // textBoxStart_PIA
            // 
            textBoxStart_PIA.Location = new Point(20, 50);
            textBoxStart_PIA.Name = "textBoxStart_PIA";
            textBoxStart_PIA.Size = new Size(100, 23);
            textBoxStart_PIA.TabIndex = 0;
            textBoxStart_PIA.Text = "-5";
            textBoxStart_PIA.KeyPress += textBoxVarX_KeyPress;
            // 
            // textBoxStop_PIA
            // 
            textBoxStop_PIA.Location = new Point(150, 50);
            textBoxStop_PIA.Name = "textBoxStop_PIA";
            textBoxStop_PIA.Size = new Size(100, 23);
            textBoxStop_PIA.TabIndex = 1;
            textBoxStop_PIA.Text = "5";
            textBoxStop_PIA.KeyPress += textBoxVarX_KeyPress;
            // 
            // textBoxTask_PIA
            // 
            textBoxTask_PIA.Location = new Point(23, 22);
            textBoxTask_PIA.Multiline = true;
            textBoxTask_PIA.Name = "textBoxTask_PIA";
            textBoxTask_PIA.ReadOnly = true;
            textBoxTask_PIA.Size = new Size(514, 100);
            textBoxTask_PIA.TabIndex = 2;
            textBoxTask_PIA.Text = "Дано выражение F(x) = (cos(x) / (x - 0,7)) - sin(x) * 12x + 2\r\nПроизвести табулирование f(x) на заданном диапазоне [-5; 5] с шагом 1. \r\nПроизвести проверку деления на ноль. При делении на ноль вернуть значение 0.\r\nЗначения округлить до двух знаков после запятой.";
            // 
            // groupBoxInfo_PIA
            // 
            groupBoxInfo_PIA.Controls.Add(textBoxTask_PIA);
            groupBoxInfo_PIA.Location = new Point(12, 12);
            groupBoxInfo_PIA.Name = "groupBoxInfo_PIA";
            groupBoxInfo_PIA.Size = new Size(560, 140);
            groupBoxInfo_PIA.TabIndex = 3;
            groupBoxInfo_PIA.TabStop = false;
            groupBoxInfo_PIA.Text = "Условие";
            // 
            // groupBoxInput_PIA
            // 
            groupBoxInput_PIA.Controls.Add(labelInputStop_PIA);
            groupBoxInput_PIA.Controls.Add(labelInputStart_PIA);
            groupBoxInput_PIA.Controls.Add(textBoxStart_PIA);
            groupBoxInput_PIA.Controls.Add(textBoxStop_PIA);
            groupBoxInput_PIA.Location = new Point(12, 165);
            groupBoxInput_PIA.Name = "groupBoxInput_PIA";
            groupBoxInput_PIA.Size = new Size(270, 100);
            groupBoxInput_PIA.TabIndex = 4;
            groupBoxInput_PIA.TabStop = false;
            groupBoxInput_PIA.Text = "Ввод данных";
            // 
            // labelInputStop_PIA
            // 
            labelInputStop_PIA.AutoSize = true;
            labelInputStop_PIA.Location = new Point(150, 30);
            labelInputStop_PIA.Name = "labelInputStop_PIA";
            labelInputStop_PIA.Size = new Size(101, 15);
            labelInputStop_PIA.TabIndex = 3;
            labelInputStop_PIA.Text = "Конец диапазона:";
            // 
            // labelInputStart_PIA
            // 
            labelInputStart_PIA.AutoSize = true;
            labelInputStart_PIA.Location = new Point(20, 30);
            labelInputStart_PIA.Name = "labelInputStart_PIA";
            labelInputStart_PIA.Size = new Size(109, 15);
            labelInputStart_PIA.TabIndex = 2;
            labelInputStart_PIA.Text = "Начало диапазона:";
            // 
            // groupBoxOutput_PIA
            // 
            groupBoxOutput_PIA.Controls.Add(textBoxOutput_PIA);
            groupBoxOutput_PIA.Location = new Point(300, 165);
            groupBoxOutput_PIA.Name = "groupBoxOutput_PIA";
            groupBoxOutput_PIA.Size = new Size(272, 260);
            groupBoxOutput_PIA.TabIndex = 5;
            groupBoxOutput_PIA.TabStop = false;
            groupBoxOutput_PIA.Text = "Вывод данных";
            // 
            // textBoxOutput_PIA
            // 
            textBoxOutput_PIA.Font = new Font("Consolas", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            textBoxOutput_PIA.Location = new Point(6, 22);
            textBoxOutput_PIA.Multiline = true;
            textBoxOutput_PIA.Name = "textBoxOutput_PIA";
            textBoxOutput_PIA.ReadOnly = true;
            textBoxOutput_PIA.ScrollBars = ScrollBars.Vertical;
            textBoxOutput_PIA.Size = new Size(260, 232);
            textBoxOutput_PIA.TabIndex = 0;
            // 
            // buttonCalculate_PIA
            // 
            buttonCalculate_PIA.Location = new Point(375, 440);
            buttonCalculate_PIA.Name = "buttonCalculate_PIA";
            buttonCalculate_PIA.Size = new Size(99, 40);
            buttonCalculate_PIA.TabIndex = 6;
            buttonCalculate_PIA.Text = "Выполнить";
            buttonCalculate_PIA.UseVisualStyleBackColor = true;
            buttonCalculate_PIA.Click += buttonCalculateClick;
            // 
            // buttonAbout_PIA
            // 
            buttonAbout_PIA.Location = new Point(320, 440);
            buttonAbout_PIA.Name = "buttonAbout_PIA";
            buttonAbout_PIA.Size = new Size(49, 40);
            buttonAbout_PIA.TabIndex = 7;
            buttonAbout_PIA.Text = "?";
            buttonAbout_PIA.UseVisualStyleBackColor = true;
            buttonAbout_PIA.Click += buttonAboutClick;
            // 
            // buttonSave_PIA
            // 
            buttonSave_PIA.Location = new Point(480, 440);
            buttonSave_PIA.Name = "buttonSave_PIA";
            buttonSave_PIA.Size = new Size(92, 40);
            buttonSave_PIA.TabIndex = 8;
            buttonSave_PIA.Text = "Сохранить";
            buttonSave_PIA.UseVisualStyleBackColor = true;
            buttonSave_PIA.Click += buttonSaveClick;
            // 
            // chartOutput_PIA
            // 
            chartArea1.Name = "ChartArea1";
            chartOutput_PIA.ChartAreas.Add(chartArea1);
            chartOutput_PIA.Location = new Point(12, 270);
            chartOutput_PIA.Name = "chartOutput_PIA";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Name = "Series1";
            chartOutput_PIA.Series.Add(series1);
            chartOutput_PIA.Size = new Size(282, 210);
            chartOutput_PIA.TabIndex = 9;
            chartOutput_PIA.Text = "chart1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 495);
            Controls.Add(chartOutput_PIA);
            Controls.Add(buttonSave_PIA);
            Controls.Add(buttonAbout_PIA);
            Controls.Add(buttonCalculate_PIA);
            Controls.Add(groupBoxOutput_PIA);
            Controls.Add(groupBoxInput_PIA);
            Controls.Add(groupBoxInfo_PIA);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 4 | Вариант 2 | Плотников И.А.";
            groupBoxInfo_PIA.ResumeLayout(false);
            groupBoxInfo_PIA.PerformLayout();
            groupBoxInput_PIA.ResumeLayout(false);
            groupBoxInput_PIA.PerformLayout();
            groupBoxOutput_PIA.ResumeLayout(false);
            groupBoxOutput_PIA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartOutput_PIA).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TextBox textBoxStart_PIA;
        private TextBox textBoxStop_PIA;
        private TextBox textBoxTask_PIA;
        private GroupBox groupBoxInfo_PIA;
        private GroupBox groupBoxInput_PIA;
        private GroupBox groupBoxOutput_PIA;
        private Button buttonCalculate_PIA;
        private Button buttonAbout_PIA;
        private Label labelInputStart_PIA;
        private Label labelInputStop_PIA;
        private TextBox textBoxOutput_PIA;
        private Button buttonSave_PIA;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartOutput_PIA;
    }
}