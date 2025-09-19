using System;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Windows;
using System.Xml.Linq;
using BookingApp.Domain.Models;

namespace BookingApp.Services.DTO
{
    public class LocationDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        private int id;
        private string city;
        private string country;

        public int Id
        {
            get => id;
            set
            {
                if (id != value)
                {
                    id = value;
                    OnPropertyChanged(nameof(Id));
                }
            }
        }

        public string City
        {
            get => city;
            set
            {
                if (city != value)
                {
                    city = value;
                    OnPropertyChanged(nameof(City));
                }
            }
        }

        public string Country
        {
            get => country;
            set
            {
                if (country != value)
                {
                    country = value;
                    OnPropertyChanged(nameof(Country));
                }
            }
        }

        public LocationDTO() { }

        public LocationDTO(Location location)
        {
            Id = location.Id;
            City = location.City;
            Country = location.Country;
        }

        public Location ToLocation()
        {
            return new Location(City, Country) { Id = Id };
        }

        public string Error => null;

        private static readonly Regex _lettersRegex =
        new Regex(@"^[\p{L}]+(\s[\p{L}]+)*$", RegexOptions.Compiled);

        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case "City":
                        if (string.IsNullOrWhiteSpace(City))
                            return "City is required.";
                        if (!_lettersRegex.IsMatch(City))
                            return "Only letters required.";
                        break;

                    case "Country":
                        if (string.IsNullOrWhiteSpace(Country))
                            return "Country is required.";
                        if (!_lettersRegex.IsMatch(Country))
                            return "Only letters required.";
                        break;
                }
                return null;
            }
        }
        public string DisplayName => $"{City}, {Country}";

        public bool IsValid => this["City"] == null && this["Country"] == null;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

