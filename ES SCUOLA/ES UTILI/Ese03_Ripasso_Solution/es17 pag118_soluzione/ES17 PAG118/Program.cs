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
            double na, nb, nc;
            string a, b, c;
            na = double.Parse(Console.ReadLine());
            nb = double.Parse(Console.ReadLine());
            nc = double.Parse(Console.ReadLine());

            a = string.Parse(Console.ReadLine());
            b = string.Parse(Console.ReadLine());
            c = string.Parse(Console.ReadLine());
            if (na >= 300)
            {
                na = na * 0,30;
            }
            else if (200 < na < 300)
            {
                na = na * 0,20;
            }
            else if (200 >= na)
            {
                na = na * 0,10;
            }

            if (nb >= 300)
            {
                nb = nb * 0,30;
            }
            else if (200 < nb < 300)
            {
                nb = nb * 0,20;
            }
            else if (200 >= nb)
            {
                nb = nb * 0,10;
            }

            if (nc >= 300)
            {
                nc = nc * 0,30;
            }
            else if (200 < nc < 300)
            {
                nc = nc * 0,20;
            }
            else if (200 >= nc)
            {
                nc = nc * 0,10;
            }

            if(na>nb && na>nc)
            {
                Console.WriteLine($"Il libro più venduto è il {a} con un incasso di {na}.");
            }
            else if (nb>nc)
            {  
                Console.WriteLine($"Il libro più venduto è il {b} con un incasso di {nb}.");
            }
            else if (nb<nc)
            {
                Console.WriteLine($"Il libro più venduto è il {c} con un incasso di {nc}.");
            }
        }
    }
}
