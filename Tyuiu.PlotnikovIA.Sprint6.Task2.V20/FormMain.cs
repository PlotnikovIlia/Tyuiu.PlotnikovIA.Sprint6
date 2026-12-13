using System;
using System.Windows.Forms;
using Tyuiu.PlotnikovIA.Sprint6.Task2.V20.Lib;

namespace Tyuiu.PlotnikovIA.Sprint6.Task2.V20
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonAboutClick(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 2, вариант 20 выполнил студент группы НТм-25-1 Плотников Илья Алексеевич", "О программе", MessageBoxButtons.OK);
        }

        private void buttonCalculateClick(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                int start = Convert.ToInt32(textBoxStart_PIA.Text);
                int stop = Convert.ToInt32(textBoxStop_PIA.Text);

                double[] result = ds.GetMassFunction(start, stop);

                // Очищаем DataGridView перед новым заполнением
                dataGridViewOutput_PIA.Rows.Clear();

                int index = 0;
                for (int x = start; x <= stop; x++)
                {
                    // Добавляем строку с двумя значениями: X и F(X)
                    dataGridViewOutput_PIA.Rows.Add(x, result[index]);
                    index++;
                }
            }
            catch
            {
                MessageBox.Show("Введите корректные целые числа для диапазона", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxVarX_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Разрешаем цифры, минус и Backspace
            if (!((e.KeyChar >= '0' && e.KeyChar <= '9') || e.KeyChar == 8 || e.KeyChar == '-'))
            {
                e.Handled = true;
            }
        }
    }
}