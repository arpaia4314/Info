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
            int a, b, q,r;
            a = IntroduciInterNonNegativo("Introduci ill dividendo: ");
            b = IntroduciInteroPositivo("Introduci ill divisore: ");
            q = 0;
            r = 0;
            while (a>=b)
            {
                a = a - b;
                q++;
            }
            r = a;
            Console.WriteLine($"Quoziente: {q} e resto: {r}");
            AttesaTasto("GAME OVER");



        }

        static void AttesaTasto(string messaggio)
        {
            // Attesa tasto
            Console.WriteLine(messaggio);
            Console.ReadKey();
        }


        static int IntroduciInteroPositivo(string messaggio)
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
        static int IntroduciInterNonNegativo(string messaggio)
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
                else if (n < 0)
                    Console.WriteLine("ATTENZIONE: hai introdotto un numero intero negativo");
            }
            while (!isNumOk || n < 0);

            return n;
        }
    }
}
