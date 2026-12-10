using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MakeenkovMS.Sprint5.Task6.V18.Lib;

public class DataService : ISprint5Task6V18
{
    public int LoadFromDataFile(string path)
    {
        string content = File.ReadAllText(path);
        string[] tokens = content.Split(
            new[] { ' ', '\t', '\r', '\n' },
            StringSplitOptions.RemoveEmptyEntries);

        int count = 0;

        foreach (string token in tokens)
        {
            if (int.TryParse(token, out int number) && Math.Abs(number) < 10)
            {
                count++;
            }
        }

        return count;
    }
}