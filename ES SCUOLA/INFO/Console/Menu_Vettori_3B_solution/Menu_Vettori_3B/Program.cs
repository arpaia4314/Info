using System;

namespace Menu_Vettori_3B
{
    internal class Program
    {
        static Random rnd = new Random(); //VG
        static void Main(string[] args)
        {
            //VL
            int n; //lunghezza generica di un vettore
            int[] a; //dichiaro il vettore
            int[] b;
            int[] c;
            char scelta = ' ';
            do
            {
                DisegnaMenu();
                scelta = Console.ReadKey(true).KeyChar;
                switch (scelta)
                {
                    #region Vettori
                    case 'a':
                    case 'A':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
                        a = new int[n]; //istanzio l'oggetto vettore
                        ClsVettori.CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento casuale vettore a");//PARAMETRI ATTUALI!!! (PA)
                        ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
                        b = new int[n];
                        ClsVettori.CopiaVettoreAinB(a,b);
                        ClsVettori.StampaVettoreInteri(b, "Stampa vettore b");
                        Console.ReadKey(true);
                        break;
                    case 'b':
                    case 'B':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
                        a = new int[n]; //istanzio l'array
                        ClsVettori.CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento casuale vettore a");//PARAMETRI ATTUALI!!! (PA)
                        ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
                        b = new int[n];
                        ClsVettori.CopiaVettoreAinvertitoInB(a, b);
                        ClsVettori.StampaVettoreInteri(b, "Stampa vettore b");
                        Console.ReadKey(true);
                        break;
                    case 'c':
                    case 'C':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
                        a = new int[n]; //istanzio l'array
                        ClsVettori.CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento casuale vettore a");//PARAMETRI ATTUALI!!! (PA)
                        ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
                        ClsVettori.InvertiVettore(a);
                        ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
                        Console.ReadKey(true);
                        break;
                    case 'd':
                    case 'D':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
                        a = new int[n]; //istanzio l'array
                        ClsVettori.CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento casuale vettore a");//PARAMETRI ATTUALI!!! (PA)
                        ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
                        ClsVettori.CercaMaxMinVettore(a);
                        Console.ReadKey(true);
                        break;
                    case 'e':
                    case 'E':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
                        a = new int[n]; //istanzio l'array
                        ClsVettori.CaricaVettoreInteriCasuale(a, 1, 100, "Caricamento casuale vettore a");//PARAMETRI ATTUALI!!! (PA)
                        ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
                        Console.WriteLine($"La media è {ClsVettori.CalcolaMediaVettore(a):F2}");
                        Console.ReadKey(true);
                        break;
                    case 'f':
                    case 'F':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
                        a = new int[n]; //istanzio l'array
                        ClsVettori.CaricaVettoreInteriCasuale(a,-100, 100, "Caricamento casuale vettore a");//PARAMETRI ATTUALI!!! (PA)
                        ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
                        //ContaPositiviNegativi(a);
                        //int contP = ContaPositivi(a);
                        //Console.WriteLine($"Positivi: {contP} e Negativi: {a.Length - contP}");
                        int contP = 0;
                        int contN = 0;
                        ClsVettori.ContaPositiviNegativi(a, ref contP, ref contN);//PA trasmessi per REFERENZA (per INDIRIZZO)
                        Console.WriteLine($"Positivi: {contP} e Negativi: {contN}");
                        Console.ReadKey(true);
                        break;
                    case 'g':
                    case 'G':
                        Console.Clear();
                        a = new int[] { 7,12,3,68,99}; //istanzio l'array in fase dichiarativa
                        ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
                        if (ClsVettori.OrdinatoCrescente(a))
                            Console.WriteLine("Vettore ordinato crescente");
                        else
                            Console.WriteLine("Vettore NON ordinato crescente");
                        Console.ReadKey(true);
                        break;
                    case 'h':
                    case 'H':
                        Console.Clear();
                        a = new int[] { 7,7,7,5,7}; //istanzio l'array in fase dichiarativa
                        ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
                        if (ClsVettori.ElementiUguali(a))
                            Console.WriteLine("Vettore con elementi uguali");
                        else
                            Console.WriteLine("Vettore con elementi NON uguali");
                        Console.ReadKey(true);
                        break;
                    case 'i':
                    case 'I':
                        Console.Clear();
                        a = new int[] { 7,4,2,2,4,4}; //istanzio l'array in fase dichiarativa
                        ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
                        if (ClsVettori.ElementiSpeculari(a))
                            Console.WriteLine("Vettore con elementi speculari");
                        else
                            Console.WriteLine("Vettore con elementi NON speculari");
                        Console.ReadKey(true);
                        break;
                    case 'j':
                    case 'J':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
                        a = new int[n]; //istanzio l'array
                        ClsVettori.CaricaVettoreInteriCasuale(a, 1, 50, "Caricamento casuale vettore a");//PARAMETRI ATTUALI!!! (PA)
                        ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
                        ClsVettori.CopiaPariDispari(a);
                        Console.ReadKey(true);
                        break;
                    case 'k':
                    case 'K':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
                        a = new int[n]; //istanzio l'array
                        ClsVettori.CaricaVettoreInteriCasuale(a, 1, 50, "Caricamento casuale vettore a");//PARAMETRI ATTUALI!!! (PA)
                        ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
                        ClsVettori.CopiaPariTestaDispariCoda(a);
                        Console.ReadKey(true);
                        break;
                    case 'l':
                    case 'L':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
                        a = new int[n]; //istanzio l'array
                        ClsVettori.CaricaVettoreInteriCasuale(a, 1, 1000, "Caricamento casuale vettore a");//PARAMETRI ATTUALI!!! (PA)
                        ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
                        ClsVettori.PrimiTreMax(a);
                        Console.ReadKey(true);
                        break;
                    case 'm':
                    case 'M':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
                        a = new int[n]; //istanzio l'array
                        ClsVettori.CaricaVettoreInteriManualeOrdinatoCrescente(a);
                        ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
                        Console.ReadKey(true);
                        break;
                    case 'n':
                    case 'N':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
                        a = new int[n]; //istanzio l'array
                        ClsVettori.CaricaVettoreInteriCasualeOrdinatoCrescente(a);
                        ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
                        Console.ReadKey(true);
                        break;
                    case 'o':
                    case 'O':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
                        a = new int[n]; //istanzio l'array
                        ClsVettori.CaricaVettoreInteriCasualeOrdinatoCrescenteDisgiunto(a);
                        ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
                        Console.ReadKey(true);
                        break;
                    case 'u':
                    case 'U':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
                        a = new int[n]; //istanzio l'array
                        ClsVettori.CaricaVettoreInteriCasuale(a, 1,10, "Carico vettore a");
                        ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
                        int x = IntroduciInteroPositivo("Inserisci un valore da cercare: ");
                        //suppongo eventuali ripetizioni nel vettore a
                        ClsVettori.CercaElementoVettore(a, x);
                        Console.ReadKey(true);
                        break;
                    case 'v':
                    case 'V':
                        Console.Clear();
                        a = new int[] { 7, 2, 10, 34, 3, 78, 1 };
                        ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
                        x = IntroduciInteroPositivo("Inserisci un valore da cercare: ");
                        //suppongo il vettore a disgiunto
                        ClsVettori.CercaElementoVettoreDisgiunto(a, x);
                        Console.ReadKey(true);
                        break;
                    case 'w':
                    case 'W':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
                        a = new int[n]; //istanzio l'array
                        ClsVettori.CaricaVettoreInteriCasuale(a, 1, 5, "Carico vettore a");
                        ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
                        ClsVettori.Strano1(a);
                        Console.ReadKey(true);
                        break;
                    case 'x':
                    case 'X':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza del vettore: ");
                        a = new int[n]; //istanzio l'array
                        int min = int.MinValue; int max = int.MaxValue;
                        ClsVettori.CaricaVettoreInteriCasuale(a, 1, 5, "Carico vettore a");
                        ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
                        ClsVettori.CercaMinMaxRef(a, ref min, ref max);
                        Console.ReadKey(true);
                        break;
                    case 'z':
                    case 'Z':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci la lunghezza dei vettori: ");
                        a = new int[n]; b = new int[n]; c = new int[n]; //istanzio l'array
                        ClsVettori.CaricaVettoreInteriCasuale(a, 0, 9, "Carico vettore a");
                        ClsVettori.CaricaVettoreInteriCasuale(b, 0, 9, "Carico vettore b");
                        ClsVettori.StampaVettoreInteri(a, "Stampa vettore a");
                        ClsVettori.StampaVettoreInteri(b, "Stampa vettore a");
                        ClsVettori.AddizioneVettori(a, b);
                        Console.ReadKey(true);
                        break;
                    #endregion

                    #region Stringhe
                    case 'p':
                    case 'P':
                        Console.Clear();
                        Console.Write("Introduci la stringa: ");
                        string s = Console.ReadLine();
                        int nVocali = ClsStringhe.ContaVocali(s);
                        Console.WriteLine($"La stringa {s} contiene {nVocali} vocali");
                        Console.ReadKey(true);
                        break;
                    case 'q':
                    case 'Q':
                        Console.Clear();
                        Console.Write("Introduci la stringa: ");
                        s = Console.ReadLine();
                        int nParole = ClsStringhe.ContaParole(s);
                        Console.WriteLine($"La stringa \"{s}\" contiene {nParole} parole");
                        Console.ReadKey(true);
                        break;
                    case 'r':
                    case 'R':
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
                        } else if (nVoc1 > nVoc2)
                        {
                            Console.WriteLine($"La stringa {s1} ha più vocali ({nVoc1}) della stringa {s2} ({nVoc2})");
                        } else
                        {
                            Console.WriteLine($"La stringa {s2} ha più vocali ({nVoc2}) della stringa {s1} ({nVoc1})");
                        }
                        Console.ReadKey(true);
                        break;
                    case 's':
                    case 'S':
                        Console.Clear();
                        n = IntroduciInteroPositivo("Inserisci il numero: ");
                        Console.WriteLine($"Il numero {n} da come somma {ClsStringhe.SommaCifre(n)}");
                        Console.ReadKey(true);
                        break;
                    case 't':
                    case 'T':
                        Console.Clear();
                        Console.Write("Introduci la stringa: ");
                        s = Console.ReadLine();
                        Console.WriteLine($"La stringa {s} contiene {ClsStringhe.ContaCifre(s)} cifre");
                        Console.ReadKey(true);
                        break;
                    #endregion


                    case '0':
                        break;
                    default:
                        Console.WriteLine("\nHai inserito una scelta non valida");
                        Console.ReadKey(true);
                        break;
                }
            }
            while (scelta.ToString() != "0");
        }

