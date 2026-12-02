using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vallauri3B
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] cognomi = {
            "Rossi", "Bianchi", "Ferrero", "Verdi", "Gallo",
            "Russo", "Rossi", "Costa", "Romano", "Conti",
            "Ferrero", "Greco", "Marino", "Bruno", "Gallo",
            "Ricci", "Moretti", "Rossi", "Fontana", "Costa"
            };

            string[] nomi = {
            "Luca", "Marco", "Andrea", "Giulia", "Matteo",
            "Sofia", "Sandro", "Chiara", "Davide", "Alice",
            "Giorgio", "Elena", "Simone", "Francesca", "Paolo",
            "Martina", "Lorenzo", "Sara", "Federico", "Anna"
            };

            string[] classi = {
            "1A", "2A", "3A", "1A", "2A",
            "3A", "1A", "2A", "3A", "1A",
            "2A", "3A", "1A", "2A", "3A",
            "1A", "2A", "3A", "1A", "2A"
            };
            ClsStudenti.stampaStudenti("COGNOME;NOME;CLASSE",cognomi, nomi, classi);
            //Trovare studente/i con cognome in input
            ClsStudenti.CercaStudentiCognome(cognomi, nomi, classi);
            Console.ReadKey();
        }
    }
}
