using BookingApp.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Services.DTO
{
    public class TourRequestDTO
    {
        public int Id { get; set; }
        public int TouristId { get; set; }
        public int LocationId { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public Location Location { get; set; }
        public string Description { get; set; }
        public string Language { get; set; }
        public int NumberOfPeople { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public TourRequestStatus Status { get; set; } = TourRequestStatus.Pending;
        public DateTime CreatedAt { get; set; }

        // Konstruktor bez parametara
        public TourRequestDTO()
        {
            City = string.Empty;
            Country = string.Empty;
            Description = string.Empty;
            Language = string.Empty;
        }

        // Konstruktor koji prima TourRequest
        public TourRequestDTO(TourRequest request)
        {
            if (request == null)
            {
                InitializeDefaults();
                return;
            }

            try
            {
                Id = request.Id;
                TouristId = request.TouristId;
                Description = request.Description ?? string.Empty;
                Language = request.Language ?? string.Empty;
                NumberOfPeople = request.NumberOfPeople;
                StartDate = request.StartDate;
                EndDate = request.EndDate;
                Status = request.Status;
                CreatedAt = request.CreatedAt;

                // ISPRAVKA: Bolje rukovanje Location objektom
                if (request.Location != null)
                {
                    Location = request.Location;
                    LocationId = request.Location.Id;
                    City = request.Location.City ?? string.Empty;
                    Country = request.Location.Country ?? string.Empty;
                }
                else
                {
                    // NOVA LOGIKA: Pokušaj da učitaš lokaciju iz repozitorijuma ako imaš LocationId
                    Location = null;
                    LocationId = 0;

                    // DODATNA PROVERA: Možda Location nije učitan iz CSV-a
                    // Ali možda postoji u request objektu kao zasebna svojstva
                    City = string.Empty;
                    Country = string.Empty;
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Error creating TourRequestDTO: {ex.Message}");
                InitializeDefaults();
            }
        }

        // NOVA METODA: Dodaj ovu metodu u TourRequestDTO klasu
        public void LoadLocationFromRepository()
        {
            if (LocationId > 0 && (string.IsNullOrEmpty(City) || string.IsNullOrEmpty(Country)))
            {
                try
                {
                    var locationRepo = new BookingApp.Repositories.LocationRepository();
                    var location = locationRepo.GetAll().FirstOrDefault(l => l.Id == LocationId);
                    if (location != null)
                    {
                        Location = location;
                        City = location.City ?? string.Empty;
                        Country = location.Country ?? string.Empty;
                    }
                }
                catch (Exception ex)
                {
                    System.Console.WriteLine($"Error loading location: {ex.Message}");
                }
            }
        }

        private void InitializeDefaults()
        {
            Id = 0;
            TouristId = 0;
            LocationId = 0;
            City = string.Empty;
            Country = string.Empty;
            Location = null;
            Description = string.Empty;
            Language = string.Empty;
            NumberOfPeople = 0;
            StartDate = DateTime.Now;
            EndDate = DateTime.Now;
            Status = TourRequestStatus.Pending;
            CreatedAt = DateTime.Now;
        }

        // Metoda za konverziju nazad u domain model
        public TourRequest ToDomain()
        {
            return new TourRequest
            {
                Id = Id,
                TouristId = TouristId,
                Location = Location ?? (LocationId > 0 ? new Location { Id = LocationId, City = City, Country = Country } : null),
                Description = Description,
                Language = Language,
                NumberOfPeople = NumberOfPeople,
                StartDate = StartDate,
                EndDate = EndDate,
                Status = Status,
                CreatedAt = CreatedAt == default ? DateTime.Now : CreatedAt
            };
        }

        // Helper properties za UI
        public string StatusText => Status switch
        {
            TourRequestStatus.Pending => "Pending",
            TourRequestStatus.Accepted => "Accepted",
            TourRequestStatus.Invalid => "Rejected",
            _ => "Unknown"
        };

        public string LocationText
        {
            get
            {
                // Pokušaj da učitaš lokaciju ako nije učitana
                if ((string.IsNullOrEmpty(City) || string.IsNullOrEmpty(Country)) && LocationId > 0)
                {
                    LoadLocationFromRepository();
                }

                return !string.IsNullOrEmpty(City) && !string.IsNullOrEmpty(Country)
                    ? $"{City}, {Country}"
                    : "Location not specified";
            }
        }

        public string DateRangeText => StartDate == EndDate
            ? StartDate.ToString("dd.MM.yyyy")
            : $"{StartDate:dd.MM.yyyy} - {EndDate:dd.MM.yyyy}";
    }
}