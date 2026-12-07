using Tyuiu.YampolskiiMO.Sprint6.Task0.V6.Lib;

namespace Tyuiu.YampolskiiMO.Sprint6.Task0.V6.Test;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    [DataRow(3, 0.866)]
    [DataRow(1, 0.707)]
    [DataRow(-3, -1.225)]
    public void Calculate_ReturnsRoundedExpression(int x, double expected)
    {
        Assert.AreEqual(expected, new DataService().Calculate(x), 0.000001);
    }
}
