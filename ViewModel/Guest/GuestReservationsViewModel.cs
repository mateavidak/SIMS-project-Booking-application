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
        private readonly NotificationService _notificationService;
        private readonly Page _page;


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
        public int CurrentUserId => _currentUser.Id;


        public ObservableCollection<ReservationCard> ActiveReservations { get; set; } = new();
        public ObservableCollection<ReservationCard> PastReservations { get; set; } = new();
        public ObservableCollection<DomainReschedulingRequest> RequestsInProgress { get; set; } = new();
        public ObservableCollection<DomainReschedulingRequest> RequestsProcessed { get; set; } = new();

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
            NotificationService notificationService,
            Page page)
        {
            _currentUser = user;
            _reservationService = reservationService;
            _ratingService = ratingService;
            _reschedulingService = reschedulingService;
            _notificationService = notificationService;
            _page = page;

            RateReservationCommand = new RelayCommand<object?>(r => RateReservation((r as ReservationCard)?.Reservation));
            ChangeReservationCommand = new RelayCommand<object?>(r => ChangeReservation((r as ReservationCard)?.Reservation));
            CancelReservationCommand = new RelayCommand<object?>(r => CancelReservation((r as ReservationCard)?.Reservation));

            ShowActiveCommand = new BookingApp.ViewModel.Guide.RelayCommand(() => CurrentTab = "Active");
            ShowPastCommand = new BookingApp.ViewModel.Guide.RelayCommand(() => CurrentTab = "Past");
            ShowRequestedCommand = new BookingApp.ViewModel.Guide.RelayCommand(() => CurrentTab = "Requested");

            OpenDrawerCommand = new BookingApp.ViewModel.Guide.RelayCommand(OpenDrawer);

            RefreshData();

            CurrentTab = "Active";
        }

        public void RefreshData()
        {
            ActiveReservations.Clear();
            PastReservations.Clear();
            RequestsInProgress.Clear();
            RequestsProcessed.Clear();

            foreach (var r in _reservationService.GetReservationsByGuest(_currentUser)
                                                 .Where(r => r.Status == ReservationStatus.Active))
                ActiveReservations.Add(MapToCard(r));

            foreach (var r in _reservationService.GetReservationsByGuest(_currentUser)
                                                 .Where(r => r.Status == ReservationStatus.Past))
                PastReservations.Add(MapToCard(r));

            foreach (var req in _reschedulingService.GetRequestsForGuest(_currentUser.Id)
                                                    .Where(r => r.Status == "Pending"))
                RequestsInProgress.Add(MapToRequest(req));

            foreach (var req in _reschedulingService.GetRequestsForGuest(_currentUser.Id)
                                                    .Where(r => r.Status == "Approved" || r.Status == "Declined"))
                RequestsProcessed.Add(MapToRequest(req));

            UpdateTabContent();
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

        public DomainReschedulingRequest MapToRequest(DomainReschedulingRequest req)
        {
            if (req.Reservation?.Accommodation?.Images == null || !req.Reservation.Accommodation.Images.Any())
            {
                req.Reservation.Accommodation.Images = new System.Collections.Generic.List<BookingApp.Domain.Models.Image>
        {
            new BookingApp.Domain.Models.Image { Path = "Resources/Images/placeholder.png" }
        };
            }
            else
            {
                req.Reservation.Accommodation.Images[0].Path =
                    "../../" + req.Reservation.Accommodation.Images[0].Path;
            }

            return req;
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

            var freshReservation = _reservationService.GetById(reservation.Id);
            if (freshReservation == null)
            {
                MessageBox.Show("Reservation not found in repository.");
                return;
            }

            var requiredDays = Math.Max(1, freshReservation.Accommodation.CancellationDeadlineDays);
            var latestCancelDate = freshReservation.StartDate.AddDays(-requiredDays);

            if (DateTime.Now > latestCancelDate)
            {
                MessageBox.Show(
                    $"You cannot cancel this reservation now because the deadline has passed. " +
                    $"The last date for cancellation was {latestCancelDate:dd.MM.yyyy}.",
                    "Cancel Not Allowed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            var cancelPage = new ReservationCancellationPage(
                freshReservation,
                _reservationService,
                _notificationService
            );

            var mainFrame = ((MobileAppWindow)Application.Current.MainWindow).MainFrame;
            mainFrame.Navigate(cancelPage);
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

            var freshReservation = _reservationService.GetById(reservation.Id);

            if (freshReservation == null)
            {
                MessageBox.Show("Reservation not found in repository.");
                return;
            }

            var reschedulePage = new ReservationReschedulingRequestPage(
                freshReservation,
                _reschedulingService,
                _reservationService
            );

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
