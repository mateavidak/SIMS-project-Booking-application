using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Serializer;

namespace BookingApp.Repositories
{
    public class TourReviewRepository : ITourReviewRepository
    {
        private const string Path = "../../../Resources/Data/tour_reviews.csv";

        private readonly Serializer<TourReview> _serializer;
        private List<TourReview> _reviews = new();

        public TourReviewRepository()
        {
            _serializer = new Serializer<TourReview>();
            if (File.Exists(Path))
            {
                _reviews = _serializer.FromCSV(Path);
            }
        }

        public List<TourReview> GetAll() => _reviews;

        public bool HasReview(int reservationId)
        {
            return _reviews.Any(r => r.TourReservationId == reservationId);
        }

        public void Save(TourReview review)
        {
            // dodeljuje sledeći slobodan ID
            review.Id = GenerateNextId();

            _reviews.Add(review);
            _serializer.ToCSV(Path, _reviews);
        }

        public TourReview Update(TourReview review)
        {
            _reviews = _serializer.FromCSV(Path);
            TourReview current = _reviews.Find(c => c.Id == review.Id);

            if (current == null)
                throw new Exception($"Review with Id {review.Id} not found.");

            int index = _reviews.IndexOf(current);
            _reviews[index] = review;

            _serializer.ToCSV(Path, _reviews);
            return review;
        }

        private int GenerateNextId()
        {
            if (_reviews.Count == 0)
                return 1;
            return _reviews.Max(r => r.Id) + 1;
        }
    }
}
