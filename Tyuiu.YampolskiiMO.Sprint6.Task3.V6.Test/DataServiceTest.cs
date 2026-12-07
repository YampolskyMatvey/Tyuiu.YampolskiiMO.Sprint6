using Tyuiu.YampolskiiMO.Sprint6.Task3.V6.Lib;

namespace Tyuiu.YampolskiiMO.Sprint6.Task3.V6.Test;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void ValidResult()
    {
        int[,] source = { { -2, -10, -8, 11, 1 }, { -15, -9, -4, -15, 18 }, { -15, 12, 7, 6, 9 },
        { -14, -10, 10, 18, -5 }, { -1, 7, -19, -19, -4 } };
        int[,] result = new DataService().Calculate(source);
        CollectionAssert.AreEqual(new[] { -15, 0, 7, 0, 9 },
            Enumerable.Range(0, 5).Select(col => result[2, col]).ToArray());
        Assert.AreEqual(-10, result[0, 1]);
        Assert.AreEqual(12, source[2, 1]);
    }
}
