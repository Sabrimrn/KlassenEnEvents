using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlassenEnEvents
{
    public class Tijdschrift : Boek
    {
        public Periode Verschijningsperiode { get; set; }

        public Tijdschrift()
        {
        }

        public Tijdschrift(string isbn, string naam, string uitgever, double prijs, Periode periode)
            : base(isbn, naam, uitgever, prijs)
        {
            Verschijningsperiode = periode;
        }

        public override string ToString()
        {
            return base.ToString() + $", Periode: {Verschijningsperiode}";
        }

        public new void Lees()
        {
            base.Lees();
            Console.WriteLine("Verschijningsperiode (0=Dagelijks, 1=Wekelijks, 2=Maandelijks): ");
            Verschijningsperiode = (Periode)int.Parse(Console.ReadLine());
        }
    }
}
