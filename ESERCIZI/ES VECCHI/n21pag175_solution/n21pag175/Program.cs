using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace n21pag175
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a, b;
            int i = 1, cont = 0;
            do
            {
                a = introduciinteropositivo($"Inserire il primo valore della coppia numero {i}: ");
                b = introduciinteropositivo($"Inserire il secondo valore della coppia numero {i}: ");
                cont += 1;
                i++;
            }
            while (a <= b);
            if (cont == 0)
                Console.WriteLine("Il numero b è maggiore");
            else
            {
                Console.WriteLine("I numeri sono uguali");
                Console.WriteLine($"Le coppie inserite sono {cont}");
            }
            attesaTasto("Premere qualsiasi tasto per concludere il programma");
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
    }
}
