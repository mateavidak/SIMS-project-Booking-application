using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Models;

namespace BookingApp.Domain.IRepositories
{
    public interface ITourReviewRepository
    {
        public List<TourReview> GetAll();
        
        public TourReview Update(TourReview tourReview);
        public void Save(TourReview tourReview);  

        public bool HasReview(int reservationId);

        public void Save(TourReview review);


    }
}
