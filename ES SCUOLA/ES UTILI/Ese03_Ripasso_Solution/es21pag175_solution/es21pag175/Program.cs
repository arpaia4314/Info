using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es21pag175
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double a, b;
            int i=1, cont = 0;
            do 
            {
                a = IntroduciDecimale($"Inserire il primo valore della coppia numero {i}: "); 
                b = IntroduciDecimale($"Inserire il secondo valore della coppia numero {i}: ");
                cont += 1;
            } 
            while (a<=b);
            if (cont == 0)
                Console.Write("Il numero b è maggiore");
            else
            {
                Console.Write("I numeri sono uguali");
                Console.Write($"Le coppie inserite sono {cont}");
            }
            AttesaTasto("Premere qualsiasi tasto per concludere il programma");
        }

        static double IntroduciDecimale(string messaggio)
        {
            // input controllato di numero decimale
            double d;
            bool isDecOk;

            do
            {
                Console.Write(messaggio);
                isDecOk = double.TryParse(Console.ReadLine(), out d);
                if (!isDecOk)
                    Console.WriteLine("ATTENZIONE: hai introdotto una stringa!");
            }
            while (!isDecOk);

            return d;
        }
        static void AttesaTasto(string messaggio)
        {
            // Attesa tasto
            Console.WriteLine(messaggio);
            Console.ReadKey();
        }
    }
}
