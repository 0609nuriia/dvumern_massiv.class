using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a;
            int b;
            do
            {
                Console.WriteLine("Введите кол-во строчек");
                a = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Введите кол-во столбцов");
                b = Convert.ToInt32(Console.ReadLine());
                if (a != b)
                {
                    Console.WriteLine("кол-во столбцов должно быть равно кол-ву строк");
                }
            }
            while (a != b);
            int[,] massiv = new int[a, b];
            Random random = new Random();
            for (int i = 0; i < massiv.GetLength(0); i++)
            {
                for (int j = 0; j < massiv.GetLength(1); j++)
                {
                    massiv[i, j] = random.Next(1, 101);
                    Console.Write(massiv[i, j]+ " ");
                }
                Console.WriteLine(" ");
            }
            //1
            int sum = 0;
            for (int i = 0;i < massiv.GetLength(0);i++)
            {
                for(int j = 0;j < massiv.GetLength(1);j++)
                {
                    if (i == j)
                    {
                        sum += massiv[i, j];
                    }
                }
            }
            Console.WriteLine("сумма эл-в главной диагонали: " +sum);

            //2
            int sum2 = 0;
            for(int i = 0; i< massiv.GetLength(0);i++)
            {
                sum2 += massiv[i, a - 1 - i];
            }
            Console.WriteLine("сумма эл-в побочной диагонали: " + sum2);
        }
    }
}
