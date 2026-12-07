using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.YampolskiiMO.Sprint6.Task6.V6.Lib;

public class DataService : ISprint6Task6V6
{
    public string CollectTextFromFile(string path) => CollectWords(File.ReadAllText(path));

    public string CollectWords(string text)
    {
        return string.Join(" ", text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .Where(word => word.Contains('b')));
    }
}
