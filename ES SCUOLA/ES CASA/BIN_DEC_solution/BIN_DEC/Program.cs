using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BIN_DEC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n, bin = 0, cont = 0;
            do
            {
                n=int.Parse(Console.ReadLine());
                if (n == 1)
                {
                    bin = bin + 2 ^ cont;
                }
                cont++;

            } while (n == 0 || n == 1);
            Console.WriteLine(bin);
            Console.ReadKey(true);
        }
    }
}
