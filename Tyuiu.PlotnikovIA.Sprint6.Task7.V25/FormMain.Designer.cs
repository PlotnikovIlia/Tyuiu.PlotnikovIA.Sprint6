namespace Tyuiu.PlotnikovIA.Sprint6.Task7.V25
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            openFileDialogTask_PIA = new OpenFileDialog();
            saveFileDialogTask_PIA = new SaveFileDialog();
            toolTipTask_PIA = new ToolTip(components);
            buttonFolder_PIA = new Button();
            buttonCalculate_PIA = new Button();
            buttonSave_PIA = new Button();
            buttonAbout_PIA = new Button();
            textBoxTask_PIA = new TextBox();
            groupBoxInput_PIA = new GroupBox();
            dataGridViewIn_PIA = new DataGridView();
            groupBoxOutput_PIA = new GroupBox();
            dataGridViewOut_PIA = new DataGridView();
            groupBoxInput_PIA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_PIA).BeginInit();
            groupBoxOutput_PIA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_PIA).BeginInit();
            SuspendLayout();
            // 
            // openFileDialogTask_PIA
            // 
            openFileDialogTask_PIA.FileName = "InPutFileTask7V25.csv";
            // 
            // toolTipTask_PIA
            // 
            toolTipTask_PIA.ToolTipTitle = "Подсказка";
            // 
            // buttonFolder_PIA
            // 
            buttonFolder_PIA.BackColor = SystemColors.Menu;
            buttonFolder_PIA.BackgroundImage = Properties.Resources.FGolder;
            buttonFolder_PIA.BackgroundImageLayout = ImageLayout.Center;
            buttonFolder_PIA.Location = new Point(12, 12);
            buttonFolder_PIA.Name = "buttonFolder_PIA";
            buttonFolder_PIA.Size = new Size(75, 75);
            buttonFolder_PIA.TabIndex = 0;
            toolTipTask_PIA.SetToolTip(buttonFolder_PIA, "Открыть файл");
            buttonFolder_PIA.UseVisualStyleBackColor = false;
            buttonFolder_PIA.Click += buttonOpenFile_Click;
            // 
            // buttonCalculate_PIA
            // 
            buttonCalculate_PIA.BackColor = SystemColors.Menu;
            buttonCalculate_PIA.BackgroundImage = Properties.Resources.docum;
            buttonCalculate_PIA.BackgroundImageLayout = ImageLayout.Center;
            buttonCalculate_PIA.Enabled = false;
            buttonCalculate_PIA.Location = new Point(93, 12);
            buttonCalculate_PIA.Name = "buttonCalculate_PIA";
            buttonCalculate_PIA.Size = new Size(75, 75);
            buttonCalculate_PIA.TabIndex = 1;
            toolTipTask_PIA.SetToolTip(buttonCalculate_PIA, "Выполнить");
            buttonCalculate_PIA.UseVisualStyleBackColor = false;
            buttonCalculate_PIA.Click += buttonDone_Click;
            // 
            // buttonSave_PIA
            // 
            buttonSave_PIA.BackColor = SystemColors.Menu;
            buttonSave_PIA.BackgroundImage = Properties.Resources.SaveFile;
            buttonSave_PIA.BackgroundImageLayout = ImageLayout.Center;
            buttonSave_PIA.Enabled = false;
            buttonSave_PIA.Location = new Point(174, 12);
            buttonSave_PIA.Name = "buttonSave_PIA";
            buttonSave_PIA.Size = new Size(75, 75);
            buttonSave_PIA.TabIndex = 2;
            toolTipTask_PIA.SetToolTip(buttonSave_PIA, "Сохранить результат в файл");
            buttonSave_PIA.UseVisualStyleBackColor = false;
            buttonSave_PIA.Click += buttonSave_Click;
            // 
            // buttonAbout_PIA
            // 
            buttonAbout_PIA.BackColor = SystemColors.Menu;
            buttonAbout_PIA.BackgroundImage = Properties.Resources.HelpSmall;
            buttonAbout_PIA.BackgroundImageLayout = ImageLayout.Center;
            buttonAbout_PIA.Location = new Point(813, 12);
            buttonAbout_PIA.Name = "buttonAbout_PIA";
            buttonAbout_PIA.Size = new Size(75, 75);
            buttonAbout_PIA.TabIndex = 3;
            toolTipTask_PIA.SetToolTip(buttonAbout_PIA, "О программе");
            buttonAbout_PIA.UseVisualStyleBackColor = false;
            buttonAbout_PIA.Click += buttonAboutClick;
            // 
            // textBoxTask_PIA
            // 
            textBoxTask_PIA.Location = new Point(12, 93);
            textBoxTask_PIA.Multiline = true;
            textBoxTask_PIA.Name = "textBoxTask_PIA";
            textBoxTask_PIA.ReadOnly = true;
            textBoxTask_PIA.ShortcutsEnabled = false;
            textBoxTask_PIA.Size = new Size(876, 66);
            textBoxTask_PIA.TabIndex = 4;
            textBoxTask_PIA.Text = "Дан файл InPutFileTask7V25.csv в котором хранится матрица целочисленных значений. Загрузить файл через openFileDialog в объект dataGridViewIn. Изменить в седьмом столбце элементы кратные 5 на 2. Результат вывести в объект dataGridViewOut. Сохранить результат в файл OutPutFileTask7.csv через saveFileDialog.";
            // 
            // groupBoxInput_PIA
            // 
            groupBoxInput_PIA.Controls.Add(dataGridViewIn_PIA);
            groupBoxInput_PIA.Location = new Point(12, 165);
            groupBoxInput_PIA.Name = "groupBoxInput_PIA";
            groupBoxInput_PIA.Size = new Size(436, 343);
            groupBoxInput_PIA.TabIndex = 5;
            groupBoxInput_PIA.TabStop = false;
            groupBoxInput_PIA.Text = "Из файла";
            // 
            // dataGridViewIn_PIA
            // 
            dataGridViewIn_PIA.AllowUserToAddRows = false;
            dataGridViewIn_PIA.AllowUserToDeleteRows = false;
            dataGridViewIn_PIA.AllowUserToResizeColumns = false;
            dataGridViewIn_PIA.AllowUserToResizeRows = false;
            dataGridViewIn_PIA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn_PIA.Location = new Point(6, 22);
            dataGridViewIn_PIA.Name = "dataGridViewIn_PIA";
            dataGridViewIn_PIA.ReadOnly = true;
            dataGridViewIn_PIA.RowHeadersWidth = 55;
            dataGridViewIn_PIA.Size = new Size(424, 315);
            dataGridViewIn_PIA.TabIndex = 0;
            // 
            // groupBoxOutput_PIA
            // 
            groupBoxOutput_PIA.Controls.Add(dataGridViewOut_PIA);
            groupBoxOutput_PIA.Location = new Point(452, 165);
            groupBoxOutput_PIA.Name = "groupBoxOutput_PIA";
            groupBoxOutput_PIA.Size = new Size(436, 343);
            groupBoxOutput_PIA.TabIndex = 6;
            groupBoxOutput_PIA.TabStop = false;
            groupBoxOutput_PIA.Text = "Результат";
            // 
            // dataGridViewOut_PIA
            // 
            dataGridViewOut_PIA.AllowUserToAddRows = false;
            dataGridViewOut_PIA.AllowUserToDeleteRows = false;
            dataGridViewOut_PIA.AllowUserToResizeColumns = false;
            dataGridViewOut_PIA.AllowUserToResizeRows = false;
            dataGridViewOut_PIA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut_PIA.Location = new Point(6, 22);
            dataGridViewOut_PIA.Name = "dataGridViewOut_PIA";
            dataGridViewOut_PIA.ReadOnly = true;
            dataGridViewOut_PIA.RowHeadersWidth = 55;
            dataGridViewOut_PIA.Size = new Size(424, 315);
            dataGridViewOut_PIA.TabIndex = 0;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 520);
            Controls.Add(groupBoxOutput_PIA);
            Controls.Add(groupBoxInput_PIA);
            Controls.Add(textBoxTask_PIA);
            Controls.Add(buttonAbout_PIA);
            Controls.Add(buttonSave_PIA);
            Controls.Add(buttonCalculate_PIA);
            Controls.Add(buttonFolder_PIA);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 7 | Вариант 25 | Плотников И.А.";
            groupBoxInput_PIA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_PIA).EndInit();
            groupBoxOutput_PIA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_PIA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private OpenFileDialog openFileDialogTask_PIA;
        private SaveFileDialog saveFileDialogTask_PIA;
        private ToolTip toolTipTask_PIA;
        private Button buttonFolder_PIA;
        private Button buttonCalculate_PIA;
        private Button buttonSave_PIA;
        private Button buttonAbout_PIA;
        private TextBox textBoxTask_PIA;
        private GroupBox groupBoxInput_PIA;
        private GroupBox groupBoxOutput_PIA;
        private DataGridView dataGridViewIn_PIA;
        private DataGridView dataGridViewOut_PIA;
    }
}