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
            int coppie = 0;
            int a, b;
            int n;
            n = IntroduciInteroPositivo("Inserisci n > 0: ");
            for (int i = 1;i<=n;i++)
            {
                a = IntroduciIntero($"Introduci il primo valore della coppia n° {i}: ");
                b = IntroduciIntero($"Introduci il secondo valore della coppia n° {i}: ");
                if(a==b)
                    coppie++;
            }
            Console.WriteLine($"Ho trovato {coppie} coppie");
            AttesaTasto("Premi un tasto per uscire");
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
        static int IntroduciIntero(string messaggio)
        {
            // input controllato di intero
            int n;
            bool isNumOk;

            do
            {
                Console.Write(messaggio);
                isNumOk = int.TryParse(Console.ReadLine(), out n);
                if (!isNumOk)
                    Console.WriteLine("ATTENZIONE: hai introdotto una stringa o un numero decimale!");
            }
            while (!isNumOk);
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
