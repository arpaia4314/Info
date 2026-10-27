using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Es22Pagina175Correzione
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a, b;
        }
        static int IntroduciInteroPositivo()
        {
            // input controllato di intero positivo(>0)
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
        static int IntroduciInteroNonNegativo()
        {
            // input controllato di intero positivo(>=0)
            int n;
            bool isNumOk;

            do
            {
                Console.Write("Introduci un numero intero positivo maggiore o uguale a 0: ");
                isNumOk = int.TryParse(Console.ReadLine(), out n);
                if (!isNumOk)
                    Console.WriteLine("ATTENZIONE: hai introdotto una stringa o un numero decimale!");
                else if (n < 0)
                    Console.WriteLine("ATTENZIONE: hai introdotto un numero intero negativo");
            }
            while (!isNumOk || n < 0);

            return n;
        }
    }
}
