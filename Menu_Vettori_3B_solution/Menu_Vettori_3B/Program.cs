using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_Vettori_3B
{
    internal class Program
    {
        static Random rnd = new Random(); //VG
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
                    case 'd':
                    case 'D':
                        Ese04();
                        break;
                    case 'e':
                    case 'E':
                        Ese05();
                        break;
                    case 'f':
                    case 'F':
                        Ese06();
                        break;
                    case 'g':
                    case 'G':
                        Ese07();
                        break;
                    case 'h':
                    case 'H':
                        Ese10Dispense();
                        break;
                    case 'i':
                    case 'I':
                        Ese13Dispense();
                        break;
                    case 'j':
                    case 'J':
                        Ese14Dispense();
                        break;
                    case 'k':
                    case 'K':
                        Ese15Dispense();
                        break;
                    case 'l':
                    case 'L':
                        Ese16Dispense();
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

        private static void Ese16Dispense()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 15 delle dispense ...");
            int n = IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] v = new int[n], b = new int[n]; ;
            int j = 1;
            CaricaVettoreInteriCasuale(v, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            StampaVettoreInteri(v, "Stampa vettore v");
            for (int i = 0; i < v.Length && j < v.Length; i++)
            {
                if (v[i] < v[j])
                    b[i] = v[j];
                j++;
            }
            StampaVettoreInteri(b, "Stampa vettore b");
            Console.ReadKey(true);
        }

        private static void Ese15Dispense()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 15 delle dispense ...");
            int n = IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] a = new int[n], b = new int[a.Length];
            int ip = 0, id = n - 1;
            CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            StampaVettoreInteri(a, "Stampa vettore a");
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] % 2 == 0)
                    b[ip++] = a[i];
                else
                    b[id--] = a[i];
                
            }
            StampaVettoreInteri(b, "Stampa vettore b");
            Console.ReadKey(true);

        }

        private static void Ese14Dispense()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 14 delle dispense ...");
            int n = IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] a = new int[n], Pari = new int[a.Length], Dispari = new int[a.Length];
            int pari = 0, dispari = 0;
            CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            StampaVettoreInteri(a, "Stampa vettore a");
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] % 2 == 0)
                {
                    Pari[pari++] = a[i];
                }
                else
                {
                    Dispari[dispari++] = a[i];
                }
            }
            Array.Resize(ref Pari, pari);
            Array.Resize(ref Dispari, dispari);
            StampaVettoreInteri(Pari, "Stampa vettore pari");
            StampaVettoreInteri(Dispari, "Stampa vettore dispari");
            Console.ReadKey(true);

        }

        private static void Ese13Dispense()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 13  delle dispense ...");
            int n = IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] a= new int[n];
            int i = 0, j = a.Length - 1;
            CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            StampaVettoreInteri(a, "Stampa vettore a");
            while (a[i] == a[j] && i < a.Length/2)
            {
                i++;
                j--;
            }
            if (i >= j)
                Console.WriteLine("Vettore palindromo");
            else
                Console.WriteLine("Vettore NON palindromo");
            Console.ReadKey(true);
        }

        private static void Ese10Dispense()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 10 delle dispense ...");
            int i = 1, j = 2;
            int n = IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] a = new int[n];
            CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            StampaVettoreInteri(a, "Stampa vettore a");
            if (a[0] == a[1])
            {
                while (a[i] == a[j] && j <= n - 1)
                {
                    i++;
                    j++;
                }
            }
            if (a[j] == a.Length)
                Console.WriteLine("Vettore con valori consecutivi uguali");
            else
                Console.WriteLine("Vettore con valori consecutivi diversi");
            Console.ReadKey(true);
        }

        private static void Ese07()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 7 ...");
            int[] a = new int[] { 7, 12, 23, 68, 99 };
            if (ordinatoCrescente(a))
                Console.WriteLine("Vettore ordinato crescente");
            else
                Console.WriteLine("Vettore ordinato NON crescente");
            CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            StampaVettoreInteri(a, "Stampa vettore a");
            int contP = 0, contN = 0;
            ContaValoriNegativiEPositivi(a, ref contP, ref contN); //PARAMETRI ATTUALI TRASMESSI PER REFERENZA
            Console.ReadKey(true);
        }

        private static bool ordinatoCrescente(int[] v)
        {
            int i = 0;
            while (v[i + 1] >= v[i] && i <= v.Length)
            {
                i++;
            }
            if (v[i + 1] >= v[i])
                return false;

            return true;
        }

        private static void Ese06()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 6 ...");
            int n = IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] a = new int[n];
            CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            StampaVettoreInteri(a, "Stampa vettore a");
            int contP = 0, contN = 0;
            ContaValoriNegativiEPositivi(a, ref contP, ref contN); //PARAMETRI ATTUALI TRASMESSI PER REFERENZA
            Console.ReadKey(true);
        }

        private static void ContaValoriNegativiEPositivi(int[] v, ref int contP, ref int contN)
        {
            for (int i = 0; i < v.Length; i++)
                if (v[i] >= 0)
                    contP++;
            contN = v.Length-contP;
            Console.WriteLine($"Positivi: {contP} Negativi: {v.Length - contP}");

        }

        private static void ContaValoriNegativiEPositivi(int[] v)
        {
            int contP = 0;
            for (int i = 0; i < v.Length; i++)
            {
                if (v[i]>=0)
                {
                    contP++;
                }
                Console.WriteLine($"Positivi: {contP} Negativi: {v.Length-contP}");
            }
        }

        private static void Ese05()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 1 ...");
            int n = IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] a = new int[n];
            CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            StampaVettoreInteri(a, "Stampa vettore a");
            Console.WriteLine($"La media è di {CalcolaMediaVettore(a)};");
            Console.ReadKey(true);
        }

        private static double CalcolaMediaVettore(int[] v)
        {
            double somma = 0;
            for (int i = 0; i < v.Length; i++)
            {
                somma += v[i];

            }
            return somma/v.Length;
        }

        private static void Ese04()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 4 ...");
            int n = IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] a = new int[n];
            CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            StampaVettoreInteri(a, "Stampa vettore a");
            CercaMinMax(a);
            StampaVettoreInteri(a, "Stampa vettore a");
            Console.ReadKey(true);
        }

        private static void CercaMinMax(int[] v)
        {
            int max = v[0], min = v[0];
            for (int i = 0; i < v.Length; i++)
            {
                if (v[i] > max)
                    max= v[i];
                if (v[i] < min)
                    min= v[i];
            }
            Console.WriteLine($"Max: {max} Min: {min}");
        }

        private static void DisegnaMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("*** GESTIONE VETTORI ***");
            Console.ResetColor();
            Console.WriteLine("a) Copia vettore a(n) in b(n)");
            Console.WriteLine("b) Copia vettore a(n) invertito in b(n)");
            Console.WriteLine("c) Copia vettore a(n) invertito su se stesso");
            Console.WriteLine("d) Cercare massimo e minimo in vettore a(n)");
            Console.WriteLine("e) Calcolare media in vettore a(n)");
            Console.WriteLine("f) Esercizio 6");
            Console.WriteLine("g) Esercizio 7");
            Console.WriteLine("h) Verificare se ci sono valori consecutivi uguali in vettore a(n)");
            Console.WriteLine("i) Esercizio 13 delle dispense");
            Console.WriteLine("j) Esercizio 14 delle dispense");
            Console.WriteLine("k) Esercizio 15 delle dispense");
            Console.WriteLine("-------");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("q) ESCI");
            Console.ResetColor();
        }

        private static void Ese01()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 1 ...");
            int n = IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] a = new int[n];
            CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            StampaVettoreInteri(a, "Stampa vettore a");
            int[] b = new int[n];
            CopiaVettoreAinB(a, b);
            StampaVettoreInteri(b, "Stampa vettore b");
            Console.ReadKey(true);
        }

        private static void Ese02()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 2 ...");
            int n = IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] a = new int[n];
            CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            StampaVettoreInteri(a, "Stampa vettore a"); 
            int[] b = new int[n];
            CopiaVettoreAinvertitoInB(a, b);
            StampaVettoreInteri(b, "Stampa vettore b");
            Console.ReadKey(true);
        }

        private static void Ese03()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 3 ...");
            int n = IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] a = new int[n];
            CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            StampaVettoreInteri(a, "Stampa vettore a");
            InvertiVettore(a);
            StampaVettoreInteri(a, "Stampa vettore a");
            Console.ReadKey(true);
        }

        private static void InvertiVettore(int[] v)
        {
            int j = v.Length - 1;
            int aus;
            for (int i = 0; i < v.Length / 2; i++)
            {
                aus = v[i];
                v[i] = v[j];
                v[j] = aus;
                j--;
            }
        }

        private static void CopiaVettoreAinvertitoInB(int[] a, int[] b)
        {
            int j = a.Length - 1;
            for (int i = 0; i < a.Length; i++)
                b[j--] = a[i]; //notazione postfissa
        }

        private static void CopiaVettoreAinB(int[] a, int[] b)
        {
            for (int i = 0; i < a.Length; i++)
                b[i] = a[i];
        }

        private static void StampaVettoreInteri(int[] v, string msg) //PF
        {
            Console.WriteLine(msg);
            for (int i = 0; i < v.Length; i++)
                Console.WriteLine($"Pos.{i}: {v[i]}");
        }

        //i PA sostituiscono i PF all'atto del richiamo del stp
        private static void CaricaVettoreInteriManuale(int[] v, string msg) //PARAMETRI FORMALI!!! (PF)
        {
            Console.WriteLine(msg);
            for (int i = 0; i < v.Length; i++)
            {
                Console.Write($"Inserisci elemento in pos.{i}: ");
                v[i] = Convert.ToInt32(Console.ReadLine());
            }
        }
        //PROCEDURA --> void
        private static void CaricaVettoreInteriCasuale(int[] v, int min, int max, string msg) //PARAMETRI FORMALI!!! (PF)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(msg);
            Console.ResetColor();
            for (int i = 0; i < v.Length; i++)
                v[i] = rnd.Next(min, max + 1);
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
                    Console.WriteLine("ATTENZIONE: hai introdotto una stringa o un numero decimale");
                else if (n <= 0)
                    Console.WriteLine("ATTENZIONE: hai introdotto un numero non positivo");
            }
            while (!isNumOk || n <= 0); // non usare (isNumOk == false) non è elegante usa sempre ! (NOT) è più elegante
            return n;
        }
    }
}
