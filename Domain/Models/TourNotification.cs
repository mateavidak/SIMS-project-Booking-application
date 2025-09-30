using System;

namespace BookingApp.Domain.Models
{
    public class TourNotification
    {
        public int NotificationId { get; set; }
        public int TouristId { get; set; }
        public int TourId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public DateTime DateCreated { get; set; }
        public bool IsRead { get; set; }
        public Tour Tour { get; set; } // Navigation property

        public TourNotification()
        {
            DateCreated = DateTime.Now;
            IsRead = false;
        }

        public TourNotification(int touristId, int tourId, string title, string message)
        {
            TouristId = touristId;
            TourId = tourId;
            Title = title;
            Message = message;
            DateCreated = DateTime.Now;
            IsRead = false;
        }
    }
}