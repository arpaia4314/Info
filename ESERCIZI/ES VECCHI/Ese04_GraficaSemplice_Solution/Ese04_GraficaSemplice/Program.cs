using System;
using System.Threading;

namespace Ese04_GraficaSemplice
{
    internal class Program
    {
        static Random rnd = new Random();
        static ConsoleColor[] colori = {
            ConsoleColor.Red, 
            ConsoleColor.Green, 
            ConsoleColor.Blue, 
            ConsoleColor.Cyan
        };

        static void Main(string[] args)
        {
            char scelta = ' ';
            do
            {
                DisegnaMenu("GRAFICA SEMPLIFICATA");    // parametro attuale
                scelta = Console.ReadKey(true).KeyChar;
                switch (scelta)
                {
                    case 'a':
                    case 'A':
                        QuadratoPieno();
                        break;
                    case 'b':
                    case 'B':
                        QuadratoPienoColoreRiga();
                        break;
                    case 'c':
                    case 'C':
                        QuadratoPienoColoreColonna();
                        break;
                    case 'd':
                    case 'D':
                        QuadratoPienoColoreAlternato();
                        break;
                    case 'e':
                    case 'E':
                        CorniceEsternaQuadrato();
                        break;
                    case 'f':
                    case 'F':
                        CorniceEsternaColoriAlternati();
                        break;
                    case 'g':
                    case 'G':
                        CorniceEsternaDiagonale();
                        break;
                    case 'h':
                    case 'H':
                        DisegnaDiagonali();
                        break;
                    case 'i':
                    case 'I':
                        DisegnaTriangoloBassoSx();
                        break;
                    case 'l':
                    case 'L':
                        DisegnaTriangoloAltoSx();
                        break;
                    case 'm':
                    case 'M':
                        DisegnaTriangoloBassoDx();
                        break;
                    case 'n':
                    case 'N':
                        DisegnaTriangoloAltoDx();
                        break;
                    case 'o':
                    case 'O':
                        CorniceFinestra();
                        break;
                    case 'p':
                    case 'P':
                        CorniceFinestraColorataCasualmente();
                        break;
                    case 'r':
                    case 'R':
                        CorniceFinestraColorataAnimata();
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

        private static void CorniceFinestraColorataAnimata()
        {
            Console.Clear();
            for (int j = 0; j < Console.WindowWidth; j++)
            {
                Thread.Sleep(5);
                int nColore = rnd.Next(0, 4);
                Console.ForegroundColor = colori[nColore];
                Console.Write("*");
            }
            for (int i = 0; i < Console.WindowHeight; i++)
            {
                Thread.Sleep(5);
                int nColore = rnd.Next(0, 4);
                Console.ForegroundColor = colori[nColore];
                Console.SetCursorPosition(Console.WindowWidth - 1, i);
                Console.Write("*");

            }
            for (int j = Console.WindowWidth-1; j > 0;  j--)
            {
                Thread.Sleep(5);
                int nColore = rnd.Next(j, 0);
                Console.ForegroundColor = colori[nColore];
                Console.SetCursorPosition(j, Console.WindowHeight - 1);
                Console.Write("*");
            }
            for (int i = Console.WindowHeight-1; i > 0;  i--)
            {
                Thread.Sleep(5);
                int nColore = rnd.Next(0, i);
                Console.ForegroundColor = colori[nColore];
                Console.SetCursorPosition(i, Console.WindowWidth - 1);
                Console.Write("*");

            }


            Console.ResetColor();
            Console.ReadKey(true);
        }

        private static void DisegnaMenu(string titolo)  // parametro formale
        {
            Console.Clear();
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"*** {titolo} ***");
            DisegnaLinea(titolo.Length + 8);
            Console.ResetColor();
            Console.WriteLine("a) Quadrato pieno");
            Console.WriteLine("b) Quadrato pieno colori alternati per riga");
            Console.WriteLine("c) Quadrato pieno colori alternati per colonna");
            Console.WriteLine("d) Quadrato pieno colori alternati");
            Console.WriteLine("e) Cornice esterna del quadrato");
            Console.WriteLine("f) Cornice esterna colori alternati");
            Console.WriteLine("g) Cornice esterna e diagonale");
            Console.WriteLine("h) Solo le 2 diagonali");
            Console.WriteLine("i) Triangolo basso sinistro");
            Console.WriteLine("l) Triangolo alto sinistro");
            Console.WriteLine("m) Triangolo basso destro");
            Console.WriteLine("n) Triangolo alto destro");
            Console.WriteLine("o) Cornice finestra");
            Console.WriteLine("p) Cornice finestra colorata casualmente");
            Console.WriteLine("r) Cornice finestra colorata animata");
            DisegnaLinea(titolo.Length + 8);
            Console.BackgroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("q) ESCI".PadRight(titolo.Length + 8));
            Console.ResetColor();
        }

        private static void DisegnaLinea(int lunghezza)
        {
            // disegna {lunghezza} trattini
            Console.WriteLine("".PadLeft(lunghezza, '-'));
        }

        static int IntroduciInteroPositivo(string messaggio)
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

        private static void QuadratoPieno()
        {
            Console.Clear();
            Console.WriteLine("... Quadrato pieno di asterischi ...");
            int n = IntroduciInteroPositivo("Introduci il lato del quadrato: ");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            Console.ReadKey(true);
        }

        private static void QuadratoPienoColoreRiga()
        {
            Console.Clear();
            Console.WriteLine("... Quadrato pieno di asterischi colorato per riga ...");
            int n = IntroduciInteroPositivo("Introduci il lato del quadrato: ");
            for (int i = 0; i < n; i++)
            {
                //if (i % 2 == 0)
                //    Console.ForegroundColor = ConsoleColor.DarkCyan;
                //else
                //    Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.ForegroundColor = i % 2 == 0 ? ConsoleColor.DarkCyan : ConsoleColor.DarkRed;
                for (int j = 0; j < n; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            Console.ReadKey(true);
        }

        private static void QuadratoPienoColoreColonna()
        {
            Console.Clear();
            Console.WriteLine("... Quadrato pieno di asterischi colorato per colonna ...");
            int n = IntroduciInteroPositivo("Introduci il lato del quadrato: ");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.ForegroundColor = j % 2 == 0 ? ConsoleColor.DarkCyan : ConsoleColor.DarkRed;
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            Console.ReadKey(true);
        }

        private static void QuadratoPienoColoreAlternato()
        {
            Console.Clear();
            Console.WriteLine("... Quadrato pieno di asterischi con colori alternati ...");
            int n = IntroduciInteroPositivo("Introduci il lato del quadrato: ");
            int conta = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    conta++;
                    Console.ForegroundColor = conta % 2 == 0 ? ConsoleColor.DarkCyan : ConsoleColor.DarkRed;
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            Console.ReadKey(true);
        }

        private static void CorniceEsternaQuadrato()
        {
            Console.Clear();
            Console.WriteLine("... Cornice esterna del quadrato ...");
            int n = IntroduciInteroPositivo("Introduci il lato del quadrato: ");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i == 0 || i == n - 1 || j == 0 || j == n - 1)
                        Console.Write("* ");
                    else
                        Console.Write("  ");
                }
                Console.WriteLine();
            }
            Console.ReadKey(true);
        }
        private static void CorniceEsternaColoriAlternati()
        {
            Console.Clear();
            Console.WriteLine("... Cornice esterna con colori alternati ...");
            int n = IntroduciInteroPositivo("Introduci il lato del quadrato: ");
            for (int i = 0; i < n; i++)
            {
                int conta = i;
                for (int j = 0; j < n; j++)
                {
                    conta++;
                    if (i == 0 || i == n - 1 || j == 0 || j == n - 1)
                    {
                        Console.ForegroundColor = conta % 2 == 0 ? ConsoleColor.DarkCyan : ConsoleColor.DarkRed;
                        Console.Write("* ");
                        Console.ResetColor();
                    }
                    else
                        Console.Write("  ");
                }
                Console.WriteLine();
            }
            Console.ReadKey(true);
        }

        private static void CorniceEsternaDiagonale()
        {
            Console.Clear();
            Console.WriteLine("... Cornice esterna e diagonali ...");
            int n = IntroduciInteroPositivo("Introduci il lato del quadrato: ");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i == 0 || i == n - 1 || j == 0 || j == n - 1 || i == j)
                        Console.Write("* ");
                    else
                        Console.Write("  ");
                }
                Console.WriteLine();
            }
            Console.ReadKey(true);
        }

        private static void DisegnaDiagonali()
        {
            Console.Clear();
            Console.WriteLine("... Disegna le 2 diagonali ...");
            int n = IntroduciInteroPositivo("Introduci il lato del quadrato: ");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i == j || i == n - j - 1)
                        Console.Write("* ");
                    else
                        Console.Write("  ");
                }
                Console.WriteLine();
            }
            Console.ReadKey(true);
        }
        private static void DisegnaTriangoloBassoSx()
        {
            Console.Clear();
            Console.WriteLine("... Disegna triangolo basso sinistro ...");
            int n = IntroduciInteroPositivo("Introduci il lato del quadrato: ");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j <= i; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            Console.ReadKey(true);
        }

        private static void DisegnaTriangoloAltoSx()
        {
            Console.Clear();
            Console.WriteLine("... Disegna triangolo alto sinistro ...");
            int n = IntroduciInteroPositivo("Introduci il lato del quadrato: ");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n - i; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            Console.ReadKey(true);
        }

        private static void DisegnaTriangoloBassoDx()
        {
            Console.Clear();
            Console.WriteLine("... Disegna triangolo basso destro ...");
            int n = IntroduciInteroPositivo("Introduci il lato del quadrato: ");
            for (int i = 0; i < n; i++)
            {
                Console.Write("".PadLeft((n - i) * 2));
                for (int j = 0; j <= i; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            Console.ReadKey(true);
        }

        private static void DisegnaTriangoloAltoDx()
        {
            Console.Clear();
            Console.WriteLine("... Disegna triangolo alto sinistro ...");
            int n = IntroduciInteroPositivo("Introduci il lato del quadrato: ");
            for (int i = 0; i < n; i++)
            {
                Console.Write("".PadLeft(i * 2));
                for (int j = 0; j < n - i; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            Console.ReadKey(true);
        }

        private static void CorniceFinestra()
        {
            Console.Clear();
            Console.Write("".PadLeft(Console.WindowWidth, '*'));
            for (int i = 1; i < Console.WindowHeight - 1; i++)
            {
                Console.WriteLine("*" + "".PadLeft(Console.WindowWidth - 2) + "*");
            }
            Console.Write("".PadLeft(Console.WindowWidth, '*'));
            Console.ReadKey(true);
        }

        private static void CorniceFinestraColorataCasualmente()
        {
            Console.Clear();
            for (int i = 0; i < Console.WindowHeight; i++)
            {
                for (int j = 0; j < Console.WindowWidth; j++)
                {
                    if (i == 0 || i == Console.WindowHeight - 1 || 
                        j == 0 || j == Console.WindowWidth - 1) {
                        int nColore = rnd.Next(0, 4); // genera tra 0 e 3
                        Console.ForegroundColor = colori[nColore];
                        Console.Write("*");
                    }
                    else
                        Console.Write(" ");
                }
                if (i < Console.WindowHeight - 1)
                    Console.WriteLine();
            }
            Console.ResetColor();
            Console.ReadKey(true);
        }
    }
}
