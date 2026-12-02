using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ES_TABELLINA_N
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Visualizzare la tabellina di n (n>0)
            int n;
            do 
            {
                Console.Write("INSERISCI N: ");
                n=Convert.ToInt32(Console.ReadLine());
            
            } while (n<=0);
            for (int i = 1; i <= 10; i++)
            {
                Console.Write($"{n * i}");
            }
            Console.ReadKey();
        {
    }
}
