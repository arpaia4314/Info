using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrasmissioneParametri
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 45;
            int b = 88;
            Console.WriteLine($"Prima dello scambio per valore: a = {a} b = {b}");
            ScambioValori(a, b); // parametri attuali passati per valore
            Console.WriteLine($"Dopo lo scambio per valore: a = {a} b = {b}");
            Console.WriteLine($"Prima dello scambio per referenza: a = {a} b = {b}");
            ScambioValoriRef(ref a, ref b); // parametri attuali passati per referenza
            Console.WriteLine($"Dopo lo scambio per referenza: a = {a} b = {b}");
            Console.ReadKey(true);
        }

        private static void ScambioValoriRef(ref int x, ref int y)
        {
            int aus;
            aus = x;
            x = y;
            y = aus;
        }

        private static void ScambioValori(int x, int y) // parametri formali passati per valore
        {
            int aus;
            aus = x;
            x = y;
            y = aus;
        }
    }
}
