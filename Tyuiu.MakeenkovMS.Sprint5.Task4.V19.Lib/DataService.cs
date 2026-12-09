using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MakeenkovMS.Sprint5.Task4.V19.Lib;

public class DataService : ISprint5Task4V19
{
    public double LoadFromDataFile(string path)
    {
        string raw = File.ReadAllText(path).Trim();
        double x = double.Parse(raw.Replace(',', '.'), CultureInfo.InvariantCulture);

        double res = Math.Pow(x / Math.Cos(x), 2);
        return Math.Round(res, 3);
    }
}