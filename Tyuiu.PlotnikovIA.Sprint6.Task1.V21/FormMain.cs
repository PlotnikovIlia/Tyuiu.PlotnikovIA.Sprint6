using Tyuiu.PlotnikovIA.Sprint6.Task1.V21.Lib;
using System;
using System.Windows.Forms;

namespace Tyuiu.PlotnikovIA.Sprint6.Task1.V21
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonAboutClick(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1, вариант 21 выполнил студент группы НТм-25-1 Плотников Илья Алексеевич", "О программе", MessageBoxButtons.OK);
        }

        private void buttonCalculateClick(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                int start = Convert.ToInt32(textBoxStart_PIA.Text);
                int stop = Convert.ToInt32(textBoxStop_PIA.Text);

                double[] result = ds.GetMassFunction(start, stop);

                // Формируем вывод в виде таблицы
                string output = "+-------+--------+\r\n";
                output += "|   X   |  F(X)  |\r\n";
                output += "+-------+--------+\r\n";

                int index = 0;
                for (int x = start; x <= stop; x++)
                {
                    // Форматируем строку с выравниванием
                    output += string.Format("| {0,5} | {1,6:F2} |\r\n", x, result[index]);
                    index++;
                }
                output += "+-------+--------+";

                textBoxOutputResult_PIA.Text = output;
            }
            catch
            {
                MessageBox.Show("Введите корректные целые числа для диапазона", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxVarX_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Разрешаем цифры, минус (для диапазона) и Backspace
            if (!((e.KeyChar >= '0' && e.KeyChar <= '9') || e.KeyChar == 8 || e.KeyChar == '-'))
            {
                e.Handled = true;
            }
        }
    }
}
