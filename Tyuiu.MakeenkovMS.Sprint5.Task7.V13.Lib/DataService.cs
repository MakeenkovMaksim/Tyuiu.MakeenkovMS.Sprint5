using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MakeenkovMS.Sprint5.Task7.V13.Lib;

public class DataService : ISprint5Task7V13
{
    public string LoadDataAndSave(string path)
    {
        string text = File.ReadAllText(path);
        string result = new string(text.Where(c => c < 'a' || c > 'z').ToArray());

        string outPath = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V13.txt");
        File.WriteAllText(outPath, result);
        return outPath;
    }
}