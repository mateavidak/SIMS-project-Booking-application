using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Serializer;
using BookingApp.Repositories;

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
        public ComplexTourRequestStatus Status { get; set; } = ComplexTourRequestStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Lista ID-jeva Simple Tour Requests
        public List<int> TourRequestIds { get; set; }

        // Transient property - ne čuva se u CSV, puni se iz repository-a
        public List<TourRequest> TourRequests { get; set; }

        public ComplexTourRequest()
        {
            Description = string.Empty;
            TourRequestIds = new List<int>();
            TourRequests = new List<TourRequest>();
        }

        public string[] ToCSV()
        {
            // KORISTI ZAREZ za TourRequestIds (interno), a PIPE između kolona
            string requestIds = string.Join(",",
                (TourRequestIds ?? new List<int>())
                .Select(id => id.ToString()));

            string[] values = {
                Id.ToString(),
                TouristId.ToString(),
                Description ?? string.Empty,
                ((int)Status).ToString(),
                CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                requestIds  // Lista ID-jeva odvojena zarezom
            };

            return values;
        }

        public void FromCSV(string[] values)
        {
            if (values == null || values.Length < 5)
                throw new ArgumentException("Invalid CSV data for ComplexTourRequest");

            Id = ParseInt(values[0]);
            TouristId = ParseInt(values[1]);
            Description = values[2] ?? string.Empty;
            Status = ParseStatus(values[3]);
            CreatedAt = ParseDateTime(values[4]);

            // Parse TourRequestIds (comma-separated u poslednjem polju)
            TourRequestIds = GetIds(values, 5).ToList();

            // TourRequests će biti popunjeno u repository-u
            TourRequests = new List<TourRequest>();
        }

        private static IEnumerable<int> GetIds(string[] values, int index)
        {
            if (values.Length <= index || string.IsNullOrWhiteSpace(values[index]))
                return Enumerable.Empty<int>();

            return values[index]
                .Split(',')
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => ParseInt(s.Trim()));
        }

        private static int ParseInt(string s)
        {
            if (int.TryParse(s, out int result))
                return result;
            return 0;
        }

        private static ComplexTourRequestStatus ParseStatus(string s)
        {
            if (int.TryParse(s, out int statusInt) && Enum.IsDefined(typeof(ComplexTourRequestStatus), statusInt))
                return (ComplexTourRequestStatus)statusInt;
            return ComplexTourRequestStatus.Pending;
        }

        private static DateTime ParseDateTime(string s)
        {
            if (DateTime.TryParse(s, out DateTime result))
                return result;
            return DateTime.Now;
        }
    }
}