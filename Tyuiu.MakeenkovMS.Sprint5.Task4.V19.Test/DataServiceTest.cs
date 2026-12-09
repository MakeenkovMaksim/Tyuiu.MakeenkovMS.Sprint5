using Tyuiu.MakeenkovMS.Sprint5.Task4.V19.Lib;

namespace Tyuiu.MakeenkovMS.Sprint5.Task4.V19.Test;

[TestClass]
public class DataServiceTest
{
    [TestMethod]
    public void CheckedLoadFromDataFileValid()
    {
        string path = Path.Combine(@"C:\DataSprint5", "InPutDataFileTask4V19.txt");
        var ds = new DataService();
        double actual = ds.LoadFromDataFile(path);

        Assert.AreEqual(8.983, actual);
    }
}