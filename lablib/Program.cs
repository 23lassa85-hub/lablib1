using System;
using MyLib;

namespace lablib
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("введите n"); 
            int n = int.Parse(Console.ReadLine());
            double[] mas = new double[n];

            for (int i = 0; i < n; i++)
            {
                mas[i] = double.Parse(Console.ReadLine());
            }

            double sum = 0;
            for (int i = 0; i < n; i++)
            {
                sum += mas[i];
            }

            double sr = sum / n;

            double sum2 = 0;
            for (int i = 0; i < n; i++)
            {
                sum2 += (mas[i] - sr) * (mas[i] - sr);
            }

            double disp = sum2 / n;

            Console.WriteLine(sr);
            Console.WriteLine(disp);
        }
    }
}