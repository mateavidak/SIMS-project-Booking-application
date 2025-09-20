using BookingApp.Domain.Models;
using System;

namespace BookingApp.Services.DTO
{
    public class ReservationReschedulingRequestDTO
    {
        public int Id { get; set; }
        public int ReservationId { get; set; }
        public DateTime NewStartDate { get; set; }
        public DateTime NewEndDate { get; set; }
        public string Status { get; set; }
        public string OwnerComment { get; set; }
        public AccommodationReservationDTO Reservation { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool GuestNotified { get; set; }

        public ReservationReschedulingRequestDTO() { }

        public ReservationReschedulingRequestDTO(ReservationReschedulingRequest request)
        {
            Id = request.Id;
            ReservationId = request.ReservationId;
            NewStartDate = request.NewStartDate;
            NewEndDate = request.NewEndDate;
            Status = request.Status;
            OwnerComment = request.OwnerComment;
            GuestNotified = request.GuestNotified;
            CreatedAt = request.CreatedAt;

            if (request.Reservation != null)
            {
                Reservation = new AccommodationReservationDTO(request.Reservation);
            }
        }

        public ReservationReschedulingRequest ToModel()
        {
            var model = new ReservationReschedulingRequest
            {
                Id = this.Id,
                ReservationId = this.ReservationId,
                NewStartDate = this.NewStartDate,
                NewEndDate = this.NewEndDate,
                Status = this.Status,
                OwnerComment = this.OwnerComment,
                GuestNotified = this.GuestNotified,
                CreatedAt = this.CreatedAt,
                Reservation = this.Reservation?.ToReservation()
            };

            return model;
        }
    }
}
