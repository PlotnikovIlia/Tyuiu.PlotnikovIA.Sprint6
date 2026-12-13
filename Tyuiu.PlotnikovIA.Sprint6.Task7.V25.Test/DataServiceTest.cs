using Tyuiu.PlotnikovIA.Sprint6.Task7.V25.Lib;

namespace Tyuiu.PlotnikovIA.Sprint6.Task7.V25.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestGetMatrix()
        {
            string path = Path.Combine(Path.GetTempPath(), "InPutFileTask7V25_test.csv");
            // 7 столбцов. В 7-м (последнем): 10, 7, 0, 15
            File.WriteAllText(path, "1;2;3;4;5;6;10\r\n1;2;3;4;5;6;7\r\n1;2;3;4;5;6;0\r\n1;2;3;4;5;6;15\r\n");

            DataService ds = new DataService();
            int[,] res = ds.GetMatrix(path);

            // 10 кратно 5 -> 2
            // 7 не кратно 5 -> 7
            // 0 кратно 5 -> 2
            // 15 кратно 5 -> 2
            int[,] wait = new int[,]
            {
                { 1, 2, 3, 4, 5, 6, 2 },
                { 1, 2, 3, 4, 5, 6, 7 },
                { 1, 2, 3, 4, 5, 6, 2 },
                { 1, 2, 3, 4, 5, 6, 2 }
            };

            CollectionAssert.AreEqual(wait, res);
            File.Delete(path);
        }
    }
}