using Tyuiu.YampolskiiMO.Sprint6.Task6.V6.Lib;

namespace Tyuiu.YampolskiiMO.Sprint6.Task6.V6.Test;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void ValidResult()
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "apple bag\r\ncab  dog\tblue");
            Assert.AreEqual("bag cab blue", new DataService().CollectTextFromFile(path));
        }
        finally
        {
            File.Delete(path);
        }
    }
}
