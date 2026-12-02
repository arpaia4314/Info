using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Es9_pag117
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double a,b,c,t, media;
            Console.Write("Inserire la prima temperatura ");
            a= double.Parse(Console.ReadLine());
            Console.Write("Inserire la seeconda temperatura ");
            b = double.Parse(Console.ReadLine());
            Console.Write("Inserire la terza temperatura ");
            c = double.Parse(Console.ReadLine());
            Console.Write("Inserire la temperatura massima ");
            t = double.Parse(Console.ReadLine());
            media = (a + b + c) / 3;
                if(media<t)
            {
                Console.WriteLine("Accendi");
            }
            else
            {
                Console.WriteLine("NO");
            }
            Console.WriteLine($"La media è di {media:N2} gradi"); //:N2 SEVRE PER INSERIRE QUANTI NUMERI DOPO LA VIRGOLA
                Console.ReadKey();

        }
    }
}
