using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace n22_pag175
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int q, r;

            int a = introduciInteroNonNegativo("introduci il dividendo intero: ");
            int b = introduciInteroPositivo("introduci il divisore intero: ");
            q = 0;
            r = 0;

            while (a >= b)
            {
                a = a - b;
                q++;

            }
            r = a;
            Console.WriteLine($"quoziente: {q} e resto: {r}");
            attesaTasto("adam non sa l'italiano");
            


        }
        static int introduciInteroPositivo(string messaggio)
        {
            int n;
            bool isNumOk;
            do
            {
                Console.Write(messaggio);
                isNumOk = int.TryParse(Console.ReadLine(), out n);
                if (!isNumOk) // il (!Nome_Variabile) il ! va a dire NOT quindi if NOT isNumOK fai questo
                    Console.WriteLine("ATTENZIONE: hai introdotto una stirnga o un numero decimale");
                else if (n <= 0)
                    Console.WriteLine("ATTENZIONE: hai introdotto un numero non positivo (>= 0)");
            }
            while (!isNumOk || n <= 0); // non usare (isNumOk == false) non è elegante usa sempre ! (NOT) è più elegante
            return n;

        }
        static int introduciInteroNonNegativo(string messaggio)
        {
            int n;
            bool isNumOk;
            do
            {
                Console.Write(messaggio);
                isNumOk = int.TryParse(Console.ReadLine(), out n);
                if (!isNumOk) // il (!Nome_Variabile) il ! va a dire NOT quindi if NOT isNumOK fai questo
                    Console.WriteLine("ATTENZIONE: hai introdotto una stirnga o un numero decimale");
                else if (n < 0)
                    Console.WriteLine("ATTENZIONE: hai introdotto un numero negativo (>= 0)");
            }
            while (!isNumOk || n < 0); // non usare (isNumOk == false) non è elegante usa sempre ! (NOT) è più elegante
            return n;

        }
        static void attesaTasto(string messaggio)
        {
            Console.WriteLine(messaggio);
            Console.ReadKey();
        }

        static double introduciDoublePositivo()
        {
            double d;

            bool isDecOK;
            do
            {
                Console.Write("Introduci un numero decimale: ");
                isDecOK = double.TryParse(Console.ReadLine(), out d);
                if (!isDecOK)
                    Console.WriteLine("ATTENZIONE: hai introdotto una stringa");
                else if (d <= 0)
                    Console.WriteLine("ATTENZIONE: hai introdotto un numero non positivo intero");

            }
            while (!isDecOK || d <= 0);
            return d;
        }
    }
}
