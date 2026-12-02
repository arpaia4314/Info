using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfontoRicerche
{
    public class ClsVettori
    {
        public static Random rnd = new Random();

        public static void CaricaVettoreInteriCasualeOrdinatoCrescenteDisgiunto(int[] v)
        {
            //NON accetto valori ordinati ripetuti
            int seed = 3;
            v[0] = rnd.Next(1, 6);
            for (int i = 1; i < v.Length; i++)
                v[i] = rnd.Next(v[i - 1] + 1, v[i - 1] + 1 + seed);
        }
        public static long RicSeqDisordinatoSenzaRipetizioni(int[] v, int x)
        {
            Stopwatch sw = Stopwatch.StartNew();
            int n=v.Length;
            int i = 0;
            while (v[i] != x && i != n - 1)
                i++;
            return sw.ElapsedTicks;
        }
        public static long RicercaBinaria(int[] v, int x)
        {
            Stopwatch sw = Stopwatch.StartNew();
            int n = v.Length;
            int sup = 0;
            int inf=n-1;
            int metà;
            do
            {
                metà=(inf+sup)/2;
                if (v[metà]!=x)
                {
                    if (v[metà] > x)
                        inf = metà - 1;
                    else
                        sup = metà + 1;
                }
            } 
            while (v[metà]!=x && sup <= inf);
            return sw.ElapsedTicks;
        }
    }
}
