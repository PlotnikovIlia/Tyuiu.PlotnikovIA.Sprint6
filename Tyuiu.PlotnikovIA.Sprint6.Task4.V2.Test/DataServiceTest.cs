using Tyuiu.PlotnikovIA.Sprint6.Task4.V2.Lib;

namespace Tyuiu.PlotnikovIA.Sprint6.Task4.V2.Test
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

            Assert.AreEqual(11, res.Length);

            // x = -5
            Assert.AreEqual(59.49, res[0]);

            // x = 0
            Assert.AreEqual(0.57, res[5]);

            // x = 5
            Assert.AreEqual(59.60, res[10]);
        }
    }
}