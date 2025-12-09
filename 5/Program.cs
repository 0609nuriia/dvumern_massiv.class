using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace _5
{
    internal class Program //Поиск «седловой» точки 
    {
        static void Main(string[] args)
        {
            int[,] matrix = new int[4, 4];
            Random random = new Random();
            // 2. Заполнить от 1 до 100
            Console.WriteLine("массив:");
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for( int j = 0; j < matrix.GetLength(1); j++)
                {
                    matrix[i, j] = random.Next(1, 101);
                    Console.Write(matrix[i,j] + " ");
                }
                Console.WriteLine();
            }

            //седл точки
            int n = 0;
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    int el = matrix[i, j];
                    int min = 1;
                    int max = 1;

                    //мин
                    for (int k = 0; k < 4; k++)
                    {
                        if (matrix[i, k] < el)
                        {
                            min = 0;
                            break;
                        }

                    }
                    //макс
                    for (int k = 0; k < 4; k++)
                    {
                        if (matrix[k, j] > el)
                        {
                            max = 0;
                            break;
                        }

                    }
                    if (min == 1 && max == 1)
                    {
                        Console.WriteLine("седловая точка: [" + i + "," + j + "] =" + el);
                        n = n + 1;
                    }
                }
            }
            if (n == 0)
            {
                Console.WriteLine("седл точек нет");
            }

        }
    }
}
