using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Impiccato
{
    internal class Program
    {
        static Random rnd = new Random();
        static void Main(string[] args)
        {
            string[] parole = 
                {
                "cane", "gatto", "libro", "tavolo", "giorno",
                "scuola", "strada", "sole", "mare", "casa",
                "festa", "musica", "verde", "rosso", "blu",
                "pioggia", "vento", "nuvola", "ombrello", "bicchiere",
                "felice", "felicità", "viaggio", "riso", "spiaggia",
                "montagna", "parco", "amico", "felino", "animale",
                "notte", "stella", "magia", "sogno", "profumo",
                "fiori", "parola", "ponte", "città", "luna",
                "rosa", "mente", "dolce", "melodia",
                "sorriso", "amore", "chitarra", "pietra", "ventura"
                };
            char gioca = 'y';
            do
            {
                string segreto = parole[rnd.Next(parole.Length)];
                char[] lettereIndovinata = new char[segreto.Length];
                char lettera = ' ';
                for (int i = 0; i < lettereIndovinata.Length; i++)
                {
                    lettereIndovinata[i] = '-';
                }
                int ContaErrati = 0;

                do
                {
                Console.Clear();
                Console.Write("Parola da indovinare: ");
                for (int i = 0; i < lettereIndovinata.Length; i++)
                    {
                        Console.ForegroundColor = lettereIndovinata[i] == '-' ? ConsoleColor.Red : ConsoleColor.Green;
                        Console.Write(lettereIndovinata[i]);
                }
                Console.ResetColor();
                Console.WriteLine();

                    Console.WriteLine($"Tentativi errati: {ContaErrati}");

                    DisegnaGioca(ContaErrati);

                Console.Write("Inserisci una lettera: ");
                lettera = Console.ReadKey(true).KeyChar;

                //Verifico se la lettera è presente nella parola segreta
                if (segreto.Contains(lettera))
                    ContaErrati++;

                else
                    for (int i = 0; i < segreto.Length; i++)
                    {
                        if (segreto[i] == lettera)
                        {
                                lettereIndovinata[i] = lettera;
                        }
                    }

                    } while (ContaErrati < 6 && lettereIndovinata.Contains('-'));   
                if (lettereIndovinata.Contains('-'))
                {
                    Console.WriteLine($"Hai perso! La parola segreta era: {segreto}");
                }
                else
                {
                    Console.WriteLine($"Hai vinto! La parola segreta era: {segreto}");
                }   

                Console.WriteLine("Vuoi continuare a giocare all'impiccato? (y per giocare): ");
                gioca = Console.ReadKey(true).KeyChar;

            } while (gioca.ToString().ToLower() == "y");
        }

        private static void DisegnaGioca(int conta)
        {
            DisegnaImpiccato(conta);
        }
        private static void DisegnaImpiccato(int tentativi)
        {
            Console.WriteLine("  ----");
            Console.WriteLine(" |    |");
            switch (tentativi)
            {
                case 0:
                    Console.WriteLine(" |");
                    Console.WriteLine(" |");
                    Console.WriteLine(" |");
                    break;
                case 1:
                    Console.WriteLine(" |    O");
                    Console.WriteLine(" |");
                    Console.WriteLine(" |");
                    break;
                case 2:
                    Console.WriteLine(" |    O");
                    Console.WriteLine(" |    |");
                    Console.WriteLine(" |");
                    break;
                case 3:
                    Console.WriteLine(" |    O");
                    Console.WriteLine(" |   /|");
                    Console.WriteLine(" |");
                    break;
                case 4:
                    Console.WriteLine(" |    O");
                    Console.WriteLine(" |   /|\\");
                    Console.WriteLine(" |");
                    break;
                case 5:
                    Console.WriteLine(" |    O");
                    Console.WriteLine(" |   /|\\");
                    Console.WriteLine(" |   /");
                    break;
                case 6:
                    Console.WriteLine(" |    O");
                    Console.WriteLine(" |   /|\\");
                    Console.WriteLine(" |   / \\");
                    break;
            }
            Console.WriteLine("_|___");
        
    }
    }
}
