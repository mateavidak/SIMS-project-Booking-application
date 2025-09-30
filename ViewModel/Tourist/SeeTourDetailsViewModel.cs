using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Tourist;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace BookingApp.ViewModel.Tourist
{
    public class SeeTourDetailsViewModel : INotifyPropertyChanged
    {
        private readonly Tour _tour;
        private readonly NavigationWindowTouristViewModel _navigationViewModel;
        private readonly TourReservationViewService _reservationService;
        private int _currentImageIndex = 0;

        public string TourName => _tour?.Name ?? "Unknown Tour";
        public string Description => _tour?.Description ?? "No description available.";
        public string Language => _tour?.Language ?? "Unknown";
        public double DurationHours => _tour?.DurationHours ?? 0;
        public int MaxTourists => _tour?.MaxTourists ?? 0;
        public string LocationText => _tour?.Location != null ? $"{_tour.Location.City}, {_tour.Location.Country}" : "Unknown Location";

        public ObservableCollection<TourStartTime> TourStartTimes { get; }
        public ObservableCollection<KeyPoint> KeyPoints { get; }
        public ObservableCollection<Image> Images { get; }

        // Image carousel properties
        public string CurrentImagePath
        {
            get
            {
                if (Images == null || Images.Count == 0)
                    return "../../Resources/Images/Owner/Icons/tour_default.png";

                return Images[_currentImageIndex].Path;
            }
        }

        public string ImageCounterText => Images != null && Images.Count > 0 ? $"{_currentImageIndex + 1}/{Images.Count}" : "0/0";

        // Commands
        public ICommand NextImageCommand { get; }
        public ICommand PreviousImageCommand { get; }
        public ICommand BookTourCommand { get; }
        public ICommand BackToToursCommand { get; }

        public SeeTourDetailsViewModel(Tour tour, NavigationWindowTouristViewModel navigationViewModel, TourReservationViewService reservationService)
        {
            _tour = tour ?? throw new ArgumentNullException(nameof(tour));
            _navigationViewModel = navigationViewModel;
            _reservationService = reservationService;

            // Initialize collections
            TourStartTimes = new ObservableCollection<TourStartTime>(tour.TourStartTimes ?? new List<TourStartTime>());
            KeyPoints = new ObservableCollection<KeyPoint>(tour.KeyPoints ?? new List<KeyPoint>());
            Images = new ObservableCollection<Image>(tour.Images ?? new List<Image>());

            // Initialize commands
            NextImageCommand = new RelayCommand(_ => NextImage());
            PreviousImageCommand = new RelayCommand(_ => PreviousImage());
            BookTourCommand = new RelayCommand(_ => BookTour());
            BackToToursCommand = new RelayCommand(_ => BackToTours());
        }

        private void NextImage()
        {
            if (Images != null && Images.Count > 1)
            {
                _currentImageIndex = (_currentImageIndex + 1) % Images.Count;
                OnPropertyChanged(nameof(CurrentImagePath));
                OnPropertyChanged(nameof(ImageCounterText));
            }
        }

        private void PreviousImage()
        {
            if (Images != null && Images.Count > 1)
            {
                _currentImageIndex = (_currentImageIndex - 1 + Images.Count) % Images.Count;
                OnPropertyChanged(nameof(CurrentImagePath));
                OnPropertyChanged(nameof(ImageCounterText));
            }
        }

        private void BookTour()
        {
            if (_navigationViewModel != null && _reservationService != null)
            {
                _navigationViewModel.OpenTourReservations(_tour, _reservationService);
            }
        }

        private void BackToTours()
        {
            if (_navigationViewModel != null)
            {
                _navigationViewModel.HomeCommand.Execute(null);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}