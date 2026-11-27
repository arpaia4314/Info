using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ES17_PAG118
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n, i;
            Console.Write("Inserire il numero di settimane che si vuole: ");
            n = int.Parse(Console.ReadLine());
            if (n==1)
            {
                n = 100 + 600;
            }
            else
            {
                n = 100 + 1100;
            }
            Console.Write("Digitare il numero di supplemento di lenzuola che si vuole: ");
            i = int.Parse(Console.ReadLine());
            n=n+(i*20);
            Console.Write($"La tariffa finale è di: {n}");
            Console.ReadKey();
        }
    }
}
