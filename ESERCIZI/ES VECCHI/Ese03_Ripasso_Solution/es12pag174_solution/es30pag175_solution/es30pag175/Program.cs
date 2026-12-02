using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es30pag175
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int y=1, x=1, n = IntroduciInteroPositivo();
            for (x = 1; x < n; x *= 2)
            {

            }
            do
            {
                y *= 2;
            } while (y < n);
            Console.WriteLine($"Il primo valore maggiore a {n} nella sequenza è {x} (for) {y} (do while)");
            AttesaTasto("Permere un tasto per concludere il programma");
        }

        static void AttesaTasto(string messaggio)
        {
            // Attesa tasto
            Console.WriteLine(messaggio);
            Console.ReadKey();
        }

        static int IntroduciInteroPositivo(string messaggio= "Introduci un numero intero positivo: ")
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
