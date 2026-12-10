using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MakeenkovMS.Sprint5.Task5.V9.Lib;

public class DataService : ISprint5Task5V9
{
    public double LoadFromDataFile(string path)
    {
        string raw = File.ReadAllText(path);
        string[] tokens = raw.Split(
            new[] { ' ', '\t', '\r', '\n', ',', ';' },
            StringSplitOptions.RemoveEmptyEntries);

        bool foundInteger = false;
        double maxInteger = double.NegativeInfinity;

        foreach (string token in tokens)
        {
            string normalized = token.Trim().Replace(',', '.');
            if (double.TryParse(
                normalized,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double value))
            {
                if (value % 1 == 0)
                {
                    if (!foundInteger || value > maxInteger)
                    {
                        maxInteger = value;
                        foundInteger = true;
                    }
                }
            }
        }

        if (!foundInteger)
        {
            throw new InvalidOperationException("В файле не найдено ни одного целого числа.");
        }

        return Math.Round(maxInteger, 3);
    }
}