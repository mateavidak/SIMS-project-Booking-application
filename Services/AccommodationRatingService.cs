using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Services
{
    public class AccommodationRatingService
    {
        private readonly IAccommodationRatingRepository _repo;

        public AccommodationRatingService(IAccommodationRatingRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        public void AddRating(AccommodationReservation reservation, int cleanliness, int ownerCorrectness, string comment, List<string> images)
        {
            if (reservation == null) throw new ArgumentNullException(nameof(reservation));
            if (images == null) images = new List<string>();

            int newId = _repo.GetAll().Any() ? _repo.GetAll().Max(r => r.Id) + 1 : 1;

            var cleanImages = images
                .Select(p => p.Replace("pack://siteoforigin:,,,/", "")) // ukloni prefiks
                .ToList();

            var rating = new AccommodationRating(
                newId,
                reservation.Accommodation,
                reservation.Guest,
                cleanliness,
                ownerCorrectness,
                comment,
                cleanImages
            );

            _repo.Add(rating);
        }

        public bool HasAlreadyRated(AccommodationReservation reservation)
        {
            if (reservation == null) throw new ArgumentNullException(nameof(reservation));

            return _repo.GetAll().Any(r => r.Guest.Id == reservation.Guest.Id &&
                                           r.Accommodation.Id == reservation.Accommodation.Id);
        }

    }
}
