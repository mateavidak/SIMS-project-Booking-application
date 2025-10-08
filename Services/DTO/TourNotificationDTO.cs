using BookingApp.Domain.Models;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Linq;

namespace BookingApp.Services.DTO
{
    public class TourNotificationDTO : INotifyPropertyChanged
    {
        // Basic properties
        public int NotificationId { get; set; }
        public int TouristId { get; set; }
        public int TourId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public DateTime DateCreated { get; set; }
        public bool IsRead { get; set; }

        // Display properties
        public string TourName { get; set; }
        public string LocationText { get; set; }
        public string Language { get; set; }
        public double DurationHours { get; set; }
        public int MaxTourists { get; set; }
        public string Description { get; set; }
        public string FormattedDate => DateCreated.ToString("dd.MM.yyyy HH:mm");
        public string TimeAgo => CalculateTimeAgo();

        // Image carousel
        private int _currentImageIndex;
        public string[] ImagePaths { get; set; }
        public int CurrentImageIndex
        {
            get => _currentImageIndex;
            private set
            {
                _currentImageIndex = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CurrentImagePath));
                OnPropertyChanged(nameof(ImageCounterText));
            }
        }

        public string CurrentImagePath => ImagePaths?.Length > 0
            ? ImagePaths[CurrentImageIndex]
            : "pack://application:,,,/Resources/Images/Tourist/default_tour.png";

        public bool HasMultipleImages => ImagePaths?.Length > 1;
        public string ImageCounterText => HasMultipleImages ? $"{CurrentImageIndex + 1}/{ImagePaths.Length}" : "";

        public TourNotificationDTO(TourNotification notification)
        {
            NotificationId = notification.NotificationId;
            TouristId = notification.TouristId;
            TourId = notification.TourId;
            Title = notification.Title;
            Message = notification.Message;
            DateCreated = notification.DateCreated;
            IsRead = notification.IsRead;

            LoadTourData(notification.Tour);
        }

        private void LoadTourData(Tour tour)
        {
            if (tour == null)
            {
                SetDefaultImages();
                return;
            }

            TourName = tour.Name;
            LocationText = $"{tour.Location?.City}, {tour.Location?.Country}";
            Language = tour.Language;
            DurationHours = tour.DurationHours;
            MaxTourists = tour.MaxTourists;
            Description = tour.Description;

            ImagePaths = tour.Images?.Select(img => img.Path).ToArray() ?? new string[0];
            if (ImagePaths.Length == 0)
                SetDefaultImages();

            CurrentImageIndex = 0;
        }

        private void SetDefaultImages()
        {
            ImagePaths = new[] { "pack://application:,,,/Resources/Images/Tourist/default_tour.png" };
            CurrentImageIndex = 0;
        }

        public void NextImage()
        {
            if (HasMultipleImages)
                CurrentImageIndex = (CurrentImageIndex + 1) % ImagePaths.Length;
        }

        public void PreviousImage()
        {
            if (HasMultipleImages)
                CurrentImageIndex = CurrentImageIndex > 0 ? CurrentImageIndex - 1 : ImagePaths.Length - 1;
        }

        private string CalculateTimeAgo()
        {
            var timeSpan = DateTime.Now - DateCreated;
            if (timeSpan.TotalMinutes < 1) return "Just now";
            if (timeSpan.TotalHours < 1) return $"{(int)timeSpan.TotalMinutes} min ago";
            if (timeSpan.TotalDays < 1) return $"{(int)timeSpan.TotalHours} h ago";
            if (timeSpan.TotalDays < 7) return $"{(int)timeSpan.TotalDays} days ago";
            return DateCreated.ToString("dd.MM.yyyy");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}