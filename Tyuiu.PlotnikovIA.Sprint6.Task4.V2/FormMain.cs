using System;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.PlotnikovIA.Sprint6.Task4.V2.Lib;

namespace Tyuiu.PlotnikovIA.Sprint6.Task4.V2
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonAboutClick(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 4, вариант 2 выполнил студент группы НТм-25-1 Плотников Илья Алексеевич", "О программе", MessageBoxButtons.OK);
        }

        private void buttonCalculateClick(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                int start = Convert.ToInt32(textBoxStart_PIA.Text);
                int stop = Convert.ToInt32(textBoxStop_PIA.Text);

                double[] result = ds.GetMassFunction(start, stop);

                // Очищаем предыдущие данные
                textBoxOutput_PIA.Clear();
                chartOutput_PIA.Series[0].Points.Clear();

                // Формируем шапку таблицы в TextBox
                string output = "+-------+--------+\r\n";
                output += "|   X   |  F(X)  |\r\n";
                output += "+-------+--------+\r\n";

                int index = 0;
                for (int x = start; x <= stop; x++)
                {
                    // Вывод в текстовое поле
                    output += string.Format("| {0,5} | {1,6:F2} |\r\n", x, result[index]);

                    // Добавление точки на график
                    chartOutput_PIA.Series[0].Points.AddXY(x, result[index]);

                    index++;
                }
                output += "+-------+--------+";
                textBoxOutput_PIA.Text = output;
            }
            catch
            {
                MessageBox.Show("Введите корректные целые числа для диапазона", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSaveClick(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxOutput_PIA.Text))
            {
                MessageBox.Show("Сначала выполните расчет!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Сохраняем в файл во временной папке
                string tempPath = Path.GetTempPath();
                string fileName = "OutPutFileTask4V2.txt";
                string fullPath = Path.Combine(tempPath, fileName);

                File.WriteAllText(fullPath, textBoxOutput_PIA.Text);

                MessageBox.Show($"Файл успешно сохранен по пути:\n{fullPath}", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxVarX_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!((e.KeyChar >= '0' && e.KeyChar <= '9') || e.KeyChar == 8 || e.KeyChar == '-'))
            {
                e.Handled = true;
            }
        }
    }
}