using Tyuiu.MakeenkovMS.Sprint5.Task7.V13.Lib;

namespace Tyuiu.MakeenkovMS.Sprint5.Task7.V13.Test;

[TestClass]
public class DataServiceTest
{
    [TestMethod]
    public void CheckedLoadDataAndSaveValid()
    {
        string inPath = Path.Combine(Path.GetTempPath(), "InPutDataFileTask7V13.txt");
        File.WriteAllText(inPath, "Привет, Мир! Это моя первая программа.");

        var ds = new DataService();
        string outPath = ds.LoadDataAndSave(inPath);

        Assert.AreEqual("Привет, Мир! Это моя первая программа.", File.ReadAllText(outPath));
    }
}
