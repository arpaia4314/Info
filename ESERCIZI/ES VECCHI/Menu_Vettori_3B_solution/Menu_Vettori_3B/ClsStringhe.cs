using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_Vettori_3B
{
    public class ClsStringhe
    {

        public static void DisegnaMenuStringhe()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("*** GESTIONE STRINGHE ***");
            Console.ResetColor();
            Console.WriteLine("a) Contare numero vocali in una stringa");
            Console.WriteLine("b) Contare numero parole in una stringa");
            Console.WriteLine("c) Date due stringhe verificare quale ha più vocali");
            Console.WriteLine("d) Sommare le cifre di una stringa numerica");
            Console.WriteLine("e) Contare numero di cifre in una stringa");
            Console.WriteLine("-------");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("0) ESCI");
            Console.ResetColor();
        }
        internal static void Menu()
        {
            char scelta = ' ';
            do
            {
                ClsStringhe.DisegnaMenuStringhe();
                scelta = Console.ReadKey(true).KeyChar;
                switch (scelta)
                {
                    case 'a':
                    case 'A':
                        ClsStringhe.Ese01();
                        break;
                    case 'b':
                    case 'B':
                        ClsStringhe.ContaParole();
                        break;
                    case 'c':
                    case 'C':
                        ClsStringhe.Ese03();
                        break;
                    case 'D':
                    case 'd':
                        Ese04();
                        break;
                    case 'E':
                    case 'e':
                        Ese05();
                        break;
                    case '0':
                        break;
                    default:
                        Console.WriteLine("\nHai inserito una scelta non valida");
                        Console.ReadKey(true);
                        break;
                }
            }
            while (scelta.ToString().ToLower() != "0");
        }

        private static void Ese05()
        {
            Console.Clear();
            Console.Write("Introduci la prima stringa: ");
            string s1 = Console.ReadLine();
            int nVoc1 = ClsStringhe.ContaVocali(s1);
                Console.WriteLine($"La stringa {s1} contiene {ClsStringhe.ContaCifre(s1)}");
            Console.ReadKey(true);
        }

        private static int ContaCifre(string s1)
        {
            int conta = 0;
            for (int i = 0; i < s1.Length; i++)
            {
                char c = s1[i];
                if (c >= '0' && c <= '9')
                    conta++;
            }
            return conta;
        }


        public static int ContaVocali(string str)
        {
            int conta = 0;
            for (int i = 0; i < str.Length; i++)
            {
                char c = str[i];
                if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u')
                    conta++;
            }
            return conta;
        }
        public static void ContaParole()
        {
            Console.Clear();
            Console.WriteLine("Introduci una stringa: ");
            string s = Console.ReadLine();
            // supponiamo che il separatore di parola sia sempre lo spazio
            string[] parole = s.Split(' ');
            Console.WriteLine($"La stringa contiene {parole.Length} parole");
        }



        public static void Ese01()
        {
            Console.Clear();
            Console.WriteLine("Introduci una stringa: ");
            string s = Console.ReadLine();
            int nVocali = ContaVocali(s);
            Console.WriteLine($"La stringa {s} contiene {nVocali}");
            Console.ReadKey(true);
        }
        private static void Ese03()
        {
            Console.Clear();
            Console.Write("Introduci la prima stringa: ");
            string s1 = Console.ReadLine();
            Console.Write("Introduci la seconda stringa: ");
            string s2 = Console.ReadLine();
            int nVoc1 = ClsStringhe.ContaVocali(s1);
            int nVoc2 = ClsStringhe.ContaVocali(s2);
            if (nVoc1 == nVoc2)
            {
                Console.WriteLine($"Le stringhe {s1} e {s2} hanno lo stesso numero di vocali ({nVoc1})");
            }
            else if (nVoc1 > nVoc2)
            {
                Console.WriteLine($"La stringa {s1} ha più vocali ({nVoc1}) della stringa {s2} ({nVoc2})");
            }
            else
            {
                Console.WriteLine($"La stringa {s2} ha più vocali ({nVoc2}) della stringa {s1} ({nVoc1})");
            }
            Console.ReadKey(true);
        }
        private static void Ese04()
        {
            throw new NotImplementedException();
        }
    }
    
}
