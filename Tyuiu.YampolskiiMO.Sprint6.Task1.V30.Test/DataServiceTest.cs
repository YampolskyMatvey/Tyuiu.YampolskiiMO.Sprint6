using Tyuiu.YampolskiiMO.Sprint6.Task1.V30.Lib;

namespace Tyuiu.YampolskiiMO.Sprint6.Task1.V30.Test;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void ValidResult()
    {
        double[] expected = [-32.26, -27.50, -22.80, -17.95, -12.97, -9.00, -0.31, 3.77, 8.57, 13.42, 18.28];
        CollectionAssert.AreEqual(expected, new DataService().GetMassFunction(-5, 5));
    }
}
