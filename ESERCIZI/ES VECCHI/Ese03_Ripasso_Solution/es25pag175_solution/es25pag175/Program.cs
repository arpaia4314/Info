using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es25pag175
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int e=5, s=0;
            for (int i = 0; i < 22; i++)
            {
                e *= 2;
                s += e;
            }
            Console.WriteLine($"Il valore finale è di {s}");
            AttesaTasto("Premere un tasto per terminare");
        }
        static void AttesaTasto(string messaggio)
        {
            // Attesa tasto
            Console.WriteLine(messaggio);
            Console.ReadKey();
        }
    }
}
