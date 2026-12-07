using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.YampolskiiMO.Sprint6.Task0.V6.Lib;

public class DataService : ISprint6Task0V6
{
    public double Calculate(int x)
    {
        double value = x;
        return Math.Round(value / Math.Sqrt(value * value + value), 3);
    }
}
