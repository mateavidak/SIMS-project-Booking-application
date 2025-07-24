using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.IO;
using BookingApp.Model;

namespace BookingApp.Repository
{
    public class TourReviewRepository
    {
        private const string Path = "../../../Resources/Data/tour_reviews.csv";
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
        }

        public List<TourReview> GetAll() => _reviews;

        public bool HasReview(int reservationId)
        {
            return _reviews.Any(r => r.TourReservationId == reservationId);
        }

        public void Save(TourReview review)
        {
            _reviews.Add(review);
            File.AppendAllLines(Path, new[] { string.Join("|", review.ToCSV()) });
        }
    }
}
