using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Models;
using BookingApp.Domain.IRepositories;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class GuestRatingService
    {
        private readonly IGuestRatingRepository _guestRatingRepository;
        private readonly IAccommodationReservationRepository _reservationRepository;

        public GuestRatingService(IGuestRatingRepository guestRatingRepository,
                                  IAccommodationReservationRepository reservationRepository)
        {
            _guestRatingRepository = guestRatingRepository;
            _reservationRepository = reservationRepository;
        }

        public List<GuestReservationDisplayDTO> GetPendingRatingsForOwner(int ownerId)
        {
            var today = DateTime.Now;
            var allReservations = _reservationRepository.GetByOwnerId(ownerId);

            return allReservations
                .Where(r =>
                    !_guestRatingRepository.ExistsForReservation(r.Id) &&
                    r.EndDate < today &&
                    (today - r.EndDate).TotalDays <= 5
                )
                .Select(r => new GuestReservationDisplayDTO
                {
                    ReservationId = r.Id,
                    GuestId = r.Guest.Id,
                    GuestUsername = r.Guest.Username,
                    AccommodationId = r.Accommodation.Id,
                    AccommodationName = r.Accommodation.Name,
                    OwnerId = ownerId,
                    Period = $"{r.StartDate:dd.MM.yyyy} - {r.EndDate:dd.MM.yyyy}"
                })
                .ToList();
        }

        public void SaveGuestRating(GuestRating rating)
        {
            _guestRatingRepository.Save(rating);
        }

        public bool HasOwnerRatedAllGuests(int ownerId)
        {
            var allReservations = _reservationRepository.GetByOwnerId(ownerId);
            return allReservations.All(r => _guestRatingRepository.ExistsForReservation(r.Id));
        }
        public List<GuestReservationDisplayDTO> GetRatedReservationsForOwner(int ownerId)
        {
            var ratedReservationIds = _guestRatingRepository.GetAll()
                .Where(r => r.OwnerId == ownerId && r.IsRated)
                .Select(r => r.ReservationId)
                .ToList();

            var reservations = _reservationRepository.GetByOwnerId(ownerId)
                .Where(r => ratedReservationIds.Contains(r.Id))
                .Select(r => new GuestReservationDisplayDTO
                {
                    ReservationId = r.Id,
                    GuestId = r.Guest.Id,
                    GuestUsername = r.Guest.Username,
                    AccommodationId = r.Accommodation.Id,
                    AccommodationName = r.Accommodation.Name,
                    OwnerId = ownerId,
                    Period = $"{r.StartDate:dd.MM.yyyy} - {r.EndDate:dd.MM.yyyy}"
                }).ToList();

            return reservations;
        }


    }
}

