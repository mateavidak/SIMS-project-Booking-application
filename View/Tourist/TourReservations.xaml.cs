using BookingApp.Domain.Models;
using BookingApp.Repositories;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;

namespace BookingApp.View.Tourist
{
    public partial class TourReservations : Window
    {
        private int maxReservationId;
        private int maxTouristId;

        public int MaxReservationId => maxReservationId;
        public int MaxTouristId => maxTouristId;

        private Tour selektovanaTura;
        private int brojOsoba = 0;
        private List<Tourists> uneseniTuristi = new List<Tourists>();
        private readonly string fullPath = @"C:\Users\Asus\sims-ra-2025-group-4-team-b\Resources\Data\tour_reservations.csv";
        private List<Tour> sveTure;

        public TourReservations(Tour tura, int maxReservationId, int maxTouristId, List<Tour> sveTure)
        {
            InitializeComponent();

            this.maxReservationId = maxReservationId;
            this.maxTouristId = maxTouristId;
            this.selektovanaTura = tura;
            this.sveTure = sveTure;

            TourNameTextBlock.Text = $"Odabrana tura: {selektovanaTura.Name}";

            for (int i = 1; i <= 100; i++)
            {
                AgeComboBox.Items.Add(i);
            }
        }

        private void AddPerson_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(PeopleCountTextBox.Text, out brojOsoba) || brojOsoba <= 0)
            {
                MessageBox.Show("Unesite validan broj osoba pre unosa podataka.", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (uneseniTuristi.Count >= brojOsoba)
            {
                MessageBox.Show("Već ste uneli sve osobe.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string ime = FirstNameTextBox.Text.Trim();
            string prezime = LastNameTextBox.Text.Trim();
            string godineText = AgeComboBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(ime) || string.IsNullOrWhiteSpace(prezime) || string.IsNullOrWhiteSpace(godineText))
            {
                MessageBox.Show("Sva polja moraju biti popunjena.", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(godineText, out int godine) || godine <= 0)
            {
                MessageBox.Show("Unesite ispravan broj godina.", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var turista = new Tourists
            {
                TouristId = GenerateUniqueTouristId(),
                FirstName = ime,
                LastName = prezime,
                Age = godine
            };

            uneseniTuristi.Add(turista);
            OsveziPersonListBox();

            FirstNameTextBox.Text = "";
            LastNameTextBox.Text = "";
            AgeComboBox.Text = "";
        }

        private void OsveziPersonListBox()
        {
            PersonListBox.Items.Clear();
            for (int i = 0; i < uneseniTuristi.Count; i++)
            {
                var t = uneseniTuristi[i];
                PersonListBox.Items.Add($"{i + 1}. {t.FirstName} {t.LastName}, {t.Age} godina");
            }
        }

        private void RemovePerson_Click(object sender, RoutedEventArgs e)
        {
            int index = PersonListBox.SelectedIndex;

            if (index >= 0 && index < uneseniTuristi.Count)
            {
                uneseniTuristi.RemoveAt(index);
                OsveziPersonListBox();
            }
            else
            {
                MessageBox.Show("Selektujte osobu koju želite da uklonite.", "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ConfirmReservation_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(PeopleCountTextBox.Text, out brojOsoba) || brojOsoba <= 0)
            {
                MessageBox.Show("Unesite validan broj osoba.", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (uneseniTuristi.Count != brojOsoba)
            {
                MessageBox.Show($"Uneli ste {uneseniTuristi.Count} od ukupno {brojOsoba} osoba.", "Provera", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int slobodnaMesta = selektovanaTura.MaxTourists - selektovanaTura.ReservedSpots;

            if (slobodnaMesta == 0)
            {
                MessageBox.Show("Tura je potpuno popunjena. Prikazuju se alternativne ture.", "Popunjeno", MessageBoxButton.OK, MessageBoxImage.Information);

                var altWindow = new AlternativeTours(selektovanaTura.Location, sveTure, selektovanaTura, brojOsoba);
                altWindow.ShowDialog();

                if (altWindow.SelectedAlternativeTour != null)
                {
                    var nova = new TourReservations(altWindow.SelectedAlternativeTour, maxReservationId, maxTouristId, sveTure);
                    nova.Show();
                }

                this.Close();
                return;
            }
            else if (brojOsoba > slobodnaMesta)
            {
                MessageBoxResult izbor = MessageBox.Show(
                    $"Nažalost, ima samo {slobodnaMesta} slobodnih mesta.\nDa li želite da promenite broj osoba?",
                    "Ograničen kapacitet",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (izbor == MessageBoxResult.Yes)
                {
                    return;
                }
                else
                {
                    this.Close();
                    return;
                }
            }

            selektovanaTura.ReservedSpots += brojOsoba;
            var tourRepo = new TourRepository();
            tourRepo.UpdateReservedSpots(selektovanaTura.Id, brojOsoba);

            var novaRezervacija = new Domain.Models.TourReservation
            {
                TourReservationId = GenerateUniqueReservationId(),
                TourId = selektovanaTura.Id,
                TourName = selektovanaTura.Name,
                DatumRezervacije = DateTime.Now,
                Turisti = new List<Tourists>(uneseniTuristi)
            };

            Reservations.DodajRezervaciju(novaRezervacija);

            var linijeZaUpis = Reservations.ToCSV(novaRezervacija);

            try
            {
                if (!File.Exists(fullPath))
                    File.WriteAllText(fullPath, "ReservationId | TourId | BrojTurista | TouristId | TouristFirstName | TouristLastName\n");

                File.AppendAllLines(fullPath, linijeZaUpis);

                MessageBox.Show("Rezervacija uspešna!", "Potvrda", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri čuvanju rezervacije: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            this.Close();
        }

        private int GenerateUniqueReservationId() => ++maxReservationId;
        private int GenerateUniqueTouristId() => ++maxTouristId;

        private void Cancel_Click(object sender, RoutedEventArgs e) => this.Close();
    }
}