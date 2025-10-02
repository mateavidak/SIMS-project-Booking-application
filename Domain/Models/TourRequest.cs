using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Repositories;
using BookingApp.Serializer;

namespace BookingApp.Domain.Models
{
    public enum TourRequestStatus
    {
        Pending,
        Accepted,
        Invalid
    }

    public class TourRequest : ISerializable
    {
        public int Id { get; set; }
        public Location Location { get; set; }
        public string Description { get; set; }
        public string Language { get; set; }
        public int NumberOfPeople { get; set; }
        public List<Tourists> PeopleInfo { get; set; } = new();
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public TourRequestStatus Status { get; set; } = TourRequestStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int GuideId { get; set; } = -1;

        public TourRequest() { }

        public TourRequest(
            Location location,
            string description,
            string language,
            int numberOfPeople,
            List<Tourists> peopleInfo,
            DateTime startDate,
            DateTime endDate,
            TourRequestStatus status,
            DateTime createdAt,
            int guideId = -1)
        {
            Location = location;
            Description = description;
            Language = language;
            NumberOfPeople = numberOfPeople;
            PeopleInfo = peopleInfo ?? new List<Tourists>();
            StartDate = startDate;
            EndDate = endDate;
            Status = status;
            CreatedAt = createdAt;
            GuideId = guideId;
        }

        public string[] ToCSV()
        {
            string peopleIds = string.Join(",", PeopleInfo.Select(p => p.TouristId.ToString()));

            return new[]
            {
                Id.ToString(),
                (Location?.Id ?? 0).ToString(),
                Description ?? string.Empty,
                Language ?? string.Empty,
                NumberOfPeople.ToString(),
                StartDate.ToString("o"),
                EndDate.ToString("o"),
                Status.ToString(),
                CreatedAt.ToString("o"),
                peopleIds,
                GuideId.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            if (values == null || values.Length < 10)
                throw new ArgumentException("Invalid CSV data for TourRequest.");

            Id = int.Parse(values[0]);

            int locationId = int.TryParse(values[1], out var lid) ? lid : 0;
            var locationRepo = new LocationRepository();
            Location = locationId > 0
                ? locationRepo.GetAll().FirstOrDefault(l => l.Id == locationId)
                : null;

            Description = values[2];
            Language = values[3];
            NumberOfPeople = int.Parse(values[4]);
            StartDate = DateTime.Parse(values[5]);
            EndDate = DateTime.Parse(values[6]);

            if (Enum.TryParse(values[7], true, out TourRequestStatus parsedStatus))
                Status = parsedStatus;
            else
                Status = TourRequestStatus.Invalid;

            CreatedAt = DateTime.Parse(values[8]);

            var touristRepo = new TouristRepository();
            if (!string.IsNullOrWhiteSpace(values[9]))
            {
                var ids = values[9].Split(',')
                                   .Select(s => s.Trim())
                                   .Where(s => s.Length > 0)
                                   .Select(int.Parse)
                                   .ToHashSet();
                PeopleInfo = touristRepo.GetAll()
                                        .Where(t => ids.Contains(t.TouristId))
                                        .ToList();
            }
            else
            {
                PeopleInfo = new List<Tourists>();
            }

            GuideId = values.Length > 10 ? int.Parse(values[10]) : -1;
        }
    }
}
