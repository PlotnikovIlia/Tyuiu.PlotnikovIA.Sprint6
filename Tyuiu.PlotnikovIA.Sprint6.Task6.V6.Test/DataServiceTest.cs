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

            // Создаем временный файл для теста
            string tempPath = Path.GetTempFileName();
            string input = "YebQ some text HbJcPW and cat";
            File.WriteAllText(tempPath, input);

            // Вызываем метод, передавая путь к файлу
            string res = ds.CollectTextFromFile(tempPath);

            // Слова с 'b'/'B': YebQ, HbJcPW
            string expected = "YebQ HbJcPW";

            Assert.AreEqual(expected, res);

            // Удаляем временный файл
            File.Delete(tempPath);
        }
    }
}