using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlassenEnEvents
{
    public class Bestelling<T>
    {
        private static int volgnummer = 0;
        private int id;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public T Item { get; set; }
        public DateTime Datum { get; set; }
        public int Aantal { get; set; }

        public event EventHandler BestellingGeplaatst;

        public Bestelling(T item, int aantal)
        {
            volgnummer++;
            Id = volgnummer;
            Item = item;
            Aantal = aantal;
            Datum = DateTime.Now;
        }

        public Tuple<string, int, double> Bestel()
        {
            Boek boek = Item as Boek;
            if (boek != null)
            {
                double totaalPrijs = boek.Prijs * Aantal;
                BestellingGeplaatst?.Invoke(this, EventArgs.Empty);
                return Tuple.Create(boek.Isbn, Aantal, totaalPrijs);
            }
            return null;
        }
    }
}
