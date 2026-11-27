using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ese08_Pag117
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Esercizio 8, Pagina 117");

            int a, b, c;
            double d;

            Console.Write("Introduci a: ");
            a = int.Parse(Console.ReadLine());

            Console.Write("Introduci d: ");
            d = double.Parse(Console.ReadLine());

            Console.Write($"Il valore di a è {a} - il valore di d è {d:N2}");

            Console.ReadKey();
        }
    }
}
