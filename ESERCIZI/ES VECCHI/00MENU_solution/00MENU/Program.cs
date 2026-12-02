using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _00MENU
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char scelta = ' ';
            do
            {
                DisegnaMenu();
                scelta = Console.ReadKey(true).KeyChar;
                switch (scelta)
                {
                    case 'a':
                    case 'A':
                        Ese01();
                        break;
                    case 'b':
                    case 'B':
                        Ese02();
                        break;
                    case 'c':
                    case 'C':
                        Ese03();
                        break;
                    case 'q':
                    case 'Q':
                        //ESCO DAL PROGRAMMA
                        break;
                    default:
                        Console.WriteLine("\nHai inserito una scelta non valida");
                        Console.ReadKey();
                        break;


                }

            } while (scelta.ToString().ToLower() != "q"); // '' E' PER I CHAR MENTRE "" E' PER LE STRINGHE
        }

        private static void Ese03()
        {
            Console.Clear();
            Console.WriteLine("... Esecuzione esercizio 3 ...");
            Console.ReadKey();
        }

        private static void Ese02()
        {
            Console.Clear();
            Console.WriteLine("... Esecuzione esercizio 2 ...");
            Console.ReadKey();
        }

        private static void Ese01()
        {
            Console.Clear();
            Console.WriteLine("... Esecuzione esercizio 1 ...");
            Console.ReadKey();
        }

        private static void DisegnaMenu()
        {
            Console.Clear();
            Console.BackgroundColor = ConsoleColor.DarkGreen;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("*** TITOLO ***");
            Console.ResetColor();
            Console.WriteLine("------------------");
            Console.WriteLine("a) ES. 1");
            Console.WriteLine("b) ES. 2");
            Console.WriteLine("v) ES. 3");
            Console.WriteLine("-----------");
            Console.BackgroundColor= ConsoleColor.DarkRed;
            Console.WriteLine("q) ESCI");
            Console.ResetColor();
        }
    }
}
