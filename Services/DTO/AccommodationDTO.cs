using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using BookingApp.Domain.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BookingApp.Services.DTO
{
    public class AccommodationDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        public int id;
        public string name;
        public AccommodationType type;
        public int locationId;
        public int maxGuests;
        public int minReservationDays;
        public int cancellationDeadlineDays;
        public LocationDTO Location {  get; set; }
        public int OwnerId { get; set; }
        public List<Image> Images { get; set; } = new List<Image>();
        public int Id
        {
            get
            {
                return id;
            }
            set
            {
                if (value != id)
                {
                    id = value;
                    OnPropertyChanged(nameof(id));
                }
            }
        }

        public string Name
        {
            get => name;
            set
            {
                if (name != value)
                {
                    name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public AccommodationType Type
        {
            get => type;
            set
            {
                if (type != value)
                {
                    type = value;
                    OnPropertyChanged(nameof(Type));
                }
            }
        }

        public int MaxGuests
        {
            get 
            { 
                return maxGuests; 
            }
            set
            {
                if (value != maxGuests)
                {
                    maxGuests = value;
                    OnPropertyChanged(nameof(MaxGuests));
                }
            }
        }

        public int MinReservationDays
        {
            get 
            { 
                return minReservationDays; 
            }
            set
            {
                if (value != minReservationDays)
                {
                     minReservationDays = value;
                     OnPropertyChanged(nameof(MinReservationDays));
                }
            }
        }

        public int CancellationDeadlineDays
        {
            get => cancellationDeadlineDays;
            set
            {
                if (value != cancellationDeadlineDays)
                {
                      cancellationDeadlineDays = value;
                      OnPropertyChanged(nameof(CancellationDeadlineDays));
                }
            }
        }

        public int LocationId
        {
            get
            {
                return locationId;
            }
            set
            {
                if (value != locationId)
                {
                    locationId = value;
                    OnPropertyChanged(nameof(LocationId));
                }
            }
        }

        public AccommodationDTO()
        {
            Images = new List<Image>();
        }

        public AccommodationDTO(Accommodation accommodation)
        {
            Id = accommodation.Id;
            Name = accommodation.Name;
            Type = accommodation.Type;
            MaxGuests = accommodation.MaxGuests;
            MinReservationDays = accommodation.MinReservationDays;
            CancellationDeadlineDays = accommodation.CancellationDeadlineDays;
            LocationId = accommodation.LocationId;
            OwnerId = accommodation.OwnerId;
            Images = accommodation.Images;
        }

        public AccommodationDTO(string name, int locationId, AccommodationType type,
           int maxGuests, int minReservationDays, int cancellationDeadlineDays, int ownerId, List<Image> images)
        {
            Name = name;
            LocationId = locationId;
            Type = type;
            MaxGuests = maxGuests;
            MinReservationDays = minReservationDays;
            CancellationDeadlineDays = cancellationDeadlineDays;
            OwnerId = ownerId;
            Images = images;
        }

        public Accommodation ToAccommodation()
        {
            Accommodation accommodation = new Accommodation(
                Name,
                LocationId,
                Type,
                MaxGuests,
                MinReservationDays,
                CancellationDeadlineDays,
                OwnerId,
                Images
            );

            accommodation.Id = Id;

            return accommodation;
        }
        public string LocationText => Location != null ? $"{Location.City}, {Location.Country}" : "Unknown";
        public string ImagePath => Images != null && Images.Any()
                                    ? "../../" + Images.First().Path
                                    : "../../placeholder.png";

        public string Error => null;

        private readonly string[] _validatedProperties = {
                "Name",
                "MaxGuests",
                "MinReservationDays",
                "CancellationDeadlineDays"
        };

        private static readonly Regex _lettersRegex =
        new Regex(@"^[\p{L}]+(\s[\p{L}]+)*$", RegexOptions.Compiled);

        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case "Name":
                        if (string.IsNullOrWhiteSpace(Name))
                            return "Name is required.";
                        if (!_lettersRegex.IsMatch(Name))
                            return "Only letters required.";
                        break;

                    case "MaxGuests":
                        if (MaxGuests <= 0)
                            return "Max number of guests is required.";
                        break;

                    case "MinReservationDays":
                        if (MinReservationDays <= 0)
                            return "Min number of reservasion days is required.";
                        break;

                    case "CancellationDeadlineDays":
                        if (CancellationDeadlineDays < 0)
                            return "Cancellation deadline is required.";
                        break;
                }
                return null;
            }
        }

        public bool IsValid
        {
            get
            {
                foreach (var prop in _validatedProperties)
                {
                    if (this[prop] != null)
                        return false;
                }
                return true;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string propName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

    }
}