namespace Tyuiu.PlotnikovIA.Sprint6.Task5.V6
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
            textBoxTask_PIA = new TextBox();
            groupBoxInfo_PIA = new GroupBox();
            groupBoxOutput_PIA = new GroupBox();
            dataGridViewOutput_PIA = new DataGridView();
            ColumnIndex_PIA = new DataGridViewTextBoxColumn();
            ColumnValue_PIA = new DataGridViewTextBoxColumn();
            chartOutput_PIA = new System.Windows.Forms.DataVisualization.Charting.Chart();
            buttonCalculate_PIA = new Button();
            buttonAbout_PIA = new Button();
            groupBoxInfo_PIA.SuspendLayout();
            groupBoxOutput_PIA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutput_PIA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartOutput_PIA).BeginInit();
            SuspendLayout();
            // 
            // textBoxTask_PIA
            // 
            textBoxTask_PIA.Location = new Point(23, 22);
            textBoxTask_PIA.Multiline = true;
            textBoxTask_PIA.Name = "textBoxTask_PIA";
            textBoxTask_PIA.ReadOnly = true;
            textBoxTask_PIA.Size = new Size(650, 100);
            textBoxTask_PIA.TabIndex = 2;
            textBoxTask_PIA.Text = "Прочитать данные из файла InPutFileTask5V6.txt. Вывести в dataGridView. \r\nДан список из 20 чисел. Вывести все числа, кратные 3. Построить диаграмму по этим значениям. \r\nУ вещественных значений округлить до трёх знаков после запятой.\r\nПуть к файлу: C:\\DataSprint5\\InPutFileTask5V6.txt";
            // 
            // groupBoxInfo_PIA
            // 
            groupBoxInfo_PIA.Controls.Add(textBoxTask_PIA);
            groupBoxInfo_PIA.Location = new Point(12, 12);
            groupBoxInfo_PIA.Name = "groupBoxInfo_PIA";
            groupBoxInfo_PIA.Size = new Size(700, 130);
            groupBoxInfo_PIA.TabIndex = 3;
            groupBoxInfo_PIA.TabStop = false;
            groupBoxInfo_PIA.Text = "Условие";
            // 
            // groupBoxOutput_PIA
            // 
            groupBoxOutput_PIA.Controls.Add(dataGridViewOutput_PIA);
            groupBoxOutput_PIA.Controls.Add(chartOutput_PIA);
            groupBoxOutput_PIA.Location = new Point(12, 150);
            groupBoxOutput_PIA.Name = "groupBoxOutput_PIA";
            groupBoxOutput_PIA.Size = new Size(700, 280);
            groupBoxOutput_PIA.TabIndex = 5;
            groupBoxOutput_PIA.TabStop = false;
            groupBoxOutput_PIA.Text = "Вывод данных";
            // 
            // dataGridViewOutput_PIA
            // 
            dataGridViewOutput_PIA.AllowUserToAddRows = false;
            dataGridViewOutput_PIA.AllowUserToDeleteRows = false;
            dataGridViewOutput_PIA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOutput_PIA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOutput_PIA.Columns.AddRange(new DataGridViewColumn[] { ColumnIndex_PIA, ColumnValue_PIA });
            dataGridViewOutput_PIA.Location = new Point(6, 22);
            dataGridViewOutput_PIA.Name = "dataGridViewOutput_PIA";
            dataGridViewOutput_PIA.ReadOnly = true;
            dataGridViewOutput_PIA.RowHeadersVisible = false;
            dataGridViewOutput_PIA.Size = new Size(240, 252);
            dataGridViewOutput_PIA.TabIndex = 0;
            // 
            // ColumnIndex_PIA
            // 
            ColumnIndex_PIA.HeaderText = "№";
            ColumnIndex_PIA.Name = "ColumnIndex_PIA";
            ColumnIndex_PIA.ReadOnly = true;
            // 
            // ColumnValue_PIA
            // 
            ColumnValue_PIA.HeaderText = "Значение (кратное 3)";
            ColumnValue_PIA.Name = "ColumnValue_PIA";
            ColumnValue_PIA.ReadOnly = true;
            // 
            // chartOutput_PIA
            // 
            chartArea1.Name = "ChartArea1";
            chartOutput_PIA.ChartAreas.Add(chartArea1);
            chartOutput_PIA.Location = new Point(252, 22);
            chartOutput_PIA.Name = "chartOutput_PIA";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            series1.Name = "Series1";
            chartOutput_PIA.Series.Add(series1);
            chartOutput_PIA.Size = new Size(442, 252);
            chartOutput_PIA.TabIndex = 9;
            chartOutput_PIA.Text = "chart1";
            // 
            // buttonCalculate_PIA
            // 
            buttonCalculate_PIA.Location = new Point(590, 440);
            buttonCalculate_PIA.Name = "buttonCalculate_PIA";
            buttonCalculate_PIA.Size = new Size(99, 40);
            buttonCalculate_PIA.TabIndex = 6;
            buttonCalculate_PIA.Text = "Загрузить данные";
            buttonCalculate_PIA.UseVisualStyleBackColor = true;
            buttonCalculate_PIA.Click += buttonCalculateClick;
            // 
            // buttonAbout_PIA
            // 
            buttonAbout_PIA.Location = new Point(535, 440);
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
            ClientSize = new Size(724, 492);
            Controls.Add(buttonAbout_PIA);
            Controls.Add(buttonCalculate_PIA);
            Controls.Add(groupBoxOutput_PIA);
            Controls.Add(groupBoxInfo_PIA);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 5 | Вариант 6 | Плотников И.А.";
            groupBoxInfo_PIA.ResumeLayout(false);
            groupBoxInfo_PIA.PerformLayout();
            groupBoxOutput_PIA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutput_PIA).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartOutput_PIA).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TextBox textBoxTask_PIA;
        private GroupBox groupBoxInfo_PIA;
        private GroupBox groupBoxOutput_PIA;
        private Button buttonCalculate_PIA;
        private Button buttonAbout_PIA;
        private DataGridView dataGridViewOutput_PIA;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartOutput_PIA;
        private DataGridViewTextBoxColumn ColumnIndex_PIA;
        private DataGridViewTextBoxColumn ColumnValue_PIA;
    }
}