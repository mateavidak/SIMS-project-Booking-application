using BookingApp.Domain.Models;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Linq;

namespace BookingApp.Services.DTO
{
    public class TourNotificationDTO : INotifyPropertyChanged
    {
        public int NotificationId { get; set; }
        public int TouristId { get; set; }
        public int TourId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public DateTime DateCreated { get; set; }
        public bool IsRead { get; set; }

        // Tour details for display
        public string TourName { get; set; }
        public string LocationText { get; set; }
        public string Language { get; set; }
        public double DurationHours { get; set; }
        public int MaxTourists { get; set; }
        public string Description { get; set; }
        public string FormattedDate { get; set; }
        public string TimeAgo { get; set; }

        // Carousel properties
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

        public string CurrentImagePath => ImagePaths != null && ImagePaths.Length > 0
            ? ImagePaths[CurrentImageIndex]
            : "pack://application:,,,/Resources/Images/Tourist/default_tour.png";

        public bool HasMultipleImages => ImagePaths != null && ImagePaths.Length > 1;

        public string ImageCounterText => HasMultipleImages
            ? $"{CurrentImageIndex + 1}/{ImagePaths.Length}"
            : "";

        public TourNotificationDTO(TourNotification notification)
        {
            NotificationId = notification.NotificationId;
            TouristId = notification.TouristId;
            TourId = notification.TourId;
            Title = notification.Title;
            Message = notification.Message;
            DateCreated = notification.DateCreated;
            IsRead = notification.IsRead;

            FormattedDate = DateCreated.ToString("dd.MM.yyyy HH:mm");
            TimeAgo = GetTimeAgo(DateCreated);

            if (notification.Tour != null)
            {
                TourName = notification.Tour.Name;
                LocationText = $"{notification.Tour.Location?.City}, {notification.Tour.Location?.Country}";
                Language = notification.Tour.Language;
                DurationHours = notification.Tour.DurationHours;
                MaxTourists = notification.Tour.MaxTourists;
                Description = notification.Tour.Description;

                // Setup image carousel from Tour.Images
                ImagePaths = notification.Tour.Images?.Select(img => img.Path).ToArray() ?? new string[0];
                if (ImagePaths.Length == 0)
                {
                    ImagePaths = new[] { "pack://application:,,,/Resources/Images/Tourist/default_tour.png" };
                }
                CurrentImageIndex = 0;
            }
            else
            {
                // Fallback for mock data or when Tour is not loaded
                ImagePaths = new[] { "pack://application:,,,/Resources/Images/Tourist/default_tour.png" };
                CurrentImageIndex = 0;
            }
        }

        public void NextImage()
        {
            if (HasMultipleImages)
            {
                CurrentImageIndex = (CurrentImageIndex + 1) % ImagePaths.Length;
            }
        }

        public void PreviousImage()
        {
            if (HasMultipleImages)
            {
                CurrentImageIndex = CurrentImageIndex > 0 ? CurrentImageIndex - 1 : ImagePaths.Length - 1;
            }
        }

        private string GetTimeAgo(DateTime dateTime)
        {
            var timeSpan = DateTime.Now - dateTime;

            if (timeSpan.TotalMinutes < 1)
                return "Just now";
            if (timeSpan.TotalHours < 1)
                return $"{(int)timeSpan.TotalMinutes} min ago";
            if (timeSpan.TotalDays < 1)
                return $"{(int)timeSpan.TotalHours} h ago";
            if (timeSpan.TotalDays < 7)
                return $"{(int)timeSpan.TotalDays} days ago";

            return dateTime.ToString("dd.MM.yyyy");
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}