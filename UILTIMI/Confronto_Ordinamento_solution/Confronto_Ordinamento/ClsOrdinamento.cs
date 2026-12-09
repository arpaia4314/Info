using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Confronto_Ordinamento
{
    internal class ClsOrdinamento
    {
        private static Random rnd = new Random();
        static Stopwatch swSelection = new Stopwatch();
        static Stopwatch swBubble = new Stopwatch();

        public static void CaricaVettoreInteriCasuale(int[] v) //PARAMETRI FORMALI!!! (PF)
        {
            for (int i = 0; i < v.Length; i++)
                v[i] = rnd.Next(1, 100000);
        }
        public static long SelectionSort(int[] v)
        {
            swSelection.Reset();
            swSelection.Start();
            int posmin, aus;
            int n = v.Length;
            //conta il numero di passi (fisso)
            for (int i = 0; i <= n - 2; i++)
            {
                posmin = i;
                //conta il numero di confronti (fisoo ad ogni pass)
                for (int j = i + 1; j <= n - 1; j++)
                    if (v[posmin] > v[j])
                        posmin = j;
                if (posmin != i)
                {
                    //eventuale scambio
                    aus = v[i];
                    v[i] = v[posmin];
                    v[posmin] = aus;
                }
            }
            swSelection.Stop();
            long n_ticks = swSelection.ElapsedTicks;
            return n_ticks;
        }
        public static long BubbleSort(int[] v)
        {
            swBubble.Reset();
            swBubble.Start();
            int i = -1;
            bool scambio;
            int n = v.Length;
            int aus;
            do
            {
                i++;
                scambio = false;
                for (int j = n - 2; j >= i; j--)
                {
                    if (v[j] > v[j + 1])
                    {
                        aus = v[j];
                        v[j] = v[j + 1];
                        v[j + 1] = aus;
                        scambio = true;
                    }
                }
            }
            while (i != n - 2 && scambio);
            swBubble.Stop();
            long n_ticks = swBubble.ElapsedTicks;
            return n_ticks;
        }
    }
}
