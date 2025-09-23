using BookingApp.Domain.Models;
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
    public class FlexibleResultsViewModel : BaseViewModel
    {
        private readonly User _currentUser;
        private readonly AccommodationService _accommodationService;
        private readonly AccommodationReservationService _reservationService;

        public ObservableCollection<AccommodationCard> Results { get; set; }

        public ICommand BookCommand { get; }
        public ICommand GoBackCommand { get; }
        public ICommand OpenDrawerCommand { get; }
        public ICommand SelectPeriodCommand { get; }

        public event Action DrawerRequested;

        public FlexibleResultsViewModel(User user,
                                        ObservableCollection<AccommodationCard> results,
                                        AccommodationService accommodationService,
                                        AccommodationReservationService reservationService)
        {
            _currentUser = user;
            _accommodationService = accommodationService;
            _reservationService = reservationService;
            Results = results;

            BookCommand = new RelayCommand<AccommodationCard>(Book, CanBook);
            GoBackCommand = new RelayCommand<object?>(_ => GoBack());
            OpenDrawerCommand = new RelayCommand<object?>(_ => DrawerRequested?.Invoke());
            SelectPeriodCommand = new RelayCommand<string>(SelectPeriod);

        }

        private void SelectPeriod(string period)
        {
            var card = Results.FirstOrDefault(c => c.AvailablePeriods.Contains(period));
            if (card != null)
            {
                card.SelectedPeriod = period;
                OnPropertyChanged(nameof(Results));
            }
        }


        private bool CanBook(AccommodationCard card)
        {
            return card != null && !string.IsNullOrEmpty(card.SelectedPeriod);
        }

        private void Book(AccommodationCard card)
        {
            if (card == null || string.IsNullOrEmpty(card.SelectedPeriod)) return;

            var accommodation = _accommodationService.GetAllAccommodations()
                .FirstOrDefault(a => a.Name == card.Name);

            if (accommodation == null) return;

            var bookingPage = new AccommodationBookingPage(
                accommodation,
                _currentUser,
                _reservationService,
                _accommodationService,
                card.SelectedPeriod,
                card.GuestsNumber,
                card.ReservationDays
            );

            var mainFrame = ((MobileAppWindow)Application.Current.MainWindow).MainFrame;
            mainFrame.Navigate(bookingPage);
        }


        private void GoBack()
        {
            var mainFrame = ((MobileAppWindow)Application.Current.MainWindow).MainFrame;
            if (mainFrame.CanGoBack) mainFrame.GoBack();
        }
    }
}
