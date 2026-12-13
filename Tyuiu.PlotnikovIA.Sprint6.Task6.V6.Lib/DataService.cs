using System;
using System.Collections.Generic;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.PlotnikovIA.Sprint6.Task6.V6.Lib
{
    public class DataService : ISprint6Task6V6
    {
        // Точное имя метода из интерфейса
        public string CollectTextFromFile(string path)
        {
            // Читаем текст из файла по указанному пути
            string text = File.ReadAllText(path);

            // Разбиваем текст на слова по пробелам и знакам препинания
            char[] delimiters = new char[] { ' ', '.', ',', '!', '?', ';', ':', '-', '\r', '\n', '\t' };
            string[] words = text.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

            List<string> result = new List<string>();

            foreach (string word in words)
            {
                // Проверяем наличие 'b' или 'B'
                if (word.Contains("b") || word.Contains("B"))
                {
                    result.Add(word);
                }
            }

            // Склеиваем найденные слова через пробел
            return string.Join(" ", result);
        }
    }
}