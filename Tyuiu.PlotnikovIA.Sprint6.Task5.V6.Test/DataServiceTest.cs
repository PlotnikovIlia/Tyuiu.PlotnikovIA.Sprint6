using Tyuiu.PlotnikovIA.Sprint6.Task5.V6.Lib;
using System.IO;

namespace Tyuiu.PlotnikovIA.Sprint6.Task5.V6.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();

            // Создаем временный файл для теста
            string tempPath = Path.GetTempFileName();
            // Записываем числа: 1.5, 6, 9.33, 12, 15, 19.5, 21
            // Кратные 3: 6, 12, 15, 21
            File.WriteAllText(tempPath, "1.5 6 9.33 12 15 19.5 21");

            double[] res = ds.LoadFromDataFile(tempPath);

            // Ожидаемый массив
            double[] expected = { 6, 12, 15, 21 };

            CollectionAssert.AreEqual(expected, res);

            File.Delete(tempPath);
        }
    }
}