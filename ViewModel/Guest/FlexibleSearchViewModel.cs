using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.View.Guest;
using BookingApp.ViewModel.Guide;
using BookingApp.ViewModel.Tourist;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModel.Guest
{
    public class FlexibleSearchViewModel : BaseViewModel
    {
        private readonly User _currentUser;
        private readonly AccommodationService _accommodationService;
        private readonly AccommodationReservationService _reservationService;

        public ObservableCollection<AccommodationCard> Results { get; set; }

        public bool CanSearch => GuestsNumber.HasValue && GuestsNumber > 0
                         && ReservationDays.HasValue && ReservationDays > 0;
        public DateTime MinStartDate => DateTime.Today;
        public DateTime MinEndDate => StartDate?.AddDays(1) ?? DateTime.Today.AddDays(1);

        private int? _guestsNumber;
        public int? GuestsNumber
        {
            get => _guestsNumber;
            set { _guestsNumber = value; OnPropertyChanged(nameof(CanSearch)); }
        }

        private int? _reservationDays;
        public int? ReservationDays
        {
            get => _reservationDays;
            set { _reservationDays = value; OnPropertyChanged(nameof(CanSearch)); }
        }

        private DateTime? _startDate;
        public DateTime? StartDate
        {
            get => _startDate;
            set { _startDate = value; OnPropertyChanged(); OnPropertyChanged(nameof(MinEndDate)); }
        }

        private DateTime? _endDate;
        public DateTime? EndDate
        {
            get => _endDate;
            set { _endDate = value; OnPropertyChanged(); }
        }

        public ICommand SearchCommand { get; }
        public ICommand BookCommand { get; }
        public ICommand GoBackCommand { get; }
        public ICommand OpenDrawerCommand { get; }
        public ICommand OpenTutorialCommand { get; }

        public event Action DrawerRequested;

        public FlexibleSearchViewModel(User user, AccommodationService accommodationService, AccommodationReservationService reservationService)
        {
            _currentUser = user;
            _accommodationService = accommodationService;
            _reservationService = reservationService;

            Results = new ObservableCollection<AccommodationCard>();

            SearchCommand = new RelayCommand<object?>(_ => Search());
            BookCommand = new RelayCommand<AccommodationCard>(Book);
            GoBackCommand = new RelayCommand<object?>(_ => GoBack());
            OpenDrawerCommand = new RelayCommand<object?>(_ => DrawerRequested?.Invoke());
            OpenTutorialCommand = new RelayCommand<object?>(_ => OpenTutorial());

        }

        private void OpenTutorial()
        {
            var tutorialPage = new BookingApp.View.Guest.TutorialPage("../../../Resources/Videos/SecondTutorial1.mp4");
            var mainFrame = ((MobileAppWindow)Application.Current.MainWindow).MainFrame;
            mainFrame.Navigate(tutorialPage);
        }

        private void Search()
        {
            var accommodations = _accommodationService.GetAllAccommodations()
                .Where(a => a.MaxGuests >= GuestsNumber.Value
                         && ReservationDays.Value >= a.MinReservationDays)
                .ToList();

            var results = new ObservableCollection<AccommodationCard>();

            foreach (var acc in accommodations)
            {
                var card = new AccommodationCard
                {
                    Name = acc.Name,
                    Location = $"{acc.Location.City}, {acc.Location.Country}",
                    Type = acc.Type.ToString(),
                    ImagePath = acc.Images.Any()
                        ? "../../" + acc.Images.First().Path
                        : "../../placeholder.png",
                    SearchDateRange = (StartDate.HasValue && EndDate.HasValue)
                        ? $"{StartDate:dd.MM.yyyy} - {EndDate:dd.MM.yyyy}"
                        : "Anytime",
                    GuestsNumber = GuestsNumber ?? 1,                  
                    ReservationDays = ReservationDays ?? acc.MinReservationDays 
                };

                if (StartDate.HasValue && EndDate.HasValue)
                {
                    var dates = _reservationService.GetAvailableStartDates(
                        acc, StartDate.Value, EndDate.Value, ReservationDays.Value);

                    foreach (var d in dates)
                    {
                        card.AvailablePeriods.Add(
                            $"{d:dd.MM.yyyy} - {d.AddDays(ReservationDays.Value - 1):dd.MM.yyyy}");
                    }
                }
                else
                {
                    var today = DateTime.Now.Date;
                    var nextMonth = today.AddMonths(1);

                    var dates = _reservationService.GetAvailableStartDates(
                        acc, today, nextMonth, ReservationDays.Value);

                    foreach (var d in dates)
                    {
                        card.AvailablePeriods.Add(
                            $"{d:dd.MM.yyyy} - {d.AddDays(ReservationDays.Value - 1):dd.MM.yyyy}");
                    }
                }

                if (card.AvailablePeriods.Any())
                    results.Add(card);
            }

            if (!results.Any())
            {
                MessageBox.Show("No available accommodations found.", "Flexible Search", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var resultsPage = new BookingApp.View.Guest.FlexibleResultsPage(
                _currentUser, results, _accommodationService, _reservationService);

            var mainFrame = ((MobileAppWindow)Application.Current.MainWindow).MainFrame;
            mainFrame.Navigate(resultsPage);
        }



        private void Book(AccommodationCard card)
        {
            if (card == null) return;

            var accommodation = _accommodationService.GetAllAccommodations()
                .FirstOrDefault(a => a.Name == card.Name);

            if (accommodation == null) return;

            var bookingPage = new BookingApp.View.Guest.AccommodationBookingPage(
                accommodation, _currentUser, _reservationService, _accommodationService);

            var mainFrame = ((MobileAppWindow)Application.Current.MainWindow).MainFrame;
            mainFrame.Navigate(bookingPage);
        }

        private void GoBack()
        {
            var mainFrame = ((MobileAppWindow)Application.Current.MainWindow).MainFrame;
            mainFrame.Navigate(new AccommodationOverviewPage(_currentUser, _accommodationService));
        }

        private AccommodationCard MapToCard(Accommodation a, DateTime? startDate, int days)
        {
            return new AccommodationCard
            {
                Name = a.Name,
                Location = $"{a.Location.City}, {a.Location.Country}",
                Type = a.Type.ToString(),
                MaxGuests = a.MaxGuests,
                MinDays = a.MinReservationDays,
                ImagePath = a.Images.Any() ? "../../" + a.Images.First().Path : "../../placeholder.png"
               
            };
        }


    }
}
