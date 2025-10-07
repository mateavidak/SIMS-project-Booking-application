using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Guide;
using BookingApp.ViewModel.Tourist;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookingApp.View.Guest
{
    public class AccommodationBookingViewModel : BaseViewModel
    {
        private readonly Accommodation _accommodation;
        private readonly User _currentUser;
        private readonly AccommodationReservationService _reservationService;
        private readonly AccommodationService _accommodationService;   
        private readonly Page _page;

        public string Name => _accommodation.Name;
        public string Location => $"{_accommodation.Location.City}, {_accommodation.Location.Country}";
        public string Type => _accommodation.Type.ToString();
        public int MaxGuests => _accommodation.MaxGuests;
        public int MinDays => _accommodation.MinReservationDays;
        
        private int _currentImageIndex = 0;
        private string _currentImagePath;
        public string CurrentImagePath
        {
            get => _currentImagePath;
            set
            {
                if (_currentImagePath != value)
                {
                    _currentImagePath = value;
                    OnPropertyChanged();
                }
            }
        }


        private DateTime? _startDate;
        public DateTime? StartDate
        {
            get => _startDate;
            set
            {
                if (_startDate != value)
                {
                    _startDate = value;
                    OnPropertyChanged();

                    if (_startDate.HasValue && EndDate.HasValue && EndDate <= _startDate.Value)
                        EndDate = _startDate.Value.AddDays(1);

                    OnPropertyChanged(nameof(MinEndDate));
                }
            }
        }

        private DateTime? _endDate;
        public DateTime? EndDate
        {
            get => _endDate;
            set
            {
                if (_endDate != value)
                {
                    _endDate = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateTime MinEndDate => StartDate?.AddDays(1) ?? DateTime.Today;

        private int _days;
        public int Days
        {
            get => _days;
            set
            {
                if (_days != value)
                {
                    _days = value;
                    OnPropertyChanged();
                }
            }
        }

        private int _guestsNumber;
        public int GuestsNumber
        {
            get => _guestsNumber;
            set
            {
                if (_guestsNumber != value)
                {
                    _guestsNumber = value;
                    OnPropertyChanged();
                }
            }
        }

        public ObservableCollection<string> AvailableDates { get; set; } = new();
        public string SelectedDateRange { get; set; }

        public ICommand SearchAvailableDatesCommand { get; }
        public ICommand ConfirmReservationCommand { get; }
        public ICommand GoBackCommand { get; }

        public ICommand NextImageCommand { get; }
        public ICommand PreviousImageCommand { get; }
        public ICommand OpenDrawerCommand { get; }
        public event Action DrawerRequested;

        private bool _isFromFlexibleSearch;
        public bool IsFromFlexibleSearch
        {
            get => _isFromFlexibleSearch;
            set
            {
                _isFromFlexibleSearch = value;
                OnPropertyChanged();
            }
        }

        public AccommodationBookingViewModel(Accommodation accommodation, User user,
            AccommodationReservationService reservationService, AccommodationService accommodationService, Page page)
        {
            _accommodation = accommodation ?? throw new ArgumentNullException(nameof(accommodation));
            _currentUser = user ?? throw new ArgumentNullException(nameof(user));
            _reservationService = reservationService ?? throw new ArgumentNullException(nameof(reservationService));
            _accommodationService = accommodationService ?? throw new ArgumentNullException(nameof(accommodationService));
            _page = page ?? throw new ArgumentNullException(nameof(page));

            SearchAvailableDatesCommand = new RelayCommand<object?>(_ => SearchAvailableDates());
            ConfirmReservationCommand = new RelayCommand<object?>(_ => ConfirmReservation());
            GoBackCommand = new RelayCommand<object?>(_ => GoBack());
            NextImageCommand = new RelayCommand<object?>(_ => ShowNextImage());
            PreviousImageCommand = new RelayCommand<object?>(_ => ShowPreviousImage());

            OpenDrawerCommand = new RelayCommand<object?>(_ => DrawerRequested?.Invoke());
            Days = _accommodation.MinReservationDays;
            GuestsNumber = 1;
            if (_accommodation.Images != null && _accommodation.Images.Any())
                CurrentImagePath = "../../" + _accommodation.Images[0].Path;
            else
                CurrentImagePath = "../../placeholder.png";

        }

        public AccommodationBookingViewModel(
            Accommodation accommodation,
            User user,
            AccommodationReservationService reservationService,
            AccommodationService accommodationService,
            Page page,
            string selectedPeriod,
            int guestsNumber,
            int reservationDays)
            : this(accommodation, user, reservationService, accommodationService, page)
        {
            if (!string.IsNullOrEmpty(selectedPeriod))
            {
                var parts = selectedPeriod.Split('-');
                if (parts.Length == 2)
                {
                    StartDate = DateTime.ParseExact(parts[0].Trim(), "dd.MM.yyyy", null);
                    EndDate = DateTime.ParseExact(parts[1].Trim(), "dd.MM.yyyy", null);
                    Days = reservationDays;
                }
            }

            IsFromFlexibleSearch = true;
            GuestsNumber = guestsNumber;
            SelectedDateRange = selectedPeriod;
        }

        private void ShowNextImage()
        {
            if (_accommodation.Images == null || !_accommodation.Images.Any()) return;

            _currentImageIndex = (_currentImageIndex + 1) % _accommodation.Images.Count;
            CurrentImagePath = "../../" + _accommodation.Images[_currentImageIndex].Path;
        }

        private void ShowPreviousImage()
        {
            if (_accommodation.Images == null || !_accommodation.Images.Any()) return;

            _currentImageIndex = (_currentImageIndex - 1 + _accommodation.Images.Count) % _accommodation.Images.Count;
            CurrentImagePath = "../../" + _accommodation.Images[_currentImageIndex].Path;
        }


        private void GoBack()
        {
            if (_page.NavigationService != null && _page.NavigationService.CanGoBack)
                _page.NavigationService.GoBack();
        }

        private void SearchAvailableDates()
        {
            if (!ValidateInputs(out int requestedDays, out DateTime startDate, out DateTime endDate))
                return;

            List<DateTime> availableDates = _reservationService.GetAvailableStartDates(
                _accommodation, startDate, endDate, requestedDays);

            AvailableDates.Clear();

            if (availableDates.Any())
            {
                foreach (var d in availableDates)
                    AvailableDates.Add($"{d:MM/dd/yyyy} - {d.AddDays(requestedDays - 1):MM/dd/yyyy}");
            }
            else
            {
                SearchAndShowAlternativeDates(startDate, endDate, requestedDays);
            }
        }

        private bool ValidateInputs(out int requestedDays, out DateTime startDate, out DateTime endDate)
        {
            requestedDays = Days;
            startDate = DateTime.MinValue;
            endDate = DateTime.MinValue;

            if (StartDate == null || EndDate == null)
            {
                MessageBox.Show("Please select both start and end dates.");
                return false;
            }

            if (requestedDays <= 0)
            {
                MessageBox.Show("Please enter a valid number of reservation days.");
                return false;
            }

            startDate = StartDate.Value;
            endDate = EndDate.Value;

            if (startDate > endDate)
            {
                MessageBox.Show("Start date must be before end date.");
                return false;
            }

            if (requestedDays < _accommodation.MinReservationDays)
            {
                MessageBox.Show($"Minimum reservation days for this accommodation is {_accommodation.MinReservationDays}.");
                return false;
            }

            int totalRangeDays = (endDate - startDate).Days + 1;
            if (requestedDays > totalRangeDays)
            {
                MessageBox.Show("Requested days exceed the selected date range.");
                return false;
            }

            return true;
        }

        private void SearchAndShowAlternativeDates(DateTime startDate, DateTime endDate, int requestedDays)
        {
            MessageBox.Show("No available dates found in selected range. Searching alternatives...");

            DateTime minStart = startDate.AddDays(-30);
            if (minStart < DateTime.Today)
                minStart = DateTime.Today;

            List<DateTime> alternativeDates = _reservationService.GetAvailableStartDates(
                _accommodation, minStart, endDate.AddDays(30), requestedDays);

            AvailableDates.Clear();

            if (alternativeDates.Any())
            {
                foreach (var d in alternativeDates)
                    AvailableDates.Add($"{d:MM/dd/yyyy} - {d.AddDays(requestedDays - 1):MM/dd/yyyy}");
                MessageBox.Show("Alternative dates found. Please select one.");
            }
            else
            {
                MessageBox.Show("No dates available within the alternative search range.");
            }
        }

        private void ConfirmReservation()
        {
            if (string.IsNullOrEmpty(SelectedDateRange))
            {
                MessageBox.Show("Please select a date range from the list.");
                return;
            }

            int guestsNumber = GuestsNumber;
            if (guestsNumber <= 0)
            {
                MessageBox.Show("Please enter a valid number of guests.");
                return;
            }

            if (guestsNumber > _accommodation.MaxGuests)
            {
                MessageBox.Show($"Maximum number of guests for this accommodation is {_accommodation.MaxGuests}.");
                return;
            }

            string startDateString = SelectedDateRange.Split('-')[0].Trim();

            string[] formats = { "dd.MM.yyyy", "MM/dd/yyyy" };
            DateTime selectedStartDate;

            if (!DateTime.TryParseExact(startDateString, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out selectedStartDate))
            {
                MessageBox.Show("Invalid date format.");
                return;
            }

            int requestedDays = Days;

            var result = MessageBox.Show(
                "Are you sure you want to reserve this accommodation?",
                "Confirm reservation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            _reservationService.CreateReservation(_accommodation, _currentUser, selectedStartDate, requestedDays, guestsNumber);

            MessageBox.Show("Reservation confirmed.");

            var mainFrame = ((MobileAppWindow)Application.Current.MainWindow).MainFrame;
            mainFrame.Navigate(new AccommodationOverviewPage(_currentUser, _accommodationService));
        }

    }
}
