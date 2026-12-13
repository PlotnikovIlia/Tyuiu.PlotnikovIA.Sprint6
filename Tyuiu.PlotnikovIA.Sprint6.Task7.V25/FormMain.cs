using System.Text;
using Tyuiu.PlotnikovIA.Sprint6.Task7.V25.Lib;

namespace Tyuiu.PlotnikovIA.Sprint6.Task7.V25
{
    public partial class FormMain : Form
    {
        private DataService ds = new DataService();

        public FormMain()
        {
            InitializeComponent();
            openFileDialogTask_PIA.Filter = "Значения, разделённые запятыми (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialogTask_PIA.Filter = "Значения, разделённые запятыми (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialogTask_PIA.FileName = "OutPutFileTask7.csv";
        }

        private static void FillGrid(DataGridView grid, int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);

            grid.Rows.Clear();
            grid.Columns.Clear();
            grid.ColumnCount = columns;

            for (int j = 0; j < columns; j++)
            {
                grid.Columns[j].Width = 45;
                grid.Columns[j].HeaderText = (j + 1).ToString();
            }

            grid.RowCount = rows;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                    grid[j, i].Value = matrix[i, j];

                grid.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }
        }

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask_PIA.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                int[,] matrix = ds.LoadMatrix1(openFileDialogTask_PIA.FileName);
                FillGrid(dataGridViewIn_PIA, matrix);

                dataGridViewOut_PIA.Rows.Clear();
                dataGridViewOut_PIA.Columns.Clear();

                groupBoxInput_PIA.Text = "Файл: " + openFileDialogTask_PIA.FileName;
                buttonCalculate_PIA.Enabled = true;
                buttonSave_PIA.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось прочитать файл:\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                int[,] arrayValues = ds.GetMatrix(openFileDialogTask_PIA.FileName);

                FillGrid(dataGridViewOut_PIA, arrayValues);

                buttonSave_PIA.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при обработке файла:\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            int[,] arrayValues = ds.GetMatrix(openFileDialogTask_PIA.FileName);
            if (arrayValues == null)
                return;
            if (saveFileDialogTask_PIA.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                int rows = arrayValues.GetLength(0);
                int columns = arrayValues.GetLength(1);
                StringBuilder sb = new StringBuilder();

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        sb.Append(arrayValues[i, j]);
                        if (j != columns - 1) sb.Append(';');
                    }
                    sb.Append(Environment.NewLine);
                }

                File.WriteAllText(saveFileDialogTask_PIA.FileName, sb.ToString());
                MessageBox.Show("Файл сохранён:\n" + saveFileDialogTask_PIA.FileName, "Готово",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить файл:\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonAboutClick(object sender, EventArgs e)
        {
            FormAbout f = new FormAbout();
            f.ShowDialog(); // ShowDialog блокирует главное окно, пока открыто "О программе" (лучшая практика)
        }
    }
}