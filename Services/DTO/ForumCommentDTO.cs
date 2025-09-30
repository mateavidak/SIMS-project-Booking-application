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
        public int Id { get; set; }
        public int ForumId { get; set; }
        public string Username { get; set; } = "";
        public bool IsOwner { get; set; }
        public bool HasVisitedLocation { get; set; }
        public int ReportsCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsReportVisible => !IsOwner && !HasVisitedLocation;

        public string IconPath
        {
            get
            {
                if (IsOwner) return "/Resources/Images/Owner/Icons/owner.png";
                if (HasVisitedLocation) return "/Resources/Images/Owner/Icons/guestVisited.png";
                return "/Resources/Images/Owner/Icons/guestNotVisited.png";
            }
        }

        public string RoleLabel
        {
            get
            {
                if (IsOwner) return "Owner";
                if (HasVisitedLocation) return "Guest - visited";
                return "Guest - not visited";
            }
        }
    }
}
