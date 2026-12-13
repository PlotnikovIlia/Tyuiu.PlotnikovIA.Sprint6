using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.PlotnikovIA.Sprint6.Task5.V6.Lib
{
    public class DataService : ISprint6Task5V6
    {
        public double[] LoadFromDataFile(string path)
        {
            // Читаем все строки из файла
            string[] lines = File.ReadAllLines(path);
            List<double> filteredNumbers = new List<double>();

            foreach (string line in lines)
            {
                // Разбиваем строку на отдельные числа (по пробелам, запятым, точкам с запятой)
                string[] tokens = line.Split(new char[] { ' ', '\t', ';', ',' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string token in tokens)
                {
                    // Парсим число (с учетом возможной запятой)
                    if (double.TryParse(token, NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
                    {
                        // Округляем до 3 знаков
                        val = Math.Round(val, 3);

                        // Проверяем кратность 3 (остаток от деления на 3 равен 0)
                        if (val % 3 == 0)
                        {
                            filteredNumbers.Add(val);
                        }
                    }
                }
            }

            return filteredNumbers.ToArray();
        }
    }
}
