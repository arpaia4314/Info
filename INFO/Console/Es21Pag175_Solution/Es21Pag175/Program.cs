using System;
using System.Collections.Generic;
using System.Deployment.Internal;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Es21Pag175
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int cont = 0;
            int a, b;
            do
            {
                a = IntroduciIntero("inserisci il primo valore");
                b = IntroduciIntero("inserisci il secodno valore");
                cont++;

            } while (a != b);
            Console.WriteLine($" ho fornito in input {cont} coppie");
            AttesaTasto("GAME OVER");
   
        }
        static void AttesaTasto(string messaggio)
        {
            // Attesa tasto
            Console.WriteLine(messaggio);
            Console.ReadKey();
        }

        static int IntroduciIntero(string messaggio)
        {
            // input controllato di un valore intero
            int n; //variabile locale 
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
