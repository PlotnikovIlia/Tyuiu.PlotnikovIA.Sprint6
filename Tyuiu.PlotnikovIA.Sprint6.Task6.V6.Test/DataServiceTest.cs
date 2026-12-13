using Tyuiu.PlotnikovIA.Sprint6.Task6.V6.Lib;

namespace Tyuiu.PlotnikovIA.Sprint6.Task6.V6.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();

            string input = "Big bear and small bird. Ball, table, cat!";
            // Слова с 'b': Big, bear, bird, Ball, table
            string expected = "Big bear bird Ball table";

            string res = ds.CollectTextFromFile(input);

            Assert.AreEqual(expected, res);
        }
    }
}