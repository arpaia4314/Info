using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es8pag174
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n1, n2, s = 0, o=0;
            n1 = IntroduciInteroPositivo();
            n2 = IntroduciInteroPositivo();
            if (n1 > n2)
            {
                for (int i = n2; i <= n1; i++) { s += i; }

            }
            else
                for (int i = n1; i <= n2; i++) { s += i; }
            Console.WriteLine($"La somma è {s}");
            Console.WriteLine($"{o}");
            AttesaTasto("Premi un pulsante per finire");

        
        
        
        
        
        
        
        }

        static void AttesaTasto(string messaggio)
        {
            // Attesa tasto
            Console.WriteLine(messaggio);
            Console.ReadKey();
        }
        static int IntroduciInteroPositivo()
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
    }
}
