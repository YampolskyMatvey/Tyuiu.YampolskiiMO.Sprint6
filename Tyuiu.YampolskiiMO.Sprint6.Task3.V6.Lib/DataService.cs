using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.YampolskiiMO.Sprint6.Task3.V6.Lib;

public class DataService : ISprint6Task3V6
{
    public int[,] Calculate(int[,] matrix)
    {
        int[,] result = (int[,])matrix.Clone();
        if (result.GetLength(0) > 2)
        {
            for (int col = 0; col < result.GetLength(1); col++)
            {
                if (result[2, col] % 2 == 0)
                    result[2, col] = 0;
            }
        }

        return result;
    }
}
