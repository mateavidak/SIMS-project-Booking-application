using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Models;

namespace BookingApp.Services.DTO
{
    public class TourRequestDTO
    {
        public int Id { get; set; }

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
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }

        public TourRequestDTO() { }

        public TourRequestDTO(TourRequest m)
        {
            Id = m.Id;

            Location = m.Location;
            LocationId = m.Location?.Id ?? 0;
            City = m.Location?.City ?? string.Empty;
            Country = m.Location?.Country ?? string.Empty;

            Description = m.Description;
            Language = m.Language;
            NumberOfPeople = m.NumberOfPeople;

            PeopleInfo = (m.PeopleInfo ?? new()).Select(t => new TouristDTO()).ToList();

            StartDate = m.StartDate;
            EndDate = m.EndDate;
            Status = m.Status;
            CreatedAt = m.CreatedAt;
        }

        public TourRequest ToDomain()
        {
            return new TourRequest
            {
                Id = Id,
                Location = Location ?? (LocationId > 0 ? new Location { Id = LocationId, City = City, Country = Country } : null),
                Description = Description,
                Language = Language,
                NumberOfPeople = NumberOfPeople,
                PeopleInfo = (PeopleInfo ?? new()).Select(p => p.ToDomain()).ToList(),
                StartDate = StartDate,
                EndDate = EndDate,
                Status = string.IsNullOrWhiteSpace(Status) ? "pending" : Status,
                CreatedAt = CreatedAt == default ? DateTime.Now : CreatedAt
            };
        }
    }
}
