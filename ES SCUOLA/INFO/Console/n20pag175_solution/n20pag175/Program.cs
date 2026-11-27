using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace n20pag175
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a, b, somma = 0;

            a = IntroduciInteroPositivo("Inserisci il moltiplicando: ");
            b = IntroduciInteroPositivo("Inserisci il moltiplicatore: ");
            Console.Write($"{a} * {b} = ");
            for (int i = 1; i <= b; i++)
            {
                somma += a;
                if(i!=b)
                    Console.Write($"{a} + ");
                else
                    Console.Write($"{a} ");
            } 
            Console.WriteLine($"= {somma}");
            AttesaTasto("GAME OVER");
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
