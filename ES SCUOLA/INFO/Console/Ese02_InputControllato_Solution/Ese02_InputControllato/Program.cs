using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ese02_InputControllato
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num = IntroduciInteroPositivo();
            Console.WriteLine($"Hai introdotto il primo intero positivo -> {num}");

            num = IntroduciInteroPositivo();
            Console.WriteLine($"Hai introdotto il secondo intero positivo -> {num}");

            AttesaTasto("\nPremi un tasto per continuare il programma\n");

            double dec = IntroduciDecimale();
            Console.WriteLine($"Hai introdotto il decimale {dec}");

            AttesaTasto("\nPremi un tasto per chiudere il programma");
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

        static double IntroduciDecimale()
        {
            // input controllato di numero decimale
            double d;
            bool isDecOk;

            do
            {
                Console.Write("Introduci un numero decimale: ");
                isDecOk = double.TryParse(Console.ReadLine(), out d);
                if (!isDecOk)
                    Console.WriteLine("ATTENZIONE: hai introdotto una stringa!");
            }
            while (!isDecOk);

            return d;
        }
    }

}