        private static void DisegnaMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("*** GESTIONE VETTORI E STRINGHE ***");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("--- VETTORI ---");
            Console.WriteLine("a) Copia vettore a(n) in b(n)");
            Console.WriteLine("b) Copia vettore a(n) invertito in b(n)");
            Console.WriteLine("c) Copia vettore a(n) invertito su se stesso");
            Console.WriteLine("d) Cercare massimo e minimo in vettore a(n)");
            Console.WriteLine("e) Calcolare media vettore a(n)");
            Console.WriteLine("f) Conta n° positivi e negativi vettore a(n)");
            Console.WriteLine("g) Verifica se vettore a(n) ordinato crescente");
            Console.WriteLine("h) Verifica se vettore a(n) con elementi tutti uguali");
            Console.WriteLine("i) Verifica se vettore a(n) con elementi speculari");
            Console.WriteLine("j) Spostare pari e dispari da vettore a(n) a vettori pari(?) e dispari(?)");
            Console.WriteLine("k) Spostare pari in testa e dispari in coda da vettore a(n) a vettore b(n)");
            Console.WriteLine("l) Trovare i primi 3 valori più grandi del vettore a(n)");
            Console.WriteLine("m) Caricare manualmente vettore a(n) con valori crescenti");
            Console.WriteLine("n) Caricare casualmente vettore a(n) con valori crescenti");
            Console.WriteLine("o) Caricare casualmente vettore a(n) con valori crescenti disgiunti");
            Console.WriteLine("u) Cercare x in vettore a(n) con eventuali duplicati");
            Console.WriteLine("v) Cercare x in vettore a(n) senza duplicati");
            Console.WriteLine("w) Dato un vettore a(n) risolvere il problema strano1");
            Console.WriteLine();
            Console.WriteLine("--- STRINGHE ---");
            Console.WriteLine("p) Contare numero vocali in stringa");
            Console.WriteLine("q) Contare numero parole in stringa");
            Console.WriteLine("r) Date 2 stringhe, verificare quale ha più vocali");
            Console.WriteLine("s) Sommare le cifre del numero in ingresso");
            Console.WriteLine("t) Contare il numero di cifre contenute in una stringa");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("0) ESCI");
            Console.ResetColor();
        }        

        static int IntroduciInteroPositivo(string messaggio)
        {
            int n;
            bool isNumOk;
            do
            {
                Console.Write(messaggio);
                isNumOk = int.TryParse(Console.ReadLine(), out n);
                if (!isNumOk) // il (!Nome_Variabile) il ! va a dire NOT quindi if NOT isNumOK fai questo
                    Console.WriteLine("ATTENZIONE: hai introdotto una stringa o un numero decimale");
                else if (n <= 0)
                    Console.WriteLine("ATTENZIONE: hai introdotto un numero non positivo");
            }
            while (!isNumOk || n <= 0); // non usare (isNumOk == false) non è elegante usa sempre ! (NOT) è più elegante
            return n;
        }
    }
}
