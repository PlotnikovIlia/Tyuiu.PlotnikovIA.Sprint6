using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.PlotnikovIA.Sprint6.Task0.V8.Lib
{
    public class DataService : ISprint6Task0V8
    {
        public double Calculate(int x)
        {
            // Формула: (2x^2 - 1) / sqrt(x^2 - 2)
            return Math.Round((2 * Math.Pow(x, 2) - 1) / Math.Sqrt(Math.Pow(x, 2) - 2), 3);
        }
    }
}