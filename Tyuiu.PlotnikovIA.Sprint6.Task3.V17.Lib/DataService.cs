using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.PlotnikovIA.Sprint6.Task3.V17.Lib
{
    public class DataService : ISprint6Task3V17
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);

            // Извлекаем 4-й столбец (индекс 3) во временный массив
            int[] column = new int[rows];
            for (int i = 0; i < rows; i++)
            {
                column[i] = matrix[i, 3];
            }

            // Сортируем временный массив по возрастанию
            Array.Sort(column);

            // Возвращаем отсортированные значения обратно в матрицу
            for (int i = 0; i < rows; i++)
            {
                matrix[i, 3] = column[i];
            }

            return matrix;
        }
    }
}