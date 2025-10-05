using System;

namespace KlassenEnEvents
{
    class Program
    {
        static void Main(string[] args)
        {
            Boek boek1 = new Boek("978-1234567890", "De Vreemdeling", "Uitgeverij A", 20);
            Boek boek2 = new Boek("978-0987654321", "1984", "Uitgeverij B", 15);

            Tijdschrift tijdschrift1 = new Tijdschrift("978-1111111111", "Tech Magazine", "Uitgeverij C", 8, Periode.Maandelijks);
            Tijdschrift tijdschrift2 = new Tijdschrift("978-2222222222", "Nieuws Vandaag", "Uitgeverij D", 3, Periode.Dagelijks);

            Console.WriteLine("=== BESTELLINGSSYSTEEM BOEKWINKEL ===\n");

            Console.WriteLine("Bestelling 1:");
            Bestelling<Boek> bestelling1 = new Bestelling<Boek>(boek1, 3);
            bestelling1.BestellingGeplaatst += (s, e) => Console.WriteLine("Bestelling bevestigd!");
            var resultaat1 = bestelling1.Bestel();
            Console.WriteLine($"ISBN: {resultaat1.Item1}, Aantal: {resultaat1.Item2}, Totaal: €{resultaat1.Item3}");
            Console.WriteLine();

            Console.WriteLine("Bestelling 2:");
            Bestelling<Tijdschrift> bestelling2 = new Bestelling<Tijdschrift>(tijdschrift1, 2);
            bestelling2.BestellingGeplaatst += (s, e) => Console.WriteLine("Bestelling bevestigd!");
            var resultaat2 = bestelling2.Bestel();
            Console.WriteLine($"ISBN: {resultaat2.Item1}, Aantal: {resultaat2.Item2}, Totaal: €{resultaat2.Item3}");

            Console.ReadKey();
        }
    }
}
