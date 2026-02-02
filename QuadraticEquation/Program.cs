using System;
using System.Text;

namespace QuadraticEquation
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Розв'язання квадратного рівняння");

            Console.Write("Введіть a: ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Введіть b: ");
            double b = double.Parse(Console.ReadLine());

            Console.Write("Введіть c: ");
            double c = double.Parse(Console.ReadLine());

            double D = b * b - 4 * a * c;

            if (D > 0)
            {
                double x1 = (-b + Math.Sqrt(D)) / (2 * a);
                double x2 = (-b - Math.Sqrt(D)) / (2 * a);
                Console.WriteLine($"Рівняння має два корені: x1 = {x1}, x2 = {x2}");
            }
            else if (D == 0)
            {
                double x = -b / (2 * a);
                Console.WriteLine($"Рівняння має один корінь: x = {x}");
            }
            else
            {
                Console.WriteLine("Рівняння не має дійсних коренів (Дискримінант < 0)");
            }
        }
    }
}