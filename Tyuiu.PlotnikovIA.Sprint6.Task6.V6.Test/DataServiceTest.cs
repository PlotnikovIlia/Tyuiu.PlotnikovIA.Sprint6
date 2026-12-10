using Tyuiu.PlotnikovIA.Sprint6.Task6.V11.Lib;

namespace Tyuiu.PlotnikovIA.Sprint6.Task5.V22.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            string Dir = "C:\\DataSprint6";
            string path = Path.Combine(Dir, "InPutDataFileTask6V11.txt");

            string res = ds.CollectTextFromFile(path);
            string ans = "btwMCZUcB" + Environment.NewLine +
                "PADUsjhlu" + Environment.NewLine +
                "JmjQKHd" + Environment.NewLine + 
                "TMRyztkPxzEVkcarVMlQ" + Environment.NewLine +
                "EUWCvEgL";

            Assert.AreEqual(ans, res);
        }
    }
}
