using Tyuiu.MakeenkovMS.Sprint5.Task2.V25.Lib;

namespace Tyuiu.MakeenkovMS.Sprint5.Task2.V25.Test;

[TestClass]
public class DataServiceTest
{
    [TestMethod]
    public void CheckedSaveToFileDataValid()
    {
        int[,] matrix =
        {
            { 4, 8, 5 },
            { 1, 4, 2 },
            { 4, 9, 9 }
        };

        var ds = new DataService();
        string path = ds.SaveToFileTextData(matrix);

        Assert.IsTrue(File.Exists(path));

        string actual = File.ReadAllText(path);
        string expected = "4;8;0\r\n0;4;2\r\n4;0;0";
        Assert.AreEqual(expected.Replace("\r\n", "\n"), actual.Replace("\r\n", "\n"));
    }
}