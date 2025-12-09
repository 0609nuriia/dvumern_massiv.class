using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace _4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[,] massiv = new string[3, 3];
            Random random = new Random();
            string[] massiv2 = { "X", "0", "-" };
            for (int i = 0; i < massiv.GetLength(0); i++)
            {
                for (int j = 0; j < massiv.GetLength(1); j++)
                {
                    massiv[i, j] = massiv2[random.Next(0, 3)];
                    Console.Write(massiv[i, j] + " ");
                }
                Console.WriteLine();
            }
            string a = "-";
            //горизонтпли
            for (int i = 0; i < 3; i++)
            {
                if (massiv[i, 0] != "-" && massiv[i, 0] == massiv[i, 1] && massiv[i, 1] == massiv[i, 2]) //первая строка
                {
                    a = massiv[i, 0];
                }
                //if (massiv[0, i] != "-" && massiv[0, i] == massiv[1, i] && massiv[1, i] == massiv[2, i])
                //{
                //    a = massiv[0, i];
                //}
            }
            //вертикали
            for (int j = 0; j < 3; j++)
            {
                if (massiv[0, j] != "-" && massiv[0, j] == massiv[1, j] && massiv[1, j] == massiv[2, j])
                {
                    {
                        a = massiv[0, j];
                    }
                }
                //диагонали 
                if (massiv[0, 0] != "-" && massiv[0, 0] == massiv[1, 1] && massiv[1, 1] == massiv[2, 2])
                {
                    a = massiv[0, 0];
                }
                if (massiv[0, 2] != "-" && massiv[0, 2] == massiv[1, 1] && massiv[1, 1] == massiv[2, 0])
                {
                    a = massiv[0, 2];
                }
                //выводим
                if (a == "X")
                {
                    Console.WriteLine("Победили крестики (X)");
                }
                else if (a == "0")
                {
                    Console.WriteLine("Победили нолики (0)");
                }
                else
                {
                    Console.WriteLine("Ничья");
                }




            }
        }
    }
}
