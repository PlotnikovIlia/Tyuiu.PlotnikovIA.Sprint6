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
                string[] tokens = line.Split(new char[] { ' ', '\t', ';', ',' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string token in tokens)
                {
                    if (double.TryParse(token, NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
                    {
                        // ВАЖНО: Сначала проверяем кратность 3 у исходного значения (с учетом погрешности double)
                        if (Math.Abs(val % 3) < 1e-6)
                        {
                            // И только потом округляем до 3 знаков для вывода
                            filteredNumbers.Add(Math.Round(val, 3));
                        }
                    }
                }
            }

            return filteredNumbers.ToArray();
        }
    }
}