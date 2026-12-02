using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace n11pag174
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n, a, b, coppie = 0;
            n = introduciinteropositivo("Inserisci n maggiore di 0");
            for (int i = 1; i<=n; i++)
            {
                a = introduciintero($"Inserisci il primo valore della coppia numero {i}");
                b = introduciintero($"Inserisci il secondo valore della coppia numero {i}");
                if (a == b)
                    coppie++;
            }
            Console.WriteLine($"Ho trovato {coppie} coppie");
            attesaTasto("Premi tasto per uscire");
        }
        static void attesaTasto(string messaggio)
        {
            Console.WriteLine(messaggio);
            Console.ReadKey();
        }
        static int introduciinteropositivo(string messaggio)
        {

            int n;
            bool isNumOK;
            do
            {
                Console.Write(messaggio);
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

        static int introduciintero(string messaggio)
        {

            int n;
            bool isNumOK;
            do
            {
                Console.Write("INTRODUCI UN NUMERO INTERO: ");
                isNumOK = int.TryParse(Console.ReadLine(), out n);
                if (!isNumOK)
                {
                    Console.WriteLine("ATTENZIONE: HAI INTRODOTTO UN NUMERO NON INTERO O UNA STRINGA!");
                }

            } while (!isNumOK);
            return n;
        }

    }
}
