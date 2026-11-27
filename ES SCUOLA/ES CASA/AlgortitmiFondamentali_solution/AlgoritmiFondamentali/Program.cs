using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgoritmiFondamentali
{
    internal class Program
    {
        static Random rnd = new Random(); //VG
        static void Main(string[] args)
        {
            char scelta = ' ';
            do
            {
                //n = lunghezza generica del vettore
                int n;
                int[] v;
                int x;
                DisegnaMenu();
                scelta = Console.ReadKey(true).KeyChar;
                switch (scelta)
                {
                    case 'a':
                    case 'A':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
                        v = new int[n];
                        ClsVettori.CaricaVettoreInteriCasuale(v, 1, 100, "Carica vettore");
                        ClsVettori.StampaVettoreInteri(v, "Stampa vettore:");
                        x = IntroduciInteroPositivo("Inserisci il numero da ricercare: ");
                        ClsVettori.RicercaSequenzialeDisordinatoSenzaRipetizione(v, x);
                        Console.ReadKey(true);
                        break;
                    case 'b':
                    case 'B':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
                        v = new int[n];
                        ClsVettori.CaricaVettoreInteriCasuale(v, 1, 100, "Carica vettore");
                        ClsVettori.StampaVettoreInteri(v, "Stampa vettore:");
                        x = IntroduciInteroPositivo("Inserisci il numero da ricercare: ");
                        ClsVettori.RicercaSequenzialeDisordinatoConRipetizione(v, x);
                        Console.ReadKey(true);
                        break;
                    case 'c':
                    case 'C':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
                        v = new int[n];
                        ClsVettori.CaricaVettoreInteriCasualeOrdinatoCrescenteDisgiunto(v);
                        ClsVettori.StampaVettoreInteri(v, "Stampa vettore:");
                        x = IntroduciInteroPositivo("Inserisci il numero da ricercare: ");
                        ClsVettori.RicercaSequenzialeOrdinatoSenzaRipetizione(v, x);
                        Console.ReadKey(true);
                        break;
                    case 'd':
                    case 'D':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
                        v = new int[n];
                        ClsVettori.CaricaVettoreInteriCasualeOrdinatoCrescente(v);
                        ClsVettori.StampaVettoreInteri(v, "Stampa vettore:");
                        x = IntroduciInteroPositivo("Inserisci il numero da ricercare: ");
                        ClsVettori.RicercaSequenzialeOrdinatoConRipetizione(v, x);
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
        public static void DisegnaMenu()
        {
            Console.Clear();
            Console.WriteLine("*** ALGORITMI FONDAMENTALI ***");
            Console.WriteLine("--------------");
            Console.ResetColor();
            Console.WriteLine("a) Ricerca sequenziale insieme disordinato distinto");
            Console.WriteLine("b) Ricerca sequenziale insieme disordinato con ripetizioni");
            Console.WriteLine("c) Ricerca sequenziale insieme ordinato senza ripetizioni");
            Console.WriteLine("d) Ricerca sequenziale insieme ordinato con ripetizioni");
            Console.WriteLine("-------");
            Console.WriteLine("q) ESCI");
            Console.ResetColor();
        }
    }
}