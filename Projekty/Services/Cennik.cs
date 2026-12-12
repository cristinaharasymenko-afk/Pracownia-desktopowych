// Plik:Services/Cennik.cs
// Opis:przechowuje cennik i oblicza koszt usług.
// Etap:5

using SerwisRowerowy.Models;

namespace SerwisRowerowy.Services
{
    public class Cennik
    {
        public List<Usluga> Uslugi { get; set; }

        public Cennik()
        {
            Uslugi = new List<Usluga>
            {
                new Usluga { Nazwa = "Przegląd roweru", Cena = 120 },
                new Usluga { Nazwa = "Regulacja przerzutek", Cena = 40 },
                new Usluga { Nazwa = "Wymiana opon", Cena = 25 },
                new Usluga { Nazwa = "Wymiana łańcucha", Cena = 50 },
                new Usluga { Nazwa = "Regulacja hamulców", Cena = 35 }
            };
        }
        public decimal Wycen(IEnumerable<Usluga> wybrane)
        {
            return wybrane.Sum(usluga => usluga.Cena);
        }
    }
}