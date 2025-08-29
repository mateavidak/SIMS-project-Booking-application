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
using BookingApp.Services.DTO;

namespace BookingApp.View.Guide
{
    public partial class TourStatistics : UserControl, INotifyPropertyChanged
    {
        private readonly TourStatisticsService _tourService;
        private readonly TourReservationService _tourReservationService;
        private MostVisitedSummary _mostVisited;
        public MostVisitedSummary MostVisited
        {
            get => _mostVisited;
            set { _mostVisited = value; OnPropertyChanged(nameof(MostVisited)); }
        }
        public ObservableCollection<Tour> FinishedTours { get; set; } = new();
        public ObservableCollection<TourStartTime> FinishedToursStartTimes { get; set; } = new();

        public TourStatistics()
        {
            _tourService = new TourStatisticsService(Injector.Injector.CreateInstance<ITourRepository>());
            _tourReservationService = new TourReservationService(Injector.Injector.CreateInstance<ITourReservationRepository>());

            InitializeComponent();
            DataContext = this;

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
                FinishedToursStartTimes.ToList());

            if (result is null)
            {
                MostVisited = null;
                return;
            }

            var (tour, startTimes, attendedCount) = result.Value;

            MostVisited = new MostVisitedSummary(
                Tour: tour,
                AttendedCount: attendedCount,
                StartTimes: new ObservableCollection<TourStartTime>(startTimes)
            );
        }



        private void TourItem_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender is not Grid { DataContext: Tour tour } grid) return;

            var startTime = tour.TourStartTimes?.FirstOrDefault(st => st.Finished);
            if (startTime is null) return;

            var (date, under18, between18And50, over50, attendedCount) =
                _tourService.GetTourStatistics(tour, startTime);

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
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));



    }
}
