using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scuola_3B
{
    internal class ClsScuola
    {
        public static void stampaStudenti(string intesta, string[] cognomi, string[] nomi, string[] classi)
        {
            string[] v = intesta.Split(';');
            Console.ForegroundColor = ConsoleColor.Red;
            for (int i = 0; i < v.Length; i++)
            {
                Console.Write(v[i].PadRight(12));
            }
            Console.ResetColor();
            Console.WriteLine();
            for (int i = 0; i < cognomi.Length; i++)
                Console.WriteLine($"{cognomi[i].PadRight(12)} {nomi[i].PadRight(12)} {classi[i]}");
        }

        public static void CercaStudentiCognome(string[] cognomi, string[] nomi, string[] classi)
        {
            //INSIEME DISORDINATO CON RIPETIZIONI
            Console.Write("Inserisci il cognome dello studente: ");
            string cognome = Console.ReadLine();
            bool trovato = false;
            for (int i = 0; i < cognomi.Length; i++)
            {
                if (cognomi[i] == cognome)
                {
                    Console.WriteLine($"{cognomi[i].PadRight(12)} {nomi[i].PadRight(12)} {classi[i]}");
                    trovato = true;
                }
            }
            if (!trovato)
                Console.WriteLine("Studente non trovato");
        }

        public static void ContaStudentiClasse(string[] cognomi, string[] nomi, string[] classi)
        {
            //INSIEME DISORDINATO CON RIPETIZIONI
            Console.Write("Inserisci la classe: ");
            string classe = Console.ReadLine();
            int cont = 0;
            for (int i = 0; i < classi.Length; i++)
            {
                if (classi[i] == classe)
                    cont++;
            }
            if (cont == 0)
                Console.WriteLine("Classe non trovata");
            else
                Console.WriteLine($"Ho trovato {cont} studenti");
        }

        public static void ContaStudentiClassi_1(string[] classi)
        {
            //INSIEME DISORDINATO CON RIPETIZIONI
            //Suppongo di conoscere le classi a disposizione
            string[] cl = new string[] { "1A", "2A", "3A", "1B", "2B", "3B" };
            //Parallelamente dichiaro un vettore per i conteggi
            int[] cont = new int[cl.Length];
            string classe = "";
            int j;
            for (int i = 0; i < classi.Length; i++)
            {
                classe = classi[i];
                //ric.seq.
                j = 0;
                while (cl[j] != classe)
                    j++;
                cont[j]++;
            }
            Console.WriteLine();
            for (int i = 0; i < cl.Length; i++)
                Console.WriteLine($"{cl[i].PadRight(7)} {cont[i].ToString()}");
        }

        public static void ContaStudentiClassi_2(string[] classi)
        {
            //INSIEME DISORDINATO CON RIPETIZIONI
            //Suppongo di NON conoscere le classi a disposizione
            //supponendolo < 100
            string[] cl = new string[100];
            //Parallelamente dichiaro un vettore per i conteggi
            int[] cont = new int[cl.Length];
            string classe = "";
            int j = 0; //indice dei vettori // cl e cont
            int k;
            for (int i = 0; i < classi.Length; i++)
            {
                classe = classi[i];
                if (j == 0)
                {
                    cl[j] = classe;
                    cont[j] = 1;
                    j++;
                }
                else
                {
                    //ric.seq.
                    k = 0;
                    while (cl[k] != classe && k != j - 1)
                        k++;
                    if (cl[k] == classe)
                        cont[k]++;
                    else
                    {
                        cl[j] = classe;
                        cont[j] = 1;
                        j++;
                    }
                }
            }
            Array.Resize(ref cl, j);
            Console.WriteLine();
            for (int i = 0; i < cl.Length; i++)
                Console.WriteLine($"{cl[i].PadRight(7)} {cont[i].ToString()}");
        }

        public static void ContaStudentiClassi_3(string[] classi)
        {
            //INSIEME ORDINATO CON RIPETIZIONI
            //Suppongo che il vettore classi sia ordinato
            //Non serve nessun vettore di appoggio
            string key = classi[0]; //chiave da rompere
            int cont = 1;
            for (int i = 1; i < classi.Length; i++)
            {
                if (classi[i] == key)
                    cont++;
                else //ROMPO LA CHIAVE
                {
                    Console.WriteLine($"{key} - {cont} studenti");
                    key = classi[i];
                    cont = 1;
                }
            }
            Console.WriteLine($"{key} - {cont} studenti");
        }

        public static void ContaStudentiClasse(string[] classi)
        {
            //INSIEME ORDINATO CON RIPETIZIONI
            Console.WriteLine("Inserisci la classe > ");
            string classe = Console.ReadLine();
            int j = 0;
            bool sup = false;
            int cont = 0;
            while (!sup && j <= classi.Length - 1)
            {
                if (classi[j] == classe)
                {
                    cont++;
                    j++;
                }
                else
                {
                    if (classi[j].CompareTo(classe) > 0) //N.B. uso il .CompareTo() pk non posso compare delle stringhe con i classici operatori logici (< > =)
                        sup = true;
                    else
                        j++;
                }
            }
            if (cont == 0)
                Console.WriteLine("Classe non trovata");
            else
                Console.WriteLine($"Ho trovato {cont} studenti");
        }
    }
}
