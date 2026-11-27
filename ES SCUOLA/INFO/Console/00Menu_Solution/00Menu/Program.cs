using System;

namespace _00Menu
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
                        break;
                    default:
                        Console.WriteLine("\nHai inserito una scelta non valida");
                        Console.ReadKey(true);
                        break;
                }
            }
            while (scelta.ToString().ToLower() != "q");
        }

        private static void DisegnaMenu()
        {
            Console.Clear();
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("*** TITOLO ***");
            Console.WriteLine("--------------");
            Console.ResetColor();
            Console.WriteLine("a) Es. 1");
            Console.WriteLine("b) Es. 2");
            Console.WriteLine("c) Es. 3");
            Console.WriteLine("-------");
            Console.BackgroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("q) ESCI");
            Console.ResetColor();
        }

        private static void Ese01()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 1 ...");
            Console.ReadKey(true);
        }

        private static void Ese02()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 2 ...");
            Console.ReadKey(true);
        }

        private static void Ese03()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 3 ...");
            Console.ReadKey(true);
        }
    }
}
