using Tyuiu.PlotnikovIA.Sprint6.Task2.V20.Lib;

namespace Tyuiu.PlotnikovIA.Sprint6.Task2.V20.Test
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

            // Проверяем размер массива
            Assert.AreEqual(11, res.Length);

            // Проверяем x = -5
            Assert.AreEqual(11.67, res[0]);

            // Проверяем x = 0
            Assert.AreEqual(0, res[5]);

            // Проверяем x = 5
            Assert.AreEqual(-8.24, res[10]);
        }
    }
}