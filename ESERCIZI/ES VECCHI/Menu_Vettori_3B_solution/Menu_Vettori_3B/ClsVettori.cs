using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_Vettori_3B
{
    public class ClsVettori
    {
        private static Random rnd = new Random();  // private = visibile solo all'interno della classe. public = visibile sia fuoro che dentro la classe

        public static void Menu()

        {
            char scelta = ' ';
            do
            {
                ClsVettori.DisegnaMenuVettori();
                scelta = Console.ReadKey(true).KeyChar;
                switch (scelta)
                {
                    case 'a':
                    case 'A':
                        ClsVettori.Ese01();
                        break;
                    case 'b':
                    case 'B':
                        ClsVettori.Ese02();
                        break;
                    case 'c':
                    case 'C':
                        ClsVettori.Ese03();
                        break;
                    case 'd':
                    case 'D':
                        ClsVettori.Ese04();
                        break;
                    case 'e':
                    case 'E':
                        ClsVettori.Ese05();
                        break;
                    case 'f':
                    case 'F':
                        ClsVettori.Ese06();
                        break;
                    case 'g':
                    case 'G':
                        ClsVettori.Ese07();
                        break;
                    case 'h':
                    case 'H':
                        ClsVettori.Ese10Dispense();
                        break;
                    case 'i':
                    case 'I':
                        ClsVettori.Ese13Dispense();
                        break;
                    case 'j':
                    case 'J':
                        ClsVettori.Ese14Dispense();
                        break;
                    case 'k':
                    case 'K':
                        ClsVettori.Ese15Dispense();
                        break;
                    case 'l':
                    case 'L':
                        ClsVettori.Ese16Dispense();
                        break;
                    case 'M':
                    case 'm':
                        ClsVettori.CaricaVettoreInteriCasualeManualeOrdinatoCrescente();
                        break;
                    case 'N':
                    case 'n':
                        ClsVettori.CaricaVettoreInteriCasualeCasualeOrdinatoCrescente();
                        break;
                    case 'O':
                    case 'o':
                        ClsVettori.Ese08pag259();
                        break;
                    case 'P':
                    case 'p':
                        ClsVettori.EseRicerca();
                        break;
                    case 'Q':
                    case 'q':
                        ClsVettori.EseRicercaNoDuplicati();
                        break;
                    case 'R':
                    case 'r':
                        ClsVettori.EseStrano1();
                        break;
                    case 'S':
                    case 's':
                        ClsVettori.Verifica();
                        break;
                    case '0':
                        break;
                    default:
                        Console.WriteLine("\nHai inserito una scelta non valida");
                        Console.ReadKey(true);
                        break;
                }


            }
            while (scelta.ToString().ToLower() != "0");
        }

        public static void Verifica()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione correzione verifica ...");
            int n = Program.IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] a = new int[n];
            ClsVettori.CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            ClsVettori.Strano1(a);
            ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
            Console.ReadKey(true);
        }

        public static void EseStrano1()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio strano 1 ...");
            int n = Program.IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] a = new int[n];
            ClsVettori.CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            ClsVettori.Strano1(a);
            ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
            Console.ReadKey(true);
        }

        public static void Strano1(int[] v)
        {
            //se a() = [2, 4, 3, 2]
            //allora b(?) = [2, 2, 4, 4, 4, 4, 3, 3, 3, 2, 2,]
            int ib = 0;
            int[] b = new int[ClsVettori.CalcoLunghezzaB(v)];
            for (int i = 0; i < v.Length; i++)
            {
                for (int j = 0; j < v.Length; j++)
                {
                    b[ib++] = v[i];
                }
            }


        }

        private static int CalcoLunghezzaB(int[] a)
        {
            int somma = 0;
            for (int i = 0; i < a.Length; i++)
            {
                somma += a[i];
            }
            return somma;
        }

        public static void DisegnaMenuVettori()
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
            Console.WriteLine("m) Carica vettore intero manuale ordinato crescente"); 
            Console.WriteLine("n) Carica vettore intero casuale ordinato crescente");
            Console.WriteLine("o) Ese 08 pag 259;");
            Console.WriteLine("p) Ese di ricerca di un elemento");
            Console.WriteLine("q) Ese di ricerca di un elemento senza duplicati");
            Console.WriteLine("r) Dato un vettroe a[n] risolvere il problema strano 1");
            Console.WriteLine("s) Correzione verifica");
            Console.WriteLine("-------");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("0) ESCI");
            Console.ResetColor();
        }


        public static void CaricaVettoreInteriCasuale(int[] v, int min, int max, string msg) //PARAMETRI FORMALI!!! (PF)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(msg);
            Console.ResetColor();
            for (int i = 0; i < v.Length; i++)
                v[i] = rnd.Next(min, max + 1);
        }

        public static void StampaVettoreInteri(int[] v, string msg) //PF
        {
            Console.WriteLine(msg);
            for (int i = 0; i < v.Length; i++)
                Console.WriteLine($"Pos.{i}: {v[i]}");
        }

        public static void InvertiVettore(int[] v)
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

        public static void CopiaVettoreAinvertitoInB(int[] a, int[] b)
        {
            int j = a.Length - 1;
            for (int i = 0; i < a.Length; i++)
                b[j--] = a[i]; //notazione postfissa
        }

        public static void CopiaVettoreAinB(int[] a, int[] b)
        {
            for (int i = 0; i < a.Length; i++)
                b[i] = a[i];
        }

        //i PA sostituiscono i PF all'atto del richiamo del stp
        public static void CaricaVettoreInteriManuale(int[] v, string msg) //PARAMETRI FORMALI!!! (PF)
        {
            Console.WriteLine(msg);
            for (int i = 0; i < v.Length; i++)
            {
                Console.Write($"Inserisci elemento in pos.{i}: ");
                v[i] = Convert.ToInt32(Console.ReadLine());
            }
        }
        //PROCEDURA --> void

        public static int ContaCoppieValoriUguali(int[] a)
        {
            for (int i = 0; i < a.Length; i++)
            {
                while (a[i] == a[1 + 1]) ;

            }
            return 0;
        }

        public static void CaricaVettoreInteriCasualeCasualeOrdinatoCrescente()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio di carica vettore intero casuale ordinato crescente ...");
            int n = Program.IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] v = new int[n];
            int seed = 10;
            for (int i = 0; i < v.Length; i++)
            {
                v[i] = rnd.Next(v[i - 1] + 1, v[i - 1] + 1 + seed);
            }
            ClsVettori.StampaVettoreInteri(v, "Stampa vettore v");
        }

        public static void CaricaVettoreInteriCasualeManualeOrdinatoCrescente()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio di carica vettore intero manuale ordinato crescente ...");
            int n = Program.IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] v = new int[n];
            for (int i = 1; i <= v.Length; i++)
            {
                do
                {
                    Console.WriteLine("Inserisci un elemento: ");
                    v[i] = Convert.ToInt32(Console.ReadLine());
                } while (v[i] < v[i - 1]);
            }
            ClsVettori.StampaVettoreInteri(v, "Stampa vettore v");
        }

        public static bool OrdinatoCrescente(int[] v)
        {
            int i = 0;
            while (v[i + 1] >= v[i] && i < v.Length - 1)
            {
                i++;
            }
            if (v[i + 1] >= v[i])
                return false;

            return true;
        }

        public static void ContaValoriNegativiEPositivi(int[] v, ref int contP, ref int contN)
        {
            for (int i = 0; i < v.Length; i++)
                if (v[i] >= 0)
                    contP++;
            contN = v.Length - contP;
            Console.WriteLine($"Positivi: {contP} Negativi: {v.Length - contP}");

        }

        public static void ContaValoriNegativiEPositivi(int[] v)
        {
            int contP = 0;
            for (int i = 0; i < v.Length; i++)
            {
                if (v[i] >= 0)
                {
                    contP++;
                }
                Console.WriteLine($"Positivi: {contP} Negativi: {v.Length - contP}");
            }
        }

        public static double CalcolaMediaVettore(int[] v)
        {
            double somma = 0;
            for (int i = 0; i < v.Length; i++)
            {
                somma += v[i];

            }
            return somma / v.Length;
        }

        public static void CercaMinMax(int[] v)
        {
            int max = v[0], min = v[0];
            for (int i = 0; i < v.Length; i++)
            {
                if (v[i] > max)
                    max = v[i];
                if (v[i] < min)
                    min = v[i];
            }
            Console.WriteLine($"Max: {max} Min: {min}");
        }


        //ESERCIZI
        public static void Ese01()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 1 ...");
            int n = Program.IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] a = new int[n];
            ClsVettori.CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
            int[] b = new int[n];
            CopiaVettoreAinB(a, b);
            ClsVettori.StampaVettoreInteri(b, "Stampa vettore b");
            Console.ReadKey(true);
        }
        public static void Ese02()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 2 ...");
            int n = Program.IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] a = new int[n];
            ClsVettori.CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
            int[] b = new int[n];
            CopiaVettoreAinvertitoInB(a, b);
            ClsVettori.StampaVettoreInteri(b, "Stampa vettore b");
            Console.ReadKey(true);
        }
        public static void Ese03()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 3 ...");
            int n = Program.IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] a = new int[n];
            ClsVettori.CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
            InvertiVettore(a);
            ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
            Console.ReadKey(true);
        }
        public static void Ese04()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 4 ...");
            int n = Program.IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] a = new int[n];
            ClsVettori.CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
            CercaMinMax(a);
            ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
            Console.ReadKey(true);
        }
        public static void Ese05()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 1 ...");
            int n = Program.IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] a = new int[n];
            ClsVettori.CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
            Console.WriteLine($"La media è di {CalcolaMediaVettore(a)};");
            Console.ReadKey(true);
        }
        public static void Ese06()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 6 ...");
            int n = Program.IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] a = new int[n];
            ClsVettori.CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
            int contP = 0, contN = 0;
            ContaValoriNegativiEPositivi(a, ref contP, ref contN); //PARAMETRI ATTUALI TRASMESSI PER REFERENZA
            Console.ReadKey(true);
        }
        public static void Ese07()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 7 ...");
            int[] a = new int[] { 7, 12, 23, 68, 99 };
            if (OrdinatoCrescente(a))
                Console.WriteLine("Vettore ordinato crescente");
            else
                Console.WriteLine("Vettore ordinato NON crescente");
            ClsVettori.CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
            int contP = 0, contN = 0;
            ContaValoriNegativiEPositivi(a, ref contP, ref contN); //PARAMETRI ATTUALI TRASMESSI PER REFERENZA
            Console.ReadKey(true);
        }
        public static void Ese10Dispense()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 10 delle dispense ...");
            int i = 1, j = 2;
            int n = Program.IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] a = new int[n];
            ClsVettori.CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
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
        public static void Ese13Dispense()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 13  delle dispense ...");
            int n = Program.IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] a = new int[n];
            int i = 0, j = a.Length - 1;
            ClsVettori.CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
            while (a[i] == a[j] && i < a.Length / 2)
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
        public static void Ese14Dispense()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 14 delle dispense ...");
            int n = Program.IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] a = new int[n], Pari = new int[a.Length], Dispari = new int[a.Length];
            int pari = 0, dispari = 0;
            ClsVettori.CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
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
            ClsVettori.StampaVettoreInteri(Pari, "Stampa vettore pari");
            ClsVettori.StampaVettoreInteri(Dispari, "Stampa vettore dispari");
            Console.ReadKey(true);

        }
        public static void Ese15Dispense()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 15 delle dispense ...");
            int n = Program.IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] a = new int[n], b = new int[a.Length];
            int ip = 0, id = n - 1;
            ClsVettori.CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] % 2 == 0)
                    b[ip++] = a[i];
                else
                    b[id--] = a[i];

            }
            ClsVettori.StampaVettoreInteri(b, "Stampa vettore b");
            Console.ReadKey(true);

        }
        public static void Ese16Dispense()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 15 delle dispense ...");
            int n = Program.IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] v = new int[n], b = new int[n]; ;
            int j = 1;
            ClsVettori.CaricaVettoreInteriCasuale(v, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            ClsVettori.StampaVettoreInteri(v, "Stampa vettore v");
            for (int i = 0; i < v.Length && j < v.Length; i++)
            {
                if (v[i] < v[j])
                    b[i] = v[j];
                j++;
            }
            ClsVettori.StampaVettoreInteri(b, "Stampa vettore b");
            Console.ReadKey(true);
        }
        public static void Ese08pag259()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio 15 delle dispense ...");
            int n = Program.IntroduciInteroPositivo("Inserisci la lunghezza pari dei vettori: ");
            int[] a = new int[n];
            ClsVettori.CaricaVettoreInteriCasuale(a, 1, 2, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
            Console.WriteLine($"Ho trovato {ContaCoppieValoriUguali(a)}");
        }
        public static void EseRicerca()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio ricerca ...");
            int n = Program.IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
            int[] a = new int[n];
            ClsVettori.CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
            int x = Program.IntroduciInteroPositivo("Inserisci un valore da cercare: ");
            CercaElementoVettore(a, x);
            Console.ReadKey(true);

        }
        public static void EseRicercaNoDuplicati()
        {
            Console.Clear();
            Console.WriteLine("... esecuzione esercizio ricerca ...");
            int[] a = new int[] {3, 56, 67, 2, 90 };
            ClsVettori.CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
            int x = Program.IntroduciInteroPositivo("Inserisci un valore da cercare: ");
            CercaElementoVettoreDisgiunto(a, x);
            Console.ReadKey(true);
        }

        private static void CercaElementoVettoreDisgiunto(int[] a, int x)
        {
            int i = 0;
            while (a[i] != x && i != a.Length-1)
                i++;
            if (a[i] == x)
                Console.WriteLine($"Trovato in posizione: {i}");
            else
                Console.WriteLine($"Non trovato");

        }

        public static void CercaElementoVettore(int[] v, int x)
        {
            bool trovato = false;
            for (int i = 0; i < v.Length; i++)
            {
                if (v[i] == x)
                {
                    trovato = true;
                    Console.WriteLine($"Trovato in posizione: {i}");
                }

            }
            if (!trovato)
            {
                Console.WriteLine($"Non trovato");
            }
        }
    }
}
