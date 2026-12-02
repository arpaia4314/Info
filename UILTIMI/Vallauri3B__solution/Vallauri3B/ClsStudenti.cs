using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vallauri3B
{
    internal class ClsStudenti
    {
        public static void stampaStudenti(string intesta,string[] cognomi, string[] nomi, string[] classi)
        {
            string[]v = intesta.Split(';');
            Console.ForegroundColor=ConsoleColor.Red;
            for (int i = 0; i < v.Length; i++)
            {
                Console.Write(v[i].PadRight(12));
            }
            Console.ResetColor();
            Console.WriteLine();
            for(int i = 0; i < cognomi.Length; i++)
                Console.WriteLine($"{cognomi[i].PadRight(12)} {nomi[i].PadRight(12)} {classi[i]}");
        }

        public static void CercaStudentiCognome(string[] cognomi, string[] nomi, string[] classi)
        {
            Console.Write("Inserisci il cognome dello studente: ");
            string cognome=Console.ReadLine();
            bool trovato = false;
            for (int i = 0; i < cognomi.Length; i++)
            {
                if (cognomi[i]==cognome)
                {
                    Console.WriteLine($"{cognomi[i].PadRight(12)} {nomi[i].PadRight(12)} {classi[i]}");
                    trovato = true;
                }
            }
            if (!trovato)
                Console.WriteLine("Studente non trovato");
        }
    }
}
