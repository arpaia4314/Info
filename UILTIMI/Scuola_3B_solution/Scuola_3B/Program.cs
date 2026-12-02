using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scuola_3B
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
            char scelta = ' ';
                do
                {
                    DisegnaMenu();
                    scelta = Console.ReadKey(true).KeyChar;
                    switch (scelta)
                    {
                        case 'a':
                        case 'A':
                        Console.Clear();
                        ClsScuola.stampaStudenti("COGNOME;NOME;CLASSE", cognomi, nomi, classi);            
                        ClsScuola.CercaStudentiCognome(cognomi, nomi, classi);
                        Console.ReadKey(true);
                        break;
                        case 'b':
                        case 'B':
                        Console.Clear();
                        ClsScuola.stampaStudenti("COGNOME;NOME;CLASSE", cognomi, nomi, classi);
                        ClsScuola.ContaStudentiClasse(cognomi, nomi, classi);
                        Console.ReadKey(true);
                        break;
                        case 'c':
                        case 'C':
                        Console.Clear();
                        ClsScuola.stampaStudenti("COGNOME;NOME;CLASSE", cognomi, nomi, classi);
                        ClsScuola.ContaStudentiClassi_1(classi);
                        Console.ReadKey(true);
                        break;
                        case 'd':
                        case 'D':
                        Console.Clear();
                        ClsScuola.stampaStudenti("COGNOME;NOME;CLASSE", cognomi, nomi, classiOrd);
                        ClsScuola.ContaStudentiClassi_2(classi);
                        Console.ReadKey(true);
                        break;
                        case 'e':
                        case 'E':
                        Console.Clear();
                        ClsScuola.stampaStudenti("COGNOME;NOME;CLASSE", cognomi, nomi, classiOrd);
                        ClsScuola.ContaStudentiClassi_3(classiOrd); //OTTIMALE
                        Console.ReadKey(true);
                        break;
                        case 'f':
                        case 'F':
                        Console.Clear();
                        ClsScuola.stampaStudenti("COGNOME;NOME;CLASSE", cognomi, nomi, classiOrd);
                        ClsScuola.ContaStudentiClasse(classiOrd);
                        Console.ReadKey(true);
                        break;
                        case 'q':
                        case 'Q':
                            break;
                        default:
                            Console.WriteLine("\nHai inserito una scelta non valida");
                            Console.ReadKey(true);
                            break;
                    }
                }
                while (scelta.ToString().ToLower() != "q");
            }

            private static void DisegnaMenu()
            {
                Console.Clear();
                Console.BackgroundColor = ConsoleColor.DarkBlue;
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("*** TITOLO ***");
                Console.WriteLine("--------------");
                Console.ResetColor();
                Console.WriteLine("a) Trovare studente/i con cognome in input\r\n");
                Console.WriteLine("b) Contare il numero studenti di una classe in input (insieme NON ordinato)");
                Console.WriteLine("c) Contare il numero studenti per ogni classe - 1^soluzione");
                Console.WriteLine("d) Contare il numero studenti per ogni classe - 2^soluzione");
                Console.WriteLine("e) Contare il numero studenti per ogni classe - OTTIMALE");
                Console.WriteLine("f) Contare il numero studenti di una classe");
                Console.WriteLine("-------");
            Console.BackgroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("q) ESCI");
                Console.ResetColor();
            }
        }
}

