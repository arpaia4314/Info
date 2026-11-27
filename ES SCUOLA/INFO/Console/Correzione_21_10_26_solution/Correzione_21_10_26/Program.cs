using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Correzione_21_10_26
{
    internal class Program
    {
        static Random rnd=new Random();
        static void Main(string[] args)
        {
            int turno = 1;
            int punti1 = 0;
            int punti2= 0;
            do
            {
                //passaggio per referenza (per indirizzo)
                GeneraTurno(turno,ref punti1,ref punti2);
                StampaRisultatoTurno(punti1, punti2);
                turno++;
            } 
            while (punti1<30 && punti2 <30);
            Vittoria(punti1, punti2);
            Console.ReadKey(true);
        }

        private static void Vittoria(int punti1, int punti2)
        {
            Console.WriteLine("--- RISULTATO FINALE ---");
            if (punti1 >= 30 && punti2 >= 30)
                Console.WriteLine("Pareggio");
            else
            {
                if(punti1 > punti2)
                    Console.WriteLine("Vince il giocatore 1!");
                else
                    Console.WriteLine("Vince il giocatore 2!");
            }
        }

        private static void StampaRisultatoTurno(int punti1, int punti2)
        {
            string colore = "";
            Console.Write($"Punteggio giocatore 1: ");
            colore= cercaColore(punti1,punti2);
            StampaGrafico(punti1, colore);
            Console.Write($"Punteggio giocatore 2: ");
            colore = cercaColore(punti2, punti1);
            StampaGrafico(punti2,colore);
            Console.ResetColor();
        }

        private static string cercaColore(int punti1, int punti2)
        {
            if (punti1 == punti2)
                return "giallo";
            else
            {
                if (punti1 > punti2)
                    return "verde";
                else
                    return "rosso";
            }
        }

        private static void StampaGrafico(int punti, string colore)
        {
            switch(colore)
            {
                case "rosso": 
                    Console.ForegroundColor= ConsoleColor.Red;
                    break;
                case "verde":
                    Console.ForegroundColor = ConsoleColor.Green;
                    break;
                case "giallo":
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;
            }  
            for (int i = 0; i < punti; i++)
                Console.Write("*");
            Console.WriteLine($" [{punti}]");
            Console.ResetColor();
        }

        private static void GeneraTurno(int turno, ref int punti1, ref int punti2)
        {
            int d1,d2;
            Console.WriteLine($"\n--- TURNO {turno} ---");
            d1 = rnd.Next(1, 7);
            d2=rnd.Next(1, 7);
            Console.WriteLine($"Giocatore 1 lancia: {d1}");
            Console.WriteLine($"Giocatore 2 lancia: {d2}");
            punti1 += d1;
            punti2 += d2;
        }
    }
}
