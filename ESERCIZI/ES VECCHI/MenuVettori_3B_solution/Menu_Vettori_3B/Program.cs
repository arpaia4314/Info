using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_Vettori_3B
{
    internal class Program
    {
        static Random rnd = new Random();
        static void Main(string[] args)
        {
            char decisione = ' ';
            do
            {
                DisegnaMenu();
                decisione = Console.ReadKey(true).KeyChar;
                switch (decisione)
                {
                    case 'x':
                    case 'X':
                        { 
                        ClsVettori.Menu();
                        break;
                        }
                    case 'y':
                    case 'Y':
                        {
                            ClsStringhe.Menu();
                            break;
                        }
                    case '0':
                        break;
                    default:
                        Console.WriteLine("\nHai inserito una scelta non valida");
                        Console.ReadKey(true);
                        break;
                }

            } while (decisione.ToString().ToLower() != "0");
        }
        public static void DisegnaMenu()
        {

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("*** GESTIONE ***");
            Console.ResetColor();
            Console.WriteLine("x) GESTIONE VETTORI");
            Console.WriteLine("y) GESTIONE STRINGHE");
            Console.WriteLine("-------");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("0) ESCI");
            Console.ResetColor();
        }
        public static int IntroduciInteroPositivo(string messaggio)
        {
            int n;
            bool isNumOk;
            do
            {
                Console.Write(messaggio);
                isNumOk = int.TryParse(Console.ReadLine(), out n);
                if (!isNumOk) // il (!Nome_Variabile) il ! va a dire NOT quindi if NOT isNumOK fai questo
                    Console.WriteLine("ATTENZIONE: hai introdotto una stringa o un numero decimale");
                else if (n <= 0)
                    Console.WriteLine("ATTENZIONE: hai introdotto un numero non positivo");
            }
            while (!isNumOk || n <= 0); // non usare (isNumOk == false) non è elegante usa sempre ! (NOT) è più elegante
            return n;
        }
    }
}
