// Plik:MainWindow.xaml.cs
// Opis:obsługa głównego okna programu Serwis Rowerowy.

using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using SerwisRowerowy.Models;
using SerwisRowerowy.Services;

namespace SerwisRowerowy
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Zlecenie> zlecenia = new();
        private Cennik cennik = new();
        private ZleceniaRepository repo = new("Data Source=serwis.db");
        private ICollectionView widok;
        public MainWindow()
        {
            InitializeComponent();

            repo.Inicjalizuj();

            foreach (var zlecenie in repo.PobierzWszystkie())
            {
                zlecenia.Add(zlecenie);
            }
            dgZlecenia.ItemsSource = zlecenia;

            widok = CollectionViewSource.GetDefaultView(zlecenia);
            dgZlecenia.ItemsSource = widok;

            lstUslugi.ItemsSource = cennik.Uslugi;
            lstUslugi.DisplayMemberPath = "Nazwa";
            lstUslugi.SelectionMode = SelectionMode.Multiple;

            cmbFiltr.Items.Add("Wszystkie");
            foreach (var status in Enum.GetValues(typeof(StatusZlecenia)))
            {
                cmbFiltr.Items.Add(status);
            }

            cmbFiltr.SelectedIndex = 0;
            AktualizujPodsumowanie();
        }
        private void btnPrzyjmij_Click(object sender, RoutedEventArgs e)
        {
            if (!Walidator.CzyPoprawnyKlient(txtKlient.Text))
            {
                MessageBox.Show("Podaj poprawne imię i nazwisko klienta.");
                return;
            }

            if (!Walidator.CzyPoprawnyTelefon(txtTelefon.Text))
            {
                MessageBox.Show("Telefon musi zawierać 9 cyfr.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtRower.Text))
            {
                MessageBox.Show("Podaj model roweru.");
                return;
            }

            var wybraneUslugi = lstUslugi.SelectedItems
                .Cast<Usluga>()
                .ToList();

            if (wybraneUslugi.Count == 0)
            {
                MessageBox.Show("Wybierz przynajmniej jedną usługę.");
                return;
            }

            Zlecenie nowe = new Zlecenie
            {
                Klient = txtKlient.Text,
                Telefon = txtTelefon.Text,
                Rower = txtRower.Text,
                Opis = txtOpis.Text,
                DataPrzyjecia = DateTime.Now,
                Status = StatusZlecenia.Przyjete,
                Koszt = cennik.Wycen(wybraneUslugi)
            };

            repo.Dodaj(nowe);
            zlecenia.Add(nowe);
            txtKlient.Clear();
            txtTelefon.Clear();
            txtRower.Clear();
            txtOpis.Clear();
            lstUslugi.SelectedItems.Clear();
            AktualizujPodsumowanie();
            MessageBox.Show("Zlecenie zostało przyjęte.");
        }
        private void btnUsun_Click(object sender, RoutedEventArgs e)
        {
            if (dgZlecenia.SelectedItem is not Zlecenie wybrane)
            {
                MessageBox.Show("Najpierw wybierz zlecenie.");
                return;
            }

            var wynik = MessageBox.Show(
                "Czy na pewno usunąć to zlecenie?",
                "Potwierdzenie",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (wynik == MessageBoxResult.Yes)
            {
                repo.Usun(wybrane.Numer);
                zlecenia.Remove(wybrane);
                AktualizujPodsumowanie();
            }
        }
        private void cmbFiltr_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (widok == null || cmbFiltr.SelectedItem == null)
                return;

            string filtr = cmbFiltr.SelectedItem.ToString()!;

            widok.Filter = obiekt =>
            {
                if (filtr == "Wszystkie")
                    return true;

                if (obiekt is Zlecenie zlecenie)
                    return zlecenie.Status.ToString() == filtr;

                return false;
            };
        }
        private void AktualizujPodsumowanie()
        {
            int liczba = zlecenia.Count(
                z => z.Status != StatusZlecenia.Odebrane);

            lblPodsumowanie.Text =
                $"Nieodebrane zlecenia: {liczba}";
        }
    }
}