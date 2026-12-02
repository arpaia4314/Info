using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace N02_InputControllato
{
    internal class Program
    {
        static void Main(string[] args)
        {
          
            //ESEMPIO SENZA INPUT CONTROLLATO
            //Console.Write("INTRODUCI UN NUMERO INTERO: ");
            //n=int.Parse(Console.ReadLine());    
            //Console.WriteLine($"HAI INTRODOTTO IL NUMERO {n}");


            //ESEMPIO CON INPUT CONTROLLATO
            int num = introduciinteropositivo();

            Console.WriteLine($"HAI INTRODOTTO IL NUMERO {num}");

            attesaTasto("\n PREMI UN TASTO PER CONTINUARE IL PROGRAMMA");

            double dec=introducidecimale();
            Console.WriteLine($"HAI INTRODOTTO IL NUMERO DECIMALE {dec}");

            attesaTasto("\n PREMI UN TASTO PER CONCLUDERE IL PROGRAMMA");

        }

        //ATTESA TASTO
        static void attesaTasto(string messaggio)
        {
            Console.WriteLine(messaggio);
            Console.ReadKey();
        }
        static int introduciinteropositivo()
        {

            int n;
            bool isNumOK;
            do
            {
                Console.Write("INTRODUCI UN NUMERO INTERO POSITIVO: ");
                isNumOK = int.TryParse(Console.ReadLine(), out n);
                if (!isNumOK)
                {
                    Console.WriteLine("ATTENZIONE: HAI INTRODOTTO UN NUMERO NON INTERO O UNA STRINGA!");
                }
                else if (n <= 0)
                {
                    Console.WriteLine($"HAI INTRODOTTO IL NUMERO {n}");
                }

            } while (!isNumOK || n <= 0);
            return n;
        }
        static double introducidecimale()
        {

            //ESEMPIO CON INPUT CONTROLLATO
            bool isDecOK;
            double d;
            do
            {
                Console.Write("INTRODUCI UN NUMERO decimale: ");
                isDecOK = double.TryParse(Console.ReadLine(), out d);
                if (!isDecOK)
                {
                    Console.WriteLine("ATTENZIONE: HAI INTRODOTTO UN NUMERO INTERO O UNA STRINGA!");
                }

            } while (!isDecOK);
            return d;







        }
    }   
    
}
