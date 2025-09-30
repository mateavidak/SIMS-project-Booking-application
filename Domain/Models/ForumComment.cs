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
        public int ForumId { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; } = "";
        public bool IsOwner { get; set; }
        public bool HasVisitedLocation { get; set; }
        public string Text { get; set; } = "";
        public int ReportsCount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public HashSet<int> ReportedBy { get; set; } = new HashSet<int>();
    }
}
