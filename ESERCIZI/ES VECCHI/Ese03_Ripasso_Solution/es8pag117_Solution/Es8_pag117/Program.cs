using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Es8_pag117
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Esercizio 8 pag 117");
            int a, b, c, diff;
            Console.Write("Introduci a:");
            a=int.Parse(Console.ReadLine());
            Console.Write("Introduci b:");
            b =int.Parse(Console.ReadLine());
            Console.Write("Introduci c:");
            c =int.Parse(Console.ReadLine());
            diff = b - a;
            if (c - b == diff)
                Console.Write("I numeri sono in progerssione");
            else
                Console.Write("I numeri non sono in progerssione");

            Console.ReadKey();
        }
    }
}
