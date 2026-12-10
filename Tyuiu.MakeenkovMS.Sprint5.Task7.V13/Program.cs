using Tyuiu.MakeenkovMS.Sprint5.Task7.V13.Lib;

namespace Tyuiu.MakeenkovMS.Sprint5.Task7.V13;

internal class Program
{
    static void Main(string[] args)
    {
        Console.Title = "Спринт #5 | Выполнил: Макеенков М. С. | ПИНб-26-1";

        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #5                                                               *");
        Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринту                 *");
        Console.WriteLine("* Задание #7                                                              *");
        Console.WriteLine("* Вариант #13                                                             *");
        Console.WriteLine("* Выполнил: Макеенков Максим Сергеевич | ПИНб-26-1                       *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* УСЛОВИЕ:                                                                *");
        Console.WriteLine("* Удалить все строчные латинские буквы из файла и сохранить результат в    *");
        Console.WriteLine("* OutPutDataFileTask7V13.txt.                                             *");
        Console.WriteLine("***************************************************************************");

        string path = Path.Combine(@"C:\DataSprint5", "InPutDataFileTask7V13.txt");
        DataService ds = new DataService();
        string outPath = ds.LoadDataAndSave(path);

        Console.WriteLine($"Результат сохранён: {outPath}");
        Console.ReadKey();
    }
}