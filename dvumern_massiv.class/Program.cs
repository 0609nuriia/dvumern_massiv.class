using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dvumern_massiv.@class
{
    internal class Program //классная работа
    {
        static void Main(string[] args)
        {
            int[,] matrix =
         {
           {1, 2, 3},
           {4, 5, 6}
         };
            for (int i = 0; i < matrix.GetLength(0); i++) //i строка
            {
                for (int j = 0; j < matrix.GetLength(1); j++) //j столбец
                {
                    Console.Write(matrix[i, j] + " ");
                }
                Console.WriteLine();
            }
            foreach (var element in matrix)
            {
                Console.Write(element);
            }

        }
    }
}
