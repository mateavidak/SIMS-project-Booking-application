using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services.DTO;

namespace BookingApp.Services
{
    public class TourReviewService
    {
        private readonly ITourReviewRepository _tourReviewRepository;
        private readonly TourReservationService _tourReservationService;
        private readonly TouristService _touristService;

        public TourReviewService(ITourReviewRepository tourReviewRepository)
        {
            _tourReviewRepository = tourReviewRepository;
            _tourReservationService = new TourReservationService(Injector.Injector.CreateInstance<ITourReservationRepository>());
            _touristService = new TouristService(Injector.Injector.CreateInstance<ITouristRepository>());

        }
        public List<TourReview> GetAll()
        {
            return _tourReviewRepository.GetAll();
        }
        public void SubmitReview(TourReservation reservation, string comment, double guideKnowledge, double guideLanguage, double tourInterest, List<Image> images)
        {
            if (reservation == null)
                throw new ArgumentException("Nevalidna rezervacija.");

            var review = new TourReview
            {
                TourReservationId = reservation.TourReservationId,
                Comment = comment,
                GuideKnowledge = guideKnowledge,
                GuideLanguage = guideLanguage,
                TourInterest = tourInterest,
                Images = images ?? new List<Image>()
            };

            _tourReviewRepository.Save(review);
        }
        public bool HasUserAlreadyReviewed(TourReservation reservation)
        {
            if (reservation == null)
                return false;

            return _tourReviewRepository.GetAll()
                .Any(r => r.TourReservationId == reservation.TourReservationId);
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
        public (List<TourReview>, List<Tourists>, List<KeyPoint>, List<TourReservation>)
            GetTourReviewsData(Tour finishedTour)
        {
            var allReviews = _tourReviewRepository.GetAll();
            var allTourists = _touristService.GetAll();
            var keypoints = finishedTour.KeyPoints.ToList();    
            var allReservations = _tourReservationService.GetAll();

            return (allReviews, allTourists, keypoints, allReservations);
        }
        public static IEnumerable<TourReviewDTO> MapToDtos(
            IEnumerable<TourReview> allReviews,
            IEnumerable<Tourists> allTourists,
            IEnumerable<KeyPoint> keyPoints,
            ISet<int> reservationIds)
        {
            foreach (var review in allReviews.Where(r => reservationIds.Contains(r.TourReservationId)))
            {
                var tourist = allTourists.FirstOrDefault(t => t.HasArrived && t.ReservationId == review.TourReservationId);
                if (tourist == null) continue;

                yield return new TourReviewDTO
                {
                    Id = review.Id,
                    TouristName = $"{tourist.FirstName} {tourist.LastName}, {tourist.Age}",
                    TouristAge = tourist.Age,
                    JoinedKeyPointName = "Joined: " + (keyPoints.FirstOrDefault(kp => kp.Id == tourist.JoinedKeyPoint)?.Name ?? "Unknown"),
                    GuideKnowledge = review.GuideKnowledge,
                    GuideLanguage = review.GuideLanguage,
                    TourInterest = review.TourInterest,
                    Comment = review.Comment,
                    IsValid = true,
                    IsReported = review.IsReported,
                    Images = review.Images ?? new List<Domain.Models.Image>()
                };
            }
        }



    }
}
