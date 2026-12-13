using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.PlotnikovIA.Sprint6.Task6.V6.Lib;

namespace Tyuiu.PlotnikovIA.Sprint6.Task6.V6
{
    public partial class FormMain : Form
    {
        // Добавим переменную для хранения пути к выбранному файлу
        private string selectedFilePath = "";

        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonAboutClick(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 6, вариант 6 выполнил студент группы НТм-25-1 Плотников Илья Алексеевич", "О программе", MessageBoxButtons.OK);
        }

        private void buttonLoadClick(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            openFileDialog.Title = "Выберите файл InPutFileTask6V6.txt";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Сохраняем путь к файлу
                    selectedFilePath = openFileDialog.FileName;

                    // Читаем файл и выводим в textBoxIn_PIA для наглядности
                    string content = File.ReadAllText(selectedFilePath);
                    textBoxIn_PIA.Text = content;
                    textBoxOut_PIA.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при чтении файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonCalculateClick(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(selectedFilePath))
            {
                MessageBox.Show("Сначала загрузите файл!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataService ds = new DataService();
            try
            {
                // Передаем ПУТЬ к файлу в метод
                string result = ds.CollectTextFromFile(selectedFilePath);
                textBoxOut_PIA.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при вычислении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}