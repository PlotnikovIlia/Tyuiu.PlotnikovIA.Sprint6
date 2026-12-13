using Tyuiu.PlotnikovIA.Sprint6.Task6.V6.Lib;
using System.IO;

namespace Tyuiu.PlotnikovIA.Sprint6.Task6.V6.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();

            string tempPath = Path.GetTempFileName();
            // Слова с маленькой 'b': YebQ, HbJcPW
            // Слова с большой 'B': BV, ltxrhBXm (должны быть отброшены)
            string input = "YebQ BV ltxrhBXm HbJcPW wUdVEuNB";
            File.WriteAllText(tempPath, input);

            string res = ds.CollectTextFromFile(tempPath);

            string expected = "YebQ HbJcPW";

            Assert.AreEqual(expected, res);

            File.Delete(tempPath);
        }
    }
}