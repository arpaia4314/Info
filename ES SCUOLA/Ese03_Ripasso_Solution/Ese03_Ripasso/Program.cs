using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ese03_Ripasso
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
                        Potenza();
                        break;
                    case 'b':
                    case 'B':
                        Prodotto();
                        break;
                    case 'c':
                    case 'C':
                        Divisione();
                        break;
                    case 'd':
                    case 'D':
                        Fibonacci();
                        break;
                    case 'e':
                    case 'E':
                        Pettine();
                        break;
                    case 'f':
                    case 'F':
                        Doppi();
                        break;
                    case 'g':
                    case 'G':
                        Triangolo();
                        break;
                    case 'h':
                    case 'H':
                        ContaTrisCoppie1();
                        break;
                    case 'i':
                    case 'I':
                        ContaTrisCoppie2();
                        break;
                    case 'j':
                    case 'J':
                        Fattoriale();
                        break;
                    case 'k':
                    case 'K':
                        DaDecBin();
                        break;
                    case 'l':
                    case 'L':
                        DaBinDec();
                        break;
                    case 'm':
                    case 'M':
                        DivisoriInteri();
                        break;
                    case 'n':
                    case 'N':
                        Perfetto();
                        break;
                    case 'o':
                    case 'O':
                        Perfetti();
                        break;
                    case 'p':
                    case 'P':
                        NumeroPrimo();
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

        private static void NumeroPrimo()
        {
            int n = IntroduciInteroPositivo("messaggio"), i;
            if (n % 2 == 1) 
            {
                i = 3;
                while (n % i != 0 && i < n / 2)
                {
                    i += 2;
                    if (n%i==0)
                    {
                        Console.WriteLine("NON primo");
                    }
                    else
                        Console.WriteLine(" primo");
                }
                
            }
            else
                Console.WriteLine("NON primo");
            Console.ReadKey(true);
        }

        private static void Perfetti()
        {
            Console.Clear();
            Console.WriteLine("*** NUMERI PERFETTI ***");
            int  somma = 1, X = 1;
            string s="";
            for (int n = 6; n < 10000; n++)
            {


                for (int i = 2; i <= n / 2; i++)
                {
                    if (n % i == 0)
                    {
                        somma += i;
                        s += "+" + i.ToString();
                    }

                }
                if (n == somma)
                {

                    Console.Write($"{n}=1+");
                    for (int J = 2; J < n / 2; J++)
                    {
                        if (n % J == 0)
                        {
                            X += J;
                            Console.Write($"{J}+");
                        }

                    }
                    Console.WriteLine($"{n / 2}");
                    Console.WriteLine($"{n} è un numero perfetto");
                }
            }

            Console.ReadKey(true);
        }

        private static void Perfetto()
        {
            Console.Clear();
            Console.WriteLine("*** NUMERO PERFETTO ***");
            int n = IntroduciInteroPositivo("Inserisci n: "), somma = 1, X=1;

            for (int i = 2; i <= n / 2; i++)
            {
                if (n % i == 0)
                {
                    somma += i;
                }

            }
            if (n == somma)
            {

                Console.Write($"{n}=1+");
                for (int J = 2; J < n / 2; J++)
                {
                    if (n % J == 0)
                    {
                        X += J;
                        Console.Write($"{J}+");
                    }

                }
                Console.WriteLine($"{n / 2}");
                Console.WriteLine($"{n} è un numero perfetto");
            }
            else
                Console.WriteLine($"{n} non è un numero perfetto");

            
            Console.ReadKey(true);
        }

        private static void DivisoriInteri()
        {
            Console.Clear();
            Console.WriteLine("*** DIVISORI INTERI ***");
            int n = IntroduciInteroPositivo("Inserisci n: ");
            Console.Write($"I fattori di {n} sono: 1,");
            for (int i = 2; i <= n/2; i++)
            {
                if (n % i == 0)
                   Console.Write($"{i},");
                 
            }
            Console.WriteLine($"{n}.");
            Console.ReadKey(true);
        }

        private static void DaBinDec()
        {
            Console.Clear();
            Console.WriteLine("*** COVERSIONE BIN --> DEC ***");
            int n, bin = 0, cont = 0;
            do
            {
                n = IntroduciInteroNonNegativo("Introduci un n intero positivo: ");
                if (n == 1)
                {
                    bin += Convert.ToInt32(Math.Pow(2, cont));
                }
                cont++;

            } while (n == 0 || n == 1);
            Console.WriteLine(bin);
            Console.ReadKey(true);
        }

        private static void DaDecBin()
        {
            Console.Clear();
            Console.WriteLine("*** COVERSIONE DEC --> BIN ***");
            int n = IntroduciInteroNonNegativo("Inserisci il decimale da convertire: ");
            int resto;
            string binario = "";
            do
            {
                resto = n % 2;
                binario = resto.ToString() + binario;
                n = n / 2;
            } 
            while (n!=0);
            Console.WriteLine(binario);
            Console.ReadKey(true);
        }

        private static void Fattoriale()
        {
            Console.Clear();
            Console.WriteLine("*** FATTORIALE ***");
            int n = IntroduciInteroNonNegativo("Inserisci n: ");
            int f = 1;
            Console.Write($"{n}!=");
            for (int i = 1; i <= n; i++)
            {
                f = f * i;
                if(i==n)
                    Console.Write($"{i}");
                else
                    Console.Write($"{i}*");
            }
            Console.WriteLine($"={f}");
            Console.ReadKey(true);
        }

        private static void ContaTrisCoppie2()
        {
            Random rnd = new Random();
            Console.Clear();
            Console.WriteLine("*** CONTA TRIS E COPPIE ***");
            int n = IntroduciInteroPositivo("Inserisci il numero di lanci: ");
            int soldi=IntroduciInteroPositivo("Inserisci quanto vuoi giocare: ");
            int t = 0; //conta tris
            int c = 0; //conta coppie
            int d1, d2, d3;
            for (int i = 1; i <= n; i++)
            {
                d1 = rnd.Next(1, 7);
                d2 = rnd.Next(1, 7);
                d3 = rnd.Next(1, 7);
                if (d1 == d2 && d2 == d3)
                {
                    t++;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"{d1} - {d2} - {d3}");
                    Console.ResetColor();
                    soldi += 3;
                }
                else
                {
                    if (d1 == d2 || d2 == d3 || d3 == d1)
                    {
                        c++;
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"{d1} - {d2} - {d3}");
                        Console.ResetColor();
                        soldi += 2;
                    }
                    else
                    {
                        soldi -= 1;
                        Console.WriteLine($"{d1} - {d2} - {d3}");
                    }
                }
            }
            Console.WriteLine($"TRIS: {t} e COPPIE: {c} e SOLDI: {soldi}");
            Console.ReadKey(true);
        }

        private static void ContaTrisCoppie1()
        {
            Random rnd=new Random();
            Console.Clear();
            Console.WriteLine("*** CONTA TRIS E COPPIE ***");
            int n = IntroduciInteroPositivo("Inserisci il numero di lanci: ");
            int t = 0; //conta tris
            int c = 0; //conta coppie
            int d1, d2, d3;
            for (int i = 1; i <= n; i++)
            {
                d1 = rnd.Next(1, 7);
                d2 = rnd.Next(1, 7);
                d3 = rnd.Next(1, 7);
                if (d1 == d2 && d2 == d3)
                {
                    t++;
                    Console.ForegroundColor=ConsoleColor.Red;
                    Console.WriteLine($"{d1} - {d2} - {d3}");
                    Console.ResetColor();
                }    
                else
                {
                    if (d1 == d2 || d2 == d3 || d3 == d1)
                    {
                        c++;
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"{d1} - {d2} - {d3}");
                        Console.ResetColor();
                    }
                    else
                    {
                        //Console.ResetColor();
                        Console.WriteLine($"{d1} - {d2} - {d3}");
                    }       
                }
            }
            Console.WriteLine($"TRIS: {t} e COPPIE: {c}");
            Console.ReadKey(true);
        }

        private static void Triangolo()
        {
            Console.Clear();
            Console.WriteLine("*** TRIANGOLO DI NUMERI ***");
            int n = IntroduciInteroPositivo("Inserisci altezza del triangolo: ");
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= i; j++)
                    Console.Write($"{i}");
                Console.WriteLine();
            }
            Console.ReadKey(true);
        }

        private static void Doppi()
        {
            Console.Clear();
            Console.WriteLine("*** SUCCESSIONE DEI DOPPI ***");
            int n = IntroduciInteroNonNegativo("Inseisci n: ");
            int s = 1;
            while (s <= n)
                s = s * 2;
            Console.WriteLine($"Il numero della successione che supera {n} è {s}");
            Console.ReadKey(true);
        }

        private static void Pettine()
        {
            Console.Clear();
            Console.WriteLine("*** SUCCESSIONE DEL PETTINE ***");
            //Var. LOCALI
            int n = IntroduciInteroPositivo("Inserisci quanti valori del pettine vuoi: ");
            int a = 3;
            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine($"{i}° termine: {a}");
                a = (2 * a) + i + 1;
            }
            Console.ReadKey(true);
        }

        private static void Fibonacci()
        {
            Console.Clear();
            Console.WriteLine("*** SUCCESSIONE DI FIBONACCI ***");
            //Var. LOCALI
            int n = IntroduciInteroPositivo("Inserisci quanti valori di Fibonacci vuoi: ");
            int a = 1;
            int b = 1;
            int c;
            for (int i = 1; i <=n; i++)
            {
                Console.WriteLine($"{i}° termine: {a}");
                c = a + b;
                a = b;
                b=c;
            }
            Console.ReadKey(true);
        }

        private static void DisegnaMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("*** ESERCIZI DI RIPASSO ***");
            Console.WriteLine();
            Console.ResetColor();
            Console.WriteLine("a) Elevamento a potenza");
            Console.WriteLine("b) Prodotto con somme");
            Console.WriteLine("c) Divisione con sottrazioni");
            Console.WriteLine("d) Successione di Fibonacci");
            Console.WriteLine("e) Successione del pettine (n.28)");
            Console.WriteLine("f) Successione dei doppi (n.30)");
            Console.WriteLine("g) Triangolo numeri (n.19)");
            Console.WriteLine("h) Lancio 3 dadi e conto tris e coppie (ver.1)");
            Console.WriteLine("i) Lancio 3 dadi e conto tris e coppie (ver.2)");
            Console.WriteLine("j) Fattoriale");
            Console.WriteLine("k) Conversione da DEC a BIN");
            Console.WriteLine("l) Conversione da BIN a DEC");
            Console.WriteLine("m) Divisori Interi");
            Console.WriteLine("n) Numero Perfetto");
            Console.WriteLine("o) Numeri Perfetti");
            Console.WriteLine("p) Numero primo");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("q) ESCI");
            Console.ResetColor();
        }

        private static void Potenza()
        {
            Console.Clear();
            Console.WriteLine("*** ELEVAMENTO A POTENZA ***");

            int b = IntroduciInteroNonNegativo("Introduci la base: ");
            int e = IntroduciInteroNonNegativo("Introduci l'esponente: ");
            int p = 1;

            for (int i = 1; i <= e; i++)
            {
                // p = p * b;
                p *= b;
            }

            Console.WriteLine($"{b} elevato {e} = {p}");
            Console.ReadKey(true);
        }

        private static void Prodotto()
        {
            Console.Clear();
            Console.WriteLine("... PRODOTTO CON SOMME SUCCESSIVE ...");

            int a = IntroduciIntero("Introduci il moltiplicando: ");
            int b = IntroduciIntero("Introduci il moltiplicatore: ");
            int s = 0;

            for (int i = 0; i < b; i++)
            {
                s += a;
            }

            Console.WriteLine($"{a} moltiplicato {b} = {s}");
            Console.ReadKey(true);
        }

        private static void Divisione()
        {
            Console.Clear();
            Console.WriteLine("... DIVISIONE CON SOTTRAZIONI SUCCESSIVE ...");

            int q, r;

            int a = IntroduciInteroNonNegativo("Introduci il dividendo intero: ");
            int b = IntroduciInteroPositivo("Introduci il divisore intero: ");
            q = 0;
            r = 0;

            while (a >= b)
            {
                a = a - b;
                q++;
            }
            r = a;

            Console.WriteLine($"Quoziente: {q} e resto: {r}");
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
                    Console.WriteLine("ATTENZIONE: hai introdotto una stringa o un numero decimale");
                else if (n < 0)
                    Console.WriteLine("ATTENZIONE: hai introdotto un numero negativo (< 0)");
            }
            while (!isNumOk || n < 0); // non usare (isNumOk == false) non è elegante usa sempre ! (NOT) è più elegante
            return n;
        }

        static int IntroduciIntero(string messaggio = "Introduci un numero intero: ")
        {
            // input controllato di un valore intero 
            int n;
            bool isNumOk;
            do
            {
                Console.Write(messaggio);
                isNumOk = int.TryParse(Console.ReadLine(), out n);
                if (!isNumOk)
                    Console.WriteLine("ATTENZIONE: hai introdotto una stringa o un numero decimale!");
            }
            while (!isNumOk);
            return n;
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
    }
}
