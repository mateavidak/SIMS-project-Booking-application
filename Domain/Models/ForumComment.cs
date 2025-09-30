using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BookingApp.Domain.Models
{
    public class ForumComment
    {
        public int ForumId { get; set; }
        public string Author { get; set; } = "";   
        public string Text { get; set; } = "";     
        public bool IsGuestVisited { get; set; }  
        public bool IsOwnerOnLocation { get; set; }

        public string ToCSV()
        {
            return $"{ForumId}|{Author}|{Text}|{IsGuestVisited}|{IsOwnerOnLocation}";
        }

        public static ForumComment FromCSV(string line)
        {
            var parts = line.Split('|');
            if (parts.Length < 5) return new ForumComment();

            return new ForumComment
            {
                ForumId = int.Parse(parts[0]),
                Author = parts[1],
                Text = parts[2],
                IsGuestVisited = bool.Parse(parts[3]),
                IsOwnerOnLocation = bool.Parse(parts[4])
            };
        }

        public int Id { get; set; }
       // public int ForumId { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; } = "";
        public bool IsOwner { get; set; }
        public bool HasVisitedLocation { get; set; }
       // public string Text { get; set; } = "";
        public int ReportsCount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public HashSet<int> ReportedBy { get; set; } = new HashSet<int>();

    }
}
