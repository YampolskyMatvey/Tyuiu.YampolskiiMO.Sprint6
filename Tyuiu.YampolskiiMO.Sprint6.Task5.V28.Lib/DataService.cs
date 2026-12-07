using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.YampolskiiMO.Sprint6.Task5.V28.Lib;

public class DataService : ISprint6Task5V28
{
    public double[] LoadFromDataFile(string path) =>
        ReadValues(path).Where(value => value < 10).Select(value => Math.Round(value, 3)).ToArray();

    public double[] ReadValues(string path)
    {
        return File.ReadLines(path)
            .SelectMany(line => line.Split([';', ' ', '\t'], StringSplitOptions.RemoveEmptyEntries))
            .SelectMany(field => field.Contains('.') || field.Count(c => c == ',') > 1
                ? field.Split(',', StringSplitOptions.RemoveEmptyEntries)
                : new[] { field.Replace(',', '.') })
            .Select(field => double.Parse(field, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture))
            .ToArray();
    }
}
