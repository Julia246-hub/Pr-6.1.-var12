using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            FileStream f = new FileStream("F.txt", FileMode.Create, FileAccess.Write);

            Console.WriteLine("Введите 10 символов подряд:");
            string input = Console.ReadLine();

            // Если ввели меньше 10 — дополним пробелами, если больше — обрежем
            if (input.Length < 10)
                input = input.PadRight(10, ' ');
            else if (input.Length > 10)
                input = input.Substring(0, 10);

            // Запись в файл
            for (int i = 0; i < 10; i++)
                f.WriteByte((byte)input[i]);
            f.Close();

            // Подсчёт символов до '*'
            f = new FileStream("F.txt", FileMode.Open, FileAccess.Read);
            int count = 0, current;
            bool starFound = false;

            while ((current = f.ReadByte()) != -1)
            {
                if (current == '*')
                {
                    starFound = true;
                    break;
                }
                count++;
            }
            f.Close();

            // Вывод содержимого файла
            Console.Write("\nСодержимое файла F: ");
            f = new FileStream("F.txt", FileMode.Open, FileAccess.Read);
            int b;
            while ((b = f.ReadByte()) != -1)
                Console.Write((char)b);
            Console.WriteLine();
            f.Close();

            if (starFound)
                Console.WriteLine($"Количество символов до '*': {count}");
            else
                Console.WriteLine("Символ '*' не найден.");
        }
        catch (Exception e)
        {
            Console.WriteLine("Ошибка: " + e.Message);
        }
    }
}