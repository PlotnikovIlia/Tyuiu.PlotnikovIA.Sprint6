using Tyuiu.PlotnikovIA.Sprint6.Task3.V17.Lib;

namespace Tyuiu.PlotnikovIA.Sprint6.Task3.V17.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[,]
            {
                { 22,  32, -16,  24,  27 },
                {  3, -20,  24, -20,  25 },
                { 21,  17,  -8, -19,  17 },
                {  8,  22,  28,  27,  19 },
                { 11,  20,  12,  27,  29 }
            };

            int[,] res = ds.Calculate(matrix);

            // Проверяем 4-й столбец (индекс 3)
            Assert.AreEqual(-20, res[0, 3]);
            Assert.AreEqual(-19, res[1, 3]);
            Assert.AreEqual(24, res[2, 3]);
            Assert.AreEqual(27, res[3, 3]);
            Assert.AreEqual(27, res[4, 3]);

            // Проверяем, что остальные элементы не изменились (например, 0-й столбец)
            Assert.AreEqual(22, res[0, 0]);
            Assert.AreEqual(3, res[1, 0]);
        }
    }
}