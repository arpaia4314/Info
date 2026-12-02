using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace N15PAG118
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double b;
            int p;
            double sup;
            Console.Write("Inserisci il costo del biglietto: ");
            b=Convert.ToDouble(Console.ReadLine());
            Console.Write("Inserire il peso del bagaglio in KG: ");
            p=Convert.ToInt32(Console.ReadLine());
            if(b>0 && p>=0) { if (p>20) { sup = (b * 2) / 100;
                    b = b + (p - 20) * sup;
                    Console.WriteLine($"Il costo del biglietto è {b:F2}");
                }
            else { Console.WriteLine("ERRORE"); }

                    Console.ReadKey();
        }
    }
}
