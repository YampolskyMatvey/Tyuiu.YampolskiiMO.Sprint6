using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.YampolskiiMO.Sprint6.Task7.V24.Lib;

public class DataService : ISprint6Task7V24
{
    public int[,] GetMatrix(string path) => UpdateMatrix(ReadMatrix(path));

    public int[,] ReadMatrix(string path)
    {
        int[][] rows = File.ReadLines(path)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(line => line.Trim().TrimEnd(';', ',').Split(
                [';', ',', ' ', '\t'], StringSplitOptions.RemoveEmptyEntries)
                .Select(value => int.Parse(value, System.Globalization.CultureInfo.InvariantCulture)).ToArray())
            .ToArray();

        int columns = rows.Length == 0 ? 0 : rows[0].Length;
        if (rows.Any(row => row.Length != columns))
            throw new FormatException("Все строки матрицы должны содержать одинаковое число значений.");

        int[,] matrix = new int[rows.Length, columns];
        for (int row = 0; row < rows.Length; row++)
        {
            for (int col = 0; col < columns; col++)
                matrix[row, col] = rows[row][col];
        }

        return matrix;
    }

    public int[,] UpdateMatrix(int[,] source)
    {
        int[,] result = (int[,])source.Clone();
        if (result.GetLength(0) > 1)
        {
            for (int col = 0; col < result.GetLength(1); col++)
            {
                if (result[1, col] % 2 == 0)
                    result[1, col] = 1;
            }
        }

        return result;
    }
}
