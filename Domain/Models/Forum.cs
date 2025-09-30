using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Domain.Models
{
    public class Forum
    {
        public int Id { get; set; }
        public int LocationId { get; set; }
        public string Creator { get; set; }
        public bool IsClosed { get; set; } = false;

        public string ToCSV()
        {
            return $"{Id}|{LocationId}|{Creator}|{IsClosed}";
        }

        public static Forum FromCSV(string line)
        {
            var parts = line.Split('|');
            return new Forum
            {
                Id = int.Parse(parts[0]),
                LocationId = int.Parse(parts[1]),
                Creator = parts[2],
                IsClosed = bool.Parse(parts[3])
            };
        }
        public string Country { get; set; } = "";
        public string City { get; set; } = "";
        public string Title { get; set; } = "";
        public bool IsVeryUseful { get; set; }
        public List<ForumComment> Comments { get; set; } = new();
        public bool NotificationsSent { get; set; }

    }
}
