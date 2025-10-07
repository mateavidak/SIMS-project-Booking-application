using BookingApp.Serializer;
using System;

namespace BookingApp.Domain.Models
{
    public class ReservationReschedulingRequest : ISerializable
    {
        public int Id { get; set; }
        public int ReservationId { get; set; }
        public DateTime OldStartDate { get; set; }
        public DateTime OldEndDate { get; set; }
        public DateTime NewStartDate { get; set; }
        public DateTime NewEndDate { get; set; }
        public string Status { get; set; }
        public string OwnerComment { get; set; }
        public AccommodationReservation Reservation { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool GuestNotified { get; set; } = false;

        public ReservationReschedulingRequest() { }

        public ReservationReschedulingRequest(AccommodationReservation reservation, DateTime newStart, DateTime newEnd)
        {
            Reservation = reservation;
            ReservationId = reservation.Id;
            NewStartDate = newStart;
            NewEndDate = newEnd;
            OldStartDate = reservation.StartDate;
            OldEndDate = reservation.EndDate;
            Status = "Pending";
            OwnerComment = "";
        }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                ReservationId.ToString(),
                OldStartDate.ToString("yyyy-MM-dd"),
                OldEndDate.ToString("yyyy-MM-dd"),
                NewStartDate.ToString("yyyy-MM-dd"),
                NewEndDate.ToString("yyyy-MM-dd"),
                Status,
                OwnerComment ?? "",
                GuestNotified.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            ReservationId = int.Parse(values[1]);
            OldStartDate = DateTime.Parse(values[2]);
            OldEndDate = DateTime.Parse(values[3]);
            NewStartDate = DateTime.Parse(values[4]);
            NewEndDate = DateTime.Parse(values[5]);
            Status = values[6];
            OwnerComment = values[7];
            GuestNotified = bool.Parse(values[8]);
        }
    }
}
