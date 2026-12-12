// Plik:Services/Walidator.cs
// Opis:sprawdzanie danych z formularza przyjęcia.
// Etap:3
namespace SerwisRowerowy.Services
{
    class Walidator
    {
        public static bool CzyPoprawnyTelefon(string telefon)
        {
            string numer = telefon.Replace(" ", "");

            return numer.Length == 9 &&
                   numer.All(char.IsDigit);
        }
        public static bool CzyPoprawnyKlient(string klient)
        {
            return !string.IsNullOrWhiteSpace(klient) &&
                   klient == klient.Trim() &&
                   klient.Length >= 3;
        }
    }
}