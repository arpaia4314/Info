using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettori3B
{
    internal class Program
    {
        static Random rnd=new Random(); //VG
        static void Main(string[] args)
        {
            //n = lunghezza generica del vettore
            int n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
            int[] a = new int[n];
            int[] b=new int[n];
            CaricaVettoreInteriCasuale(a,1,100, "Caricamento vettore a");//PARAMETRI ATTUALI!!! (PA)
            StampaVettoreInteri(a, "Stampa vettore a");
            //CopiaVettoreAinB(a, b);
            //CopiaVettoreAinvertitoInB(a, b);
            InvertiVettore(a);
            StampaVettoreInteri(a, "Stampa vettore a");
            //StampaVettoreInteri(b, "Stampa vettore b");
            Console.ReadKey(); 
        }

        private static void InvertiVettore(int[] v)
        {
            int j=v.Length-1;
            int aus;
            for (int i = 0; i < v.Length/2; i++)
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
            Console.WriteLine(msg);
            for (int i = 0; i < v.Length; i++)
                v[i] = rnd.Next(min, max+1);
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
