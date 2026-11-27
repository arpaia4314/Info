using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es23pag175
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = IntroduciInteroPositivo("Inserire la base: "), y = IntroduciInteroPositivo("Inserire l'esponente: "), p;
            for (int i = 1; i <= y; i++)
            {
                p = x;
                x = p * x;
            }
            Console.WriteLine($"Il risultato dell'elevazione a {y} è uguale a {x}");
            AttesaTasto("Premere qualsiasi tasto per concludere il programma");
        }

        static void AttesaTasto(string messaggio)
        {
            // Attesa tasto
            Console.WriteLine(messaggio);
            Console.ReadKey();
        }

        static int IntroduciInteroPositivo(string messaggio)
        {
            // input controllato di intero positivo
            int n;
            bool isNumOk;

            do
            {
                Console.Write(messaggio);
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
