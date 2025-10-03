using System;
using System.Collections.Generic;

namespace BookingApp.Domain.Models
{
    public class Forum
    {
        public int Id { get; set; }
        public int LocationId { get; set; }
        public string Creator { get; set; }
        public bool IsClosed { get; set; } = false;

        public string Country { get; set; } = "";
        public string City { get; set; } = "";
        public string Title { get; set; } = "";

        public bool IsVeryUseful { get; set; }
        public List<ForumComment> Comments { get; set; } = new();
        public bool NotificationsSent { get; set; }

        public string ToCSV()
        {
            return $"{Id}|{LocationId}|{Creator}|{IsClosed}|{Country}|{City}|{Title}|{IsVeryUseful}|{NotificationsSent}";
        }

        public static Forum FromCSV(string line)
        {
            var parts = line.Split('|');
            return new Forum
            {
                Id = int.Parse(parts[0]),
                LocationId = int.Parse(parts[1]),
                Creator = parts[2],
                IsClosed = bool.Parse(parts[3]),
                Country = parts[4],
                City = parts[5],
                Title = parts[6],
                IsVeryUseful = bool.Parse(parts[7]),
                NotificationsSent = bool.Parse(parts[8])
            };
        }
    }
}