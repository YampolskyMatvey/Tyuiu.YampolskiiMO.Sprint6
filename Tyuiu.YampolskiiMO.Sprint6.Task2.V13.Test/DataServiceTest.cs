using Tyuiu.YampolskiiMO.Sprint6.Task2.V13.Lib;

namespace Tyuiu.YampolskiiMO.Sprint6.Task2.V13.Test;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void ValidResult()
    {
        double[] expected = [3.63, -11.70, -14.02, -5.24, 1.32, 0.00, -1.32, 5.24, 14.02, 11.70, -3.63];
        CollectionAssert.AreEqual(expected, new DataService().GetMassFunction(-5, 5));
    }
}
