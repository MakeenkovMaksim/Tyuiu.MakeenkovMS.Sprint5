using Tyuiu.MakeenkovMS.Sprint5.Task3.V29.Lib;

namespace Tyuiu.MakeenkovMS.Sprint5.Task3.V29.Test;

[TestClass]
public class DataServiceTest
{
    [TestMethod]
    public void CheckedSaveToFileDataValid()
    {
        int x = 3;
        var ds = new DataService();
        string path = ds.SaveToFileTextData(x);

        Assert.IsTrue(File.Exists(path));

        double actual;
        using (BinaryReader reader = new BinaryReader(File.Open(path, FileMode.Open)))
        {
            actual = reader.ReadDouble();
        }

        Assert.AreEqual(64, actual);
    }
}
