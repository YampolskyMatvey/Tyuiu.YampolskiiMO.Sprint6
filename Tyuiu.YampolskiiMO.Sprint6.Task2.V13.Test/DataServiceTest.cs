using Tyuiu.YampolskiiMO.Sprint6.Task2.V13.Lib;

namespace Tyuiu.YampolskiiMO.Sprint6.Task2.V13.Test;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void ValidResult()
    {
        double[] expected = [3.30, -12.37, -14.02, -5.57, 0.65, 0.00, -0.65, 5.57, 14.02, 12.37, -3.30];
        CollectionAssert.AreEqual(expected, new DataService().GetMassFunction(-5, 5));
    }
}
