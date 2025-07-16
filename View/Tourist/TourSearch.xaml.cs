using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using BookingApp.Model;
using BookingApp.Repository;
using BookingApp.DTO;
using BookingApp.View.Tourist;

namespace BookingApp.View
{
    public partial class TourSearchView : Window
    {
        private List<Tour> allTours;
        private readonly string reservationsPath = @"C:\Users\Asus\sims-ra-2025-group-4-team-b\Resources\Data\tour_reservations.csv";
        private readonly string touristsPath = @"C:\Users\Asus\sims-ra-2025-group-4-team-b\Resources\Data\tourists.csv";

        private int maxReservationId = 0;
        private int maxTouristId = 0;

        public TourSearchView(User user)
        {
            InitializeComponent();

            if (File.Exists(reservationsPath))
            {
                var lines = File.ReadAllLines(reservationsPath);

                if (lines.Length > 1)
                {
                    TourReservation.LoadFromTwoFiles(reservationsPath, touristsPath);

                    var sveRezervacije = TourReservation.GetAll();
                    maxReservationId = sveRezervacije.Any() ? sveRezervacije.Max(r => r.TourReservationId) : 0;
                    maxTouristId = sveRezervacije.SelectMany(r => r.Turisti).Any()
                                    ? sveRezervacije.SelectMany(r => r.Turisti).Max(t => t.TouristId) : 0;
                }
                else
                {
                    TourReservation.Clear();
                    maxReservationId = 0;
                    maxTouristId = 0;
                }
            }
            else
            {
                TourReservation.Clear();
                maxReservationId = 0;
                maxTouristId = 0;
            }

            var tourRepository = new TourRepository();
            allTours = tourRepository.GetAll();
            var zauzetaMesta = TourReservation.GetZauzetaMestaPoTuri();

            foreach (var tour in allTours)
            {
                if (zauzetaMesta.ContainsKey(tour.Id))
                {
                    tour.ReservedSpots = zauzetaMesta[tour.Id];
                }
            }

            var dtoList = allTours.Select(t => new TourDTO(t)).ToList();
            TourList.ItemsSource = dtoList;
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            string city = CityTextBox.Text.ToLower();
            string country = CountryTextBox.Text.ToLower();
            string language = LanguageTextBox.Text.ToLower();

            double duration;
            int people;

            var filtered = allTours.Where(t =>
                (string.IsNullOrEmpty(city) || t.Location.City.ToLower().Contains(city)) &&
                (string.IsNullOrEmpty(country) || t.Location.Country.ToLower().Contains(country)) &&
                (string.IsNullOrEmpty(language) || t.Language.ToLower().Contains(language)) &&
                (string.IsNullOrEmpty(DurationTextBox.Text) ||
                    (double.TryParse(DurationTextBox.Text, out duration) && t.DurationHours == duration)) &&
                (string.IsNullOrEmpty(PeopleTextBox.Text) ||
                    (int.TryParse(PeopleTextBox.Text, out people) && people <= t.MaxTourists))
            ).ToList();

            var dtoList = filtered.Select(t => new TourDTO(t)).ToList();
            TourList.ItemsSource = dtoList;
        }

        private void Booking_Click(object sender, RoutedEventArgs e)
        {
            var selectedTourDTO = (TourDTO)TourList.SelectedItem;

            if (selectedTourDTO == null)
            {
                MessageBox.Show("Molimo vas da selektujete turu pre rezervacije.", "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedTour = allTours.FirstOrDefault(t => t.Id == selectedTourDTO.Id);
            if (selectedTour == null)
            {
                MessageBox.Show("Greška: Tura nije pronađena.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var tourRepo = new TourRepository();
            var sveTure = tourRepo.GetAll();

            var rezervacijaProzor = new TourReservations(selectedTour, maxReservationId, maxTouristId, sveTure);
            rezervacijaProzor.ShowDialog();

            maxReservationId = rezervacijaProzor.MaxReservationId;
            maxTouristId = rezervacijaProzor.MaxTouristId;

            tourRepo.SaveAll(allTours);

            var dtoList = allTours.Select(t => new TourDTO(t)).ToList();
            TourList.ItemsSource = dtoList;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}