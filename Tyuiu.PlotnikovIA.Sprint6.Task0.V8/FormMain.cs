using Tyuiu.PlotnikovIA.Sprint6.Task0.V8.Lib;
using System;
using System.Windows.Forms;

namespace Tyuiu.PlotnikovIA.Sprint6.Task0.V8
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonAboutClick(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 0, вариант 8 выполнил студент группы НТм-25-1 Плотников Илья Алексеевич", "О программе", MessageBoxButtons.OK);
        }

        private void buttonCalculateClick(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                // Считываем x, вычисляем, выводим результат в TextBox
                textBoxOutputResult_PIA.Text = Convert.ToString(ds.Calculate(Convert.ToInt32(textBoxInputX_PIA.Text)));
            }
            catch
            {
                MessageBox.Show("Введите целое число", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Валидация: разрешаем вводить только цифры и Backspace
        private void textBoxVarX_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!((e.KeyChar >= '0' && e.KeyChar <= '9') || e.KeyChar == 8))
            {
                e.Handled = true;
            }
        }
    }
}