using BookingApp.Domain.Models;
using System;

namespace BookingApp.Services.DTO
{
    public class AccommodationReservationDTO
    {
        public int Id { get; set; }
        public AccommodationDTO Accommodation { get; set; }
        public UserDTO Guest { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int GuestsNumber { get; set; }
        public ReservationStatus Status { get; set; }
        public string ImagePath { get; set; }

        public AccommodationReservationDTO() { }

        public AccommodationReservationDTO(AccommodationReservation reservation)
        {
            Id = reservation.Id;
            Accommodation = new AccommodationDTO(reservation.Accommodation);
            Guest = new UserDTO(reservation.Guest);
            StartDate = reservation.StartDate;
            EndDate = reservation.EndDate;
            GuestsNumber = reservation.GuestsNumber;
            Status = reservation.Status;
            ImagePath = reservation.ImagePath;
        }

        public AccommodationReservation ToReservation()
        {
            return new AccommodationReservation(
                Id,
                Accommodation?.ToAccommodation(),
                Guest?.ToUser(),
                StartDate,
                EndDate,
                GuestsNumber,
                Status
            );
        }
    }
}
