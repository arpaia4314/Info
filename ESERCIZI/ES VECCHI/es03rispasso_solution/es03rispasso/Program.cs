using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es03rispasso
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
            Console.WriteLine("*** ESERCIZI DI RIPASSO ***");
            Console.ResetColor();
            Console.WriteLine("---------------------------");
            Console.WriteLine("a) Elevamento potenza");
            Console.WriteLine("b) Prodotto con somme");
            Console.WriteLine("c) Divisione con sottrazioni");
            Console.WriteLine("-------");
            Console.BackgroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("q) ESCI");
            Console.ResetColor();
        }

        private static void Ese01()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione elevamento potenza ...");

            int b = IntroduciInteroNonNegativo("Introduci la base: ");
            int e = IntroduciInteroNonNegativo("Introduci l' esponente: ");
            int p = 1;
            for (int i = 0; i < e; i++)
            {
                p *= b;
            }

            Console.WriteLine($"{b} elevato a {e} è uguale a {p}");
            Console.ReadKey(true);

        }

        private static void Ese02()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione prodotto con somme ...");

            int n1, n2, p=0;
            n1 = IntroduciInteroPositivo("Inserisci il primo numero del prodotto: ");
            n2 = IntroduciInteroPositivo("Inserisci il secondo numero del prodotto: ");
            for (int i = 0; i < n2; i++)
            {
                p += n1;
            }
            Console.Write($"La somma finale è di: {p}");
            Console.ReadKey(true);
        }

        private static void Ese03()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione divisione con sottrazioni ...");
            int a, b, q, r;
            a = IntroduciInterNonNegativo("Introduci il dividendo: ");
            b = IntroduciInteroPositivo("Introduci il divisore: ");
            q = 0;
            r = 0;
            while (a >= b)
            {
                a = a - b;
                q++;
            }
            r = a;
            Console.WriteLine($"Quoziente: {q} e resto: {r}");
            AttesaTasto("GAME OVER");
            Console.ReadKey(true);
        }

        static int IntroduciInteroNonNegativo(string messaggio)
        {
            int n;
            bool isNumOk;
            do
            {
                Console.Write(messaggio);
                isNumOk = int.TryParse(Console.ReadLine(), out n);
                if (!isNumOk) // il (!Nome_Variabile) il ! va a dire NOT quindi if NOT isNumOK fai questo
                    Console.WriteLine("ATTENZIONE: hai introdotto una stirnga o un numero decimale");
                else if (n < 0)
                    Console.WriteLine("ATTENZIONE: hai introdotto un numero negativo (> 0)");
            }
            while (!isNumOk || n < 0); // non usare (isNumOk == false) non è elegante usa sempre ! (NOT) è più elegante
            return n;

        }

        static void AttesaTasto(string messaggio)
        {
            // Attesa tasto
            Console.WriteLine(messaggio);
            Console.ReadKey();
        }

        static int IntroduciInteroPositivo(string messaggio="Introduci un numero intero positivo: ")
        {
            int n;
            bool isNumOk;
            do
            {
                Console.Write(messaggio);
                isNumOk = int.TryParse(Console.ReadLine(), out n);
                if (!isNumOk) // il (!Nome_Variabile) il ! va a dire NOT quindi if NOT isNumOK fai questo
                    Console.WriteLine("ATTENZIONE: hai introdotto una stirnga o un numero decimale");
                else if (n <= 0)
                    Console.WriteLine("ATTENZIONE: hai introdotto un numero non positivo (>= 0)");
            }
            while (!isNumOk || n <= 0); // non usare (isNumOk == false) non è elegante usa sempre ! (NOT) è più elegante
            return n;

        }

        static int IntroduciInterNonNegativo(string messaggio)
        {
            // input controllato di intero positivo
            int n;
            bool isNumOk;

            do
            {
                Console.Write(messaggio);
                isNumOk = int.TryParse(Console.ReadLine(), out n);
                if (!isNumOk)
                    Console.WriteLine("ATTENZIONE: hai introdotto una stringa o un numero decimale!");
                else if (n < 0)
                    Console.WriteLine("ATTENZIONE: hai introdotto un numero intero negativo");
            }
            while (!isNumOk || n < 0);

            return n;
        }

    }
}

