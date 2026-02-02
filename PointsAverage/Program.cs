using System;
using System.Text;

namespace PointsAverage
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Перевірка допуску до екзамену");

            double sum = 0;
            for (int i = 1; i <= 5; i++)
            {
                Console.Write($"Введіть оцінку {i}: ");
                sum += double.Parse(Console.ReadLine());
            }

            double average = sum / 5;
            Console.WriteLine($"Середній бал: {average}");

            if (average >= 50)
            {
                Console.WriteLine("Студент допущений до екзамену.");
            }
            else
            {
                Console.WriteLine("Студент НЕ допущений до екзамену.");
            }
        }
    }
}