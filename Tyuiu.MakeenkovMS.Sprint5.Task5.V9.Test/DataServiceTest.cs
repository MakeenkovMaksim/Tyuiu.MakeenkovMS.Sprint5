using Tyuiu.MakeenkovMS.Sprint5.Task5.V9.Lib;

namespace Tyuiu.MakeenkovMS.Sprint5.Task5.V9.Test;

[TestClass]
public class DataServiceTest
{
    [TestMethod]
    public void CheckedLoadFromDataFileValid()
    {
        string tempPath = Path.Combine(Path.GetTempPath(), "InPutDataFileTask5V9_Test.txt");
        File.WriteAllText(tempPath, "12.45 8 -3 19.999 15 4.1");

        var ds = new DataService();
        double actual = ds.LoadFromDataFile(tempPath);

        Assert.AreEqual(15, actual);
    }
}