namespace BookingApp.Domain.Models
{
    public class MyTourCard
    {
        public string TourName { get; set; }
        public string ReservationDate { get; set; }
        public string TouristName { get; set; }
        public string ImagePath { get; set; }

        public TourReservation OriginalReservation { get; set; }
       // public Tourists Tourist { get; set; } 

        public bool IsFinished { get; set; }
        public bool HasReviewed { get; set; } 
    }
}