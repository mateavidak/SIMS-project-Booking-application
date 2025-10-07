// ComplexTourRequest.cs
using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Serializer;

namespace BookingApp.Domain.Models
{
    public enum ComplexTourRequestStatus
    {
        Pending = 0,
        Accepted = 1,
        Invalid = 2,
        PartiallyAccepted = 3
    }

    public class ComplexTourRequest : ISerializable
    {
        public int Id { get; set; }
        public int TouristId { get; set; }
        public string Description { get; set; }
        public string City { get; set; } // NOVO: Dodano svojstvo
        public string Country { get; set; } // NOVO: Dodano svojstvo
        public string Language { get; set; } // NOVO: Dodano svojstvo
        public int NumberOfPeople { get; set; } // NOVO: Dodano svojstvo
        public DateTime StartDate { get; set; } // NOVO: Dodano svojstvo
        public DateTime EndDate { get; set; } // NOVO: Dodano svojstvo
        public ComplexTourRequestStatus Status { get; set; } = ComplexTourRequestStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<ComplexTourPart> TourParts { get; set; } = new();

        public ComplexTourRequest() { }

        public string[] ToCSV()
        {
            return new[]
            {
                Id.ToString(),
                TouristId.ToString(),
                Description ?? string.Empty,
                City ?? string.Empty,
                Country ?? string.Empty,
                Language ?? string.Empty,
                NumberOfPeople.ToString(),
                StartDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                EndDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                ((int)Status).ToString(),
                CreatedAt.ToString("yyyy-MM-ddTHH:mm:ss")
            };
        }

        public void FromCSV(string[] values)
        {
            try
            {
                if (values == null || values.Length < 11)
                    throw new ArgumentException("Invalid CSV data for ComplexTourRequest.");

                Id = int.Parse(values[0]);
                TouristId = int.Parse(values[1]);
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

                if (DateTime.TryParse(values[10], out DateTime createdAt))
                    CreatedAt = createdAt;
                else
                    CreatedAt = DateTime.Now;

                TourParts = new List<ComplexTourPart>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error parsing ComplexTourRequest CSV: {ex.Message}");
                Description = "Error loading";
                Status = ComplexTourRequestStatus.Invalid;
                CreatedAt = DateTime.Now;
                TourParts = new List<ComplexTourPart>();
            }
        }
    }
}
