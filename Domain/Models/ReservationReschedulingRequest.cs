using BookingApp.Serializer;
using System;

namespace BookingApp.Domain.Models
{
    public class ReservationReschedulingRequest : ISerializable
    {
        public int Id { get; set; }
        public int ReservationId { get; set; }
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
            Status = "Pending";
            OwnerComment = "";
        }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                ReservationId.ToString(),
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
            NewStartDate = DateTime.Parse(values[2]);
            NewEndDate = DateTime.Parse(values[3]);
            Status = values[4];
            OwnerComment = values[5];
            GuestNotified = bool.Parse(values[6]);
        }
    }
}
