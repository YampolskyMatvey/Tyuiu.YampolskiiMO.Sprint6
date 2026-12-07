using Tyuiu.YampolskiiMO.Sprint6.Task5.V28.Lib;

namespace Tyuiu.YampolskiiMO.Sprint6.Task5.V28.Test;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void ValidResult()
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "10\n9.4321; -2\n12\n9,87654");
            CollectionAssert.AreEqual(new double[] { 9.432, -2, 9.877 }, new DataService().LoadFromDataFile(path));
        }
        finally
        {
            File.Delete(path);
        }
    }
}
