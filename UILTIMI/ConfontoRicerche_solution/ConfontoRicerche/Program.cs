using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfontoRicerche
{
    internal class Program
    {
        static int[] v;
        static void Main(string[] args)
        {
            Console.WriteLine("\n CONFRONTO RICERCHE SEQ E BIN! ");
            DisegnaLinea();
            Console.WriteLine($"\n|" + "N°".PadLeft(6) + "|".PadLeft(4) + " Ric.SEQ | Ric.BIN |");
            int initialSize = 500000, lastSize = 5000000, inc = 100000;
            for (int size = initialSize; size <= lastSize; size+=inc)
            {
                v = new int[size];
                ClsVettori.CaricaVettoreInteriCasualeOrdinatoCrescenteDisgiunto(v);
                int x = ClsVettori.rnd.Next(1, size);
                long seqTicks = ClsVettori.RicSeqDisordinatoSenzaRipetizioni(v, x);
                long BinTicks = ClsVettori.RicercaBinaria(v, x);
                DisegnaLinea();
                Console.WriteLine();
                Console.WriteLine("|" + $"{size.ToString("N0")}".PadLeft(9) + "|" + $"{seqTicks.ToString("N0")}".PadLeft(9) + "|" + $"{BinTicks.ToString("N0")}".PadLeft(9) + "|");
            }
            DisegnaLinea();
            Console.ReadKey(true);
        }

        private static void DisegnaLinea()
        {
            Console.Write("+");
            for (int i = 0; i < 3; i++)
                 Console.Write("+".PadLeft(10, '-'));
            //Console.Write("----+");
        }
    }
}
