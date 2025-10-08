using System;
using System.IO;
using System.Linq;

namespace BookingApp.Services
{
    public class TourRequestParser
    {
        private const string RequestsPath = "../../../Resources/Data/tour_requests.csv";

        public TourRequestData[] ParseAll()
        {
            if (!File.Exists(RequestsPath))
            {
                Console.WriteLine("ERROR: Tour requests file not found!");
                return Array.Empty<TourRequestData>();
            }

            return File.ReadAllLines(RequestsPath)
                .Select(ParseSingle)
                .Where(r => r != null)
                .ToArray();
        }

        private TourRequestData ParseSingle(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return null;

            var parts = line.Split('|');
            if (parts.Length < 9) return null;

            try
            {
                return new TourRequestData
                {
                    RequestId = int.Parse(parts[0]),
                    TouristId = int.Parse(parts[1]),
                    LocationId = int.Parse(parts[2]),
                    Description = parts[3],
                    Language = parts[4],
                    NumberOfPeople = int.Parse(parts[5]),
                    StartDate = DateTime.Parse(parts[6]),
                    EndDate = DateTime.Parse(parts[7]),
                    Status = parts[8]
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error parsing request: {ex.Message}");
                return null;
            }
        }
    }

    public class TourRequestData
    {
        public int RequestId { get; set; }
        public int TouristId { get; set; }
        public int LocationId { get; set; }
        public string Description { get; set; }
        public string Language { get; set; }
        public int NumberOfPeople { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }

        public bool IsActive()
        {
            var inactiveStatuses = new[] { "Accepted", "Invalid", "Completed", "Rejected" };
            return !inactiveStatuses.Contains(Status, StringComparer.OrdinalIgnoreCase);
        }
    }
}