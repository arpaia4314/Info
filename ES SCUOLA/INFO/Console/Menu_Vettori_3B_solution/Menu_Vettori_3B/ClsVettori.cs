using System;

namespace Menu_Vettori_3B
{
    public class ClsVettori
    {
        private static Random rnd = new Random();

        public static void CaricaVettoreInteriCasuale(int[] v, int min, int max, string msg) //PARAMETRI FORMALI!!! (PF)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(msg);
            Console.ResetColor();
            for (int i = 0; i < v.Length; i++)
                v[i] = rnd.Next(min, max + 1);
        }

        public static void StampaVettoreInteri(int[] v, string msg) //PF
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(msg);
            Console.ResetColor();
            for (int i = 0; i < v.Length; i++)
                Console.WriteLine($"Pos.{i}: {v[i]}");
        }

        public static void CopiaVettoreAinB(int[] a, int[] b)
        {
            for (int i = 0; i < a.Length; i++)
                b[i] = a[i];
        }

        public static void CopiaVettoreAinvertitoInB(int[] a, int[] b)
        {
            int j = a.Length - 1;
            for (int i = 0; i < a.Length; i++)
                b[j--] = a[i]; //notazione postfissa
        }

        public static void InvertiVettore(int[] v)
        {
            int j = v.Length - 1;
            int aus;
            for (int i = 0; i < v.Length / 2; i++)
            {
                aus = v[i];
                v[i] = v[j];
                v[j] = aus;
                j--;
            }
        }

        public static int ContaCoppieValoriUguali(int[] v)
        {
            int cont = 0;
            for (int i = 0; i < v.Length; i += 2)
            {
                //if (v[i])

            }
            return cont;
        }

        public static void CaricaVettoreInteriCasualeOrdinatoCrescenteDisgiunto(int[] v)
        {
            //NON accetto valori ordinati ripetuti
            int seed = 10;
            v[0] = rnd.Next(1, 11);
            for (int i = 1; i < v.Length; i++)
                v[i] = rnd.Next(v[i - 1] + 1, v[i - 1] + 1 + seed);
        }

        public static void CaricaVettoreInteriCasualeOrdinatoCrescente(int[] v)
        {
            //accetto anche valori ordinati ripetuti
            v[0] = rnd.Next(1, 101);
            for (int i = 1; i < v.Length; i++)
                do
                    v[i] = rnd.Next(1, 101);
                while (v[i] < v[i - 1]);
        }

        public static void CaricaVettoreInteriManualeOrdinatoCrescente(int[] v)
        {
            Console.Write("Inserisci un elemento: ");
            v[0] = Convert.ToInt32(Console.ReadLine());
            for (int i = 1; i < v.Length; i++)
                do
                {
                    Console.Write("Inserisci un elemento: ");
                    v[i] = Convert.ToInt32(Console.ReadLine());
                }
                while (v[i] < v[i - 1]);
        }

        public static void PrimiTreMax(int[] v)
        {
            int p = int.MinValue;
            int s = int.MinValue;
            int t = int.MinValue;
            for (int i = 0; i < v.Length; i++)
            {
                if (v[i] > p)
                {
                    t = s;
                    s = p;
                    p = v[i];
                }
                else
                {
                    if (v[i] > s)
                    {
                        t = s;
                        s = v[i];
                    }
                    else
                    {
                        if (v[i] > t)
                            t = v[i];
                    }
                }
            }
            Console.WriteLine($"1. {p}\n2. {s}\n3. {t}");
        }

        public static void CopiaPariTestaDispariCoda(int[] a)
        {
            //uso un vettore locale
            int[] b = new int[a.Length];
            int ip = 0;
            int id = a.Length - 1;
            for (int i = 0; i < a.Length; i++)
                if (a[i] % 2 == 0)
                    b[ip++] = a[i];
                else
                    b[id--] = a[i];
            ClsVettori.StampaVettoreInteri(b, "Stampa vettore b");
        }

        public static void CopiaPariDispari(int[] a)
        {
            //uso 2 vettori locali
            int[] pari = new int[a.Length];
            int[] dispari = new int[a.Length];
            int ip = 0;
            int id = 0;
            for (int i = 0; i < a.Length; i++)
                if (a[i] % 2 == 0)
                    pari[ip++] = a[i];
                else
                    dispari[id++] = a[i];
            Array.Resize(ref pari, ip);
            ClsVettori.StampaVettoreInteri(pari, "Elementi Pari");
            Array.Resize(ref dispari, id);
            ClsVettori.StampaVettoreInteri(dispari, "Elementi Dispari");
        }

        public static bool ElementiSpeculari(int[] v)
        {
            int i = 0; //VL
            int j = v.Length - 1;
            while (v[i] == v[j] && i < v.Length / 2)
            {
                i++;
                j--;
            }

            if (v[i] == v[j])
                return true;
            else
                return false;
        }

        public static bool ElementiUguali(int[] v)
        {
            int i = 0; //VL
            while (v[i] == v[i + 1] && i < v.Length - 2)
                i++;
            if (v[i] == v[i + 1])
                return true;
            else
                return false;
        }

        public static bool OrdinatoCrescente(int[] v)
        {
            int i = 0; //VL
            while (v[i + 1] >= v[i] && i < v.Length - 2)
                i++;
            if (v[i + 1] >= v[i])
                return true;
            else
                return false;
        }

        public static void ContaPositiviNegativi(int[] v, ref int contP, ref int contN) //PF trasmessi per REFERENZA (per INDIRIZZO)
        {
            for (int i = 0; i < v.Length; i++)
                if (v[i] >= 0)
                    contP++;
            contN = v.Length - contP;
        }

        public static int ContaPositivi(int[] v)
        {
            int contP = 0;
            for (int i = 0; i < v.Length; i++)
                if (v[i] >= 0)
                    contP++;
            return contP;
        }

        public static void ContaPositiviNegativi(int[] v)
        {
            int contP = 0;
            for (int i = 0; i < v.Length; i++)
                if (v[i] >= 0)
                    contP++;
            Console.WriteLine($"Positivi: {contP} e Negativi: {v.Length - contP}");
        }

        public static double CalcolaMediaVettore(int[] v)
        {
            double somma = 0;
            for (int i = 0; i < v.Length; i++)
                somma += v[i];
            return somma / v.Length;
        }

        public static void CercaMaxMinVettore(int[] v)
        {
            int max = v[0];
            int min = v[0];
            //int max = int.MinValue;
            //int min = int.MaxValue;
            Console.WriteLine($"Max: {max} e Min: {min}");
            for (int i = 1; i < v.Length; i++)
            {
                if (v[i] > max)
                    max = v[i];
                if (v[i] < min)
                    min = v[i];
            }
            Console.WriteLine($"Max: {max} e Min: {min}");
        }

        public static void CaricaVettoreInteriManuale(int[] v, string msg) //PARAMETRI FORMALI!!! (PF)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(msg);
            Console.ResetColor();
            for (int i = 0; i < v.Length; i++)
            {
                Console.Write($"Inserisci elemento in pos.{i}: ");
                v[i] = Convert.ToInt32(Console.ReadLine());
            }
        }

        public static void CercaElementoVettore(int[] v, int x)
        {
            bool trovato = false;
            for (int i = 0; i < v.Length; i++)
                if (v[i] == x)
                {
                    trovato = true;
                    Console.WriteLine($"Trovato posizione: {i}");
                }
            if (!trovato)
                Console.WriteLine("Elemento non trovato");        
        }

        public static void CercaElementoVettoreDisgiunto(int[] v, int x)
        {
            int i = 0;
            while (v[i]!=x && i!= v.Length-1)
                i++;
            if (v[i] == x)
                Console.WriteLine($"Trovato in pos. {i}");
            else
                Console.WriteLine("Non trovato");
        }

        public static void Strano1(int[] a)
        {
            // se a(4) = [2, 4, 3, 2]
            //allora b(?) = [2, 2, 4, 4, 4, 4, 3, 3, 3, 2, 2]
            int[] b= new int[CalcolaLunghezzaVettore(a)];
            int ib = 0;
            for (int i = 0; i < a.Length; i++)
                for (int j = 0; j < a[i]; j++)
                    b[ib++] = a[i];
            StampaVettoreInteri(b, "Stampa vettore b");
        }

        private static int CalcolaLunghezzaVettore(int[] v)
        {
            int somma = 0;
            for (int i = 0; i < v.Length; i++)
                somma += v[i];
            return somma;
        }

        internal static void CercaMinMaxRef(int[] a, ref int min, ref int max)
        {
            throw new NotImplementedException();
        }

        internal static void AddizioneVettori(int[] a, int[] b)
        {
            int[] c = new int[a.Length + 1];
            for (int i = a.Length; i < 0; i--)
            {
                c[i] = 0;
                c[i] = a[i] + b[i] + c[i];
                if (c[i] > 9)
                {
                    c[i - 1] = c[i] - 10;   
                }
                
            }
        }
    }
}
