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
            "1A", "2B", "3A", "1A", "2B",
            "3A", "1A", "2A", "3A", "1A",
            "2B", "3A", "1B", "2A", "3A",
            "1A", "2A", "3B", "1B", "2A"
            };
            string[] classiOrd = {
            "1A", "1A", "1A", "1B", "1B",
            "1B", "1B", "2A", "2A", "2A",
            "2A", "2B", "2B", "3A", "3A",
            "3A", "3A", "3B", "3B", "3B"
            };
            //ClsStudenti.stampaStudenti("COGNOME;NOME;CLASSE",cognomi, nomi, classi);
            //Trovare studente/i con cognome in input
            //ClsStudenti.CercaStudentiCognome(cognomi, nomi, classi);
            //Contare il numero studenti di una classe in input (insieme NON ordinato)
            //ClsStudenti.ContaStudentiClasse(cognomi, nomi, classi);
            //Contare il numero studenti per ogni classe - 1^soluzione
            //ClsStudenti.ContaStudentiClassi_1(classi); 
            //ClsStudenti.ContaStudentiClassi_2(classi); 
            ClsStudenti.stampaStudenti("COGNOME;NOME;CLASSE", cognomi, nomi, classiOrd);
            //ClsStudenti.ContaStudentiClassi_3(classiOrd); //OTTIMALE
            ClsStudenti.ContaStudentiClasse(classiOrd);
            Console.ReadKey();
        }
    }
}
