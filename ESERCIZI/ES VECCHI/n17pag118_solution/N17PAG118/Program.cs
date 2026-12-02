using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace N17PAG118
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string g1, g2, g3; //nomi giornale
            int v1, v2, v3; //vendite giornale
            double guadagno;
            //input
            Console.Write("Inserisci g1: ");
            g1 = Console.ReadLine();
            Console.Write("Inserisci v1: ");
            v1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Inserisci g2: ");
            g2 = Console.ReadLine();
            Console.Write("Inserisci v2: ");
            v2 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Inserisci g3: ");
            g3 = Console.ReadLine();
            Console.Write("Inserisci v3: ");
            v3 = Convert.ToInt32(Console.ReadLine());

            if (v1 < v2 && v2 > v3)
            {
                Console.WriteLine($"Il giornale piò venduto è il {g1} con {v1} copie");
                v = v1;
            }
            else
            {
                if (v2 > v3)
                {
                    Console.WriteLine($"Il giornale piò venduto è il {g2} con {v2} copie");
                    v = v1;

                }
                else
                {
                    Console.WriteLine($"Il giornale piò venduto è il {g3} con {v3} copie");
                    v = v1;
                }
            }
            if (v <= 200)
                    {
                guadagno = v1 * 0.10;
            }
            else {
                if (v <= 300)
                {
                    guadagno = v1 * 0.30;
                }
                else
                    guadagno = v * 0.20;

            }
            Console.WriteLine($"Il guadagno è di {v1}");
        }      
        
    }
}
