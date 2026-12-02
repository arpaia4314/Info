using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es29_aggiuntivi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = IntroduciInteroPositivo();
            Console.Write($"I fattori di {n} sono: ");
            for (int i = 1; i <= n; i++)
            {
                if (n % i == 0)
                {
                    if (i==n)
                    {
                        Console.WriteLine($"{i}.");
                    }
                    else
                    {
                        Console.Write($"{i},");
                    }
                }
            }
            Console.ReadKey(true);
        }

        static int IntroduciInteroPositivo()
        {
            // input controllato di intero positivo
            int n;
            bool isNumOk;

            do
            {
                Console.Write("Introduci un numero intero positivo: ");
                isNumOk = int.TryParse(Console.ReadLine(), out n);
                if (!isNumOk)
                    Console.WriteLine("ATTENZIONE: hai introdotto una stringa o un numero decimale!");
                else if (n <= 0)
                    Console.WriteLine("ATTENZIONE: hai introdotto un numero intero non positivo");
            }
            while (!isNumOk || n <= 0);

            return n;
        }
    }
}
