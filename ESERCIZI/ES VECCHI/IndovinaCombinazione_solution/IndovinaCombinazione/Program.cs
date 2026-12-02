using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace IndovinaCombinazione
{
    internal class Program
    {
        //Range
        const int MAX = 4;
        const int MIN = 1;

        //Numero 
        const int N_CIFRE_FACILE = 3;
        const int N_CIFRE_INTERMEDIO = 4;
        const int N_CIFRE_DIFFICILE = 5;

        //Numero tentativi
        const int N_TENTATIVI = 5;

        static Random rnd = new Random();

        static int[] Combinazione;
        static int[] Tentativo;
        static void Main(string[] args)
        {
            char scelta = ' ';
            do
            {
                scelta = DisegnaMenu();
                switch (scelta)
                {
                    case 'a':
                    case 'A':
                        Gioca(N_CIFRE_FACILE);
                        break;
                    case 'b':
                    case 'B':
                        Gioca(N_CIFRE_INTERMEDIO);
                        break;
                    case 'C':
                    case 'c':
                        Gioca(N_CIFRE_DIFFICILE);
                        break;
                    case 'Q':
                    case 'q':
                        break;
                    default:
                        Console.WriteLine("Inserire una scelta valida");
                        Console.ReadKey(true);
                        break;
                }

            } while (scelta.ToString().ToLower() != "q");
        }

        private static void Gioca(int nCifre)
        {
            Tentativo = new int[nCifre];
            Combinazione = new int[nCifre];
            //Genero la combinazione
            GeneraCombinazione(nCifre);
            int tentativiResidui = N_TENTATIVI;
            bool haiVinto;
            do
            {
                StampaTavoloGioco(nCifre);
                IntroduciTentativo(nCifre);
                haiVinto = AnalisiVittoria(nCifre);


                tentativiResidui--;
            } while (tentativiResidui > 0 && !haiVinto);
            StampaTavoloGioco(nCifre);
            if (haiVinto)
            {
                int tentativiEffettuati = N_TENTATIVI - tentativiResidui;
                Console.WriteLine("Bravo: hai vinto");
            }
            else
            {
                Console.WriteLine("Mi spiace: hai vinto");
                Console.Write("La combinazione era:");
                for (int i = 0; i < Combinazione.Length; i++)
                {
                    Console.Write($"{Combinazione[i]}");
                }
            }
                Console.ReadKey(true);

        }

        private static bool AnalisiVittoria(int nCifre)
        {
            int conta = 0;
            while (conta < Combinazione.Length && Combinazione[conta] == Tentativo[conta])
                conta++;
            //if (conta == Combinazione.Length) 
            //    return true;
            //else
            //    return false;

            return conta == Combinazione.Length;
        }

        private static void IntroduciTentativo(int nCifre)
        {
            for (int i = 0; i < Tentativo.Length; i++)
            {
                do
                {
                    Console.Write($"Cella {i}: ");
                } while (!int.TryParse(Console.ReadLine(), out Tentativo[i]) || Tentativo[i] < MIN || Tentativo[i] > MAX);
            }
        }

        private static void StampaTavoloGioco(int nCifre)
        {
            Console.Clear();
            for (int i = 0; i < nCifre; i++)
            {
                Console.Write("| ");
                Console.ForegroundColor = Combinazione[i] == Tentativo[i] ? ConsoleColor.Green : ConsoleColor.Red;
                Console.Write("X ");
                Console.ResetColor();
            }
            Console.WriteLine("|");
            StampaRiga(nCifre);
            Console.ResetColor();
            for (int i = 0; i < nCifre; i++)
            {
                Console.Write($"| {Tentativo[i]} ");
            }
            Console.WriteLine("|");
            StampaRiga(nCifre);
        }

        private static void StampaRiga(int nCifre)
        {
            Console.WriteLine("".PadLeft(4*nCifre+1,'-'));
        }

        private static void GeneraCombinazione(int nCifre)
        {
            for (int i = 0; i < Combinazione.Length; i++)
            {
                Combinazione[i] = rnd.Next(MIN,MAX+1);
            }
        }

        private static char DisegnaMenu()
        {
            Console.Clear();
            Console.WriteLine("*** INDOVINA LA COMBINAZIONE ***");
            Console.WriteLine($"\na) Semplice: {N_CIFRE_FACILE} cifre da {MIN} a {MAX} - {N_TENTATIVI} tentativi");
            Console.WriteLine($"\nb) Intermedio: {N_CIFRE_INTERMEDIO} cifre da {MIN} a {MAX} - {N_TENTATIVI} tentativi");
            Console.WriteLine($"\nc) Difficile: {N_CIFRE_DIFFICILE} cifre da {MIN} a {MAX} - {N_TENTATIVI} tentativi");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nq) ESCI");
            Console.ResetColor();
            return Console.ReadKey(true).KeyChar;

        }
    }
}
