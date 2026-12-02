using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rigori
{
    internal class Program
    {
        static int p1, p2;
        const int turni = 10;
        const int tiri = 5;
        static char[] sq1 = new char[tiri] , sq2 = new char[tiri];
        static void Main(string[] args)
        {
            ClsRigori.InizializzaSquadra(sq1);
            ClsRigori.InizializzaSquadra(sq2);
            char scelta;
            int i;
            do
            {
                Console.Clear();
                for (i = 0; i < turni; i++)
                {
                    Riepilogo(i, sq1, sq2);
                    ClsRigori.Gioca(i, sq1, sq2, ref p1, ref p2);
                    AttesaTasto(i,turni);
                    if (i!=turni - 1)
                     Console.Clear();
                }
                IndicazioneVittoria();
                Console.WriteLine("Vuoi ancora giocare (y/n)");
                scelta = Console.ReadKey(true).KeyChar;
            }
            while (scelta.ToString().ToLower() == "y");
        }



        private static void Riepilogo(int nturni, char[] sq1, char[] sq2)
        {
            Console.WriteLine("*** Calci di rigore ***");
            Console.WriteLine($"Turno: {nturni + 1}");
            Console.WriteLine();
            Console.WriteLine("GOAL G: 2 punti");
            Console.WriteLine("PARATA P: 0 punti");
            Console.WriteLine("FUORI F: -1 punti");
            Console.WriteLine();
            DisegnaLinea();
            Console.WriteLine();
            DisegnaSituazioneSquadra(sq1);
            Console.Write(" Squadra 1");
            Console.WriteLine();
            DisegnaLinea();
            Console.WriteLine();
            DisegnaSituazioneSquadra(sq2);
            Console.Write(" Squadra 2");
            Console.WriteLine();
            DisegnaLinea();
            Console.WriteLine($"\n\nSquadra 1: {p1}");
            Console.WriteLine($"Squadra 1: {p2}");

        }

        private static void IndicazioneVittoria()
        {
            if (p1 == p2)
                Console.WriteLine("Hanno pareggiato!");
            else if (p1 > p2)
                Console.WriteLine("Ha vinto il giocatore 1");
            else
                Console.WriteLine("Ha vinto il giocatore 2");
        }

        private static void DisegnaSituazioneSquadra(char[] sq)
        {
            for (int i = 0; i < sq.Length; i++)
            {
                Console.Write($"| ");
                Console.ForegroundColor = sq[i] == 'F' ? ConsoleColor.Red : sq[i] == 'G' ? ConsoleColor.Green : sq[i] == 'X' ? ConsoleColor.White : ConsoleColor.Yellow;
                Console.Write($"{sq[i]} ");
                Console.ResetColor();
            }
            Console.Write("|");
        }

        private static void DisegnaLinea()
        {
            for (int i = 0; i < tiri; i++)
                if (i==0)
                    Console.Write("+".PadLeft(5, '-'));
                else
                    Console.Write("+".PadLeft(4, '-'));
            //Console.Write("----+");
        }

        private static void AttesaTasto(int i, int turni)
        {
            Console.WriteLine("\n");
            if (i!=turni-1)
            Console.WriteLine("Premi un tasto per continuare");
            else
                Console.WriteLine("Premi un tasto per finire");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}
