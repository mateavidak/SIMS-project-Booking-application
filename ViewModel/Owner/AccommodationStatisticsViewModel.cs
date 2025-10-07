using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.Services.DTO;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BookingApp.ViewModel.Guide;

namespace BookingApp.ViewModel.Owner
{
    public class AccommodationStatisticsViewModel : INotifyPropertyChanged
    {
        private readonly StatisticsService _statisticsService;
        private readonly int _ownerId;
        private readonly Action<object> _navigate;

        public ObservableCollection<Accommodation> Accommodations { get; set; }
        private Accommodation _selectedAccommodation;
        public Accommodation SelectedAccommodation
        {
            get => _selectedAccommodation;
            set
            {
                if (_selectedAccommodation != value)
                {
                    _selectedAccommodation = value;
                    OnPropertyChanged();
                    LoadYearlyStatistics();
                }
            }
        }

        public ObservableCollection<YearlyStatisticsDTO> YearlyStatistics { get; set; }
        public ObservableCollection<MonthlyStatisticsDTO> MonthlyStatistics { get; set; }

        private string _mostOccupiedYear;
        public string MostOccupiedYear
        {
            get => _mostOccupiedYear;
            set { _mostOccupiedYear = value; OnPropertyChanged(); }
        }

        private ObservableCollection<string> _mostOccupiedMonths = new();
        public ObservableCollection<string> MostOccupiedMonths
        {
            get => _mostOccupiedMonths;
            set { _mostOccupiedMonths = value; OnPropertyChanged(); }
        }

        public ICommand ShowMonthlyStatisticsCommand { get; }
        public ICommand ShowSuggestionsCommand { get; }
        public ICommand ShowChartsCommand { get; }
        public AccommodationStatisticsViewModel(int ownerId, StatisticsService statisticsService,
            Action<object> navigate = null)
        {
            _ownerId = ownerId;
            _statisticsService = statisticsService;
            _navigate = navigate;

            Accommodations = new ObservableCollection<Accommodation>(
                _statisticsService.GetAccommodationsByOwner(ownerId));

            YearlyStatistics = new ObservableCollection<YearlyStatisticsDTO>();
            MonthlyStatistics = new ObservableCollection<MonthlyStatisticsDTO>();

            ShowMonthlyStatisticsCommand = new RelayCommand(_ => ShowMonthlyStatistics());
            ShowSuggestionsCommand = new RelayCommand(_ => ExecuteShowSuggestions());
            ShowChartsCommand = new RelayCommand(_ => _navigate?.Invoke(
                                new AccommodationStatisticsChartsViewModel(_ownerId, _statisticsService,
                                    () => _navigate?.Invoke(this))
                            ));
        }

        private void LoadYearlyStatistics()
        {
            YearlyStatistics.Clear();
            MonthlyStatistics.Clear();
            MostOccupiedMonths.Clear();

            if (SelectedAccommodation == null) return;

            var stats = _statisticsService.GetYearlyStatistics(SelectedAccommodation.Id, _ownerId);
            foreach (var s in stats) YearlyStatistics.Add(s);

            MostOccupiedYear = _statisticsService.GetMostOccupiedYear(SelectedAccommodation.Id);
        }

        private void ShowMonthlyStatistics()
        {
            MonthlyStatistics.Clear();
            MostOccupiedMonths.Clear();

            if (SelectedAccommodation == null)
            {
                MostOccupiedMonths.Add("-");
                return;
            }

            var year = YearlyStatistics.LastOrDefault()?.Year;
            if (year == null)
            {
                MostOccupiedMonths.Add("-");
                return;
            }

            var stats = _statisticsService.GetMonthlyStatistics(SelectedAccommodation.Id, year.Value, _ownerId);
            foreach (var s in stats)
                MonthlyStatistics.Add(s);

            var months = _statisticsService.GetMostOccupiedMonths(SelectedAccommodation.Id, year.Value);

            if (months == null || !months.Any())
            {
                MostOccupiedMonths.Add("-");
            }
            else
            {
                foreach (var m in months)
                    MostOccupiedMonths.Add(m);
            }
        }

        private void ExecuteShowSuggestions()
        {
            _navigate?.Invoke(new SuggestionsViewModel(
                _ownerId,
                new SuggestionsService(
                    _statisticsService.ReservationService,
                    _statisticsService.AccommodationService
                ),
                _statisticsService.AccommodationService,
                vm => _navigate?.Invoke(vm)
            ));
        }


        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}