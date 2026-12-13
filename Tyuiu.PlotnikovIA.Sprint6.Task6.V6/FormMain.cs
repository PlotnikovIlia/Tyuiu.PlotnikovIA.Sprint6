using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.PlotnikovIA.Sprint6.Task6.V6.Lib;

namespace Tyuiu.PlotnikovIA.Sprint6.Task6.V6
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonAboutClick(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 6, вариант 6 выполнил студент группы НТм-25-1 Плотников Илья Алексеевич", "О программе", MessageBoxButtons.OK);
        }

        // Загрузка файла через OpenFileDialog
        private void buttonLoadClick(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            openFileDialog.Title = "Выберите файл InPutFileTask6V6.txt";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Читаем файл и выводим в textBoxIn_PIA
                    string content = File.ReadAllText(openFileDialog.FileName);
                    textBoxIn_PIA.Text = content;
                    // Очищаем предыдущий результат
                    textBoxOut_PIA.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при чтении файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Выполнение расчета
        private void buttonCollectTextFromFileClick(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxIn_PIA.Text))
            {
                MessageBox.Show("Сначала загрузите файл!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataService ds = new DataService();
            try
            {
                // Передаем текст из первого поля, получаем результат во второе
                string result = ds.CollectTextFromFile(textBoxIn_PIA.Text);
                textBoxOut_PIA.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при вычислении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}