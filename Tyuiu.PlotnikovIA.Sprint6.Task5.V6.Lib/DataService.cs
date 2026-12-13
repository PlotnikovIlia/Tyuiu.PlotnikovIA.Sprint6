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
            string[] lines = File.ReadAllLines(path);
            List<double> filteredNumbers = new List<double>();

            foreach (string line in lines)
            {
                // ВАЖНО: Разбиваем ТОЛЬКО по пробелам и табам, не трогая запятые!
                string[] tokens = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string token in tokens)
                {
                    // Заменяем запятую на точку для корректного парсинга (например, "-12,0" -> "-12.0")
                    string normalized = token.Replace(",", ".");

                    if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
                    {
                        // Проверяем кратность 3
                        if (Math.Abs(val % 3) < 1e-6)
                        {
                            filteredNumbers.Add(Math.Round(val, 3));
                        }
                    }
                }
            }

            return filteredNumbers.ToArray();
        }
    }
}