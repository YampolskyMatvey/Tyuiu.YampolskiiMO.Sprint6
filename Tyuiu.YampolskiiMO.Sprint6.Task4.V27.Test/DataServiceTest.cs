using Tyuiu.YampolskiiMO.Sprint6.Task4.V27.Lib;

namespace Tyuiu.YampolskiiMO.Sprint6.Task4.V27.Test;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void ValidResult()
    {
        double[] expected = [-15.44, -10.93, -7.22, -5.04, 0.00, -0.30, 2.57, 6.40, 10.04, 12.72, 14.68];
        CollectionAssert.AreEqual(expected, new DataService().GetMassFunction(-5, 5));
    }
}
