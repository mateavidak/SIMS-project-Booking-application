using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Serializer;
using BookingApp.View;

namespace BookingApp.Repositories
{
    public class TourReviewRepository :ITourReviewRepository
    {
        private const string Path = "../../../Resources/Data/tour_reviews.csv";

        private readonly Serializer<TourReview> _serializer;
        private List<TourReview> _reviews = new();

        public TourReviewRepository()
        {
            if (File.Exists(Path))
            {
                foreach (var line in File.ReadAllLines(Path))
                {
                    var r = new TourReview();
                    r.FromCSV(line.Split('|'));
                    _reviews.Add(r);
                }
            }
            _serializer = new Serializer<TourReview>();
            _reviews = _serializer.FromCSV(Path);
        }



        public List<TourReview> GetAll() => _reviews;

        public bool HasReview(int reservationId)
        {
            return _reviews.Any(r => r.TourReservationId == reservationId);
        }

       /* public bool HasReview(int reservationId, int touristId)
        {
            return _reviews.Any(r => r.TourReservationId == reservationId && r.TouristId == touristId);
        }*/

        public void Save(TourReview review)
        {
            _reviews.Add(review);
            File.AppendAllLines(Path, new[] { string.Join("|", review.ToCSV()) });
        }

        public TourReview Update(TourReview review)
        {
            _reviews = _serializer.FromCSV(Path);
            TourReview current = _reviews.Find(c => c.Id == review.Id);
            int index = _reviews.IndexOf(current);
            _reviews.Remove(current);
            _reviews.Insert(index, review);      
            _serializer.ToCSV(Path, _reviews);
            return review;
        }
    }
}
