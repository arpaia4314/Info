using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ES_MEDIA
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Calcolare la media di n valori in input (n>0)
            int num, somma = 0,x;
            num = introduciinteropositivo("INTRODUCI LA CARDANALITA' DI NUMERI DA INSERIRE: ");
            for (int i = 1; i <= num; i++)
            {
                x = introduciinteropositivo("INTRODUCI UN NUMERO INTERO POSITIVO: ");
            somma += x;
            }
            Console.WriteLine($"LA MEDIA E' DI {(double)somma/num:F2}"); //INVECE DI USARE UNA VARIABILE IN PIù USA {(double)somma/n:F2}
            attesaTasto("\nDIGITARE UN TASTO PER CHIUDERE IL PROGRAMMA");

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
