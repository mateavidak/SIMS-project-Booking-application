using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using BookingApp.Domain.Models;

namespace BookingApp.DTO
{
    public class MyTourCardDto : INotifyPropertyChanged
    {
        public string TourName { get; set; }
        public string ReservationDate { get; set; }
        public string TouristName { get; set; }
        public string ImagePath { get; set; }
        public string Status { get; set; }
        public bool IsFinished { get; set; }
        public bool HasReviewed { get; set; }
        public TourReservation OriginalReservation { get; set; }


        public bool CanTrack => Status == "Started";

        // Carousel properties
        public List<Image> Images { get; set; } = new List<Image>();
        public int CurrentImageIndex { get; set; } = 0;

        private string _currentImagePath;
        public string CurrentImagePath
        {
            get => _currentImagePath;
            set
            {
                if (_currentImagePath != value)
                {
                    _currentImagePath = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _hasMultipleImages;
        public bool HasMultipleImages
        {
            get => _hasMultipleImages;
            set
            {
                if (_hasMultipleImages != value)
                {
                    _hasMultipleImages = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _imageCounterText;
        public string ImageCounterText
        {
            get => _imageCounterText;
            set
            {
                if (_imageCounterText != value)
                {
                    _imageCounterText = value;
                    OnPropertyChanged();
                }
            }
        }

        public void UpdateCarouselProperties()
        {
            if (Images != null && Images.Count > 0)
            {
                CurrentImagePath = Images[CurrentImageIndex].Path;
                HasMultipleImages = true; // UVEK TRUE ako ima bilo koju sliku
                ImageCounterText = $"{CurrentImageIndex + 1}/{Images.Count}";

                System.Diagnostics.Debug.WriteLine($"Set CurrentImagePath to: {CurrentImagePath}");
                System.Diagnostics.Debug.WriteLine($"HasMultipleImages: {HasMultipleImages}");
                System.Diagnostics.Debug.WriteLine($"ImageCounterText: {ImageCounterText}");
            }
            else
            {
                CurrentImagePath = ImagePath;
                HasMultipleImages = false; // FALSE samo ako nema slika uopšte
                ImageCounterText = "";

                System.Diagnostics.Debug.WriteLine("Using fallback ImagePath, no images at all");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}