// Plik:Services/ZleceniaRepository.cs
// Opis:obsługuje bazę danych SQLite i zapis zleceń.
// Etap:6
using Microsoft.Data.Sqlite;
using SerwisRowerowy.Models;

namespace SerwisRowerowy.Services
{
    public class ZleceniaRepository
    {
        private readonly string connectionString;

        public ZleceniaRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }
        public void Inicjalizuj()
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Zlecenia (
                    Numer INTEGER PRIMARY KEY AUTOINCREMENT,
                    Klient TEXT NOT NULL,
                    Telefon TEXT NOT NULL,
                    Rower TEXT NOT NULL,
                    Opis TEXT NOT NULL,
                    DataPrzyjecia TEXT NOT NULL,
                    Status INTEGER NOT NULL,
                    Koszt TEXT NOT NULL
                );";

            command.ExecuteNonQuery();
        }
        public List<Zlecenie> PobierzWszystkie()
        {
            var lista = new List<Zlecenie>();

            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Zlecenia ORDER BY Numer DESC";

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Zlecenie
                {
                    Numer = reader.GetInt32(0),
                    Klient = reader.GetString(1),
                    Telefon = reader.GetString(2),
                    Rower = reader.GetString(3),
                    Opis = reader.GetString(4),
                    DataPrzyjecia = DateTime.Parse(reader.GetString(5)),
                    Status = (StatusZlecenia)reader.GetInt32(6),
                    Koszt = decimal.Parse(
                        reader.GetString(7),
                        System.Globalization.CultureInfo.InvariantCulture)
                });
            }

            return lista;
        }
        public void Dodaj(Zlecenie zlecenie)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Zlecenia
                (Klient, Telefon, Rower, Opis, DataPrzyjecia, Status, Koszt)
                VALUES
                ($klient, $telefon, $rower, $opis, $data, $status, $koszt);
                SELECT last_insert_rowid();";

            command.Parameters.AddWithValue("$klient", zlecenie.Klient);
            command.Parameters.AddWithValue("$telefon", zlecenie.Telefon);
            command.Parameters.AddWithValue("$rower", zlecenie.Rower);
            command.Parameters.AddWithValue("$opis", zlecenie.Opis);
            command.Parameters.AddWithValue("$data", zlecenie.DataPrzyjecia.ToString("O"));
            command.Parameters.AddWithValue("$status", (int)zlecenie.Status);
            command.Parameters.AddWithValue("$koszt",
                zlecenie.Koszt.ToString(
                    System.Globalization.CultureInfo.InvariantCulture));

            zlecenie.Numer = Convert.ToInt32(command.ExecuteScalar());
        }
        public void Aktualizuj(Zlecenie zlecenie)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Zlecenia SET
                Klient = $klient,
                Telefon = $telefon,
                Rower = $rower,
                Opis = $opis,
                DataPrzyjecia = $data,
                Status = $status,
                Koszt = $koszt
                WHERE Numer = $numer;";

            command.Parameters.AddWithValue("$klient", zlecenie.Klient);
            command.Parameters.AddWithValue("$telefon", zlecenie.Telefon);
            command.Parameters.AddWithValue("$rower", zlecenie.Rower);
            command.Parameters.AddWithValue("$opis", zlecenie.Opis);
            command.Parameters.AddWithValue("$data", zlecenie.DataPrzyjecia.ToString("O"));
            command.Parameters.AddWithValue("$status", (int)zlecenie.Status);
            command.Parameters.AddWithValue("$koszt",
                zlecenie.Koszt.ToString(
                    System.Globalization.CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("$numer", zlecenie.Numer);

            command.ExecuteNonQuery();
        }
        public void Usun(int numer)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Zlecenia WHERE Numer = $numer";
            command.Parameters.AddWithValue("$numer", numer);

            command.ExecuteNonQuery();
        }
    }
}