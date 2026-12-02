using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es11_pag174
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num = IntroduciInteroPositivo("\n Introduci il numero di coppie di valori \n");
            int cont = 0;
            int y, x;
            for (int i = 0; i < num; i++)
            {
                x= IntroduciInteroPositivo("\n Introduci il primo numero della coppia \n");
                y = IntroduciInteroPositivo("\n Introduci il secondo numero della coppia \n");
                if (x==y)
                {
                    cont++;
                }

            }
            Console.Write($"Il numero di coppie uguali è di {cont}");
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
