using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.PlotnikovIA.Sprint6.Task1.V21.Lib
{
    public class DataService : ISprint6Task1V21
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            // Размер массива зависит от диапазона
            double[] result = new double[stopValue - startValue + 1];
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 2 - 2 * x;
                double y;

                // Проверка деления на ноль
                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    // Вычисление функции
                    y = Math.Cos(x) + (Math.Sin(x) / denominator) - 4 * x;
                }

                // Округление до 2 знаков
                result[index] = Math.Round(y, 2);
                index++;
            }

            return result;
        }
    }
}
