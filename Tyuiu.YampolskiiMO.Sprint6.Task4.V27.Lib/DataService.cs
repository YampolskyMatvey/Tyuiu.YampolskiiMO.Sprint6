using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.YampolskiiMO.Sprint6.Task4.V27.Lib;

public class DataService : ISprint6Task4V27
{
    public double[] GetMassFunction(int startValue, int stopValue)
    {
        if (startValue > stopValue)
            return [];

        double[] values = new double[checked(stopValue - startValue + 1)];
        for (int i = 0; i < values.Length; i++)
        {
            double x = startValue + i;
            double cosine = Math.Cos(x);
            values[i] = x == -1 ? 0 : Math.Round(cosine / (x + 1) - cosine * 1.3 + 3 * x, 2);
        }

        return values;
    }
}
