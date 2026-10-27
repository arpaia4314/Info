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
            int n = IntroduciInteroPositivo("Inserisci n: ");
            for (int i = 1; i <= n; i++) //conta le righe da stampare
            {
                for (int j = 1; j <= i; j++) //conta il n° di caratteri da stampare
                {
                    Console.Write($"{i}");
                }
                Console.WriteLine();
            }
            AttesaTasto("Buon intervallo!");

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
