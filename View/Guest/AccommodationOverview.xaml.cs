using BookingApp.Model;
using BookingApp.Repository.AccommodationRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Linq;

namespace BookingApp.View.Guest
{
    public partial class AccommodationOverview : Window
    {
        private readonly User _currentUser;
        private readonly AccommodationRepository _accommodationRepo = new AccommodationRepository();
        private List<Accommodation> _allAccommodations;

        public AccommodationOverview(User user)
        {
            InitializeComponent();
            _currentUser = user ?? throw new ArgumentNullException(nameof(user));
            GetAccommodations();
        }

        private void GetAccommodations()
        {
            _allAccommodations = _accommodationRepo.GetAll();
            ShowAccommodations(_allAccommodations);
        }

        private void ShowAccommodations(List<Accommodation> accommodations)
        {
            List<AccommodationCard> cards = new List<AccommodationCard>();

            foreach (Accommodation a in accommodations)
            {
                AccommodationCard card = new AccommodationCard();
                card.Name = a.Name;
                card.Location = a.Location.City + ", " + a.Location.Country;
                card.Type = a.Type.ToString();
                card.MaxGuests = a.MaxGuests;

                if (a.Images != null && a.Images.Any())
                {
                    card.ImagePath = "../../" + a.Images.First().Path;
                }
                else
                {
                    card.ImagePath = "../../placeholder.png";
                }

                cards.Add(card);
            }

            AccommodationList.ItemsSource = cards;
        }


        private void Search_Click(object sender, RoutedEventArgs e)
        {
            string name = txtName.Text.ToLower();
            string city = txtCity.Text.ToLower();
            string country = txtCountry.Text.ToLower();

            string selectedType = (cbType.SelectedItem as ComboBoxItem)?.Content.ToString();
            bool hasTypeFilter = !string.IsNullOrWhiteSpace(selectedType);

            bool guestsParsed = int.TryParse(txtGuestsNumber.Text, out int guests);
            bool daysParsed = int.TryParse(txtReservationDays.Text, out int days);

            var filtered = _allAccommodations.Where(a =>
                a.Name.ToLower().Contains(name) &&
                a.Location.City.ToLower().Contains(city) &&
                a.Location.Country.ToLower().Contains(country) &&
                (!hasTypeFilter || a.Type.ToString().Equals(selectedType, StringComparison.OrdinalIgnoreCase)) &&
                (!guestsParsed || guests <= a.MaxGuests) &&
                (!daysParsed || days >= a.MinReservationDays)
            ).ToList();

            ShowAccommodations(filtered);
        }


        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            var signIn = new SignInForm();
            signIn.Show();
            Close();
        }

        private class AccommodationCard
        {
            public string Name { get; set; }
            public string Location { get; set; }
            public string Type { get; set; }
            public int MaxGuests { get; set; }
            public string ImagePath { get; set; }
        }

        private void AccommodationCard_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            
            var border = sender as Border;
            if (border == null) return;

            var card = border.DataContext as AccommodationCard;
            if (card == null) return;

            var accommodation = _allAccommodations.FirstOrDefault(a => a.Name == card.Name);
            if (accommodation == null) return;

            var bookWindow = new BookAccommodation(accommodation, _currentUser);
            bookWindow.ShowDialog();
        }

        private void Reservations_Click(object sender, RoutedEventArgs e)
        {
            var reservationsWindow = new GuestReservations(_currentUser);
            reservationsWindow.ShowDialog();
        }

    }
}
