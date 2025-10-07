using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services;
using BookingApp.Services.DTO;
using BookingApp.View.Guide;

namespace BookingApp.ViewModel.Guide
{
    public class TourRequestsViewModel : INotifyPropertyChanged
    {
        private readonly TourRequestService _service;
        private readonly User _guide;
        private TourRequestDTO _selected;
        public ObservableCollection<TourRequestDTO> TourRequests { get; } = new();
        public ObservableCollection<string> Languages { get; } = new();
        public ObservableCollection<LocationDTO> Locations { get; } = new();
        private int? _locationId;
        public int? LocationId
        {
            get => _locationId;
            set { _locationId = value; OnPropertyChanged(); }
        }
        private string _language;
        public string Language
        {
            get => _language;
            set { _language = value; OnPropertyChanged(); }
        }
        private int? _numberOfPeople;
        public int? NumberOfPeople
        {
            get => _numberOfPeople;
            set { _numberOfPeople = value; OnPropertyChanged(); }
        }
        private DateTime? _from;
        public DateTime? From
        {
            get => _from;
            set { _from = value; OnPropertyChanged(); }
        }
        private DateTime? _to;
        public DateTime? To
        {
            get => _to;
            set { _to = value; OnPropertyChanged(); }
        }
        public TourRequestDTO Selected
        {
            get => _selected;
            set { _selected = value; OnPropertyChanged(); }
        }
        public ICommand SearchCommand { get; }
        public ICommand ClearCommand { get; }
        public ICommand AcceptCommand { get; }
        public ICommand DeclineCommand { get; }
        public TourRequestsViewModel(User guide)
        {
            _guide = guide ?? throw new ArgumentNullException(nameof(guide));
            _service = new TourRequestService(new TourRequestRepository());

            SearchCommand = new RelayCommand(Search);
            ClearCommand = new RelayCommand(Clear);
            AcceptCommand = new RelayCommand<TourRequestDTO>(
                execute: Accept,
                canExecute: request => request != null && request.Status == TourRequestStatus.Pending
            );

            LoadSources();
            LoadAll();
        }
        public TourRequestsViewModel() : this(new User { Id = 0, Username = "(guide)" }) { }
        private void LoadSources()
        {
            Languages.Clear();
            var langPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Data", "languages.csv");
            if (File.Exists(langPath))
            {
                foreach (var l in File.ReadAllLines(langPath)
                                       .Select(s => (s ?? string.Empty).Trim())
                                       .Where(s => s.Length > 0)
                                       .Distinct(StringComparer.OrdinalIgnoreCase)
                                       .OrderBy(s => s))
                    Languages.Add(l);
            }

            Locations.Clear();
            var locationRepo = Injector.Injector.CreateInstance<ILocationRepository>();
            foreach (var loc in locationRepo.GetAll())
                Locations.Add(new LocationDTO { Id = loc.Id, City = loc.City, Country = loc.Country });
        }

        private void LoadAll()
        {
            TourRequests.Clear();
            foreach (var r in _service.GetAll())
                TourRequests.Add(r);
        }

        private void Search()
        {
            TourRequests.Clear();
            foreach (var r in _service.Filter(LocationId, Language, NumberOfPeople, From, To))
                TourRequests.Add(r);
        }

        private void Clear()
        {
            LocationId = null;
            Language = null;
            NumberOfPeople = null;
            From = null;
            To = null;
            LoadAll();
        }

        private void Accept(TourRequestDTO item)
        {
            if (item == null || item.Status != TourRequestStatus.Pending) return;

            var win = new AcceptRequest(item, chosenDateTime =>
            {
                var result = _service.Accept(item.Id, chosenDateTime, _guide?.Id ?? -1);
                if (!result.success)
                {
                    System.Windows.MessageBox.Show(result.message, "Accept failed", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                    return;
                }

                System.Windows.MessageBox.Show("Tour request accepted!", "Success", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                Search();
            });

            win.ShowDialog();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string n = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }
}
