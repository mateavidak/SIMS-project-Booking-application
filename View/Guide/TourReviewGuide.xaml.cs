using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using BookingApp.Services.DTO;
using BookingApp.Domain.Models;
using BookingApp.Repositories;

namespace BookingApp.View.Guide
{
    /// <summary>
    /// Interaction logic for TourReview.xaml
    /// </summary>
    public partial class TourReviewGuide : Window
    {
        public ObservableCollection<TourReviewDTO> Reviews { get; set; }

        public TourReviewGuide(List<TourReview> allReviews, List<Tourists> allTourists,List<KeyPoint> keyPoints, List<TourReservation> allReservations, int currentTourId)
        {
            InitializeComponent();


            var reservationsForCurrentTour = allReservations
                .Where(r => r.TourId == currentTourId)
                .Select(r => r.TourReservationId)
                .ToList();

            Reviews = new ObservableCollection<TourReviewDTO>(
                from review in allReviews
                where reservationsForCurrentTour.Contains(review.TourReservationId)
                join tourist in allTourists on review.TourReservationId equals tourist.ReservationId
                select new TourReviewDTO
                {
                    Id = review.Id,
                    TouristName = $"{tourist.FirstName} {tourist.LastName}, {tourist.Age}",
                    TouristAge = tourist.Age,
                    JoinedKeyPointName = "Joined: " + (keyPoints.FirstOrDefault(kp => kp.Id == tourist.JoinedKeyPoint)?.Name ?? "Unknown"),
                    GuideKnowledge = review.GuideKnowledge,
                    GuideLanguage = review.GuideLanguage,
                    TourInterest = review.TourInterest,
                    Comment = review.Comment,
                    IsValid = tourist.HasArrived,
                    IsReported=review.IsReported,
                    Images = review.Images?.Select(img => new Domain.Models.Image { Path = img.Path }).ToList() ?? new List<Domain.Models.Image>()

                });

            DataContext = this;
        }

        private void Report_Click(object sender, RoutedEventArgs e)
        {
            var selectedReviews = ReviewsListBox.SelectedItems.Cast<TourReviewDTO>().ToList();

            if (!selectedReviews.Any())
            {
                MessageBox.Show("Choose review to report!");
                return;
            }

            var reviewRepo = new TourReviewRepository();
            var allReviews = reviewRepo.GetAll(); 

            foreach (var reviewDTO in selectedReviews)
            {
                var realReview = allReviews.FirstOrDefault(r => r.Id == reviewDTO.Id);
                if (realReview != null)
                {
                    realReview.IsReported = true;
                    reviewRepo.Update(realReview); 
                    reviewDTO.IsReported = true;   
                }
            }

            MessageBox.Show("Review is reported");
        }



        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
