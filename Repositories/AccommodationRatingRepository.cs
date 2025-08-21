using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Models;
using BookingApp.Domain.IRepositories;

namespace BookingApp.Repositories
{
    public class AccommodationRatingRepository : IAccommodationRatingRepository
    {
        private const string FilePath = "../../../Resources/Data/accommodationRatings.csv";
        private readonly Serializer<AccommodationRating> _serializer = new Serializer<AccommodationRating>();
        private List<AccommodationRating> _ratings;

        public AccommodationRatingRepository()
        {
            _ratings = _serializer.FromCSV(FilePath);
        }

        public List<AccommodationRating> GetAll()
        {
            return _ratings;
        }

        public void Add(AccommodationRating rating)
        {
            _ratings.Add(rating);
            Save();
        }

        public void Save()
        {
            _serializer.ToCSV(FilePath, _ratings);
        }
    }
}
