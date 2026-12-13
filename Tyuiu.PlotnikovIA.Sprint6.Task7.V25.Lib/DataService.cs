using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.PlotnikovIA.Sprint6.Task7.V25.Lib
{
    public class DataService : ISprint6Task7V25
    {
        public int[,] LoadMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path)
                                 .Where(l => !string.IsNullOrWhiteSpace(l))
                                 .ToArray();

            int rows = lines.Length;
            int columns = 0;
            string[][] parts = new string[rows][];

            for (int i = 0; i < rows; i++)
            {
                parts[i] = lines[i].Split(new char[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts[i].Length > columns)
                    columns = parts[i].Length;
            }

            int[,] matrix = new int[rows, columns];

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < parts[i].Length; j++)
                    matrix[i, j] = Convert.ToInt32(parts[i][j].Trim());

            // СРАЗУ ПРИМЕНЯЕМ ЛОГИКУ ЗАМЕНЫ В 7-М СТОЛБЦЕ
            if (columns > 6)
            {
                for (int i = 0; i < rows; i++)
                {
                    // Если элемент в 7-м столбце (индекс 6) кратен 5
                    if (matrix[i, 6] % 5 == 0)
                    {
                        matrix[i, 6] = 2;
                    }
                }
            }

            return matrix;
        }

        // Оставляем вспомогательные методы, чтобы не ломать интерфейс, 
        // но теперь они возвращают уже обработанные данные
        public int[,] LoadMatrix1(string path)
        {
            return LoadMatrix(path); // Теперь этот метод тоже возвращает измененную матрицу
        }

        public int[,] GetMatrix(string path)
        {
            return LoadMatrix(path);
        }
    }
}