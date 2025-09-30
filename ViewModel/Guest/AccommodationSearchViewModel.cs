using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services;
using BookingApp.View.Guest;
using BookingApp.ViewModel.Guide;
using BookingApp.ViewModel.Tourist;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModel.Guest
{
    public class AccommodationSearchViewModel : BaseViewModel
    {
        private readonly User _currentUser;
        private readonly AccommodationService _accommodationService;

        public ObservableCollection<AccommodationCard> Accommodations { get; set; }

        public string Name { get; }
        public string City { get; }
        public string Country { get; }
        public string SelectedType { get; }
        public string GuestsNumber { get; }
        public string ReservationDays { get; }

        public ICommand GoBackCommand { get; }
        public ICommand AccommodationSelectedCommand { get; }
        public ICommand OpenDrawerCommand { get; }

        public event Action DrawerRequested;


        public AccommodationSearchViewModel(User user,
                                            AccommodationService accommodationService,
                                            string name,
                                            string city,
                                            string country,
                                            string type,
                                            int? guests,
                                            int? days)
        {
            _currentUser = user;
            _accommodationService = accommodationService;

            Name = name;
            City = city;
            Country = country;
            SelectedType = type ?? "Any";
            GuestsNumber = guests?.ToString();
            ReservationDays = days?.ToString();

            var filtered = _accommodationService.SearchAccommodations(name, city, country, type, guests, days);

            Accommodations = new ObservableCollection<AccommodationCard>(
                filtered.Select(MapToCard)
            );

            GoBackCommand = new RelayCommand<object>(_ => GoBack());
            AccommodationSelectedCommand = new RelayCommand<AccommodationCard>(OpenAccommodation);
            OpenDrawerCommand = new RelayCommand<object?>(_ => DrawerRequested?.Invoke());

        }

        private void GoBack()
        {
            var mainFrame = ((MobileAppWindow)Application.Current.MainWindow).MainFrame;
            mainFrame.Navigate(new AccommodationOverviewPage(_currentUser, _accommodationService));
        }

        private void OpenAccommodation(AccommodationCard card)
        {
            if (card == null) return;

            var accommodation = _accommodationService.GetAllAccommodations()
                .FirstOrDefault(a => a.Name == card.Name);

            if (accommodation == null) return;

            var repo = new AccommodationReservationRepository();
            var service = new AccommodationReservationService(repo);

            var bookingPage = new BookingApp.View.Guest.AccommodationBookingPage(accommodation, _currentUser, service, _accommodationService);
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
}
