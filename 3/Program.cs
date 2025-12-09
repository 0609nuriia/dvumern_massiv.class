using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            int a;
            int b;
            do
            {
                Console.WriteLine("Введите кол-во строчек");
                a = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Введите кол-во столбцов");
                b = Convert.ToInt32(Console.ReadLine());
                if (a == b)
                {
                    Console.WriteLine("кол-во столбцов должно быть  не равно кол-ву строк");
                }
            }
            while (a == b);
            //2
                int[,] massiv = new int[a, b];
                Random random = new Random();
                for (int i = 0; i < massiv.GetLength(0); i++)
                {
                    for (int j = 0; j < massiv.GetLength(1); j++)
                    {
                        massiv[i, j] = random.Next(1, 101);
                        Console.Write(massiv[i, j] + " ");
                    }
                    Console.WriteLine();
                }
//3

                int[,] massiv2 = new int[b, a];
            Console.WriteLine($"транспонированный массив: {b} на {a}");
            for (int i = 0;i < massiv2.GetLength(0);i++)
            {
                for(int j = 0;j < massiv2.GetLength(1);j++)
                {
                    massiv2[i, j] = massiv[j, i];
                    Console.Write(massiv2[i, j] + " ");
                }
                Console.WriteLine();
            }


            }
        }
    }

