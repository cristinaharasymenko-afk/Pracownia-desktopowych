// Plik:Models/Zlecenie.cs
// Opis:przechowuje informacje o zleceniu naprawy roweru.
// Etap:3, 4, 5

using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SerwisRowerowy.Models
{ 
    public class Zlecenie : INotifyPropertyChanged
    {
        private StatusZlecenia status = StatusZlecenia.Przyjete;

        public int Numer { get; set; }
        public string Klient { get; set; } = "";
        public string Telefon { get; set; } = "";
        public string Rower { get; set; } = "";
        public string Opis { get; set; } = "";
        public DateTime DataPrzyjecia { get; set; } = DateTime.Now;
        public decimal Koszt { get; set; }

        public StatusZlecenia Status
        {
            get => status;
            set
            {
                if (status != value)
                {
                    status = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? nazwa = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nazwa));
        }
    }
}