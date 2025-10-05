using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlassenEnEvents
{
    public class Boek
    {
        public string Isbn { get; set; }
        public string Naam { get; set; }
        public string Uitgever { get; set; }
        private double prijs;

        public double Prijs
        {
            get { return prijs; }
            set
            {
                if (value < 5)
                    prijs = 5;
                else if (value > 50)
                    prijs = 50;
                else
                    prijs = value;
            }
        }

        public Boek()
        {
        }

        public Boek(string isbn, string naam, string uitgever, double prijs)
        {
            Isbn = isbn;
            Naam = naam;
            Uitgever = uitgever;
            Prijs = prijs;
        }

        public override string ToString()
        {
            return $"ISBN: {Isbn}, Naam: {Naam}, Uitgever: {Uitgever}, Prijs: €{Prijs}";
        }

        public void Lees()
        {
            Console.Write("ISBN: ");
            Isbn = Console.ReadLine();
            Console.Write("Naam: ");
            Naam = Console.ReadLine();
            Console.Write("Uitgever: ");
            Uitgever = Console.ReadLine();
            Console.Write("Prijs: ");
            Prijs = double.Parse(Console.ReadLine());
        }
    }
}
