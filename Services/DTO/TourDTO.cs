using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Models;

namespace BookingApp.Services.DTO
{
    public class TourDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        private int id;
        public int Id
        {
            get => id;
            set { if (id != value) { id = value; OnPropertyChanged(); } }
        }

        private string name;
        public string Name
        {
            get => name;
            set { if (name != value) { name = value; OnPropertyChanged(); } }
        }

        private string description;
        public string Description
        {
            get => description;
            set { if (description != value) { description = value; OnPropertyChanged(); } }
        }

        private string language;
        public string Language
        {
            get => language;
            set { if (language != value) { language = value; OnPropertyChanged(); } }
        }

        private int maxTourists;
        public int MaxTourists
        {
            get => maxTourists;
            set { if (maxTourists != value) { maxTourists = value; OnPropertyChanged(); } }
        }

        private double durationHours;
        public double DurationHours
        {
            get => durationHours;
            set { if (durationHours != value) { durationHours = value; OnPropertyChanged(); } }
        }

        private string city;
        public string City
        {
            get => city;
            set { if (city != value) { city = value; OnPropertyChanged(); } }
        }

        private string country;
        public string Country
        {
            get => country;
            set { if (country != value) { country = value; OnPropertyChanged(); } }
        }

        private int locationId;
        public int LocationId
        {
            get => locationId;
            set { if (locationId != value) { locationId = value; OnPropertyChanged(); } }
        }

        public int GuideId { get; set; }

        public ObservableCollection<TourStartTimeDTO> TourStartTimes { get; set; } = new();
        public ObservableCollection<KeyPointDTO> KeyPoints { get; set; } = new();
        public ObservableCollection<ImageDTO> Images { get; set; } = new();

        // Image carousel functionality
        private int _currentImageIndex = 0;

        public Location Location => new Location { City = City, Country = Country };

        private static readonly TourDTOValidator _validator = new();
        public string Error => null;

        public string this[string columnName] => _validator.Validate(this, columnName);

        public bool IsValid
        {
            get
            {
                if (!_validator.ValidateAll(this)) return false;

                bool collectionsOk =
                    TourStartTimes != null && TourStartTimes.Count > 0 &&
                    KeyPoints != null && KeyPoints.Count > 0 &&
                    Images != null && Images.Count > 0;

                return collectionsOk;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string prop = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));

        public TourDTO() { }

        public TourDTO(Tour tour)
        {
            TourMapper.PopulateDto(this, tour);
        }

        public Tour ToTour()
        {
            return TourMapper.ToEntity(this);
        }

        public string LocationText => $"{City}, {Country}";

        // Updated ImagePath to support carousel
        public string ImagePath => CurrentImagePath;

        public string CurrentImagePath
        {
            get
            {
                if (Images == null || Images.Count == 0)
                    return "../../Resources/Images/Owner/Icons/tour_default.png";

                return Images[_currentImageIndex].Path;
            }
        }

        public bool HasMultipleImages => true; // Always show navigation

        public string ImageCounterText => Images != null && Images.Count > 0 ? $"{_currentImageIndex + 1}/{Images.Count}" : "0/0";

        // For backward compatibility - some kod možda koristi TourName
        public string TourName => Name;

        public void NextImage()
        {
            if (Images != null && Images.Count > 1)
            {
                _currentImageIndex = (_currentImageIndex + 1) % Images.Count;
                OnPropertyChanged(nameof(CurrentImagePath));
                OnPropertyChanged(nameof(ImagePath));
                OnPropertyChanged(nameof(ImageCounterText));
            }
        }

        public void PreviousImage()
        {
            if (Images != null && Images.Count > 1)
            {
                _currentImageIndex = (_currentImageIndex - 1 + Images.Count) % Images.Count;
                OnPropertyChanged(nameof(CurrentImagePath));
                OnPropertyChanged(nameof(ImagePath));
                OnPropertyChanged(nameof(ImageCounterText));
            }
        }

        /*
        public string InfoEmptySpots
        {
            get
            {
                var src = TourStartTimes?.OrderBy(t => t.DateStart) ?? Enumerable.Empty<TourStartTime>();
                var sb = new StringBuilder();
                foreach (var ts in src)
                {
                    string datum = ts.DateStart.ToString("dd.MM.yyyy. HH:mm");
                    string info = ts.EmptySpots == 0
                        ? $"{datum} - No available spots 😞"
                        : ts.EmptySpots <= 2
                            ? $"{datum} - Number of empty spots : {ts.EmptySpots}⚠️"
                            : $"{datum} - Number of empty spots : {ts.EmptySpots}";
                    sb.AppendLine(info);
                }
                return sb.ToString().TrimEnd();
            }
        }*/
    }
}