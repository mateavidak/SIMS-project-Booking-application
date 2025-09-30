using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Domain.Models;
using BookingApp.Domain.IRepositories;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class GuestReviewService
    {
        private readonly IAccommodationRatingRepository _ratingRepo;
        private readonly IAccommodationRepository _accommodationRepo;
        private readonly IAccommodationReservationRepository _reservationRepo;

        public GuestReviewService(
            IAccommodationRatingRepository ratingRepo,
            IAccommodationRepository accommodationRepo,
            IAccommodationReservationRepository reservationRepo)
        {
            _ratingRepo = ratingRepo;
            _accommodationRepo = accommodationRepo;
            _reservationRepo = reservationRepo;
        }

        public List<GuestReviewDTO> GetReviewsForOwner(int ownerId)
        {
            var allRatings = _ratingRepo.GetAll();
            var reviewsForOwner = allRatings
                .Where(r => r.Accommodation.OwnerId == ownerId)
                .ToList();

            var displayList = new List<GuestReviewDTO>();

            foreach (var rating in reviewsForOwner)
            {
                var reservation = _reservationRepo.GetByGuestAndAccommodation(rating.Guest.Id, rating.Accommodation.Id);
                string period = reservation != null
                    ? $"{reservation.StartDate:dd.MM.yyyy} - {reservation.EndDate:dd.MM.yyyy}"
                    : "Unknown";

                displayList.Add(new GuestReviewDTO
                {
                    GuestUsername = rating.Guest.Username,
                    AccommodationName = rating.Accommodation.Name,
                    Period = period,
                    Cleanliness = rating.Cleanliness,
                    Correctness = rating.OwnerCorrectness,
                    Comment = rating.Comment,
                    Images = rating.ImagePaths
                });
            }

            return displayList;
        }

    }
}