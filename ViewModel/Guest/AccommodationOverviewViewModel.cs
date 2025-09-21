using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services;
using BookingApp.ViewModel.Tourist;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModel.Guest
{
    public class AccommodationOverviewViewModel : BaseViewModel
    {
        private readonly User _currentUser;
        private readonly AccommodationService _accommodationService;
        private readonly ReservationReschedulingRequestService _reschedulingService;

        public ObservableCollection<AccommodationCard> Accommodations { get; set; }

        private string _name;
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        private string _city;
        public string City
        {
            get => _city;
            set { _city = value; OnPropertyChanged(); }
        }

        private string _country;
        public string Country
        {
            get => _country;
            set { _country = value; OnPropertyChanged(); }
        }

        private string _selectedType = "Any";
        public string SelectedType
        {
            get => _selectedType;
            set { _selectedType = value; OnPropertyChanged(); }
        }

        private string _guestsNumber;
        public string GuestsNumber
        {
            get => _guestsNumber;
            set { _guestsNumber = value; OnPropertyChanged(); }
        }

        private string _reservationDays;
        public string ReservationDays
        {
            get => _reservationDays;
            set { _reservationDays = value; OnPropertyChanged(); }
        }

        public ICommand SearchCommand { get; }
        public ICommand ReservationsCommand { get; }
        public ICommand ReviewsCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand AccommodationSelectedCommand { get; }

        public AccommodationOverviewViewModel(User user, AccommodationService accommodationService,
            ReservationReschedulingRequestService reschedulingService)
        {
            _currentUser = user;
            _accommodationService = accommodationService;
            _reschedulingService = reschedulingService;

            Accommodations = new ObservableCollection<AccommodationCard>(
                _accommodationService.GetAllAccommodations().Select(MapToCard)
            );

            SearchCommand = new Guide.RelayCommand(Search);
            ReservationsCommand = new Guide.RelayCommand(OpenReservations);
            ReviewsCommand = new Guide.RelayCommand(OpenReviews);
            LogoutCommand = new Guide.RelayCommand<object>(Logout);
            AccommodationSelectedCommand = new Guide.RelayCommand<AccommodationCard>(OpenAccommodation);

            CheckNotifications();
        }

        private void CheckNotifications()
        {
            var requests = _reschedulingService.GetRequestsForGuest(_currentUser.Id);

            bool hasNewResponse = requests.Any(r =>
                (r.Status == "Approved" || r.Status == "Declined") && !r.GuestNotified);

            if (hasNewResponse)
            {
                MessageBox.Show("The owner has responded to your rescheduling request.\nYou can view details in the Reservations section.",
                    "Notification", MessageBoxButton.OK, MessageBoxImage.Information);

                foreach (var req in requests.Where(r => (r.Status == "Approved" || r.Status == "Declined") && !r.GuestNotified))
                {
                    req.GuestNotified = true;
                    _reschedulingService.UpdateRequest(req);
                }
            }
        }

        private void Search()
        {
            int? guests = int.TryParse(GuestsNumber, out var g) ? g : null;
            int? days = int.TryParse(ReservationDays, out var d) ? d : null;
            string type = SelectedType == "Any" ? null : SelectedType;

            var searchPage = new BookingApp.View.Guest.AccommodationSearchPage(
                _currentUser, _accommodationService, Name, City, Country, type, guests, days);

            var mainFrame = ((BookingApp.View.Guest.MobileAppWindow)Application.Current.MainWindow).MainFrame;
            mainFrame.Navigate(searchPage);
        }


        private void OpenReservations()
        {
            IAccommodationReservationRepository repo = new AccommodationReservationRepository();
            var service = new AccommodationReservationService(repo);
            IAccommodationRatingRepository rateRepo = new AccommodationRatingRepository();
            var rateService = new AccommodationRatingService(rateRepo);
            IReservationReschedulingRequestRepository resRepo = new ReservationReschedulingRequestRepository();
            var resService = new ReservationReschedulingRequestService(resRepo, repo);

            var reservationsPage = new BookingApp.View.Guest.GuestReservationsPage(_currentUser, service, rateService, resService);
            var mainFrame = ((BookingApp.View.Guest.MobileAppWindow)Application.Current.MainWindow).MainFrame;
            mainFrame.Navigate(reservationsPage);
        }

        private void OpenReviews()
        {
            IAccommodationRatingRepository accommodationRatingRepository = new AccommodationRatingRepository();
            IGuestRatingRepository guestRatingRepository = new GuestRatingRepository();
            IUserRepository userRepository = new UserRepository();
            IAccommodationRepository accommodationRepository = new AccommodationRepository();

            var service = new GuestReviewsService(accommodationRatingRepository, guestRatingRepository, userRepository, accommodationRepository);
            var reviewsPage = new BookingApp.View.Guest.GuestReviewsPage(_currentUser, service);
            var mainFrame = ((BookingApp.View.Guest.MobileAppWindow)Application.Current.MainWindow).MainFrame;
            mainFrame.Navigate(reviewsPage);
        }

        private void Logout(object _)
        {
            App.CurrentUser = null;
            var signIn = new BookingApp.View.SignInForm();
            signIn.Show();
            Application.Current.MainWindow.Close();
        }

        private void OpenAccommodation(AccommodationCard card)
        {
            if (card == null) return;

            var accommodation = _accommodationService.GetAllAccommodations()
                .FirstOrDefault(a => a.Name == card.Name);

            if (accommodation == null) return;

            IAccommodationReservationRepository repo = new AccommodationReservationRepository();
            var service = new AccommodationReservationService(repo);

            var bookingPage = new BookingApp.View.Guest.AccommodationBookingPage(accommodation, _currentUser, service);
            var mainFrame = ((BookingApp.View.Guest.MobileAppWindow)Application.Current.MainWindow).MainFrame;
            mainFrame.Navigate(bookingPage);
        }

        private AccommodationCard MapToCard(Accommodation a)
        {
            return new AccommodationCard
            {
                Name = a.Name,
                Location = a.Location.City + ", " + a.Location.Country,
                Type = a.Type.ToString(),
                MaxGuests = a.MaxGuests,
                MinDays = a.MinReservationDays,
                ImagePath = a.Images != null && a.Images.Any()
                    ? "../../" + a.Images.First().Path
                    : "../../placeholder.png"
            };
        }
    }

    public class AccommodationCard
    {
        public string Name { get; set; }
        public string Location { get; set; }
        public string Type { get; set; }
        public int MaxGuests { get; set; }
        public int MinDays { get; set; }
        public string ImagePath { get; set; }
    }
}
