using Tyuiu.YampolskiiMO.Sprint6.Task7.V24.Lib;

namespace Tyuiu.YampolskiiMO.Sprint6.Task7.V24.Test;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void ValidResult()
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "2;3;4\n0;-2;5\n6;7;8");
            int[,] result = new DataService().GetMatrix(path);
            CollectionAssert.AreEqual(new[] { 2, 3, 4, 1, 1, 5, 6, 7, 8 }, result.Cast<int>().ToArray());
        }
        finally
        {
            File.Delete(path);
        }
    }
}
