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

            return matrix;
        }

        public int[,] LoadMatrix1(string path)
        {
            return LoadMatrix(path);
        }

        // Изменяем 7-й столбец (индекс 6)
        public int[,] ReplaceSeventhColumn(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            int[,] result = (int[,])matrix.Clone();

            // Проверяем, что столбцов хотя бы 7 (индекс от 0 до 6)
            if (columns > 6)
            {
                for (int i = 0; i < rows; i++)
                {
                    // Если элемент в 7-м столбце кратен 5
                    if (result[i, 6] % 5 == 0)
                    {
                        result[i, 6] = 2;
                    }
                }
            }

            return result;
        }

        public int[,] GetMatrix(string path)
        {
            return ReplaceSeventhColumn(LoadMatrix(path));
        }
    }
}