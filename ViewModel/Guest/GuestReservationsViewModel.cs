using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Guide;
using BookingApp.ViewModel.Tourist;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

using DomainReschedulingRequest = BookingApp.Domain.Models.ReservationReschedulingRequest;

namespace BookingApp.View.Guest
{
    public class GuestReservationsViewModel : BaseViewModel
    {
        private readonly User _currentUser;
        private readonly AccommodationReservationService _reservationService;
        private readonly AccommodationRatingService _ratingService;
        private readonly ReservationReschedulingRequestService _reschedulingService;
        private readonly Page _page;

        public ObservableCollection<AccommodationReservation> ActiveReservations { get; set; } = new();
        public ObservableCollection<AccommodationReservation> PastReservations { get; set; } = new();
        public ObservableCollection<DomainReschedulingRequest> RequestsInProgress { get; set; } = new();
        public ObservableCollection<DomainReschedulingRequest> RequestsProcessed { get; set; } = new();

        public ICommand RateReservationCommand { get; }
        public ICommand ChangeReservationCommand { get; }

        public GuestReservationsViewModel(
            User user,
            AccommodationReservationService reservationService,
            AccommodationRatingService ratingService,
            ReservationReschedulingRequestService reschedulingService,
            Page page)
        {
            _currentUser = user;
            _reservationService = reservationService;
            _ratingService = ratingService;
            _reschedulingService = reschedulingService;
            _page = page;

            RateReservationCommand = new RelayCommand<object?>(r => RateReservation(r as AccommodationReservation));
            ChangeReservationCommand = new RelayCommand<object?>(r => ChangeReservation(r as AccommodationReservation));

            RefreshData();
        }

        private void RefreshData()
        {
            ActiveReservations.Clear();
            PastReservations.Clear();
            RequestsInProgress.Clear();
            RequestsProcessed.Clear();

            foreach (var r in _reservationService.GetReservationsByGuest(_currentUser).Where(r => r.Status == ReservationStatus.Active))
                ActiveReservations.Add(r);

            foreach (var r in _reservationService.GetReservationsByGuest(_currentUser).Where(r => r.Status == ReservationStatus.Past))
                PastReservations.Add(r);

            foreach (var req in _reschedulingService.GetRequestsForGuest(_currentUser.Id).Where(r => r.Status == "Pending"))
                RequestsInProgress.Add(req);

            foreach (var req in _reschedulingService.GetRequestsForGuest(_currentUser.Id).Where(r => r.Status == "Approved" || r.Status == "Declined"))
                RequestsProcessed.Add(req);
        }

        private void RateReservation(AccommodationReservation? reservation)
        {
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

            var ratePage = new AccommodationRatingPage(reservation, _ratingService);
            var mainFrame = ((MobileAppWindow)Application.Current.MainWindow).MainFrame;
            mainFrame.Navigate(ratePage);

            RefreshData();
        }

        private void ChangeReservation(AccommodationReservation? reservation)
        {
            if (reservation == null) return;

            var reschedulePage = new ReservationReschedulingRequestPage(reservation, _reschedulingService, _reservationService);
            var mainFrame = ((MobileAppWindow)Application.Current.MainWindow).MainFrame;
            mainFrame.Navigate(reschedulePage);

            RefreshData();
        }
    }
}
