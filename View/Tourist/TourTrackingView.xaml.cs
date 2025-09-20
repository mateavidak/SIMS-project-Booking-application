using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Threading;

namespace BookingApp.View.Tourist
{
    public partial class TourTrackingView : Window
    {
        public string TourName { get; set; }
        public string Location { get; set; }
        public string Duration { get; set; }
        public string MaxPeople { get; set; }
        public string Description { get; set; }

        public ObservableCollection<KeyPoint> KeyPoints { get; set; }
        public ObservableCollection<string> PresentTourists { get; set; }

        private readonly TourService _tourService;
        private readonly KeyPointService _keyPointService;
        private readonly TouristService _touristService;

        private readonly Tour _tour;
        private readonly TourStartTime _tourStartTime;
        private readonly DispatcherTimer _refreshTimer;

        public TourTrackingView(Tour tour)
        {
            InitializeComponent();

            _tourService = new TourService(Injector.Injector.CreateInstance<ITourRepository>());
            _keyPointService = new KeyPointService(Injector.Injector.CreateInstance<IKeyPointRepository>());
            _touristService = new TouristService(Injector.Injector.CreateInstance<ITouristRepository>());

            _tour = tour;

            // Inicijalizacija aktivnog TourStartTime
            _tourStartTime = _tour.TourStartTimes
                                  .FirstOrDefault(ts => !ts.Finished)
                              ?? _tour.TourStartTimes.LastOrDefault();

            if (_tourStartTime == null)
            {
                MessageBox.Show("There is no active time for tour beginning.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
                return;
            }

            // Postavljanje osnovnih podataka
            TourName = tour.Name;
            Location = tour.Location?.City ?? "Nepoznata lokacija";
            Duration = $"{tour.DurationHours}h";
            MaxPeople = tour.MaxTourists.ToString();
            Description = tour.Description;

            // Učitavanje ključnih tačaka i prisutnih turista
            KeyPoints = new ObservableCollection<KeyPoint>(_keyPointService.LoadKeypoints(tour));

            PresentTourists = new ObservableCollection<string>(
                _touristService.LoadTourists(tour, _tourStartTime)
                               .Where(t => t.HasArrived)
                               .Select(t => $"{t.FirstName} {t.LastName}")
            );

            DataContext = this;

            // Pokretanje tajmera za osvežavanje
            _refreshTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(5)
            };
            _refreshTimer.Tick += RefreshKeyPoints;
            _refreshTimer.Start();
        }

        private void RefreshKeyPoints(object? sender, EventArgs e)
        {
            var updatedPoints = _keyPointService.LoadKeypoints(_tour);

            foreach (var point in KeyPoints)
            {
                var match = updatedPoints.FirstOrDefault(p => p.Id == point.Id);
                if (match != null)
                {
                    point.IsVisited = match.IsVisited;
                }
            }

            PresentTourists.Clear();
            foreach (var tourist in _touristService.LoadTourists(_tour, _tourStartTime)
                                                   .Where(t => t.HasArrived)
                                                   .Select(t => $"{t.FirstName} {t.LastName}"))
            {
                PresentTourists.Add(tourist);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            _refreshTimer.Stop();
            this.Close();
        }
    }
}
