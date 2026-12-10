using Tyuiu.MakeenkovMS.Sprint5.Task6.V18.Lib;

namespace Tyuiu.MakeenkovMS.Sprint5.Task6.V18.Test;

[TestClass]
public class DataServiceTest
{
    [TestMethod]
    public void CheckedLoadFromDataFileValid()
    {
        string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask6V18_Test.txt");
        File.WriteAllText(path, "1 привет 12 км 4 раза 543 вычисления");

        var ds = new DataService();
        int actual = ds.LoadFromDataFile(path);

        Assert.AreEqual(2, actual);
    }
}