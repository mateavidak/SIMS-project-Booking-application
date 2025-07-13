using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using BookingApp.Model;
using BookingApp.Repository;
using BookingApp.DTO;

namespace BookingApp.View
{
    public partial class TourSearchView : Window
    {
        private List<Tour> allTours;

        public TourSearchView(User user)
        {
            InitializeComponent();

            var tourRepository = new TourRepository();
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

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
