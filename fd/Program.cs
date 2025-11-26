using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Instrumentation;
using System.Text;
using System.Threading.Tasks;

namespace console15
{
    internal class Program
    {
        static int[,] Mnumeros = new int[10, 10];

        static void Main(string[] args)
        {
            insetar();
            mostrar();

            Console.ResetColor();
            Console.ReadKey();
        }

        static void insetar()
        {
            for (int i = 0; i < Mnumeros.GetLength(0); i++)
            {
                for (int j = 0; j < Mnumeros.GetLength(1); j++)
                {
                    if (i == j)
                    {
                        Mnumeros[i, j] = 1;
                    }
                    else
                    {
                        Mnumeros[i, j] = 0;
                    }
                }
            }
        }

        static void mostrar()
        {
            for (int i = 0; i < Mnumeros.GetLength(0); i++)
            {
                for (int j = 0; j < Mnumeros.GetLength(1); j++)
                {
                    if (Mnumeros[i, j] == 1)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                    }
                    else
                    {
                        Console.ResetColor();
                    }

                    Console.Write(Mnumeros[i, j] + " ");
                }

                Console.ResetColor();
                Console.WriteLine();
            }
        }
    }
}
