using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Services
{
    public class GuestReviewsService
    {
        private readonly IAccommodationRatingRepository _accRatingsRepo;
        private readonly IGuestRatingRepository _guestRatingsRepo;
        private readonly IUserRepository _userRepo;
        private readonly IAccommodationRepository _accRepo;

        public GuestReviewsService( IAccommodationRatingRepository accRatingsRepo, IGuestRatingRepository guestRatingsRepo, IUserRepository userRepo, IAccommodationRepository accRepo)
        {
            _accRatingsRepo = accRatingsRepo;
            _guestRatingsRepo = guestRatingsRepo;
            _userRepo = userRepo;
            _accRepo = accRepo;
        }

        public List<GuestReviewsDTO> GetGuestReviews(User currentUser)
        {
            var guestRatingsGiven = _accRatingsRepo.GetAll()
                .Where(r => r.Guest.Id == currentUser.Id)
                .Select(r => r.Accommodation.Id)
                .ToList();

            var ownerRatings = _guestRatingsRepo.GetAll()
                .Where(r => r.GuestId == currentUser.Id)
                .ToList();

            var visibleOwnerRatings = ownerRatings
                .Where(orating => guestRatingsGiven.Contains(orating.AccommodationId))
                .ToList();

            var displayList = new List<GuestReviewsDTO>();

            foreach (var rating in visibleOwnerRatings)
            {
                var owner = _userRepo.GetById(rating.OwnerId);
                var accommodation = _accRepo.GetById(rating.AccommodationId);

                displayList.Add(new GuestReviewsDTO
                {
                    OwnerUsername = owner?.Username ?? $"Owner {rating.OwnerId}",
                    AccommodationName = accommodation?.Name ?? $"Accommodation {rating.AccommodationId}",
                    Cleanliness = rating.Cleanliness,
                    RuleCompliance = rating.RuleCompliance,
                    Comment = rating.Comment
                });
            }

            return displayList;
        }
    }
}
