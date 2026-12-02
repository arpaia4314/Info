using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmi_fondamentali
{
    internal class ClsVettori
    {
        private static Random rnd = new Random();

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
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(msg);
            Console.ResetColor();
            for (int i = 0; i < v.Length; i++)
                Console.WriteLine($"Pos.{i}: {v[i]}");
        }

        public static void CaricaVettoreInteriCasualeOrdinatoCrescenteDisgiunto(int[] v)
        {
            //NON accetto valori ordinati ripetuti
            int seed = 5;
            v[0] = rnd.Next(1, 6);
            for (int i = 1; i < v.Length; i++)
                v[i] = rnd.Next(v[i - 1] + 1, v[i - 1] + 1 + seed);
        }

        public static void CaricaVettoreInteriCasualeOrdinatoCrescente(int[] v)
        {
            //accetto anche valori ordinati ripetuti
            v[0] = rnd.Next(1, 101);
            for (int i = 1; i < v.Length; i++)
                do
                    v[i] = rnd.Next(1, 101);
                while (v[i] < v[i - 1]);
        }

        public static void CaricaVettoreInteriManualeOrdinatoCrescente(int[] v)
        {
            Console.Write("Inserisci un elemento: ");
            v[0] = Convert.ToInt32(Console.ReadLine());
            for (int i = 1; i < v.Length; i++)
                do
                {
                    Console.Write("Inserisci un elemento: ");
                    v[i] = Convert.ToInt32(Console.ReadLine());
                }
                while (v[i] < v[i - 1]);
        }

        public static void CaricaVettoreInteriManuale(int[] v, string msg) //PARAMETRI FORMALI!!! (PF)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(msg);
            Console.ResetColor();
            for (int i = 0; i < v.Length; i++)
            {
                Console.Write($"Inserisci elemento in pos.{i}: ");
                v[i] = Convert.ToInt32(Console.ReadLine());
            }
        }

        public static void RicSeqDisordinatoSenzaRipetizioni(int[] v, int x)
        {
            int n=v.Length;
            int i = 0;
            while (v[i] != x && i != n - 1)
                i++;
            if (v[i] == x)
                Console.WriteLine($"Trovato in pos: {i}");
            else
                Console.WriteLine("Non trovato");
        }

        public static void RicSeqDisordinatoConRipetizioni(int[] v, int x)
        {
            int n=v.Length;
            bool trovato = false;
            for (int i = 0; i < n; i++)
                if(v[i] == x)
                {
                    Console.WriteLine($"Trovato in pos: {i}");
                    trovato = true; 
                }
            if (!trovato)
                Console.WriteLine("Non trovato"); 
        }

        public static void RicSeqOrdinatoSenzaRipetizioni(int[] v, int x)
        {
            int n = v.Length;
            int i = 0;
            while (v[i] < x && i != n - 1)
                i++;
            if (v[i] == x)
                Console.WriteLine($"Trovato in pos: {i}");
            else
                Console.WriteLine("Non trovato");
        }

        public static void RicSeqOrdinatoConRipetizioni(int[] v, int x)
        {
            int n = v.Length;
            int i = 0;
            bool trovato = false;
            bool superato = false;
            while (!superato && i<=n-1)
            {
                if (v[i]==x)
                {
                    Console.WriteLine($"Trovato in pos: {i}");
                    trovato=true;
                    i++;
                }
                else
                {
                    if (v[i] > x)
                        superato = true;
                    else
                        i++;
                }
            }
            if(!trovato)
                Console.WriteLine("Non trovato");
        }

        internal static void RicBinSenzaRipetizioni(int[] v, int x)
        {
            int n = v.Length, sup = 0, inf = n - 1, metà;
            do
            {
                metà = (inf + sup) / 2;
                if (v[metà]!=x)
                {
                    if (v[metà] > x)
                        inf = metà - 1;
                    else
                        sup = metà + 1;

                }

            } while (v[metà] != x && sup <=inf);
            if (v[metà] == x)
                Console.WriteLine($"Trovato in pos: {metà}");
            else
                Console.WriteLine("Non trovato");

        }
    }
}
