using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es7pag174
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n, pari=0, positivi=0, x;
            n = IntroduciInteroPositivo("Inserire un numero");
            for(int i=1; i<=n; i++)
            {
                x = IntroduciIntero("Inserire un numero");
                if (x % 2 == 0)
                    pari++;
                if(x>0)
                    positivi++;
            }
            Console.WriteLine($"PARI: {pari} - DISPARI: {n - pari}");
            Console.WriteLine($"POSITIVI: {positivi} - NEGATIVI: {n - positivi}");
            AttesaTasto("Premi un tasto per finire");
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
        static int IntroduciIntero(string messaggio)
        {
            // input controllato di intero 
            int n;
            bool isNumOk;

            do
            {
                Console.Write("Introduci un numero intero: ");
                isNumOk = int.TryParse(Console.ReadLine(), out n);
                if (!isNumOk)
                    Console.WriteLine("ATTENZIONE: hai introdotto una stringa o un numero decimale!");
            }
            while (!isNumOk);

            return n;
        }
    }
}
