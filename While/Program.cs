using System;
using System.Text;

namespace While
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Введіть натуральне число n: ");
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine($"\nTask A result: {CalculateA(n)}");
            Console.WriteLine($"Task B result: {CalculateB(n)}");
            Console.WriteLine($"Task C result: {CalculateC(n)}");
        }

        static double CalculateA(int n)
        {
            double sum = 0;
            for (int i = 1; i <= n; i++)
            {
                sum += Math.Pow(-1, i) / (2 * i + 1);
            }
            return sum;
        }

        static double CalculateB(int n)
        {
            double sum = 0;
            for (int i = 1; i <= n; i++)
            {
                sum += 1 + 1.0 / (i * i);
            }
            return sum;
        }

        static double CalculateC(int n)
        {
            double sum = 0;
            double factorial = 1;

            for (int i = 1; i <= n; i++)
            {
                factorial *= i;
                sum += factorial;
            }
            return sum;
        }
    }
}