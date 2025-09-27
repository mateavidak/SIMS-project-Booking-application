using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Serializer;

namespace BookingApp.Domain.Models
{
    public class ComplexTourPart : ISerializable
    {
        public int Id { get; set; }
        public int ComplexTourRequestId { get; set; }
        public string Description { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public Location Location { get; set; }
        public string Language { get; set; }
        public int NumberOfPeople { get; set; }
        public List<Tourists> PeopleInfo { get; set; } = new();
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ComplexTourRequestStatus Status { get; set; } = ComplexTourRequestStatus.Pending;
        public DateTime? AcceptedDate { get; set; }
        public int? GuideId { get; set; }

        public ComplexTourPart() { }

        public string[] ToCSV()
        {
            string peopleIds = PeopleInfo != null && PeopleInfo.Any()
                ? string.Join(";", PeopleInfo.Select(p => p.TouristId.ToString()))
                : string.Empty;

            return new[]
            {
                Id.ToString(),
                ComplexTourRequestId.ToString(),
                Description ?? string.Empty,
                City ?? string.Empty,
                Country ?? string.Empty,
                Language ?? string.Empty,
                NumberOfPeople.ToString(),
                StartDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                EndDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                ((int)Status).ToString(),
                (GuideId?.ToString() ?? string.Empty), // Ispravljeno: bolja provera za GuideId
                AcceptedDate?.ToString("yyyy-MM-ddTHH:mm:ss") ?? string.Empty,
                peopleIds
            };
        }

        public void FromCSV(string[] values)
        {
            try
            {
                if (values == null || values.Length < 10)
                {
                    System.Console.WriteLine($"ComplexTourPart CSV has {values?.Length ?? 0} columns, expected at least 10");
                    throw new ArgumentException("Invalid CSV data for ComplexTourPart.");
                }

                Id = int.Parse(values[0]);
                ComplexTourRequestId = int.Parse(values[1]);
                Description = values[2] ?? string.Empty;
                City = values[3] ?? string.Empty;
                Country = values[4] ?? string.Empty;
                Language = values[5] ?? string.Empty;
                NumberOfPeople = int.Parse(values[6]);

                if (DateTime.TryParse(values[7], out DateTime startDate))
                    StartDate = startDate;
                else
                    StartDate = DateTime.Now;

                if (DateTime.TryParse(values[8], out DateTime endDate))
                    EndDate = endDate;
                else
                    EndDate = DateTime.Now.AddHours(8);

                if (int.TryParse(values[9], out int statusInt))
                    Status = (ComplexTourRequestStatus)statusInt;
                else
                    Status = ComplexTourRequestStatus.Pending;

                if (values.Length > 10 && int.TryParse(values[10], out int guideId) && guideId > 0)
                    GuideId = guideId;
                else
                    GuideId = null;

                if (values.Length > 11 && !string.IsNullOrEmpty(values[11]) && DateTime.TryParse(values[11], out DateTime acceptedDate))
                    AcceptedDate = acceptedDate;
                else
                    AcceptedDate = null;

                PeopleInfo = new List<Tourists>();
                if (!string.IsNullOrEmpty(City) && !string.IsNullOrEmpty(Country))
                {
                    Location = new Location { City = City, Country = Country };
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Error parsing ComplexTourPart CSV: {ex.Message}");
                System.Console.WriteLine($"CSV data: {string.Join(",", values ?? new string[0])}");

                Description = "Error loading";
                City = string.Empty;
                Country = string.Empty;
                Language = "English";
                NumberOfPeople = 1;
                StartDate = DateTime.Now;
                EndDate = DateTime.Now.AddHours(8);
                Status = ComplexTourRequestStatus.Invalid;
                PeopleInfo = new List<Tourists>();
            }
        }
    }
}