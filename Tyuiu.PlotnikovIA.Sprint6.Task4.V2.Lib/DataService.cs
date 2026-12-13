using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.PlotnikovIA.Sprint6.Task4.V2.Lib
{
    public class DataService : ISprint6Task4V2
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] result = new double[stopValue - startValue + 1];
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = x - 0.7;
                double y;

                // Проверка деления на ноль
                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    // Формула: cos(x) / (x - 0.7) - sin(x) * 12x + 2
                    y = (Math.Cos(x) / denominator) - (Math.Sin(x) * 12 * x) + 2;
                }

                // Округление до 2 знаков
                result[index] = Math.Round(y, 2);
                index++;
            }

            return result;
        }
    }
}