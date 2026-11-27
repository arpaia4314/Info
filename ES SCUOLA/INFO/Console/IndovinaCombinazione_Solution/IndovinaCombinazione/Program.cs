using System;

namespace IndovinaCombinazione
{
    internal class Program
    {
        // Range dei numeri da indovinare
        const int MIN = 1;
        const int MAX = 4;

        // Numero cifre della combinazione
        const int N_CIFRE_FACILE = 3;
        const int N_CIFRE_MEDIO = 4;
        const int N_CIFRE_DIFFICILE = 5;

        // Numero tentativi
        const int N_TENTATIVI = 5;

        static Random rnd = new Random();

        static int[] combinazione;
        static int[] tentatativo;

        static void Main(string[] args)
        {
            char scelta = ' ';

            do
            {
                scelta = VisualizzaMenu();

                switch (scelta) {
                    case 'a':
                    case 'A':
                        Gioca(N_CIFRE_FACILE);
                        break;
                    case 'b':
                    case 'B':
                        Gioca(N_CIFRE_MEDIO);
                        break;
                    case 'c':
                    case 'C':
                        Gioca(N_CIFRE_DIFFICILE);
                        break;
                    case 'q':
                    case 'Q':
                        break;
                    default:
                        Console.WriteLine("Scelta non ammessa (premi un tasto per continuare...)");
                        Console.ReadKey(true);
                        break;
                }
            }
            while (scelta.ToString().ToLower() != "q");
        }

        private static void Gioca(int nCifre)
        {
            combinazione = new int[nCifre];
            tentatativo = new int[nCifre];
            // Genero la combinazione
            GeneraCombinazione(nCifre);

            int tentativiResidui = N_TENTATIVI;
            bool haiVinto;
            do
            {
                StampaTavoloGioco(nCifre);
                Console.WriteLine($"Tentativi residui: {tentativiResidui}");
                IntroduciTentativo(nCifre);
                haiVinto = AnalisiVittoria();
                tentativiResidui--;
            } while (tentativiResidui > 0 && !haiVinto);

            StampaTavoloGioco(nCifre);
            if (haiVinto)
            {
                int tentativiEffettuati = N_TENTATIVI - tentativiResidui;
                Console.WriteLine($"BRAVO: hai VINTO con {tentativiEffettuati} tentativi!");
            }
            else
            {
                Console.WriteLine("CATTIVO: HAI PERSO!");
                Console.Write("La combinazione era: ");
                for (int i = 0; i < combinazione.Length; i++)
                {
                    Console.Write($"{combinazione[i]} "); 
                }
            }
            Console.ReadKey(true);
        }

        private static bool AnalisiVittoria()
        {
            int conta = 0;
            while (conta < combinazione.Length && combinazione[conta] == tentatativo[conta])
                conta++;
            //if (conta == combinazione.Length)
            //    return true;
            //else 
            //    return false;
            return conta == combinazione.Length;
        }

        private static void IntroduciTentativo(int nCifre)
        {
            for (int i = 0; i < tentatativo.Length; i++)
            {
                do
                {
                    Console.Write($"Cella {i + 1}: ");
                } while (
                            !int.TryParse(Console.ReadLine(), out tentatativo[i])
                            || tentatativo[i] < MIN
                            || tentatativo[i] > MAX
                        );
            }
        }

        private static void StampaTavoloGioco(int nCifre)
        {
            Console.Clear();
            for (int i = 0; i < nCifre; i++)
            {
                Console.Write("| ");
                Console.ForegroundColor = combinazione[i] == tentatativo[i] ?
                    ConsoleColor.Green :
                    ConsoleColor.Red;
                Console.Write("X ");
                Console.ResetColor();
            }
            Console.WriteLine("|");
            StampaRiga(nCifre);
            for (int i = 0; i < nCifre; i++)
            {
                Console.Write($"| {tentatativo[i]} ");
            }
            Console.WriteLine("|");
            StampaRiga(nCifre);
        }

        private static void StampaRiga(int nCifre)
        {
            Console.WriteLine("".PadLeft(4 * nCifre + 1, '-'));
        }

        private static void GeneraCombinazione(int nCifre)
        {
            for (int i = 0; i < combinazione.Length; i++)
            {
                combinazione[i] = rnd.Next(MIN, MAX + 1);
            }
        }

        private static char VisualizzaMenu()
        {
            Console.Clear();
            Console.WriteLine("*** INDOVINA LA COMBINAZIONE ***");
            Console.WriteLine($"\na) Semplice: {N_CIFRE_FACILE} cifre da {MIN} a {MAX} - {N_TENTATIVI} tentativi");
            Console.WriteLine($"b) Intermedio: {N_CIFRE_MEDIO} cifre da {MIN} a {MAX} - {N_TENTATIVI} tentativi");
            Console.WriteLine($"c) Difficile: {N_CIFRE_DIFFICILE} cifre da {MIN} a {MAX} - {N_TENTATIVI} tentativi");
            Console.WriteLine("\nq) ESCI");
            return Console.ReadKey(true).KeyChar;
        }
    }
}
