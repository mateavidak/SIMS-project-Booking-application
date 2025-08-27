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

        private readonly AccommodationService _accommodationService;
        private readonly LocationService _locationService;
        private readonly ImageService _imageService;
        private readonly GuestRatingService _guestRatingService;
        private readonly GuestReviewService _guestReviewService;
        private readonly ReservationReschedulingRequestService _reschedulingService;
        private readonly AccommodationReservationService _reservationService;

        public MainWindow(User user)
        {
            InitializeComponent();

            _currentUser = user ?? throw new ArgumentNullException(nameof(user));

            var accommodationRepo = new AccommodationRepository();
            var locationRepo = new LocationRepository();
            var imageRepo = new ImageRepository();
            var guestRatingRepo = new GuestRatingRepository();
            var reservationRepo = new AccommodationReservationRepository();
            var ratingRepo = new AccommodationRatingRepository();
            var reschedulingRepo = new ReservationReschedulingRequestRepository();

            _accommodationService = new AccommodationService(accommodationRepo);
            _locationService = new LocationService(locationRepo);
            _imageService = new ImageService(imageRepo);
            _guestRatingService = new GuestRatingService(guestRatingRepo, reservationRepo);
            _guestReviewService = new GuestReviewService(ratingRepo, accommodationRepo, reservationRepo);
            _reservationService = new AccommodationReservationService(reservationRepo);
            _reschedulingService = new ReservationReschedulingRequestService(reschedulingRepo, reservationRepo);

            ShowAccommodationsForOwner(_currentUser.Id);
            NotifyOwnerOfPendingRatings();

            Title = $"Booking app - Owner: {_currentUser.Username}";

            if (_currentUser.Type != UserType.Owner)
                btnRegisterAccommodation.Visibility = Visibility.Collapsed;
        }

        private void RegisterAccommodation_Click(object sender, RoutedEventArgs e)
        {
            var reg = new AccommodationRegistration(
                _currentUser.Id,
                _accommodationService,
                _locationService,
                _imageService
            );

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
            var accommodations = _accommodationService.GetByOwnerId(ownerId)
                .Select(a =>
                {
                    var dto = new AccommodationDTO(a);
                    dto.Location = new LocationDTO(_locationService.GetById(a.LocationId));
                    return dto;
                })
                .ToList();

            AccommodationList.ItemsSource = accommodations;
        }

        private void RateGuests_Click(object sender, RoutedEventArgs e)
        {
            var ratingForm = new GuestRating(_currentUser.Id, _guestRatingService);
            ratingForm.ShowDialog();
        }

        private void NotifyOwnerOfPendingRatings()
        {
            var guestRatingRepo = new GuestRatingRepository();
            var reservationRepo = new AccommodationReservationRepository();

            var guestRatingService = new GuestRatingService(guestRatingRepo, reservationRepo);

            var pendingRatings = guestRatingService.GetPendingRatingsForOwner(_currentUser.Id);

            if (pendingRatings.Any())
            {
                MessageBox.Show("You have guests to rate! Please rate them before the 5-day deadline.");
            }
        }

        private void GuestReviews_Click(object sender, RoutedEventArgs e)
        {
            var ratedReservations = _guestRatingService.GetRatedReservationsForOwner(_currentUser.Id);

            if (!ratedReservations.Any())
            {
                MessageBox.Show("You can view guest reviews only for guests you have already rated.");
                return;
            }

            var guestReviewsWindow = new GuestReviews(_currentUser.Id, _guestReviewService);
            guestReviewsWindow.ShowDialog();
        }

        private void ReservationRescheduling_Click(object sender, RoutedEventArgs e)
        {
            var window = new ReservationReschedulingManagement(
                _currentUser,
                _reschedulingService,
                _reservationService
            );
            window.ShowDialog();
        }

    }
}


