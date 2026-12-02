using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgoritmiFondamentali
{
    internal class ClsVettori
    {
        static Random rnd = new Random();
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
            Console.ResetColor();
            for (int i = 0; i < v.Length; i++)
                Console.WriteLine($"Pos.{i}: {v[i]}");
        }
        internal static void RicercaSequenzialeDisordinatoSenzaRipetizione(int[] v1, int v2)
        {
            int i = 0;
            bool trovato = false;
            while (i < v1.Length && !trovato)
            {
                if (v1[i] == v2)
                    trovato = true;
                else
                    i++;
            }
            if (trovato)
                Console.WriteLine($"Il valore {v2} è stato trovato in posizione {i}");
            else
                Console.WriteLine($"Il valore {v2} non è stato trovato");
        }

        internal static void RicercaSequenzialeDisordinatoConRipetizione(int[] v, int x)
        {
            int n = v.Length;
            bool trovato = false;
            for (int i = 0; i < n; i++)
            {
                if (v[i] == x)
                {
                    trovato = true;
                    Console.WriteLine($"Il valore {x} è stato trovato in posizione {i}");
                }
            }   
            if (!trovato)
                    Console.WriteLine($"Il valore {x} non è stato trovato");
        }

        internal static void RicercaSequenzialeOrdinatoSenzaRipetizione(int[] v, int x)
        {
            int i = 0;
            bool trovato = false;
            while (i <= x && !trovato)
            {
                if (v[i] == x)
                    trovato = true;
                else
                    i++;
            }
            if (trovato)
                Console.WriteLine($"Il valore {x} è stato trovato in posizione {i}");
            else
                Console.WriteLine($"Il valore {x} non è stato trovato");
        }

        internal static void RicercaSequenzialeOrdinatoConRipetizione(int[] v, int x)
        {
            int i = 0;
            bool trovato = false;
            bool superato = false;
            while (i <= v.Length - 1 && !superato)
            {
                if (v[i] == x)
                {
                    Console.WriteLine($"Il valore {x} è stato trovato in posizione {i}");
                    trovato = true;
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
        }
    }
}
