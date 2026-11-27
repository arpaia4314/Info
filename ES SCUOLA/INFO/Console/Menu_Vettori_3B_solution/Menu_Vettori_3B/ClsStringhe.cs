using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Menu_Vettori_3B
{
    public class ClsStringhe
    {
        public static int ContaVocali(string str)
        {
            int conta = 0;
            str = str.ToLower();
            for (int i = 0; i < str.Length; i++)
            {
                char c = str[i];
                if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u')
                {
                    conta++;
                }
            }
            return conta;
        }

        public static int ContaParole(string s)
        {
            // supponiamo che il separatore di parola sia sempre lo spazio
            string[] parole = s.Split(' ');
            return parole.Length;
        }

        public static int SommaCifre(int n)
        {
            string s = n.ToString();
            int somma = 0;
            foreach (char ch in s)
            {
                int cifra = (int)ch - 48;
                somma += cifra;
            }
            return somma;
        }

        public static int ContaCifre(string s)
        {
            int conta = 0;
            foreach (char ch in s)
            {
                // if (ch >= '0' && ch <= '9')
                if (char.IsDigit(ch))
                {
                    conta++;
                }
            }
            return conta;
        }
    }
}
