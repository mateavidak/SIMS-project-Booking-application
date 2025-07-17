using BookingApp.Model;
using BookingApp.Repository;
using BookingApp.Repository.AccommodationRepositories;
using System;
using System.Windows;
using System.Linq;
using BookingApp.DTO;

namespace BookingApp.View.Owner
{
    public partial class MainWindow : Window
    {
        private readonly User _currentUser;

        public MainWindow(User user)
        {
            InitializeComponent();

            _currentUser = user ?? throw new ArgumentNullException(nameof(user));

            ShowAccommodationsForOwner(_currentUser.Id);
            NotifyOwnerOfPendingRatings();

            Title = $"Booking app - Owner: {_currentUser.Username}";

            if (_currentUser.Type != UserType.Owner)
                btnRegisterAccommodation.Visibility = Visibility.Collapsed;
        }

        private void RegisterAccommodation_Click(object sender, RoutedEventArgs e)
        {
            var reg = new AccommodationRegistration(_currentUser.Id);
            reg.Owner = this;

            bool? result = reg.ShowDialog();

            ShowAccommodationsForOwner(_currentUser.Id);
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            var signIn = new SignInForm();
            signIn.Show();
            Close();
        }

        private void ShowAccommodationsForOwner(int ownerId)
        {
            var accommodationRepository = new AccommodationRepository();
            var locationRepository = new LocationRepository();

            var accommodations = accommodationRepository.GetByOwnerId(ownerId).Select(a =>
                {
                    var dto = new AccommodationDTO(a);
                    dto.Location = new LocationDTO(locationRepository.GetById(a.LocationId));
                    return dto;
                }).ToList();

            AccommodationList.ItemsSource = accommodations;
        }

        private void RateGuests_Click(object sender, RoutedEventArgs e)
        {
            var ratingForm = new GuestRating(_currentUser.Id);
            ratingForm.ShowDialog();
        }

        private void NotifyOwnerOfPendingRatings()
        {
            var reservationRepo = new AccommodationReservationRepository();
            var guestRatingRepo = new GuestRatingRepository();

            var allReservations = reservationRepo.GetByOwnerId(_currentUser.Id);

            var pendingRatings = allReservations
                .Where(r =>
                    r.EndDate.AddDays(5) >= DateTime.Now &&
                    r.EndDate <= DateTime.Now && 
                    !guestRatingRepo.ExistsForReservation(r.Id) 
                ).ToList();

            if (pendingRatings.Any())
            {
                MessageBox.Show("You have guests to rate! Please rate them before the 5-day deadline.");
            }
        }

    }

}

