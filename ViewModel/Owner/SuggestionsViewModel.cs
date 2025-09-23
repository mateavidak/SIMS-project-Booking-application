using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.ViewModel.Guide;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModel.Owner
{
    public class SuggestionsViewModel : INotifyPropertyChanged
    {
        private readonly int _ownerId;
        private readonly SuggestionsService _suggestionsService;
        private readonly AccommodationService _accommodationService;
        private readonly Action<object> _navigate;

        public ObservableCollection<string> PopularLocations { get; } = new();
        public ObservableCollection<string> UnpopularLocations { get; } = new();
        public ObservableCollection<Accommodation> AccommodationsOnSelectedLocation { get; } = new();

        private string _selectedUnpopularLocation;
        public string SelectedUnpopularLocation
        {
            get => _selectedUnpopularLocation;
            set
            {
                _selectedUnpopularLocation = value;
                OnPropertyChanged();
                LoadAccommodationsForLocation();
            }
        }

        private Accommodation _selectedAccommodation;
        public Accommodation SelectedAccommodation
        {
            get => _selectedAccommodation;
            set { _selectedAccommodation = value; OnPropertyChanged(); }
        }

        public ICommand RegisterCommand { get; }
        public ICommand RemoveCommand { get; }

        public SuggestionsViewModel(
            int ownerId,
            SuggestionsService suggestionsService,
            AccommodationService accommodationService,
            Action<object> navigate)
        {
            _ownerId = ownerId;
            _suggestionsService = suggestionsService;
            _accommodationService = accommodationService;
            _navigate = navigate;

            RegisterCommand = new RelayCommand(_ => ExecuteRegister());
            RemoveCommand = new RelayCommand(_ => ExecuteRemove());

            LoadSuggestions();
        }

        private void LoadSuggestions()
        {
            PopularLocations.Clear();
            UnpopularLocations.Clear();
            AccommodationsOnSelectedLocation.Clear();
            var popular = _suggestionsService.GetPopularLocations(_ownerId);
            var unpopular = _suggestionsService.GetUnpopularLocations(_ownerId);

            foreach (var loc in popular)
                PopularLocations.Add(loc);

            foreach (var loc in unpopular)
                UnpopularLocations.Add(loc);
        }

        private void LoadAccommodationsForLocation()
        {
            AccommodationsOnSelectedLocation.Clear();
            SelectedAccommodation = null;

            if (string.IsNullOrWhiteSpace(SelectedUnpopularLocation)) return;

            var list = _suggestionsService.GetOwnerAccommodationsAtLocation(_ownerId, SelectedUnpopularLocation);
            foreach (var a in list) AccommodationsOnSelectedLocation.Add(a);
        }

        private void ExecuteRegister()
        {
            var regVm = new AccommodationRegistrationViewModel(
                _ownerId,
                _accommodationService,
                new LocationService(new BookingApp.Repositories.LocationRepository()),
                new ImageService(new BookingApp.Repositories.ImageRepository()),
                onSaved: () =>
                {
                    _navigate?.Invoke(new SuggestionsViewModel(
                        _ownerId,
                        _suggestionsService,
                        _accommodationService,
                        _navigate
                    ));
                }
            );

            _navigate?.Invoke(regVm);
        }

        private void ExecuteRemove()
        {
            if (SelectedAccommodation == null)
            {
                MessageBox.Show("Select an accommodation to remove.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            _accommodationService.DeleteById(SelectedAccommodation.Id);
            MessageBox.Show($"Accommodation '{SelectedAccommodation.Name}' has been removed.", "Removed", MessageBoxButton.OK, MessageBoxImage.Information);

            LoadAccommodationsForLocation();

            if (AccommodationsOnSelectedLocation.Count == 0)
            {
                LoadSuggestions();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}