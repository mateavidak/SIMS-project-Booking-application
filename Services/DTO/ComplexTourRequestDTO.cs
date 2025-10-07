
// ComplexTourRequestDTO.cs - DTO za UI
using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Models;

namespace BookingApp.Services.DTO
{
    public class ComplexTourRequestDTO
    {
        public int Id { get; set; }
        public int TouristId { get; set; }
        public string Description { get; set; }
        public ComplexTourRequestStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<ComplexTourPartDTO> TourParts { get; set; } = new();

        // UI Properties
        public string StatusText => Status.ToString();
        public string CreatedAtText => CreatedAt.ToString("dd.MM.yyyy");
        public int TotalParts => TourParts?.Count ?? 0;
        public int AcceptedParts => TourParts?.Count(p => p.Status == ComplexTourRequestStatus.Accepted) ?? 0;
        public string ProgressText => $"{AcceptedParts}/{TotalParts} parts accepted";

        public ComplexTourRequestDTO() { }

        public ComplexTourRequestDTO(ComplexTourRequest request)
        {
            Id = request.Id;
            TouristId = request.TouristId;
            Description = request.Description;
            Status = request.Status;
            CreatedAt = request.CreatedAt;
            TourParts = request.TourParts?.Select(p => new ComplexTourPartDTO(p)).ToList() ?? new List<ComplexTourPartDTO>();
        }

        public ComplexTourRequest ToDomain()
        {
            return new ComplexTourRequest
            {
                Id = Id,
                TouristId = TouristId,
                Description = Description,
                Status = Status,
                CreatedAt = CreatedAt,
                TourParts = TourParts?.Select(p => p.ToDomain()).ToList() ?? new List<ComplexTourPart>()
            };
        }
    }

    public class ComplexTourPartDTO
    {
        public int Id { get; set; }
        public int ComplexTourRequestId { get; set; }
        public int LocationId { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public Location Location { get; set; }
        public string Description { get; set; }
        public string Language { get; set; }
        public int NumberOfPeople { get; set; }
        public List<TouristDTO> PeopleInfo { get; set; } = new();
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ComplexTourRequestStatus Status { get; set; }
        public DateTime? AcceptedDate { get; set; }
        public int? GuideId { get; set; }

        // UI Properties
        public string LocationText
        {
            get
            {
                // Prvo pokušaj Location objekat
                if (Location != null &&
                    !string.IsNullOrEmpty(Location.City) &&
                    !string.IsNullOrEmpty(Location.Country))
                {
                    return $"{Location.City}, {Location.Country}";
                }

                // Zatim direktna svojstva
                if (!string.IsNullOrEmpty(City) && !string.IsNullOrEmpty(Country))
                {
                    return $"{City}, {Country}";
                }

                return "Location not specified";
            }
        }
        public string StatusText => Status.ToString();
        public string DateRangeText => $"{StartDate:dd.MM.yyyy} - {EndDate:dd.MM.yyyy}";
        public string AcceptedDateText => AcceptedDate?.ToString("dd.MM.yyyy HH:mm") ?? "Not accepted";
        public bool IsAccepted => Status == ComplexTourRequestStatus.Accepted;
        public bool IsPending => Status == ComplexTourRequestStatus.Pending;

        public ComplexTourPartDTO() { }

        public ComplexTourPartDTO(ComplexTourPart part)
        {
            Id = part.Id;
            ComplexTourRequestId = part.ComplexTourRequestId;
            Description = part.Description;
            Language = part.Language;
            NumberOfPeople = part.NumberOfPeople;
            PeopleInfo = new List<TouristDTO>();
            StartDate = part.StartDate;
            EndDate = part.EndDate;
            Status = part.Status;
            AcceptedDate = part.AcceptedDate;
            GuideId = part.GuideId;

            // ISPRAVKA: Pravilno rukovanje lokacijom
            if (part.Location != null)
            {
                Location = part.Location;
                LocationId = part.Location.Id;
                City = part.Location.City ?? string.Empty;
                Country = part.Location.Country ?? string.Empty;
            }
            else
            {
                // Koristi direktna svojstva iz part objekta
                City = part.City ?? string.Empty;
                Country = part.Country ?? string.Empty;
                LocationId = 0;

                // KLJUČNO: Ako postoje City i Country, stvori Location objekat
                if (!string.IsNullOrEmpty(City) && !string.IsNullOrEmpty(Country))
                {
                    Location = new Location
                    {
                        City = City,
                        Country = Country,
                        Id = 0
                    };
                }
                else
                {
                    Location = null;
                }
            }

            // DEBUG ispis
            Console.WriteLine($"ComplexTourPartDTO created: City='{City}', Country='{Country}', LocationText='{LocationText}'");
        }

        public ComplexTourPart ToDomain()
        {
            return new ComplexTourPart
            {
                Id = Id,
                ComplexTourRequestId = ComplexTourRequestId,
                Location = Location ?? (LocationId > 0 ? new Location { Id = LocationId, City = City, Country = Country } : null),
                City = City ?? string.Empty,
                Country = Country ?? string.Empty,
                Description = Description,
                Language = Language,
                NumberOfPeople = NumberOfPeople,
                PeopleInfo = new List<Tourists>(),
                StartDate = StartDate,
                EndDate = EndDate,
                Status = Status,
                AcceptedDate = AcceptedDate,
                GuideId = GuideId
            };
        }
    }
}
