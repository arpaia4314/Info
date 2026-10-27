using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es12pag174
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num = IntroduciInteroPositivo("\n Introduci il numero di valori da inserire: \n");
            int magg = 0, min = 0, u = 0;
            int x, k;
            Console.Write("Inserie il numero k: ");
            k = int.Parse(Console.ReadLine());
            for (int i = 0; i < num; i++)
            {
                Console.Write("\n Introduci un numero da comparare a k: \n");
                x = int.Parse(Console.ReadLine());
                if (x > k)
                {
                    magg++;
                }
                else if (x < k)
                {
                    min++;
                }
                else
                {
                    u++;
                }

            }
            Console.Write($"I numeri uguali a k sono {u}\n");
            Console.Write($"I numeri maggiori a k sono {magg}\n");
            Console.Write($"I numeri minori a k sono {min}\n");
            AttesaTasto("\n Schiacciare un qualsiasi tasto per concludere il programma \n");

        }

        static int IntroduciInteroPositivo(string messaggio)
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

        static void AttesaTasto(string messaggio)
        {
            // Attesa tasto
            Console.WriteLine(messaggio);
            Console.ReadKey();
        }

    }
}
