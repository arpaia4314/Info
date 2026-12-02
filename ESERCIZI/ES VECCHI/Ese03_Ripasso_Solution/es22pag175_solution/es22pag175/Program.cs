using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es22pag175
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int cont =0, a = IntroduciInteroPositivo("Introduci un numero intero positivo come dividendo: "), b=IntroduciInteroPositivo("Introduci un numero intero positivo come divisore: ");
            do
            {
                a -= b;
                cont++;
            } while (a > b);
            Console.Write($"Il quoziente è di: {cont}");
            Console.Write($"Il resto è di: {a}");
            AttesaTasto("Premere un pulsante per concludere il programma");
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
    }
}
