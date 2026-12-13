using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.PlotnikovIA.Sprint6.Task2.V20.Lib
{
    public class DataService : ISprint6Task2V20
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] result = new double[stopValue - startValue + 1];
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = x + 1.2;
                double y;

                // Проверка деления на ноль
                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    // Формула: sin(x) / (x + 1.2) - sin(x) * 2 - 2x
                    y = (Math.Sin(x) / denominator) - (Math.Sin(x) * 2) - (2 * x);
                }

                // Округление до 2 знаков
                result[index] = Math.Round(y, 2);
                index++;
            }

            return result;
        }
    }
}
