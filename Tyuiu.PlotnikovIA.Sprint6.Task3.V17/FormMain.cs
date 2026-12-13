using System;
using System.Windows.Forms;
using Tyuiu.PlotnikovIA.Sprint6.Task3.V17.Lib;

namespace Tyuiu.PlotnikovIA.Sprint6.Task3.V17
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonAboutClick(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3, вариант 17 выполнил студент группы НТм-25-1 Плотников Илья Алексеевич", "О программе", MessageBoxButtons.OK);
        }

        private void buttonCalculateClick(object sender, EventArgs e)
        {
            DataService ds = new DataService();

            // Исходная матрица из задания
            int[,] matrix = new int[,]
            {
                { 22,  32, -16,  24,  27 },
                {  3, -20,  24, -20,  25 },
                { 21,  17,  -8, -19,  17 },
                {  8,  22,  28,  27,  19 },
                { 11,  20,  12,  27,  29 }
            };

            try
            {
                // Вызываем метод сортировки
                int[,] result = ds.Calculate(matrix);

                // Очищаем DataGridView перед заполнением
                dataGridViewOutput_PIA.Rows.Clear();

                int rows = result.GetLength(0);
                int cols = result.GetLength(1);

                // Заполняем DataGridView результатом
                for (int i = 0; i < rows; i++)
                {
                    object[] rowData = new object[cols];
                    for (int j = 0; j < cols; j++)
                    {
                        rowData[j] = result[i, j];
                    }
                    dataGridViewOutput_PIA.Rows.Add(rowData);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}