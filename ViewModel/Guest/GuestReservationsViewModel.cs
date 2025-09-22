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

        // --- Properties za tabove ---
        private string _currentTab;
        public string CurrentTab
        {
            get => _currentTab;
            set
            {
                if (_currentTab != value)
                {
                    _currentTab = value;
                    OnPropertyChanged(nameof(CurrentTab));
                    UpdateTabContent();
                }
            }
        }

        private object _currentTabContent;
        public object CurrentTabContent
        {
            get => _currentTabContent;
            set
            {
                _currentTabContent = value;
                OnPropertyChanged(nameof(CurrentTabContent));
            }
        }

        // --- Data ---
        public ObservableCollection<ReservationCard> ActiveReservations { get; set; } = new();
        public ObservableCollection<ReservationCard> PastReservations { get; set; } = new();
        public ObservableCollection<DomainReschedulingRequest> RequestsInProgress { get; set; } = new();
        public ObservableCollection<DomainReschedulingRequest> RequestsProcessed { get; set; } = new();

        // --- Commands ---
        public ICommand RateReservationCommand { get; }
        public ICommand ChangeReservationCommand { get; }
        public ICommand ShowActiveCommand { get; }
        public ICommand ShowPastCommand { get; }
        public ICommand ShowRequestedCommand { get; }
        public ICommand OpenDrawerCommand { get; }
        public ICommand CancelReservationCommand { get; }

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

            RateReservationCommand = new RelayCommand<object?>(r => RateReservation((r as ReservationCard)?.Reservation));
            ChangeReservationCommand = new RelayCommand<object?>(r => ChangeReservation((r as ReservationCard)?.Reservation));
            CancelReservationCommand = new RelayCommand<object?>(r => CancelReservation((r as ReservationCard)?.Reservation));

            ShowActiveCommand = new BookingApp.ViewModel.Guide.RelayCommand(() => CurrentTab = "Active");
            ShowPastCommand = new BookingApp.ViewModel.Guide.RelayCommand(() => CurrentTab = "Past");
            ShowRequestedCommand = new BookingApp.ViewModel.Guide.RelayCommand(() => CurrentTab = "Requested");

            OpenDrawerCommand = new BookingApp.ViewModel.Guide.RelayCommand(OpenDrawer);

            RefreshData();

            // default tab
            CurrentTab = "Active";
        }

        private void RefreshData()
        {
            ActiveReservations.Clear();
            PastReservations.Clear();
            RequestsInProgress.Clear();
            RequestsProcessed.Clear();

            foreach (var r in _reservationService.GetReservationsByGuest(_currentUser).Where(r => r.Status == ReservationStatus.Active))
                ActiveReservations.Add(MapToCard(r));

            foreach (var r in _reservationService.GetReservationsByGuest(_currentUser).Where(r => r.Status == ReservationStatus.Past))
                PastReservations.Add(MapToCard(r));

            foreach (var req in _reschedulingService.GetRequestsForGuest(_currentUser.Id).Where(r => r.Status == "Pending"))
                RequestsInProgress.Add(req);

            foreach (var req in _reschedulingService.GetRequestsForGuest(_currentUser.Id).Where(r => r.Status == "Approved" || r.Status == "Declined"))
                RequestsProcessed.Add(req);
        }

        private ReservationCard MapToCard(AccommodationReservation r)
        {
            return new ReservationCard
            {
                Reservation = r,
                Name = r.Accommodation?.Name,
                StartDate = r.StartDate,
                EndDate = r.EndDate,
                ImagePath = r.Accommodation?.Images != null && r.Accommodation.Images.Any()
                    ? "../../" + r.Accommodation.Images.First().Path
                    : "../../placeholder.png"
            };
        }

        private void OpenDrawer()
        {
            var mainWindow = (MobileAppWindow)Application.Current.MainWindow;
            mainWindow.OpenDrawer();
        }

        private void UpdateTabContent()
        {
            switch (CurrentTab)
            {
                case "Active":
                    CurrentTabContent = ActiveReservations;
                    break;
                case "Past":
                    CurrentTabContent = PastReservations;
                    break;
                case "Requested":
                    CurrentTabContent = new { RequestsInProgress, RequestsProcessed };
                    break;
            }
        }

        private void CancelReservation(AccommodationReservation? reservation)
        {
            if (reservation == null) return;

            MessageBox.Show($"Cancel clicked for: {reservation.Accommodation?.Name}",
                "Cancel Reservation", MessageBoxButton.OK, MessageBoxImage.Information);

            // TODO: implementiraj pravu logiku kada budeš pravio otkazivanje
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

    public class ReservationCard
    {
        public AccommodationReservation Reservation { get; set; }
        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string ImagePath { get; set; }
    }
}
