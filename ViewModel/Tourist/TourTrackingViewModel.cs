using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.Windows.Threading;

namespace BookingApp.ViewModel.Tourist
{
    public class TourTrackingViewModel : BaseViewModel
    {
        private readonly Tour _tour;
        private readonly TourStartTime _tourStartTime;
        private readonly TourService _tourService;
        private readonly TouristService _touristService;
        private readonly KeyPointService _keyPointService;
        private readonly DispatcherTimer _refreshTimer;

        public string TourName => _tour.Name;
        public string Location => _tour.Location?.City ?? "Unknown";
        public string Duration => $"{_tour.DurationHours}h";
        public string MaxPeople => _tour.MaxTourists.ToString();
        public string Description => _tour.Description;

        public ObservableCollection<KeyPoint> KeyPoints { get; } = new();
        public ObservableCollection<string> PresentTourists { get; } = new();

        public ICommand CloseCommand { get; }

        public Action CloseAction { get; set; }

        public TourTrackingViewModel(Tour tour)
        {
            _tour = tour ?? throw new ArgumentNullException(nameof(tour));
            _tourService = new TourService(Injector.Injector.CreateInstance<ITourRepository>());
            _keyPointService = new KeyPointService(Injector.Injector.CreateInstance<IKeyPointRepository>());
            _touristService = new TouristService(Injector.Injector.CreateInstance<ITouristRepository>());

            _tourStartTime = _tour.TourStartTimes.FirstOrDefault(ts => !ts.Finished)
                             ?? _tour.TourStartTimes.LastOrDefault();

            if (_tourStartTime == null)
                throw new InvalidOperationException("No active tour start time found.");

            foreach (var kp in _keyPointService.LoadKeypoints(_tour))
                KeyPoints.Add(kp);

            foreach (var t in _touristService.LoadTourists(_tour, _tourStartTime)
                                             .Where(t => t.HasArrived)
                                             .Select(t => $"{t.FirstName} {t.LastName}"))
                PresentTourists.Add(t);

            CloseCommand = new RelayCommand(_ => CloseAction?.Invoke());

            // Timer za osvežavanje
            _refreshTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
            _refreshTimer.Tick += (s, e) => RefreshData();
            _refreshTimer.Start();
        }

        private void RefreshData()
        {
            var updatedPoints = _keyPointService.LoadKeypoints(_tour);
            foreach (var point in KeyPoints)
            {
                var match = updatedPoints.FirstOrDefault(p => p.Id == point.Id);
                if (match != null) point.IsVisited = match.IsVisited;
            }

            PresentTourists.Clear();
            foreach (var t in _touristService.LoadTourists(_tour, _tourStartTime)
                                             .Where(t => t.HasArrived)
                                             .Select(t => $"{t.FirstName} {t.LastName}"))
            {
                PresentTourists.Add(t);
            }
        }

        public void StopTimer() => _refreshTimer.Stop();
    }
}
