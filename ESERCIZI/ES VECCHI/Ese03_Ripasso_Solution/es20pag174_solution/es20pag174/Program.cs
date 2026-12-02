using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es20pag174
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n1, n2, p;
            n1 = IntroduciInteroPositivo();
            n2=IntroduciInteroPositivo();
            for(int i = 0; i<n1; i++)
            {
                p = n2;
                n2 += p;
            }
            Console.Write($"La somma finale è di: {n2}");
            AttesaTasto("Premere un tasto per concludere");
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
