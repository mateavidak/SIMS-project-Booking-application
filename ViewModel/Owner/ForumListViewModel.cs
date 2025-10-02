using BookingApp.Services;
using BookingApp.Services.DTO;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace BookingApp.ViewModel.Owner
{
    public class ForumListViewModel : INotifyPropertyChanged
    {
        private readonly ForumService _forumService;

        public ObservableCollection<ForumDTO> Forums { get; } = new();
        public ObservableCollection<string> AvailableCountries { get; } = new();
        public ObservableCollection<string> AvailableCities { get; } = new();

        private ForumDTO _selectedForum;
        public ForumDTO SelectedForum
        {
            get => _selectedForum;
            set { _selectedForum = value; OnPropertyChanged(); }
        }

        private string _country;
        public string Country
        {
            get => _country;
            set
            {
                if (_country == value) return;
                _country = value;
                OnPropertyChanged();
                LoadCities();
            }
        }

        private string _city;
        public string City
        {
            get => _city;
            set { _city = value; OnPropertyChanged(); }
        }

        public ICommand SearchCommand { get; }
        public ICommand OpenSelectedForumCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;
        public event Action<int> NavigateToForumRequested;

        public ForumListViewModel(ForumService forumService)
        {
            _forumService = forumService;

            SearchCommand = new RelayCommand(_ => LoadForums());
            OpenSelectedForumCommand = new RelayCommand(f =>
            {
                if (f is ForumDTO forum)
                    NavigateToForumRequested?.Invoke(forum.Id);
            });

            LoadCountries();
            LoadForums();
        }

        private void LoadCountries()
        {
            AvailableCountries.Clear();
            foreach (var c in _forumService.GetAllCountries())
                AvailableCountries.Add(c);

            AvailableCities.Clear();
            City = null;
        }

        private void LoadCities()
        {
            AvailableCities.Clear();
            City = null;
            if (string.IsNullOrWhiteSpace(Country)) return;

            foreach (var city in _forumService.GetCitiesByCountry(Country))
                AvailableCities.Add(city);
        }

        private void LoadForums()
        {
            Forums.Clear();
            foreach (var f in _forumService.SearchForums(Country, City))
                Forums.Add(f);
        }

        private void OnPropertyChanged([CallerMemberName] string p = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
    }
}