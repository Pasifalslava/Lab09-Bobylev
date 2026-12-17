using System;

class Program
{
    static void Main()
    {
        int count = 0;

        for (int i = 1; i <= 50; i++)
        {
            if (i % 5 == 0)
            {
                count++;
            }
        }

        Console.WriteLine($"Количество чисел: {count}");
    }
}
