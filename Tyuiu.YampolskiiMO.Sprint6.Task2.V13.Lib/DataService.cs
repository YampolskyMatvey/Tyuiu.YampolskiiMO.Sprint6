using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.YampolskiiMO.Sprint6.Task2.V13.Lib;

public class DataService : ISprint6Task2V13
{
    public double[] GetMassFunction(int startValue, int stopValue)
    {
        if (startValue > stopValue)
            return [];

        double[] values = new double[checked(stopValue - startValue + 1)];
        for (int i = 0; i < values.Length; i++)
        {
            double x = startValue + i;
            values[i] = Math.Round(Math.Sin(x) + 2L * (startValue + i) / 3 - Math.Cos(x) * 4 * x, 2);
        }

        return values;
    }
}
