using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel; // For RelayCommand
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Threading;

namespace BookingApp.ViewModel.Tourist
{
    public class TourTrackingViewModel : INotifyPropertyChanged
    {
        private readonly Tour _tour;
        private readonly TourStartTime _tourStartTime;
        private readonly NavigationWindowTouristViewModel _navigationViewModel;
        private readonly TourService _tourService;
        private readonly TouristService _touristService;
        private readonly KeyPointService _keyPointService;
        private readonly DispatcherTimer _refreshTimer;

        // Image carousel properties
        private int _currentImageIndex;

        // Basic Properties
        public string TourName => _tour.Name;
        public string Location => _tour.Location?.City ?? "Unknown";
        public string Duration => $"{_tour.DurationHours}h";
        public string MaxPeople => _tour.MaxTourists.ToString();
        public string Description => _tour.Description;

        public ObservableCollection<KeyPoint> KeyPoints { get; } = new();
        public ObservableCollection<string> PresentTourists { get; } = new();

        // Image carousel properties
        public ObservableCollection<Image> TourImages { get; } = new();

        public int CurrentImageIndex
        {
            get => _currentImageIndex;
            set
            {
                _currentImageIndex = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CurrentImagePath));
                OnPropertyChanged(nameof(ImageCounter));
                OnPropertyChanged(nameof(HasMultipleImages));
                OnPropertyChanged(nameof(HasPreviousImage));
                OnPropertyChanged(nameof(HasNextImage));
            }
        }

        public string CurrentImagePath => TourImages?.ElementAtOrDefault(CurrentImageIndex)?.Path ?? "";
        public string ImageCounter => TourImages?.Count > 0 ? $"{CurrentImageIndex + 1} / {TourImages.Count}" : "0 / 0";
        public bool HasMultipleImages => TourImages?.Count > 1;
        public bool HasPreviousImage => TourImages?.Count > 0;
        public bool HasNextImage => TourImages?.Count > 0;

        // Commands
        public ICommand BackCommand { get; }
        public ICommand PreviousImageCommand { get; }
        public ICommand NextImageCommand { get; }

        public TourTrackingViewModel(Tour tour, NavigationWindowTouristViewModel navigationViewModel)
        {
            _tour = tour ?? throw new ArgumentNullException(nameof(tour));
            _navigationViewModel = navigationViewModel ?? throw new ArgumentNullException(nameof(navigationViewModel));

            // Initialize services
            _tourService = new TourService(Injector.Injector.CreateInstance<ITourRepository>());
            _keyPointService = new KeyPointService(Injector.Injector.CreateInstance<IKeyPointRepository>());
            _touristService = new TouristService(Injector.Injector.CreateInstance<ITouristRepository>());

            // Find active tour start time
            _tourStartTime = _tour.TourStartTimes.FirstOrDefault(ts => !ts.Finished)
                             ?? _tour.TourStartTimes.LastOrDefault();

            if (_tourStartTime == null)
                throw new InvalidOperationException("No active tour start time found.");

            // Initialize commands
            BackCommand = new RelayCommand(_ => GoBack());
            PreviousImageCommand = new RelayCommand(_ => PreviousImage());
            NextImageCommand = new RelayCommand(_ => NextImage());

            // Load initial data
            LoadInitialData();
            LoadTourImages();

            // Setup refresh timer for real-time updates
            _refreshTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
            _refreshTimer.Tick += (s, e) => RefreshData();
            _refreshTimer.Start();

            // Dodaj ovu provjeru u konstruktor TourTrackingViewModel-a, poslije pronalaska _tourStartTime
            if (_tourStartTime == null)
                throw new InvalidOperationException("No active tour start time found.");

            // Dodaj provjeru da li je tura uopšte aktivna
            if (_tourStartTime.Finished)
                throw new InvalidOperationException("This tour has already finished and cannot be tracked.");

            // Provjeri da li je tura počela (da li ima posjećene ključne tačke ili je vodič označio start)
            var hasStarted = _tour.KeyPoints?.Any(kp => kp.IsVisited) == true;
            if (!hasStarted && DateTime.Now < _tourStartTime.DateStart)
                throw new InvalidOperationException("This tour has not started yet and cannot be tracked.");
        }

        private void LoadInitialData()
        {
            try
            {
                // Load key points
                var keyPoints = _keyPointService.LoadKeypoints(_tour);
                foreach (var kp in keyPoints)
                {
                    KeyPoints.Add(kp);
                }

                // Load present tourists
                var presentTourists = _touristService.LoadTourists(_tour, _tourStartTime)
                                                   .Where(t => t.HasArrived)
                                                   .Select(t => $"{t.FirstName} {t.LastName}");

                foreach (var tourist in presentTourists)
                {
                    PresentTourists.Add(tourist);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading initial tracking data: {ex.Message}");
            }
        }

        private void LoadTourImages()
        {
            try
            {
                Console.WriteLine($"Loading images for tour: {_tour.Name}");

                if (_tour.Images != null && _tour.Images.Any())
                {
                    foreach (var image in _tour.Images)
                    {
                        TourImages.Add(image);
                        Console.WriteLine($"Added image: {image.Path}");
                    }
                }
                else
                {
                    Console.WriteLine("No images found for this tour");
                }

                CurrentImageIndex = 0;
                Console.WriteLine($"Total images loaded: {TourImages.Count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading tour images: {ex.Message}");
            }
        }

        private void PreviousImage()
        {
            if (TourImages.Count > 0)
            {
                CurrentImageIndex = (CurrentImageIndex - 1 + TourImages.Count) % TourImages.Count;
                Console.WriteLine($"Previous image: {CurrentImageIndex + 1} / {TourImages.Count}");
            }
        }

        private void NextImage()
        {
            if (TourImages.Count > 0)
            {
                CurrentImageIndex = (CurrentImageIndex + 1) % TourImages.Count;
                Console.WriteLine($"Next image: {CurrentImageIndex + 1} / {TourImages.Count}");
            }
        }

        private void RefreshData()
        {
            try
            {
                // Update key points status
                var updatedPoints = _keyPointService.LoadKeypoints(_tour);
                for (int i = 0; i < KeyPoints.Count; i++)
                {
                    var match = updatedPoints.FirstOrDefault(p => p.Id == KeyPoints[i].Id);
                    if (match != null && KeyPoints[i].IsVisited != match.IsVisited)
                    {
                        KeyPoints[i].IsVisited = match.IsVisited;
                        Console.WriteLine($"Key point {KeyPoints[i].Name} visited status changed to: {match.IsVisited}");
                        // Trigger property changed notification for individual key point
                        OnPropertyChanged(nameof(KeyPoints));
                    }
                }

                // Update present tourists
                var currentTourists = _touristService.LoadTourists(_tour, _tourStartTime)
                                                    .Where(t => t.HasArrived)
                                                    .Select(t => $"{t.FirstName} {t.LastName}")
                                                    .ToList();

                // Check if the tourist list has changed
                if (!PresentTourists.SequenceEqual(currentTourists))
                {
                    Console.WriteLine("Tourist list changed, updating...");
                    PresentTourists.Clear();
                    foreach (var tourist in currentTourists)
                    {
                        PresentTourists.Add(tourist);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error refreshing tracking data: {ex.Message}");
            }
        }

        private void GoBack()
        {
            try
            {
                Console.WriteLine("Going back to My Tours...");
                StopTimer();
                _navigationViewModel.OpenReservations();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error navigating back: {ex.Message}");
            }
        }

        public void StopTimer()
        {
            Console.WriteLine("Stopping refresh timer...");
            _refreshTimer?.Stop();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}