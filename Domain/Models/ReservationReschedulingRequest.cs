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

        public ReservationReschedulingRequest() { }

        public ReservationReschedulingRequest(int reservationId, DateTime newStart, DateTime newEnd)
        {
            ReservationId = reservationId;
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
                OwnerComment ?? ""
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
        }
    }
}
