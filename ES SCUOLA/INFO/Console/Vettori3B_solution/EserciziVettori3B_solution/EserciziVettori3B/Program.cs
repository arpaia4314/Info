using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EserciziVettori3B
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //n = lunghezza generica del vettore
            int n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
            int[] a = new int[n];
            CaricaVettoreInteri(a, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            CalcolaMediaVettore(a);
            StampaVettoreInteri(a, "Stampa vettore a");
            Console.ReadKey();
        }

        private static void CalcolaMediaVettore(int[] v)
        {
            double somma = 0;
            for (int i = 0; i < v.Length; i++) 
                somma += v[i];
            Console.WriteLine($"La media è {(somma / v.Length):F2}");
        }

        private static void StampaVettoreInteri(int[] v, string msg) //PF
        {
            Console.WriteLine(msg);
            for (int i = 0; i < v.Length; i++)
                Console.WriteLine($"Pos.{i}: {v[i]}");
        }

        //i PA sostituiscono i PF all'atto del richiamo del stp
        private static void CaricaVettoreInteri(int[] v, string msg) //PARAMETRI FORMALI!!! (PF)
        {
            Console.WriteLine(msg);
            for (int i = 0; i < v.Length; i++)
            {
                Console.Write($"Inserisci elemento in pos.{i}: ");
                v[i] = Convert.ToInt32(Console.ReadLine());
            }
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
