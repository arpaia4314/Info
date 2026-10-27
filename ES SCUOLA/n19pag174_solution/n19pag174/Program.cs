using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace n19pag174
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = introduciinteropositivo();
            for (int i = 0; i <= n; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write($"{i}");
                }
                Console.WriteLine();
            }
            attesaTasto("Buon intervallo");

        }
        static void attesaTasto(string messaggio)
        {
            Console.WriteLine(messaggio);
            Console.ReadKey();
        }
        static int introduciinteropositivo()
        {

            int n;
            bool isNumOK;
            do
            {
                Console.Write("INTRODUCI UN NUMERO INTERO POSITIVO: ");
                isNumOK = int.TryParse(Console.ReadLine(), out n);
                if (!isNumOK)
                {
                    Console.WriteLine("ATTENZIONE: HAI INTRODOTTO UN NUMERO NON INTERO O UNA STRINGA!");
                }
                else if (n <= 0)
                {
                    Console.WriteLine($"HAI INTRODOTTO IL NUMERO {n}");
                }

            } while (!isNumOK || n <= 0);
            return n;
        }
    }
}
