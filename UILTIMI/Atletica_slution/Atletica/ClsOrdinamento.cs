using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atletica
{
    internal class ClsOrdinamento
    {
        public static void SelectionSort(string[] nazionalità, string[] atleti)
        {
            int posmin;
            string aus;
            int n = nazionalità.Length;
            //conta il numero di passi (fisso)
            for (int i = 0; i <= n - 2; i++)
            {
                posmin = i;
                //conta il numero di confronti (fisoo ad ogni pass)
                for (int j = i + 1; j <= n - 1; j++)
                    if (nazionalità[posmin].CompareTo(nazionalità[j]) > 0)
                        posmin = j;
                if (posmin != i)
                {
                    //eventuale scambio
                    aus = nazionalità[i];
                    nazionalità[i] = nazionalità[posmin];
                    nazionalità[posmin] = aus;

                    aus = atleti[i];
                    atleti[i] = atleti[posmin];
                    atleti[posmin] = aus;
                }
            }
        }

        internal static void StampaVettori(string[] nazionalità, string[] atleti)
        {
            DisegnaLinea();
            Console.WriteLine("|" + "ATLETI".PadRight(20) + "|" + "NAZIONALIA'".PadRight(15) + "|");
            for (int i = 0; i < nazionalità.Length; i++)
            {
                DisegnaLinea();
                Console.WriteLine("|" + atleti[i].PadRight(20) + "|" + nazionalità[i].PadRight(15) + "|");
            }
            DisegnaLinea();
        }

        public static void DisegnaLinea()
        {
            Console.Write("+");
            for (int i = 0; i < 2; i++)
            {
                if (i==1)
                    Console.Write("+".PadLeft(16, '-'));
                else
                    Console.Write("+".PadLeft(21, '-'));
            }
            Console.WriteLine();
        }

        internal static void ContaNazionalità(string[] nazionalità, string[] atleti)
        {
            Console.WriteLine("\n");
            int cont;
            int j = 0;
            for (int i = 0; i < nazionalità.Length ; i = j)
            {
                cont = 0;
                while (j < nazionalità.Length && nazionalità[i] == nazionalità[j])
                {
                    cont++;
                    j++;
                }
                Console.WriteLine($"Atleti {nazionalità[i]} -- {cont}");
            }
        }

        internal static void ContaNazionalitàInput(string[] nazionalità, string[] atleti)
        {
            Console.WriteLine("\n");
            int cont = 0;
            bool sup = false;
            int i = 0;
            Console.Write("Inserisci una nazionalità: ");
            string input = Console.ReadLine();
            while (i < nazionalità.Length && !sup)
            {
                if (nazionalità[i] == nazionalità[i])
                    cont++;
                else if (nazionalità[i].CompareTo(input) > 0)
                    sup = true;

            }
            if (cont != 0)
                Console.WriteLine($"Atleti {input} -- {cont}");
            else
                Console.WriteLine($"{input} non ha atleti ");
        }
    }
}
