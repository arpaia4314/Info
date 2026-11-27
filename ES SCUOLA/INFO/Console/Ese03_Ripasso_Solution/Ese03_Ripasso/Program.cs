using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ese03_Ripasso
{
    internal class Program
    { 
        //var. GLOBALE
        static Random rnd=new Random();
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
                        Primo();
                        break;
                    case 'r':
                    case 'R':
                        Console.WriteLine($"Il quadrato è {Ex1()}");
                        Console.ReadKey(true);
                        break;
                    case 's':
                    case 'S':
                        Ex2();
                        break;
                    case 't':
                    case 'T':
                        ConfrontoTraMedie1();
                        break;
                    case 'u':
                    case 'U':
                        ConfrontoTraMedie2();
                        break;
                    case 'v':
                    case 'V':
                        ConfrontoTraMedie3();
                        break;
                    case 'w':
                    case 'W':
                        if (ConfrontoTraMedie4())
                            Console.WriteLine("Le medie coincidono");
                        else
                            Console.WriteLine("Le medie NON coincidono");
                        Console.ReadKey(true);
                        break;
                    case 'x':
                    case 'X':
                        Console.Clear();
                        Console.WriteLine("*** CONFRONTO TRA 2 MEDIE ***");

                        int n = IntroduciInteroPositivo("Inserisci n: ");
                        if (media(n)==media(n))
                            Console.WriteLine("Le medie coincidono");
                        else
                            Console.WriteLine("Le medie NON coincidono");
                        Console.ReadKey(true);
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
        //funzione
        private static bool ConfrontoTraMedie4()
        {
            Console.Clear();
            Console.WriteLine("*** CONFRONTO TRA 2 MEDIE ***");

            int n = IntroduciInteroPositivo("Inserisci n: ");
            return media(n) == media(n);
        }

        private static void ConfrontoTraMedie3()
        {
            Console.Clear();
            Console.WriteLine("*** CONFRONTO TRA 2 MEDIE ***");

            int n = IntroduciInteroPositivo("Inserisci n: ");
            if (media(n) == media(n))
                Console.WriteLine("Le medie coincidono");
            else
                Console.WriteLine("Le medie NON coincidono");
            Console.ReadKey(true);
        }

        //Funzione
        private static double media(int n) //Parametro FORMALE (PF)
        {
            double media = 0; //V.L.
            for (int i = 0; i < n; i++)
            {
                media += rnd.Next(1, 10);
            }
            media = media / n;

            return media;
        }
        private static void ConfrontoTraMedie2()
        {
            Console.Clear();
            Console.WriteLine("*** CONFRONTO TRA 2 MEDIE ***");

            int n = IntroduciInteroPositivo("Inserisci n: ");
            double media1 = media(n);
            double media2 = media(n);
            if (media1 == media2)
                Console.WriteLine("Le medie coincidono");
            else
                Console.WriteLine("Le medie NON coincidono");
            Console.ReadKey(true);
        }

        private static void ConfrontoTraMedie1() //procedura
        {
            Console.Clear();
            Console.WriteLine("*** CONFRONTO TRA 2 MEDIE ***");

            int n = IntroduciInteroPositivo("Inserisci n: ");
            double media1 = 0;
            for (int i = 0; i < n; i++)
            {
                media1 += rnd.Next(1, 11);
            }
            media1 = media1 / n;
            double media2 = 0;
            for (int i = 0; i < n; i++)
            {
                media2 += rnd.Next(1, 11);
            }
            media2 = media2 / n;
            if (media1 == media2)
                Console.WriteLine("Le medie coincidono");
            else
                Console.WriteLine("Le medie NON coincidono");
            Console.ReadKey(true);
        }

        private static void Ex2()
        {
            Console.Clear();
            Console.WriteLine("*** EX2 ***");
            int n = IntroduciInteroNonNegativo("Inserisci n: ");
            int fd = 1;
            if (n == 0)
                Console.WriteLine($"IL fattoriale doppio di {n} è 1");
            else
            {
                if (n % 2 == 0)
                    for (int i = 2; i <=n; i+=2)
                        fd *= i;
                else
                    for (int i = 1; i <= n; i += 2)
                        fd *= i;
                Console.WriteLine($"IL fattoriale doppio di {n} è {fd}");
            }
            Console.ReadKey(true);
        }

        private static int Ex1()
        {
            Console.Clear();
            Console.WriteLine("*** EX1 ***");
            int n = IntroduciInteroPositivo("Inserisci n: ");
            int dispari = 1;
            int somma = 0;
            for (int i = 1; i <= n; i++)
            {
                somma += dispari;
                dispari += 2;
            }
            return somma;
        }

        private static void Primo()
        {
            Console.Clear();
            Console.WriteLine("*** NUMERO PRIMO ***");
            int n = IntroduciInteroPositivo("Inserisci n: ");
            int i;
            if (n % 2 == 1) //n è dispari!
            {
                i = 3;
                while (n % i != 0 && i < n / 2)
                    i += 2;
                if (n % i == 0)
                    Console.WriteLine("NON primo");
                else
                    Console.WriteLine("PRIMO");
            }
            else
                Console.WriteLine("NON primo");

            Console.ReadKey(true);

        }

        private static void Perfetti()
        {
            Console.Clear();
            Console.WriteLine("*** NUMERO PERFETTI ***");
            for (int n = 6; n <= 34000000; n++)
            {
                int somma = 1;
                string s = n.ToString() + "=1";
                for (int i = 2; i <= n / 2; i++)
                    if (n % i == 0)
                    {
                        somma += i;
                        s += "+" + i.ToString();
                    }
                if (somma == n)
                    Console.WriteLine(s);
            }
            Console.ReadKey(true);
        }

        private static void Perfetto()
        {
            Console.Clear();
            Console.WriteLine("*** NUMERO PERFETTO ***");
            int n = IntroduciInteroPositivo("Inserisci n: ");
            int somma = 1;
            string s = n.ToString()+"=1";
            for (int i = 2; i <= n / 2; i++)
                if (n % i == 0)
                {
                    somma += i;
                    s += "+" + i.ToString();
                }     
            if (somma == n)
                 Console.WriteLine(s);
                else
                    Console.WriteLine("Numero NON perfetto");
            Console.ReadKey(true);
        }

        private static void DivisoriInteri()
        {
            Console.Clear();
            Console.WriteLine("*** DIVISORI INTERI ***");
            int n = IntroduciInteroPositivo("Inserisci n: ");
            Console.WriteLine("1");
            for (int i = 2; i <= n/2; i++)
                if(n%i==0)
                    Console.WriteLine(i.ToString());
            Console.WriteLine(n.ToString());
            Console.ReadKey(true);
        }

        private static void DaBinDec()
        {
            //uso il metodo della sentinella
            //cioè suppongo di NON conoscere il n°
            //di bit e quando verrà inserito un valore !=
            //da 0 o 1 dovrò uscire.
            //suppongo di partire dal bit - significativo
            Console.Clear();
            Console.WriteLine("*** COVERSIONE BIN --> DEC ***");
            int somma = 0;
            int esp = 0;
            int bit;
            do
            {
                bit = IntroduciInteroNonNegativo("Inserisci un bit: ");
                if (bit == 1)
                    somma += Convert.ToInt32(Math.Pow(2, esp));
                esp++; 
            } 
            while (bit==1 || bit==0);
            Console.WriteLine($"DEC: {somma}");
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
            Console.WriteLine("m) Divisori interi");
            Console.WriteLine("n) Numero perfetto");
            Console.WriteLine("o) Numero perfetti");
            Console.WriteLine("p) Numero primo");
            Console.WriteLine("r) EX1");
            Console.WriteLine("s) EX2");
            Console.WriteLine("t) Confronto tra 2 medie di n valori");
            Console.WriteLine("u) Confronto tra 2 medie di n valori");
            Console.WriteLine("v) Confronto tra 2 medie di n valori");
            Console.WriteLine("w) Confronto tra 2 medie di n valori");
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
