using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.AccessControl;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Atletica
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] atleti = {
                "Jannik Sinner",
                "Carlos Alcaraz",
                "Novak Djokovic",
                "Rafael Nadal",
                "Roger Federer",
                "Matteo Berrettini",
                "Usain Bolt",
                "Carl Lewis",
                "Marcell Jacobs",
                "Gianmarco Tamberi",
                "Federica Pellegrini",
                "Simone Biles",
                "Michael Phelps",
                "Katie Ledecky",
                "Gregorio Paltrinieri",
                "LeBron James",
                "Michael Jordan",
                "Kobe Bryant",
                "Stephen Curry",
                "Luka Doncic",
                "Lionel Messi",
                "Cristiano Ronaldo",
                "Kylian Mbappe",
                "Erling Haaland",
                "Diego Maradona",
                "Valentino Rossi",
                "Marc Marquez",
                "Lewis Hamilton",
                "Max Verstappen",
                "Tadej Pogacar"
            };

    string[] nazionalita = {
            "Italiana",
            "Spagnola",
            "Serba",
            "Spagnola",
            "Svizzera",
            "Italiana",
            "Giamaicana",
            "Statunitense",
            "Italiana",
            "Italiana",
            "Italiana",
            "Statunitense",
            "Statunitense",
            "Statunitense",
            "Italiana",
            "Statunitense",
            "Statunitense",
            "Statunitense",
            "Statunitense",
            "Slovena",
            "Argentina",
            "Portoghese",
            "Francese",
            "Norvegese",
            "Argentina",
            "Italiana",
            "Spagnola",
            "Britannica",
            "Olandese",
            "Slovena"
        };
            int[] punteggi = {
    7, 9, 4, 6, 8, 3, 10, 5, 7, 2,
    6, 9, 8, 4, 5, 10, 3, 7, 6, 8,
    2, 9, 5, 4, 10, 7, 3, 8, 6, 9
};
            ClsAtletica.StampaTabella(atleti, nazionalita, punteggi);
            //ordinare gli atleti in base alla nazionalità
            ClsAtletica.OrdinaNazionalita(atleti, nazionalita);
            Console.WriteLine();
            ClsAtletica.StampaTabella(atleti, nazionalita, punteggi);
            //contare il numero di atleti di una nazionew in ingresso (seq. ott.)
            int cont=ClsAtletica.ContaAtletiNazione(nazionalita);
            if (cont == 0)
                Console.WriteLine("Nazionalità non trovata");
            else
                Console.WriteLine($"Ho trovato {cont} atleti");
                //contare numero atleti per nazione
                ClsAtletica.ContaAtletiOgniNazioni(nazionalita);
                Console.ReadKey();
            //cercare gli atleti di una nazione in input che hanno preso 10
            //calcolare per ogni nazione il punteggio medio ottenuto
        }
    }
}
