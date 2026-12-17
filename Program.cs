using System;

class Program
{
    static void Main()
    {
        int sum = 0;

        for (int i = 1; i <= 20; i++)
        {
            if (i % 2 == 0)
            {
                sum += i;
            }
        }

        Console.WriteLine($"Сумма чётных чисел от 1 до 20: {sum}");
    }
}
