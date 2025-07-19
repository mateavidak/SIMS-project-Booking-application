using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using BookingApp.Model;

namespace BookingApp.DTO
{
    public class TourDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        private Tour originalTour;
        private int id;
        public int Id
        {
            get => id;
            set { if (id != value) { id = value; OnPropertyChanged(); } }
        }

        private string name;
        public string Name1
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

        public int GuideId { get; set; }

        public ObservableCollection<TourStartTime> TourStartTimes { get; set; } = new();
        public ObservableCollection<KeyPoint> KeyPoints { get; set; } = new();
        public ObservableCollection<Image> Images { get; set; } = new();

        public Location Location => new Location
        {
            City = this.City,
            Country = this.Country
        };


        // ------------------------ REGEX VALIDACIJA ------------------------

        private readonly Regex _nameRegex = new(@"^[A-ZČĆŽŠĐ][a-zA-ZčćžšđČĆŽŠĐ\s]{2,49}$");         // Ime ture: veliko slovo + min 3
        private readonly Regex _descRegex = new(@".{10,}");                                        // Opis: min 10 karaktera
        private readonly Regex _languageRegex = new(@"^[A-Za-z]{2,20}$");                          // Jezik: samo slova
        private readonly Regex _cityRegex = new(@"^[A-ZČĆŽŠĐ][a-zčćžšđA-ZČĆŽŠĐ\s-]{1,30}$");         // Grad: veliko slovo + dozvoljeni karakteri
        private readonly Regex _countryRegex = new(@"^[A-ZČĆŽŠĐ][a-zčćžšđA-ZČĆŽŠĐ\s-]{2,30}$");      // Država: slično kao grad

        public string Error => null;

        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case nameof(Name1):
                        if (string.IsNullOrWhiteSpace(Name1))
                            return "Name is required.";
                        if (!_nameRegex.IsMatch(Name1))
                            return "Name must start with a capital letter and be 3-50 characters.";
                        break;

                    case nameof(Description):
                        if (string.IsNullOrWhiteSpace(Description))
                            return "Description is required.";
                        if (!_descRegex.IsMatch(Description))
                            return "Description must be at least 10 characters.";
                        break;

                    case nameof(Language):
                        if (string.IsNullOrWhiteSpace(Language))
                            return "Language is required.";
                        if (!_languageRegex.IsMatch(Language))
                            return "Language must contain only letters.";
                        break;

                    case nameof(City):
                        if (string.IsNullOrWhiteSpace(City))
                            return "City is required.";
                        if (!_cityRegex.IsMatch(City))
                            return "City must start with a capital letter.";
                        break;

                    case nameof(Country):
                        if (string.IsNullOrWhiteSpace(Country))
                            return "Country is required.";
                        if (!_countryRegex.IsMatch(Country))
                            return "Country must start with a capital letter.";
                        break;

                    case nameof(MaxTourists):
                        if (MaxTourists <= 0)
                            return "MaxTourists must be greater than 0.";
                        break;

                    case nameof(DurationHours):
                        if (DurationHours <= 0)
                            return "Duration must be greater than 0.";
                        break;
                }

                return null;
            }
        }
        /*
        public bool IsValid =>
            this[nameof(Name)] == null &&
            this[nameof(Description)] == null &&
            this[nameof(Language)] == null &&
            this[nameof(City)] == null &&
            this[nameof(Country)] == null &&
            this[nameof(MaxTourists)] == null &&
            this[nameof(DurationHours)] == null;*/

        public bool IsValid
        {
            get
            {
                bool osnovnaValidacija =
                    this[nameof(Name1)] == null &&
                    this[nameof(Description)] == null &&
                    this[nameof(Language)] == null &&
                    this[nameof(City)] == null &&
                    this[nameof(Country)] == null &&
                    this[nameof(MaxTourists)] == null &&
                    this[nameof(DurationHours)] == null;

                bool dodatnaValidacija =
                    TourStartTimes != null && TourStartTimes.Count > 0 &&
                    KeyPoints != null && KeyPoints.Count > 0 &&
                    Images != null && Images.Count > 0;

                return osnovnaValidacija && dodatnaValidacija;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string prop = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }




        public TourDTO() { }

        public TourDTO(Tour tour)
        {
            originalTour = tour;
            Id = tour.Id;
            Name1 = tour.Name;
            Description = tour.Description;
            Language = tour.Language;
            MaxTourists = tour.MaxTourists;
            DurationHours = tour.DurationHours;
            City = tour.Location?.City;
            Country = tour.Location?.Country;
            GuideId = tour.GuideId;
            TourStartTimes = new ObservableCollection<TourStartTime>(tour.TourStartTimes);
            KeyPoints = new ObservableCollection<KeyPoint>(tour.Keypoints);
            Images = new ObservableCollection<Image>(tour.Images);
        }

        public Tour ToTour()
        {
            return new Tour
            {
                Id = this.Id,
                Name = this.Name1,
                Description = this.Description,
                Language = this.Language,
                MaxTourists = this.MaxTourists,
                DurationHours = this.DurationHours,
                GuideId = this.GuideId,
                Location = new Location
                {
                    City = this.City,
                    Country = this.Country
                },
                TourStartTimes = new List<TourStartTime>(this.TourStartTimes),
                Keypoints = new List<KeyPoint>(this.KeyPoints),
                Images = new List<Image>(this.Images)
            };
        }

        public string LocationText => $"{City}, {Country}";

        public string InfoSlobodnaMesta
        {
            get
            {
                StringBuilder sb = new StringBuilder();
                foreach (var ts in originalTour.TourStartTimes.OrderBy(t => t.DateStart))
                {
                    string datum = ts.DateStart.ToString("dd.MM.yyyy. HH:mm");
                    string info = ts.EmptySpots == 0
                        ? $"{datum} - Nema slobodnih mesta 😞"
                        : ts.EmptySpots <= 2
                            ? $"{datum} - Slobodnih mesta : {ts.EmptySpots}⚠️"
                            : $"{datum} - Slobodnih mesta : {ts.EmptySpots}";

                    sb.AppendLine(info);
                }

                return sb.ToString().TrimEnd();
            }
        }


        public string ImagePath => Images != null && Images.Count > 0
            ? Images[0].Path
            : "../../Resources/Images/Owner/Icons/tour_default.png";

    }
}
