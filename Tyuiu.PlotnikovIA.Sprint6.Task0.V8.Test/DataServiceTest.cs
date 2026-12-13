using Tyuiu.PlotnikovIA.Sprint6.Task0.V8.Lib;

namespace Tyuiu.PlotnikovIA.Sprint6.Task0.V8.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();
            double res = ds.Calculate(3);
            double ans = 6.425; // 17 / sqrt(7) = 6.42539...
            Assert.AreEqual(ans, res);
        }
    }
}
