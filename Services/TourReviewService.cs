using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;

namespace BookingApp.Services
{
    public class TourReviewService
    {
        private readonly ITourReviewRepository _tourReviewRepository;


        public TourReviewService(ITourReviewRepository tourReviewRepository)
        {
            _tourReviewRepository = tourReviewRepository;

        }
        public List<TourReview> GetAll()
        {
            return _tourReviewRepository.GetAll();
        }
        public void ReportReviews(List<int> reviewIds)
        {
            var allReviews = _tourReviewRepository.GetAll();

            foreach (var reviewId in reviewIds)
            {
                var realReview = allReviews.FirstOrDefault(r => r.Id == reviewId);
                if (realReview != null)
                {
                    realReview.IsReported = true;
                    _tourReviewRepository.Update(realReview);
                }
            }
        }
        
    }
}
