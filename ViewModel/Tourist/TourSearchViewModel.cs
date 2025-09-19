using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.View;
using BookingApp.View.Tourist;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModel.Tourist
{
    public class TourSearchViewModel : BaseViewModel
    {
        private readonly TourRepository _tourRepository;
        private readonly TourReservationViewService _reservationService;

        public ObservableCollection<TourDTO> Tours { get; } = new();

        private TourDTO _selectedTour;
        public TourDTO SelectedTour
        {
            get => _selectedTour;
            set { _selectedTour = value; OnPropertyChanged(); }
        }

        // Filter properties
        public string City { get; set; }
        public string Country { get; set; }
        public string Language { get; set; }
        public string DurationText { get; set; }
        public string PeopleText { get; set; }

        // Commands
        public ICommand SearchCommand { get; }
        public ICommand BookCommand { get; }
        public ICommand MyToursCommand { get; }
        public ICommand RequestCommand { get; }
        public ICommand CloseCommand { get; }
        public ICommand LogoutCommand { get; }

        // Action za zatvaranje prozora
        public Action CloseAction { get; set; }

        public TourSearchViewModel(User currentUser)
        {
            _tourRepository = new TourRepository();
            _reservationService = new TourReservationViewService(
                new TourReservationRepository(),
                new TourStartTimeRepository(),
                _tourRepository
            );

            LoadTours();

            SearchCommand = new RelayCommand(_ => Search());
            BookCommand = new RelayCommand(_ => Book(), _ => SelectedTour != null);
            MyToursCommand = new RelayCommand(_ => ShowMyTours());
            RequestCommand = new RelayCommand(_ => ShowRequests());
            CloseCommand = new RelayCommand(_ => CloseAction?.Invoke());
            LogoutCommand = new RelayCommand(_ => Logout());
        }

        private void LoadTours()
        {
            Tours.Clear();
            foreach (var t in _tourRepository.GetAll().Select(t => new TourDTO(t)))
                Tours.Add(t);
        }

        private void Search()
        {
            var allTours = _tourRepository.GetAll();

            double duration;
            int people;

            var filtered = allTours.Where(t =>
                (string.IsNullOrEmpty(City) || t.Location.City.ToLower().Contains(City.ToLower())) &&
                (string.IsNullOrEmpty(Country) || t.Location.Country.ToLower().Contains(Country.ToLower())) &&
                (string.IsNullOrEmpty(Language) || t.Language.ToLower().Contains(Language.ToLower())) &&
                (string.IsNullOrEmpty(DurationText) || (double.TryParse(DurationText, out duration) && t.DurationHours == duration)) &&
                (string.IsNullOrEmpty(PeopleText) || (int.TryParse(PeopleText, out people) && people <= t.MaxTourists))
            ).ToList();

            Tours.Clear();
            foreach (var t in filtered.Select(t => new TourDTO(t)))
                Tours.Add(t);
        }

        private void Book()
        {
            if (SelectedTour == null) return;

            var allTours = _tourRepository.GetAll();
            var selectedTour = allTours.FirstOrDefault(t => t.Id == SelectedTour.Id);

            if (selectedTour == null)
            {
                MessageBox.Show("Error: Tour not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var window = new TourReservations
            {
                DataContext = new TourReservationsViewModel(selectedTour, _reservationService)
            };
            window.ShowDialog();

            LoadTours();
        }

        private void ShowMyTours()
        {
            var myToursWindow = new MyTours
            {
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            myToursWindow.ShowDialog();
        }

        private void ShowRequests()
        {
            var requestsWindow = new TourRequestView
            {
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            requestsWindow.ShowDialog();
        }

        private void Logout()
        {
            var result = MessageBox.Show("Are you sure you want to log out?", "Confirm Logout", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                App.CurrentUser = null;
                var signIn = new SignInForm();
                signIn.Show();
                CloseAction?.Invoke();
            }
        }
    }
}
