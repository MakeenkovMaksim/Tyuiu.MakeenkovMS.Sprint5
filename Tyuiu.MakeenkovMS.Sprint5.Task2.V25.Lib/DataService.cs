using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.MakeenkovMS.Sprint5.Task2.V25.Lib;

public class DataService : ISprint5Task2V25
{
    public string SaveToFileTextData(int[,] matrix)
    {
        string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask2.csv");

        if (File.Exists(path))
        {
            File.Delete(path);
        }

        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        string result = string.Empty;

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                int value = matrix[i, j] % 2 != 0 ? 0 : matrix[i, j];
                result += value;

                if (j < cols - 1)
                {
                    result += ";";
                }
            }

            if (i < rows - 1)
            {
                result += Environment.NewLine;
            }
        }

        File.WriteAllText(path, result);
        return path;
    }
}