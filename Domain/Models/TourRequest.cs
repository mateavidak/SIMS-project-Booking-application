using BookingApp.Repositories;
using BookingApp.Serializer;
using BookingApp.View.Guide;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.Intrinsics.X86;
using System.Windows.Media.Animation;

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
        public int TouristId { get; set; }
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
        TouristId.ToString(),
        (Location?.Id ?? 0).ToString(),
        Description ?? string.Empty,
        Language ?? string.Empty,
        NumberOfPeople.ToString(),
        StartDate.ToString("yyyy-MM-dd HH:mm:ss"), // PROMENJENO
        EndDate.ToString("yyyy-MM-dd HH:mm:ss"),   // PROMENJENO
        Status.ToString(),
        CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"), // PROMENJENO
        peopleIds
    };
        }

        public void FromCSV(string[] values)
        {
            if (values == null || values.Length < 10)
                throw new ArgumentException("Invalid CSV data for TourRequest.");

            Id = int.Parse(values[0]);
            TouristId = int.Parse(values[1]);

            int locationId = int.TryParse(values[2], out var lid) ? lid : 0;
            var locationRepo = new LocationRepository();
            Location = locationId > 0
                ? locationRepo.GetAll().FirstOrDefault(l => l.Id == locationId)
                : null;

            Description = values[3];
            Language = values[4];
            NumberOfPeople = int.Parse(values[5]);

            // Safe parsing za datume
            StartDate = DateTime.TryParse(values[6], out var startDate) ? startDate : DateTime.Now;
            EndDate = DateTime.TryParse(values[7], out var endDate) ? endDate : DateTime.Now;

            if (Enum.TryParse(values[8], true, out TourRequestStatus parsedStatus))
                Status = parsedStatus;
            else
                Status = TourRequestStatus.Invalid;

            CreatedAt = DateTime.TryParse(values[9], out var createdAt) ? createdAt : DateTime.Now;

            // KRITIČNA IZMENA: Safe parsing za GuideId
            if (values.Length > 10 && !string.IsNullOrWhiteSpace(values[10]) && int.TryParse(values[10], out int guideId))
                GuideId = guideId;
            else
                GuideId = -1;

            // Parse PeopleInfo
            var touristRepo = new TouristRepository();
            if (values.Length > 10 && !string.IsNullOrWhiteSpace(values[10]))
            {
                var ids = values[10].Split(',')
                                   .Select(s => s.Trim())
                                   .Where(s => s.Length > 0 && int.TryParse(s, out _))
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
        }

    }
}
