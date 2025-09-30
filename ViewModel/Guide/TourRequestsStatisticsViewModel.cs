using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.Services.DTO;

namespace BookingApp.ViewModel.Guide
{
    public class TourRequestsStatisticsViewModel : INotifyPropertyChanged
    {
        private readonly TourRequestsStatisticsService _service;
        private readonly User _guide;

        public ObservableCollection<LocationDTO> Locations { get; } = new();
        public ObservableCollection<string> Languages { get; } = new();
        public ObservableCollection<YearOption> Years { get; } = new();
        public ObservableCollection<MonthCountDTO> MonthlyCounts { get; } = new();
        public ObservableCollection<YearCountDTO> YearlyCounts { get; } = new();

        private int? _selectedYear;
        public int? SelectedYear
        {
            get => _selectedYear;
            set { _selectedYear = value; OnPropertyChanged(); Recalculate(); }
        }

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

        private string _mostLocation;
        public string MostDemandedLocation
        {
            get => _mostLocation;
            set { _mostLocation = value; OnPropertyChanged(); }
        }

        private string _mostLanguage;
        public string MostDemandedLanguage
        {
            get => _mostLanguage;
            set { _mostLanguage = value; OnPropertyChanged(); }
        }

        private int _total;
        public int TotalRequests
        {
            get => _total;
            set { _total = value; OnPropertyChanged(); }
        }

        public ICommand SearchCommand { get; }
        public ICommand ClearFiltersCommand { get; }
        public ICommand CreateTourByLocationCommand { get; }
        public ICommand CreateTourByLanguageCommand { get; }

        public TourRequestsStatisticsViewModel(User guide)
        {
            _guide = guide;
            _service = new TourRequestsStatisticsService(
                Injector.Injector.CreateInstance<BookingApp.Domain.IRepositories.ITourRequestRepository>());

            foreach (var l in _service.GetAllLocations()) Locations.Add(l);
            foreach (var s in _service.GetAllLanguages()) Languages.Add(s);

            Years.Add(new YearOption(null, "All Time"));
            foreach (var y in _service.GetYears().OrderBy(y => y))
                Years.Add(new YearOption(y, y.ToString()));

            SelectedYear = null;

            RefreshTopPicks();
            Recalculate();

            SearchCommand = new RelayCommand<object>(_ => Recalculate());
            ClearFiltersCommand = new RelayCommand<object>(_ =>
            {
                LocationId = null;
                Language = null;
                SelectedYear = null;
                Recalculate();
            });
            CreateTourByLocationCommand = new RelayCommand<object>(_ => CreateTourByLocation());
            CreateTourByLanguageCommand = new RelayCommand<object>(_ => CreateTourByLanguage());
        }

        private void RefreshTopPicks()
        {
            var loc = _service.GetMostDemandedLocationLastYear();
            MostDemandedLocation = loc?.location is null ? "—" : $"{loc.Value.location.City}, {loc.Value.location.Country}";
            var lang = _service.GetMostDemandedLanguageLastYear();
            MostDemandedLanguage = lang?.language ?? "—";
        }

        private static readonly string[] MonthNames = { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };

        private void Recalculate()
        {
            MonthlyCounts.Clear();
            YearlyCounts.Clear();

            if (SelectedYear.HasValue)
            {
                var arr = _service.CountByMonths(SelectedYear.Value, LocationId, Language);
                TotalRequests = arr.Sum();
                for (int i = 0; i < 12; i++)
                    MonthlyCounts.Add(new MonthCountDTO(i + 1, MonthNames[i], arr[i]));
            }
            else
            {
                TotalRequests = _service.CountAll(LocationId, Language);
                foreach (var t in _service.CountByYears(LocationId, Language))
                    YearlyCounts.Add(new YearCountDTO(t.year, t.count));
            }
        }

        private void CreateTourByLocation()
        {
            var top = _service.GetMostDemandedLocationLastYear();
            if (top == null || top?.location == null) return;
            OpenCreateTourWithPreset(top.Value.location, null);
        }

        private void CreateTourByLanguage()
        {
            var top = _service.GetMostDemandedLanguageLastYear();
            if (string.IsNullOrWhiteSpace(top?.language)) return;
            OpenCreateTourWithPreset(null, top!.Value.language);
        }

        private void OpenCreateTourWithPreset(LocationDTO location, string language)
        {
            var win = new BookingApp.View.Guide.CreateTour(_guide);
            var dc = win.DataContext;
            var vmType = dc?.GetType();
            if (vmType == null) { win.ShowDialog(); return; }

            var tourProp = vmType.GetProperty("Tour") ?? vmType.GetProperty("Model");
            var tour = tourProp?.GetValue(dc);
            if (tour == null) { win.ShowDialog(); return; }

            var tType = tour.GetType();

            if (location != null)
            {
                var locIdPi = tType.GetProperty("LocationId");
                if (locIdPi?.CanWrite == true) locIdPi.SetValue(tour, location.Id);

            }

            if (!string.IsNullOrWhiteSpace(language))
            {
                var langPi = tType.GetProperty("Language");
                if (langPi?.CanWrite == true) langPi.SetValue(tour, language);
            }

            win.ShowDialog();
        }



        public void ApplyYearFilter(int? year)
        {
            SelectedYear = year;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string n = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }
}
