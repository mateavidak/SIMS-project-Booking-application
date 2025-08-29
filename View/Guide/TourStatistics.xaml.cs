using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services;

namespace BookingApp.View.Guide
{
    public partial class TourStatistics : UserControl, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        public ObservableCollection<Tour> FinishedTours { get; set; } = new();
        public ObservableCollection<TourStartTime> FinishedToursStartTimes { get; set; } = new();

        private Tour _mostVisitedTour;
        public Tour MostVisitedTour
        {
            get => _mostVisitedTour;
            set { _mostVisitedTour = value; OnPropertyChanged(nameof(MostVisitedTour)); }
        }
        private int? _mostVisitedTourAttendedCount;
        public int? MostVisitedTourAttendedCount
        {
            get => _mostVisitedTourAttendedCount;
            set { _mostVisitedTourAttendedCount = value; OnPropertyChanged(nameof(MostVisitedTourAttendedCount)); }
        }
        private TourStartTime _mostVisitedTourStartTime;
        public TourStartTime MostVisitedTourStartTime
        {
            get => _mostVisitedTourStartTime;
            set { _mostVisitedTourStartTime = value; OnPropertyChanged(nameof(MostVisitedTourStartTime)); }
        }
        private ObservableCollection<TourStartTime> _mostVisitedTourStartTimes = new();
        public ObservableCollection<TourStartTime> MostVisitedTourStartTimes
        {
            get => _mostVisitedTourStartTimes;
            set { _mostVisitedTourStartTimes = value; OnPropertyChanged(nameof(MostVisitedTourStartTimes)); }
        }


        private readonly TourStatisticsService _tourService;
        private readonly TourReservationService _tourReservationService;
        private readonly ITourReservationRepository _reservationRepo;

        public TourStatistics()
        {
            _tourService = new TourStatisticsService(Injector.Injector.CreateInstance<ITourRepository>());
            _tourReservationService = new TourReservationService(Injector.Injector.CreateInstance<ITourReservationRepository>());

            InitializeComponent();
            DataContext = this;
            _reservationRepo = Injector.Injector.CreateInstance<ITourReservationRepository>();

            LoadFinishedTours();
            FindMostVisitedTour();

        }

        private static void Reset<T>(ObservableCollection<T> target, IEnumerable<T> source)
        {
            target.Clear();
            foreach (var item in source) target.Add(item);
        }

        private void LoadFinishedTours(int? year = null)
        {
            var (tours, startTimes) = _tourService.GetFinishedTours(year);
            Reset(FinishedTours, tours);
            Reset(FinishedToursStartTimes, startTimes);
        }
        private void YearFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is not ComboBox { SelectedItem: ComboBoxItem item }) return;

            var text = item.Content?.ToString();
            int? year = text == "All Time" ? (int?)null
                      : int.TryParse(text, out var y) ? y
                      : null;

            LoadFinishedTours(year);
            FindMostVisitedTour();
        }
        private void FindMostVisitedTour()
        {
            var result = _tourService.GetMostVisitedTourWithStats(
                FinishedTours.ToList(),
                FinishedToursStartTimes.ToList(),
                Injector.Injector.CreateInstance<ITourReservationRepository>()
            );

            if (result != null)
            {
                MostVisitedTour = result.Value.tour;
                MostVisitedTourAttendedCount = result.Value.attendedCount;

                MostVisitedTourStartTimes.Clear();
                foreach (var st in result.Value.startTimes)
                    MostVisitedTourStartTimes.Add(st);
            }
            else
            {
                MostVisitedTour = null;
                MostVisitedTourAttendedCount = null;
                MostVisitedTourStartTimes.Clear();
            }
        }


        private void TourItem_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender is not Grid { DataContext: Tour tour } grid) return;

            var startTime = tour.TourStartTimes?.FirstOrDefault(st => st.Finished);
            if (startTime is null) return;

            var (date, under18, between18And50, over50, attendedCount) =
                _tourService.GetTourStatistics(tour, startTime, _reservationRepo);

            SetText(grid, "Under18TextBlock", $"Under 18: {under18}");
            SetText(grid, "Between18And50TextBlock", $"Between 18 and 50: {between18And50}");
            SetText(grid, "Over50TextBlock", $"Over 50: {over50}");
            SetText(grid, "AttendedTextBlock", $"{attendedCount}");
        }

        private static void SetText(Grid grid, string name, string text)
        {
            if (grid.FindName(name) is TextBlock tb)
                tb.Text = text;
        }

    }
}
