using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.ViewModel.Guide;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModel.Owner
{
    public class MyAccommodationsViewModel : INotifyPropertyChanged
    {
        private readonly int _ownerId;
        private readonly OwnerMainService _mainService;
        private readonly Action<object> _navigate;

        private List<AccommodationDTO> _allAccommodations;

        public ObservableCollection<AccommodationDTO> FilteredAccommodations { get; }

        public List<string> Countries { get; }
        public List<string> Cities { get; }

        private string _selectedCountry;
        public string SelectedCountry
        {
            get => _selectedCountry;
            set { _selectedCountry = value; OnPropertyChanged(); }
        }

        private string _selectedCity;
        public string SelectedCity
        {
            get => _selectedCity;
            set { _selectedCity = value; OnPropertyChanged(); }
        }

        private string _searchName;
        public string SearchName
        {
            get => _searchName;
            set { _searchName = value; OnPropertyChanged(); }
        }

        public ICommand SearchCommand { get; }
        public ICommand AccommodationRegistrationCommand { get; }

        public MyAccommodationsViewModel(int ownerId, OwnerMainService mainService, Action<object> navigate)
        {
            _ownerId = ownerId;
            _mainService = mainService;
            _navigate = navigate;

            _allAccommodations = _mainService.GetAccommodationsForOwner(_ownerId).ToList();

            FilteredAccommodations = new ObservableCollection<AccommodationDTO>(_allAccommodations);

            Countries = _allAccommodations.Select(a => a.Location.Country).Distinct().ToList();
            Cities = _allAccommodations.Select(a => a.Location.City).Distinct().ToList();

            SearchCommand = new RelayCommand(_ => ApplyFilter());

            AccommodationRegistrationCommand = new RelayCommand(_ =>
            _navigate(new AccommodationRegistrationViewModel(
                _ownerId,
                _mainService.GetAccommodationService(),
                _mainService.GetLocationService(),
                _mainService.GetImageService()
            )));
        }

        private void ApplyFilter()
        {
            var filtered = _allAccommodations.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SelectedCountry))
                filtered = filtered.Where(a => a.Location.Country == SelectedCountry);

            if (!string.IsNullOrWhiteSpace(SelectedCity))
                filtered = filtered.Where(a => a.Location.City == SelectedCity);

            if (!string.IsNullOrWhiteSpace(SearchName))
                filtered = filtered.Where(a => a.Name.ToLower().Contains(SearchName.ToLower()));

            FilteredAccommodations.Clear();
            foreach (var acc in filtered)
                FilteredAccommodations.Add(acc);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}