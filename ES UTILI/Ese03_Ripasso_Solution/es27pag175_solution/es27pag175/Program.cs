using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es27pag175
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = IntroduciInteroPositivo();
            int p = 0, s = 1;
            for (int i = 1; i<=n; i++)
            {
                p = s;
                s += p;
            }
            Console.WriteLine($"Il numero nella posizione {n}^ nella seguenza di fibonacci è il {s}");
            AttesaTasto("Premere un pulsante per concludere");
        }

        static void AttesaTasto(string messaggio)
        {
            // Attesa tasto
            Console.WriteLine(messaggio);
            Console.ReadKey();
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
