using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace n21pag175
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int cont = 0;
            int a, b;
            do
            {
                a = IntroduciIntero("Inserisci il primo valore: ");
                b = IntroduciIntero("Inserisci il secondo valore: ");
                cont++;
            } 
            while (a!=b);
            Console.WriteLine($"Ho fornito in input {cont} coppie");
            AttesaTasto("GAME OVER");
        }
        static void AttesaTasto(string messaggio)
        {
            // Attesa tasto
            Console.WriteLine(messaggio);
            Console.ReadKey();
        }

        static int IntroduciIntero(string msg)
        {
            // input controllato di un valore intero 
            int n; //var. LOCALE
            bool isNumOk;

            do
            {
                Console.Write(msg);
                isNumOk = int.TryParse(Console.ReadLine(), out n);
                if (!isNumOk)
                    Console.WriteLine("ATTENZIONE: hai introdotto una stringa o un numero decimale!");
            }
            while (!isNumOk);

            return n;
        }

    }
}
