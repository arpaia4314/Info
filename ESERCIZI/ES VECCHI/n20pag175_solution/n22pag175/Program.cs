using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace n22pag175
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a, b, somma = 0;
            a = introduciinteropositivo("inserisci il moltiplicando");
            b = introduciinteropositivo("inserisci il moltiplicatore");
            Console.Write($"{a}*{b}=");
            for (int i = 1; i<= b; i++)
            {
                somma += a;
                if (i != b)
                    Console.Write($"{a}+");
                else
                    Console.Write($"{a}");

                
            }
            Console.WriteLine($"{a} per {b} è uguale a {somma} ");
            attesaTasto("GAME OVER");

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
