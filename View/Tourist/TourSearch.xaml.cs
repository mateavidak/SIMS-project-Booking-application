using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using BookingApp.Repositories;
using BookingApp.View.Tourist;
using System.IO;
using BookingApp.Domain.Models;
using BookingApp.Services.DTO;


namespace BookingApp.View
{
    public partial class TourSearchView : Window
    {
        private List<Tour> allTours;
        private TourRepository tourRepository;
        private TourReservationRepository reservationRepository;

        private int maxReservationId = 0;
        private int maxTouristId = 0;

        public TourSearchView(User user)
        {
            InitializeComponent();

            tourRepository = new TourRepository();
            reservationRepository = new TourReservationRepository();

            var sveRezervacije = reservationRepository.GetAll();
            maxReservationId = reservationRepository.NextId();
            maxTouristId = sveRezervacije.SelectMany(r => r.Turisti).Any()
                                    ? sveRezervacije.SelectMany(r => r.Turisti).Max(t => t.TouristId) + 1
                                    : 1;

            allTours = tourRepository.GetAll();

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

            var sveTure = tourRepository.GetAll(); // osveži sve ture
            var selectedTour = sveTure.FirstOrDefault(t => t.Id == selectedTourDTO.Id); // koristi svežu instancu

            if (selectedTour == null)
            {
                MessageBox.Show("Greška: Tura nije pronađena.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var rezervacijaProzor = new TourReservations(selectedTour, maxReservationId, maxTouristId, sveTure);
            rezervacijaProzor.ShowDialog();

            maxReservationId = rezervacijaProzor.MaxReservationId;
            maxTouristId = rezervacijaProzor.MaxTouristId;

            allTours = tourRepository.GetAll(); // osveži listu nakon rezervacije
            var dtoList = allTours.Select(t => new TourDTO(t)).ToList();
            TourList.ItemsSource = dtoList;
        }

        private void MyTours_Click(object sender, RoutedEventArgs e)
        {
            var myToursWindow = new MyTours();
            myToursWindow.Owner = this;
            myToursWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            myToursWindow.ShowDialog();
        }
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}