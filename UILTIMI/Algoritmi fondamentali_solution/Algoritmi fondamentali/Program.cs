using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmi_fondamentali
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char scelta = ' ';
            int n, x;
            int[] v; //dichiarazione
            do
            {
                DisegnaMenu();
                scelta = Console.ReadKey(true).KeyChar;
                switch (scelta)
                {
                    case 'a':
                    case 'A':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
                        v = new int[n]; //istanziazione
                        ClsVettori.CaricaVettoreInteriManuale(v, "Carica vettore v");
                        ClsVettori.StampaVettoreInteri(v, "Stampa vettore v");
                        x = IntroduciInteroPositivo("Inserisci l'elemento da cercare: ");
                        ClsVettori.RicSeqDisordinatoSenzaRipetizioni(v, x);
                        Console.ReadKey(true);
                        break;
                    case 'b':
                    case 'B':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
                        v = new int[n]; //istanziazione
                        ClsVettori.CaricaVettoreInteriCasuale(v, 1, 10, "Carica vettore v");
                        ClsVettori.StampaVettoreInteri(v, "Stampa vettore v");
                        x = IntroduciInteroPositivo("Inserisci l'elemento da cercare: ");
                        ClsVettori.RicSeqDisordinatoConRipetizioni(v, x);
                        Console.ReadKey(true);
                        break;
                    case 'c':
                    case 'C':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
                        v = new int[n]; //istanziazione
                        ClsVettori.CaricaVettoreInteriCasualeOrdinatoCrescenteDisgiunto(v);
                        ClsVettori.StampaVettoreInteri(v, "Stampa vettore v");
                        x = IntroduciInteroPositivo("Inserisci l'elemento da cercare: ");
                        ClsVettori.RicSeqOrdinatoSenzaRipetizioni(v, x);
                        Console.ReadKey(true);
                        break;
                    case 'd':
                    case 'D':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
                        v = new int[n]; //istanziazione
                        ClsVettori.CaricaVettoreInteriCasualeOrdinatoCrescente(v);
                        ClsVettori.StampaVettoreInteri(v, "Stampa vettore v");
                        x = IntroduciInteroPositivo("Inserisci l'elemento da cercare: ");
                        ClsVettori.RicSeqOrdinatoConRipetizioni(v, x);
                        Console.ReadKey(true);
                        break;
                    case 'e':
                    case 'E':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
                        v = new int[n]; //istanziazione
                        ClsVettori.CaricaVettoreInteriCasualeOrdinatoCrescenteDisgiunto(v);
                        ClsVettori.StampaVettoreInteri(v, "Stampa vettore v");
                        x = IntroduciInteroPositivo("Inserisci l'elemento da cercare: ");
                        ClsVettori.RicercaBinaria(v, x);
                        Console.ReadKey(true);
                        break;
                    case 'f':
                    case 'F':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
                        v = new int[n]; //istanziazione
                        ClsVettori.CaricaVettoreInteriCasuale(v,1,1000,"Carico vettore casuale");
                        ClsVettori.StampaVettoreInteri(v, "Stampa vettore v da ordinare");
                        ClsVettori.SelectionSort(v);
                        ClsVettori.StampaVettoreInteri(v, "Stampa vettore v ordinato");
                        Console.ReadKey(true);
                        break;
                    case 'g':
                    case 'G':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
                        v = new int[n]; //istanziazione
                        ClsVettori.CaricaVettoreInteriCasuale(v,1,1000,"Carico vettore casuale");
                        ClsVettori.StampaVettoreInteri(v, "Stampa vettore v da ordinare");
                        ClsVettori.BubbleSort(v);
                        ClsVettori.StampaVettoreInteri(v, "Stampa vettore v ordinato");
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

        private static void DisegnaMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("*** ALGORITMI FONDAMENTALI ***");
            Console.WriteLine("------------------------------");
            Console.ResetColor();
            Console.WriteLine("a) Ric.Seq. insieme DISORDINATO e SENZA RIPETIZIONI");
            Console.WriteLine("b) Ric.Seq. insieme DISORDINATO e CON RIPETIZIONI");
            Console.WriteLine("c) Ric.Seq. insieme ORDINATO e SENZA RIPETIZIONI");
            Console.WriteLine("d) Ric.Seq. insieme ORDINATO e CON RIPETIZIONI");
            Console.WriteLine("e) Ric.Binaria insieme ORDINATO e SENZA RIPETIZIONI");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("f) Ordinamento per SELEZIONE");
            Console.WriteLine("g) Ordinamento per SCAMBIO");

            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("\nq) ESCI");
            Console.ResetColor();
        }
        public static int IntroduciInteroPositivo(string messaggio)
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
