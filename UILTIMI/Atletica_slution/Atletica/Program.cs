using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atletica
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] atleti = new string[30]
            {
            "Jannik Sinner", "Valentino Rossi", "Federica Pellegrini", "Marcell Jacobs", "Gianmarco Tamberi",
            "Sofia Goggia", "Alberto Tomba", "Paola Egonu", "Roberto Baggio", "Francesco Totti",
            "Lionel Messi", "Cristiano Ronaldo", "Michael Jordan", "LeBron James", "Kobe Bryant",
            "Usain Bolt", "Michael Phelps", "Simone Biles", "Roger Federer", "Rafael Nadal",
            "Novak Djokovic", "Serena Williams", "Lewis Hamilton", "Michael Schumacher", "Ayrton Senna",
            "Tiger Woods", "Muhammad Ali", "Mike Tyson", "Conor McGregor", "Gregorio Paltrinieri"
            };
            string[] nazionalità = new string[30]
            {
            "Italia", "Italia", "Italia", "Italia", "Italia",
            "Italia", "Italia", "Italia", "Italia", "Italia",
            "Argentina", "Portogallo", "Stati Uniti", "Stati Uniti", "Stati Uniti",
            "Giamaica", "Stati Uniti", "Stati Uniti", "Svizzera", "Spagna",
            "Serbia", "Stati Uniti", "Regno Unito", "Germania", "Brasile",
            "Stati Uniti", "Stati Uniti", "Stati Uniti", "Irlanda", "Italia"
            };
            ClsOrdinamento.SelectionSort(nazionalità, atleti);
            ClsOrdinamento.StampaVettori(nazionalità, atleti);
            ClsOrdinamento.ContaNazionalità(nazionalità, atleti);
            ClsOrdinamento.ContaNazionalitàInput(nazionalità, atleti);
            Console.WriteLine("Clicca un tasto per concludere");
            Console.ReadKey(true);
        }
    }
}
