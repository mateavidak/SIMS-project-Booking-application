using System;

namespace BookingApp.Services.DTO
{
    public class ForumCommentDTO
    {
        public int Id { get; set; }
        public int ForumId { get; set; }
        public string Username { get; set; } = "";
        public bool IsOwner { get; set; }
        public bool HasVisitedLocation { get; set; }
        public string Text { get; set; } = "";
        public int ReportsCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsReportVisible { get; set; }
        public bool CanShowReportButton { get; set; }
        public bool CanReportEnabled { get; set; }
        public string Author => Username;
        public bool IsGuestVisited
        {
            get
            {
                return !IsOwner && HasVisitedLocation;
            }
        }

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
