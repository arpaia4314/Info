using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atletica
{
    internal class ClsAtletica
    {
        public static void StampaTabella(string[] atleti, string[] nazionalita, int[] punteggi)
        {
            for (int i = 0; i < atleti.Length; i++)
                Console.WriteLine($"{atleti[i].PadRight(20)} {nazionalita[i].PadRight(20)} {punteggi[i]}");
        }

        public static void OrdinaNazionalita(string[] atleti, string[] nazionalita)
        {
            int n = atleti.Length;
            int posmin;
            string aus=string.Empty;
            for (int i = 0;i<=n-2;i++)
            {
                posmin = i;
                for (int j = i+1; j <= n-1; j++)
                {
                    if (nazionalita[posmin].CompareTo(nazionalita[j])>0)
                        posmin = j;
                }
                if(posmin!=i)
                {
                    aus = atleti[i];
                    atleti[i] = atleti[posmin];
                    atleti[posmin] = aus;
                    aus = nazionalita[i];
                    nazionalita[i] = nazionalita[posmin];
                    nazionalita[posmin] = aus;
                }
            }
        }

        public static int ContaAtletiNazione(string[] nazionalita)
        {
            //insieme nazionalita ordinato con ripetizioni
            //ric.seq.
            Console.Write("Inserisci la nazionalità: ");
            string nazione=Console.ReadLine();
            int n=nazionalita.Length;
            int i = 0;
            int cont = 0;
            bool superato = false;
            while (!superato && i<= n-1)
            {
                if (nazionalita[i]==nazione)
                {
                    cont++;
                    i++;
                }
                else
                {
                    if (nazionalita[i].CompareTo(nazione) > 0)
                        superato = true;
                    else
                        i++;
                }
            }
            return cont;
        }

        public static void ContaAtletiOgniNazioni(string[] nazionalita)
        {
            //insieme della nazionalità ordinato
            string key = nazionalita[0];
            int cont = 1;
            int n = nazionalita.Length;
            for (int i = 1; i < n; i++)
            {
                if(nazionalita[i]==key)
                    cont++;
                else //rompo la chiave
                {
                    Console.WriteLine($"{key} - {cont}");
                    key= nazionalita[i];
                    cont = 1;
                    i++;
                }
            }
            Console.WriteLine($"{key} - {cont}");
        }
    }
}
