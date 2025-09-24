using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Services.DTO
{
    public class ForumCommentDTO
    {
        public string Author { get; set; } = "";
        public string Text { get; set; } = "";
        public bool IsGuestVisited { get; set; } 
        public bool IsOwnerOnLocation { get; set; } 
    }
}
