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
        public string Country { get; set; } = "";
        public string City { get; set; } = "";
        public string Title { get; set; } = "";
        public bool IsVeryUseful { get; set; }
        public List<ForumComment> Comments { get; set; } = new();
        public bool NotificationsSent { get; set; }
    }
}
