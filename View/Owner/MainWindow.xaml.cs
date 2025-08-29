using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace BookingApp.View.Owner
{
    public partial class MainWindow : Window
    {
        private readonly User _currentUser;
        private readonly OwnerMainService _mainService;

        public MainWindow(User user, OwnerMainService mainService)
        {
            InitializeComponent();

            _currentUser = user ?? throw new ArgumentNullException(nameof(user));
            _mainService = mainService ?? throw new ArgumentNullException(nameof(mainService));

            ShowAccommodations();
            NotifyPendingRatings();

            Title = $"Booking app - Owner: {_currentUser.Username}";

            if (_currentUser.Type != UserType.Owner)
                btnRegisterAccommodation.Visibility = Visibility.Collapsed;
        }

        private void ShowAccommodations()
        {
            AccommodationList.ItemsSource = _mainService.GetAccommodationsForOwner(_currentUser.Id);
        }

        private void NotifyPendingRatings()
        {
            if (_mainService.HasPendingRatings(_currentUser.Id))
            {
                MessageBox.Show("You have guests to rate! Please rate them before the 5-day deadline.");
            }
        }

        private void RegisterAccommodation_Click(object sender, RoutedEventArgs e)
        {
            var reg = new AccommodationRegistration(
                _currentUser.Id,
                _mainService.GetAccommodationService(),
                _mainService.GetLocationService(),
                new ImageService(new ImageRepository())
            );

            reg.Owner = this;
            reg.ShowDialog();
            ShowAccommodations();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            var signIn = new SignInForm();
            signIn.Show();
            Close();
        }

        private void RateGuests_Click(object sender, RoutedEventArgs e)
        {
            var ratingForm = new GuestRating(_currentUser.Id, _mainService.GetRatingService());
            ratingForm.ShowDialog();
        }

        private void GuestReviews_Click(object sender, RoutedEventArgs e)
        {
            var ratedReservations = _mainService.GetRatedReservations(_currentUser.Id);

            if (!ratedReservations.Any())
            {
                MessageBox.Show("You can view guest reviews only for guests you have already rated.");
                return;
            }

            var guestReviewsWindow = new GuestReviews(_currentUser.Id, _mainService.GetReviewService());
            guestReviewsWindow.ShowDialog();
        }

        private void ReservationRescheduling_Click(object sender, RoutedEventArgs e)
        {
            var window = new ReservationReschedulingManagement(
                _currentUser,
                _mainService.GetReschedulingService(),
                _mainService.GetReservationService()
            );
            window.ShowDialog();
        }
    }
}