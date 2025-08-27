using System;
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


        private readonly TourService _tourService;
        private readonly TourReservationService _tourReservationService;

        public TourStatistics()
        {
            _tourService = new TourService(Injector.Injector.CreateInstance<ITourRepository>());
            _tourReservationService = new TourReservationService(Injector.Injector.CreateInstance<ITourReservationRepository>());

            InitializeComponent();
            DataContext = this;

            LoadFinishedTours();
            FindMostVisitedTour();

        }

        private void LoadFinishedTours(int? year = null)
        {
            FinishedTours.Clear();
            FinishedToursStartTimes.Clear();

            var (tours, startTimes) = _tourService.GetFinishedTours(year);

            foreach (var tour in tours)
            {
                FinishedTours.Add(tour);
            }

            foreach (var startTime in startTimes)
            {
                FinishedToursStartTimes.Add(startTime);
            }
        }

        private void YearFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is not ComboBox comboBox) return;
            if (comboBox.SelectedItem is not ComboBoxItem selectedItem) return;

            string selectedYear = selectedItem.Content.ToString();

            if (selectedYear == "All Time")
            {
                LoadFinishedTours(null);
            }
            else if (int.TryParse(selectedYear, out int year))
            {
                LoadFinishedTours(year);
            }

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
            if (sender is not Grid grid) return;
            if (grid.DataContext is not Tour tour) return;

            var startTime = tour.TourStartTimes?.FirstOrDefault(st => st.Finished);
            if (startTime == null) return;

            var stats = _tourService.GetTourStatistics(
                tour,
                startTime,
                Injector.Injector.CreateInstance<ITourReservationRepository>()
            );

            (DateTime date, int under18, int between18And50, int over50, int attendedCount) = stats;
            var under18TextBlock = grid.FindName("Under18TextBlock") as TextBlock;
            var between18And50TextBlock = grid.FindName("Between18And50TextBlock") as TextBlock;
            var over50TextBlock = grid.FindName("Over50TextBlock") as TextBlock;
            var attendedTextBlock = grid.FindName("AttendedTextBlock") as TextBlock;

            if (under18TextBlock != null) under18TextBlock.Text = $"Under 18: {under18}";
            if (between18And50TextBlock != null) between18And50TextBlock.Text = $"Between 18 and 50: {between18And50}";
            if (over50TextBlock != null) over50TextBlock.Text = $"Over 50: {over50}";
            if (attendedTextBlock != null) attendedTextBlock.Text = $"{attendedCount}";
        }

    }
}
