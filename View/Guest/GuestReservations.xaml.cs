using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DomainReschedulingRequest = BookingApp.Domain.Models.ReservationReschedulingRequest;

namespace BookingApp.View.Guest
{
    public partial class GuestReservations : Window
    {
        private readonly User _currentUser;
        private readonly AccommodationReservationService _reservationService;
        private readonly AccommodationRatingService _ratingService;
        private readonly ReservationReschedulingRequestService _reschedulingService;

        private readonly List<AccommodationReservation> _userReservations;
        private readonly List<DomainReschedulingRequest> _userRequests;

        public GuestReservations(
            User user,
            AccommodationReservationService reservationService,
            AccommodationRatingService ratingService,
            ReservationReschedulingRequestService reschedulingService)
        {
            InitializeComponent();

            _currentUser = user ?? throw new ArgumentNullException(nameof(user));
            _reservationService = reservationService ?? throw new ArgumentNullException(nameof(reservationService));
            _ratingService = ratingService ?? throw new ArgumentNullException(nameof(ratingService));
            _reschedulingService = reschedulingService ?? throw new ArgumentNullException(nameof(reschedulingService));

            _userReservations = _reservationService.GetReservationsByGuest(_currentUser);
            _userRequests = _reschedulingService.GetRequestsForGuest(_currentUser.Id).ToList();

            RefreshData();
        }

        private void LoadReservations()
        {
            var active = _userReservations
                .Where(IsActiveReservation)
                .ToList();

            var requestedInProgress = _userRequests
                .Where(IsPendingRequest)
                .ToList();

            var requestedProcessed = _userRequests
                .Where(IsProcessedRequest)
                .ToList();

            var past = _userReservations
                .Where(IsPastReservation)
                .ToList();

            ActiveReservationsList.ItemsSource = active;
            RequestedInProgressList.ItemsSource = requestedInProgress;
            RequestedProcessedList.ItemsSource = requestedProcessed;
            PastReservationsList.ItemsSource = past;
        }

        private bool IsActiveReservation(AccommodationReservation r)
            => r.Status == ReservationStatus.Active;

        private bool IsPastReservation(AccommodationReservation r)
            => r.Status == ReservationStatus.Past;

        private bool IsPendingRequest(DomainReschedulingRequest r)
            => r.Status == "Pending";

        private bool IsProcessedRequest(DomainReschedulingRequest r)
            => r.Status == "Approved" || r.Status == "Declined";


        private void RateButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var reservation = button?.DataContext as AccommodationReservation;

            if (reservation == null) return;

            if (reservation.EndDate.AddDays(5) < DateTime.Now)
            {
                MessageBox.Show("You can no longer rate this reservation (more than 5 days have passed)");
                return;
            }

            if (_ratingService.HasAlreadyRated(reservation))
            {
                MessageBox.Show("You have already rated this reservation!");
                return;
            }

            var rateWindow = new AccommodationRating(reservation, _ratingService);
            rateWindow.ShowDialog();
        }

        private void ChangeButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var reservation = button?.DataContext as AccommodationReservation;

            if (reservation == null) return;

            var rescheduleWindow = new BookingApp.View.Guest.ReservationReschedulingRequest(
                reservation,
                _reschedulingService,
                _reservationService);
            rescheduleWindow.ShowDialog();

            _userReservations.Clear();
            _userReservations.AddRange(_reservationService.GetReservationsByGuest(_currentUser));
            LoadReservations();
        }

        private void RefreshData()
        {
            _userReservations.Clear();
            _userReservations.AddRange(_reservationService.GetReservationsByGuest(_currentUser));

            _userRequests.Clear();
            _userRequests.AddRange(_reschedulingService.GetRequestsForGuest(_currentUser.Id));

            LoadReservations();
           
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            RefreshData();
        }
    }
}
