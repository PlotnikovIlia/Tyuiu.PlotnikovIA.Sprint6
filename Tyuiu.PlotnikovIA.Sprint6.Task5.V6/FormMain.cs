using System;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.PlotnikovIA.Sprint6.Task5.V6.Lib;

namespace Tyuiu.PlotnikovIA.Sprint6.Task5.V6
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonAboutClick(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 5, вариант 6 выполнил студент группы НТм-25-1 Плотников Илья Алексеевич", "О программе", MessageBoxButtons.OK);
        }

        private void buttonCalculateClick(object sender, EventArgs e)
        {
            DataService ds = new DataService();

            string directory = Path.Combine("C:\\", "DataSprint5");
            string fileName = "InPutFileTask5V6.txt";
            string fullPath = Path.Combine(directory, fileName);

            if (!File.Exists(fullPath))
            {
                MessageBox.Show($"Файл не найден по пути: {fullPath}\nСоздайте файл с числами.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                double[] result = ds.LoadFromDataFile(fullPath);

                // Очищаем предыдущие данные
                dataGridViewOutput_PIA.Rows.Clear();
                chartOutput_PIA.Series[0].Points.Clear();

                // Заполняем DataGridView
                for (int i = 0; i < result.Length; i++)
                {
                    dataGridViewOutput_PIA.Rows.Add(i + 1, result[i]);

                    // Заполняем график
                    chartOutput_PIA.Series[0].Points.AddXY(i + 1, result[i]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при чтении файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}