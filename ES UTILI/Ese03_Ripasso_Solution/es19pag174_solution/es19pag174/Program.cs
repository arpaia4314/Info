using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es19pag174
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n;
            n = IntroduciInteroPositivo();
            for(int i = 0; i<=0; i++)
            {
                for(int j = 0; j<=i; j++)
                {
                    Console.Write($"{i}");
                }
                Console.WriteLine();
            }
            AttesaTasto("Premere un qualsiasi tasto per concludere");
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

        static void AttesaTasto(string messaggio)
        {
            // Attesa tasto
            Console.WriteLine(messaggio);
            Console.ReadKey();
        }
    }
}
