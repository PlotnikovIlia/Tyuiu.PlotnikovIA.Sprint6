namespace Tyuiu.PlotnikovIA.Sprint6.Task2.V20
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
            textBoxStart_PIA = new TextBox();
            textBoxStop_PIA = new TextBox();
            textBoxTask_PIA = new TextBox();
            groupBoxInfo_PIA = new GroupBox();
            groupBoxInput_PIA = new GroupBox();
            labelInputStop_PIA = new Label();
            labelInputStart_PIA = new Label();
            groupBoxOutput_PIA = new GroupBox();
            dataGridViewOutput_PIA = new DataGridView();
            ColumnX_PIA = new DataGridViewTextBoxColumn();
            ColumnFX_PIA = new DataGridViewTextBoxColumn();
            buttonCalculate_PIA = new Button();
            buttonAbout_PIA = new Button();
            groupBoxInfo_PIA.SuspendLayout();
            groupBoxInput_PIA.SuspendLayout();
            groupBoxOutput_PIA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutput_PIA).BeginInit();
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
            textBoxTask_PIA.Size = new Size(514, 120);
            textBoxTask_PIA.TabIndex = 2;
            textBoxTask_PIA.Text = "Дано выражение F(x) = (sin(x) / (x + 1,2)) - sin(x) * 2 - 2x\r\nПроизвести табулирование f(x) на заданном диапазоне [-5; 5] с шагом 1. \r\nПроизвести проверку деления на ноль. При делении на ноль вернуть значение 0.\r\nЗначения занести в DataGridView. Округлить до двух знаков после запятой.";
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
            groupBoxInput_PIA.Controls.Add(labelInputStop_PIA);
            groupBoxInput_PIA.Controls.Add(labelInputStart_PIA);
            groupBoxInput_PIA.Controls.Add(textBoxStart_PIA);
            groupBoxInput_PIA.Controls.Add(textBoxStop_PIA);
            groupBoxInput_PIA.Location = new Point(12, 185);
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
            groupBoxOutput_PIA.Controls.Add(dataGridViewOutput_PIA);
            groupBoxOutput_PIA.Location = new Point(300, 185);
            groupBoxOutput_PIA.Name = "groupBoxOutput_PIA";
            groupBoxOutput_PIA.Size = new Size(272, 260);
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
            dataGridViewOutput_PIA.Columns.AddRange(new DataGridViewColumn[] { ColumnX_PIA, ColumnFX_PIA });
            dataGridViewOutput_PIA.Location = new Point(6, 22);
            dataGridViewOutput_PIA.Name = "dataGridViewOutput_PIA";
            dataGridViewOutput_PIA.ReadOnly = true;
            dataGridViewOutput_PIA.RowHeadersVisible = false;
            dataGridViewOutput_PIA.Size = new Size(260, 232);
            dataGridViewOutput_PIA.TabIndex = 0;
            // 
            // ColumnX_PIA
            // 
            ColumnX_PIA.HeaderText = "X";
            ColumnX_PIA.Name = "ColumnX_PIA";
            ColumnX_PIA.ReadOnly = true;
            // 
            // ColumnFX_PIA
            // 
            ColumnFX_PIA.HeaderText = "F(X)";
            ColumnFX_PIA.Name = "ColumnFX_PIA";
            ColumnFX_PIA.ReadOnly = true;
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
            Text = "Спринт 6 | Таск 2 | Вариант 20 | Плотников И.А.";
            groupBoxInfo_PIA.ResumeLayout(false);
            groupBoxInfo_PIA.PerformLayout();
            groupBoxInput_PIA.ResumeLayout(false);
            groupBoxInput_PIA.PerformLayout();
            groupBoxOutput_PIA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutput_PIA).EndInit();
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
        private DataGridView dataGridViewOutput_PIA;
        private DataGridViewTextBoxColumn ColumnX_PIA;
        private DataGridViewTextBoxColumn ColumnFX_PIA;
    }
}