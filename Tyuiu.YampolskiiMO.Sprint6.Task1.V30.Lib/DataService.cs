using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.YampolskiiMO.Sprint6.Task1.V30.Lib;

public class DataService : ISprint6Task1V30
{
    public double[] GetMassFunction(int startValue, int stopValue)
    {
        if (startValue > stopValue)
            return [];

        double[] values = new double[checked(stopValue - startValue + 1)];
        for (int i = 0; i < values.Length; i++)
        {
            double x = startValue + i;
            double denominator = Math.Cos(x) - 2 * x;
            values[i] = denominator == 0 ? 0 : Math.Round((2 * x - 3) / denominator + 5 * x - 6, 2);
        }

        return values;
    }
}
