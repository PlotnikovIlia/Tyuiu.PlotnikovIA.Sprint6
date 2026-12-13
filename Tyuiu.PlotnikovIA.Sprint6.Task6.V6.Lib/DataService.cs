using System;
using System.Collections.Generic;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.PlotnikovIA.Sprint6.Task6.V6.Lib
{
    public class DataService : ISprint6Task6V6
    {
        // Метод принимает текст и возвращает строку из нужных слов
        public string CollectTextFromFile(string text)
        {
            // Разбиваем текст на слова, используя пробелы и знаки препинания как разделители
            char[] delimiters = new char[] { ' ', '.', ',', '!', '?', ';', ':', '-', '\r', '\n', '\t' };
            string[] words = text.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

            List<string> result = new List<string>();

            foreach (string word in words)
            {
                // Проверяем, содержит ли слово букву 'b' (латинскую, в любом регистре)
                if (word.Contains("b") || word.Contains("B"))
                {
                    result.Add(word);
                }
            }

            // Объединяем найденные слова обратно в строку через пробел
            return string.Join(" ", result);
        }
    }
}