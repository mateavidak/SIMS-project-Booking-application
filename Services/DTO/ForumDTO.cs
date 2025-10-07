using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Services.DTO
{
    public class ForumDTO
    {
        public int Id { get; set; }
        public string Location { get; set; }
        public string LocationName { get; set; }

        public string FirstComment { get; set; }
        public string Creator { get; set; }
        public int CommentsCount { get; set; }
        public bool IsClosed { get; set; }
        public bool IsVeryUseful { get; set; }
    
        public int LocationId { get; set; }
        public string Country { get; set; } = "";
        public string City { get; set; } = "";
        public string Title { get; set; } = "";
        public int OwnerCommentsCount { get; set; }
        public int ValidGuestCommentsCount { get; set; }
        public int InvalidGuestCommentsCount { get; set; }

    }
}
