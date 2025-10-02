using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Services.DTO
{
    public class ForumDetailsDTO
    {
        public int Id { get; set; }
        public string LocationName { get; set; } = "";
        public string Creator { get; set; } = "";
        public bool IsClosed { get; set; }
        public List<ForumCommentDTO> Comments { get; set; } = new();
        public bool IsVeryUseful { get; set; }
        public int LocationId { get; set; } 
        public string Title { get; set; } = "";
        public string Country { get; set; } = "";
        public string City { get; set; } = "";

    }
}
