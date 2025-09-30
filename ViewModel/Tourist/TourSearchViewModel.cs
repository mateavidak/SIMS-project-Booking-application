using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.View;
using BookingApp.View.Tourist;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModel.Tourist
{
    public class TourSearchViewModel : INotifyPropertyChanged
    {
        private readonly TourRepository _tourRepository;
        private readonly TourReservationViewService _reservationService;
        private readonly User _currentUser;
        private readonly NavigationWindowTouristViewModel _navigationViewModel;

        public ObservableCollection<TourDTO> Tours { get; } = new();

        private TourDTO _selectedTour;
        public TourDTO SelectedTour
        {
            get => _selectedTour;
            set { _selectedTour = value; OnPropertyChanged(); }
        }

        // Filter properties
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

        private string _language;
        public string Language
        {
            get => _language;
            set { _language = value; OnPropertyChanged(); }
        }

        private string _durationText;
        public string DurationText
        {
            get => _durationText;
            set { _durationText = value; OnPropertyChanged(); }
        }

        private string _peopleText;
        public string PeopleText
        {
            get => _peopleText;
            set { _peopleText = value; OnPropertyChanged(); }
        }

        // Commands
        public ICommand SearchCommand { get; }
        public ICommand ClearCommand { get; }
        public ICommand BookCommand { get; }
        public ICommand SeeDetailsCommand { get; }
        public ICommand NextImageCommand { get; }
        public ICommand PreviousImageCommand { get; }

        // Konstruktor sa opcionalnim navigation parametrom
        public TourSearchViewModel(User currentUser, NavigationWindowTouristViewModel navigationViewModel = null)
        {
            _currentUser = currentUser;
            _navigationViewModel = navigationViewModel;
            _tourRepository = new TourRepository();
            _reservationService = new TourReservationViewService(
                new TourReservationRepository(),
                new TourStartTimeRepository(),
                _tourRepository
            );

            LoadTours();

            SearchCommand = new RelayCommand(_ => Search());
            ClearCommand = new RelayCommand(_ => Clear());
            BookCommand = new RelayCommand(param => Book(param as TourDTO), _ => true);
            SeeDetailsCommand = new RelayCommand(param => SeeDetails(param as TourDTO));
            NextImageCommand = new RelayCommand(param => NextImage(param as TourDTO));
            PreviousImageCommand = new RelayCommand(param => PreviousImage(param as TourDTO));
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

        private void Clear()
        {
            City = string.Empty;
            Country = string.Empty;
            Language = string.Empty;
            DurationText = string.Empty;
            PeopleText = string.Empty;

            LoadTours(); // Reload all tours
        }

        private void Book(TourDTO tourDto)
        {
            if (tourDto == null) return;

            var allTours = _tourRepository.GetAll();
            var selectedTour = allTours.FirstOrDefault(t => t.Id == tourDto.Id);

            if (selectedTour == null)
            {
                MessageBox.Show("Error: Tour not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Uvek koristi navigaciju - nema fallback-a
            if (_navigationViewModel != null)
            {
                _navigationViewModel.OpenTourReservations(selectedTour, _reservationService);
            }
            else
            {
                MessageBox.Show("Navigation not available.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            LoadTours();
        }
        private void SeeDetails(TourDTO tour)
        {
            if (tour == null) return;

            var allTours = _tourRepository.GetAll();
            var selectedTour = allTours.FirstOrDefault(t => t.Id == tour.Id);

            if (selectedTour == null)
            {
                MessageBox.Show("Error: Tour not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (_navigationViewModel != null)
            {
                _navigationViewModel.OpenTourDetails(selectedTour, _reservationService);
            }
            else
            {
                MessageBox.Show("Navigation not available.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void NextImage(TourDTO tour)
        {
            if (tour == null) return;
            tour.NextImage();
            OnPropertyChanged(nameof(Tours)); // Refresh binding
        }

        private void PreviousImage(TourDTO tour)
        {
            if (tour == null) return;
            tour.PreviousImage();
            OnPropertyChanged(nameof(Tours)); // Refresh binding
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}