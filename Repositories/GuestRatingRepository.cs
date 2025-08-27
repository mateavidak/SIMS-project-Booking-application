using BookingApp.Domain.Models;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.IRepositories;

namespace BookingApp.Repositories
{
    public class GuestRatingRepository : IGuestRatingRepository
    {
        private const string FilePath = "../../../Resources/Data/guestRatings.csv";
        private readonly Serializer<GuestRating> _serializer = new();
        private List<GuestRating> _ratings;

        public GuestRatingRepository()
        {
            _ratings = _serializer.FromCSV(FilePath);
        }

        public int NextId()
        {
            if (_ratings.Count == 0) return 1;
            return _ratings.Max(r => r.Id) + 1;
        }

        public List<GuestRating> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public List<GuestRating> GetByOwner(int ownerId)
        {
            return _ratings.Where(r => r.OwnerId == ownerId).ToList();
        }

        public bool ExistsForReservation(int reservationId)
        {
            return _ratings.Any(r => r.ReservationId == reservationId && r.IsRated);
        }

        public void Save(GuestRating rating)
        {
            rating.Id = NextId();
            _ratings = _serializer.FromCSV(FilePath);
            _ratings.Add(rating);
            _serializer.ToCSV(FilePath, _ratings);
        }
        public bool HasOwnerRatedAllGuests(int ownerId)
        {
            _ratings = _serializer.FromCSV(FilePath);

            var reservationRepo = new AccommodationReservationRepository();
            var today = DateTime.Now;
            var allReservations = reservationRepo.GetByOwnerId(ownerId);

            var reservationsToBeRated = allReservations
                .Where(r =>
                    r.EndDate < today &&
                    (today - r.EndDate).TotalDays <= 5 &&
                    !_ratings.Any(gr => gr.ReservationId == r.Id && gr.IsRated)
                )
                .ToList();

            return reservationsToBeRated.Count == 0;
        }
    }
}