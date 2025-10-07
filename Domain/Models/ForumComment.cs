using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BookingApp.Domain.Models
{
    public class ForumComment
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; } = "";
        public bool IsOwner { get; set; }
        public bool HasVisitedLocation { get; set; }
        public int ReportsCount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public HashSet<int> ReportedBy { get; set; } = new HashSet<int>();
        public int ForumId { get; set; }
        public string Author { get; set; } = "";
        public string Text { get; set; } = "";
        public bool IsGuestVisited { get; set; }
        public bool IsOwnerOnLocation { get; set; }

        public static ForumComment FromCSV(string line)
        {
            var parts = line.Split('|');
            return new ForumComment
            {
                Id = int.Parse(parts[0]),
                ForumId = int.Parse(parts[1]),
                UserId = int.Parse(parts[2]),
                Username = parts[3],
                IsOwner = bool.Parse(parts[4]),
                HasVisitedLocation = bool.Parse(parts[5]),
                Text = parts[6],
                CreatedAt = DateTime.Parse(parts[7]),
                ReportsCount = int.Parse(parts[8]),
                ReportedBy = parts.Length > 9 && !string.IsNullOrWhiteSpace(parts[9])
                    ? new HashSet<int>(parts[9].Split(',').Select(int.Parse))
                    : new HashSet<int>()
            };
        }

        public string ToCSV()
        {
            string reportedByString = ReportedBy != null && ReportedBy.Any()
                ? string.Join(",", ReportedBy)
                : "";

            return string.Join("|",
                Id,
                ForumId,
                UserId,
                Username,
                IsOwner,
                HasVisitedLocation,
                Text,
                CreatedAt,
                ReportsCount,
                reportedByString
            );
        }
    }
}