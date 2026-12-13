using System;
using System.Collections.Generic;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.PlotnikovIA.Sprint6.Task6.V6.Lib
{
    public class DataService : ISprint6Task6V6
    {
        public string CollectTextFromFile(string path)
        {
            string text = File.ReadAllText(path);

            // Разбиваем текст на слова
            char[] delimiters = new char[] { ' ', '.', ',', '!', '?', ';', ':', '-', '\r', '\n', '\t' };
            string[] words = text.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

            List<string> result = new List<string>();

            foreach (string word in words)
            {
                // ВАЖНО: Проверяем только строчную 'b' (без учета 'B')
                if (word.Contains("b"))
                {
                    result.Add(word);
                }
            }

            return string.Join(" ", result);
        }
    }
}