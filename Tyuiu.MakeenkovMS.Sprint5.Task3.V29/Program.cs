using Tyuiu.MakeenkovMS.Sprint5.Task3.V29.Lib;

namespace Tyuiu.MakeenkovMS.Sprint5.Task3.V29
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #5 | Выполнил: Макеенков М. С. | ПИНб-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Потоковый метод записи данных в бинарный файл                     *");
            Console.WriteLine("* Задание #3                                                              *");
            Console.WriteLine("* Вариант #29                                                             *");
            Console.WriteLine("* Выполнил: Макеенков Максим Сергеевич | ПИНб-26-1                       *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дано выражение F(x) = x^3 + 2x^2 + 5x + 4, вычислить его значение при  *");
            Console.WriteLine("* x = 3, результат сохранить в бинарный файл OutPutFileTask3.bin и        *");
            Console.WriteLine("* вывести на консоль. Округлить до трёх знаков после запятой.            *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            int x = 3;
            Console.WriteLine($"x = {x}");

            Console.WriteLine();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            DataService ds = new DataService();
            string resPath = ds.SaveToFileData(x);

            double valueFromFile;
            using (BinaryReader reader = new BinaryReader(File.Open(resPath, FileMode.Open)))
            {
                valueFromFile = reader.ReadDouble();
            }

            Console.WriteLine($"Файл сохранён: {resPath}");
            Console.WriteLine($"Значение из файла: {valueFromFile}");
            Console.ReadKey();
        }
    }
}