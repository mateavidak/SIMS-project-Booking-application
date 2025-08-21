using BookingApp.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Domain.IRepositories
{
    public interface IAccommodationRatingRepository
    {
        List<AccommodationRating> GetAll();
        void Add(AccommodationRating rating);
        void Save();
    }
}
