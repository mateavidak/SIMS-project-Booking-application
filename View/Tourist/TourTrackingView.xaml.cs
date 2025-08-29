/*using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace BookingApp.View.Tourist
{
    public partial class TourTrackingView : Window
    {
        public string TourName { get; set; }
        public string Location { get; set; }
        public string Duration { get; set; }
        public string MaxPeople { get; set; }
        public string Description { get; set; }
        //public List<string> KeyPoints { get; set; }
        //public Dictionary<string, bool> VisitedPoints { get; set; }

        public List<KeyPoint> KeyPoints { get; set; }
        public List<string> PresentTourists { get; set; }

        private readonly TourService _tourService;
      

        public TourTrackingView(Tour tour)
        {
            InitializeComponent();
            _tourService = new TourService(Injector.Injector.CreateInstance<ITourRepository>());
           // _tourService = new TourService();

            TourName = tour.Name;
            Location = tour.Location.City;
            Duration = $"{tour.DurationHours}h";
            MaxPeople = tour.MaxTourists.ToString();
            Description = tour.Description;
            var allPoints = _tourService.LoadKeypoints(tour);
            KeyPoints = _tourService.LoadKeypoints(tour).ToList();
            //KeyPoints = allPoints.Select(p => p.Name).ToList();

            // var visited = allPoints.Where(p => p.Visited).Select(p => p.Name).ToHashSet();
            // VisitedPoints = KeyPoints.ToDictionary(kp => kp, kp => visited.Contains(kp));


            var visited = _tourService.LoadKeypoints(tour)
                                      .Where(kp => kp.IsVisited)
                                      .Select(kp => kp.Name)
                                      .ToHashSet();

           // VisitedPoints = KeyPoints.ToDictionary(kp => kp, kp => visited.Contains(kp));

            PresentTourists = _tourService.LoadTourists(tour)
                                          .Where(t => t.HasArrived)
                                          .Select(t => $"{t.FirstName} {t.LastName}")
                                          .ToList();

            DataContext = this;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
*/
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Threading;
using System.Xml.Linq;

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
        private readonly Tour _tour;
        private readonly DispatcherTimer _refreshTimer;
        private readonly TourStartTime tourStartTime;
        private readonly KeyPointService _keyPointService;
        private readonly TouristService _touristService;

        public TourTrackingView(Tour tour)
        {
            InitializeComponent();
            _tourService = new TourService(Injector.Injector.CreateInstance<ITourRepository>());
            _tour = tour;
            _keyPointService = new KeyPointService(Injector.Injector.CreateInstance<IKeyPointRepository>());
            _touristService = new TouristService(Injector.Injector.CreateInstance<ITouristRepository>());

            TourName = tour.Name;
            Location = tour.Location?.City ?? "Nepoznata lokacija";
            Duration = $"{tour.DurationHours}h";
            MaxPeople = tour.MaxTourists.ToString();
            Description = tour.Description;


            
            KeyPoints = new ObservableCollection<KeyPoint>(_keyPointService.LoadKeypoints(tour));

           // foreach (var kp in KeyPoints)
           // {
            //    kp.IsVisited = true;
           // }

            PresentTourists = new ObservableCollection<string>(
                _touristService.LoadTourists(tour,tourStartTime)
                            .Where(t => t.HasArrived)
                            .Select(t => $"{t.FirstName} {t.LastName}")
            );

            DataContext = this;

            // Pokretanje tajmera za osvežavanje ključnih tačaka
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
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            _refreshTimer.Stop();
            this.Close();
        }
    }
}