using Tyuiu.PlotnikovIA.Sprint6.Task1.V21.Lib;

namespace Tyuiu.PlotnikovIA.Sprint6.Task1.V21.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();
            int start = -5;
            int stop = 5;

            double[] res = ds.GetMassFunction(start, stop);

            // Проверяем размер массива (от -5 до 5 = 11 элементов)
            Assert.AreEqual(11, res.Length);

            // Проверяем x = -5: cos(-5) + sin(-5)/(2 - 2*(-5)) - 4*(-5) = 20.36
            Assert.AreEqual(20.36, res[0]);

            // Проверяем x = 1 (деление на ноль, ожидаем 0)
            Assert.AreEqual(0, res[6]);

            // Проверяем x = 5: cos(5) + sin(5)/(2 - 2*5) - 4*5 = -19.60
            Assert.AreEqual(-19.60, res[10]);
        }
    }
}
