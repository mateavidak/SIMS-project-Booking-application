using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.View.Tourist;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace BookingApp.View
{
    public partial class TourSearchView : Window
    {
        private List<Tour> allTours;
        private TourRepository tourRepository;

        public TourSearchView(User user)
        {
            InitializeComponent();

            tourRepository = new TourRepository();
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

            TourList.ItemsSource = filtered.Select(t => new TourDTO(t)).ToList();
        }

        private void Booking_Click(object sender, RoutedEventArgs e)
        {
            var selectedTourDTO = (TourDTO)TourList.SelectedItem;

            if (selectedTourDTO == null)
            {
                MessageBox.Show("Please select a tour before booking.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var allTours = tourRepository.GetAll();
            var selectedTour = allTours.FirstOrDefault(t => t.Id == selectedTourDTO.Id);

            if (selectedTour == null)
            {
                MessageBox.Show("Error: Tour not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var service = new TourReservationViewService(
                new TourReservationRepository(),
                new TourStartTimeRepository(),
                tourRepository
            );

            var rezervacijaProzor = new TourReservations(selectedTour, service);
            rezervacijaProzor.ShowDialog();

            allTours = tourRepository.GetAll();
            TourList.ItemsSource = allTours.Select(t => new TourDTO(t)).ToList();
        }

        private void MyTours_Click(object sender, RoutedEventArgs e)
        {
            var myToursWindow = new MyTours();
            myToursWindow.Owner = this;
            myToursWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            myToursWindow.ShowDialog();
        }

        private void RequestButton_Click(object sender, RoutedEventArgs e)
        {
            var requestsWindow = new TourRequestView
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            requestsWindow.ShowDialog(); 
        }
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to log out?", "Confirm Logout", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                App.CurrentUser = null;
                var signIn = new SignInForm();
                signIn.Show();
                Close();
            }
        }
    }
}