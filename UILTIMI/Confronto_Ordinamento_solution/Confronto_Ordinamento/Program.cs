using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Confronto_Ordinamento
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] a, b; 
            StampaTitolo();
            for (int n = 10000; n <= 50000; n += 10000)
            {
                DisegnaLinea();
                Console.WriteLine();
                a = new int[n];
                ClsOrdinamento.CaricaVettoreInteriCasuale(a);
                b = new int[n];
                Array.Copy(a, b, a.Length);
                long nTickSel = ClsOrdinamento.SelectionSort(a);
                long nTickBub = ClsOrdinamento.SelectionSort(b);
                StampaRiga(n, nTickSel, nTickBub);
            }
            Console.ReadKey();
        }

        private static void StampaTitolo()
        {
            Console.WriteLine("\n CONFRONTO ORDINAMENTI ");
            DisegnaLinea();
            Console.WriteLine($"\n|" + "N°".PadLeft(6) + "|".PadLeft(5) + " Ord.Sel  | Ord.Bub  |");
        }

        private static void StampaRiga(int n, long nTickSel, long nTickBub)
        {
            Console.WriteLine("| " + n.ToString("#,#").PadRight(9) + "|" + nTickSel.ToString("#,#").PadRight(10) + "|" + nTickBub.ToString("#,#").PadRight(10) + "|");
        }
        private static void DisegnaLinea()
        {
            Console.Write("+");
            for (int i = 0; i < 3; i++)
                Console.Write("+".PadLeft(11, '-'));
        }
    }
}
