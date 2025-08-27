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
using BookingApp.Domain.IRepositories;
using BookingApp.Domain.Models;
using BookingApp.Repositories;
using BookingApp.Services;
using BookingApp.Services.DTO;
using static System.Net.Mime.MediaTypeNames;

namespace BookingApp.View.Guide
{
    /// <summary>
    /// Interaction logic for TourReview.xaml
    /// </summary>
    public partial class TourReviewGuide : Window
    {
        public ObservableCollection<TourReviewDTO> Reviews { get; set; }
        private readonly TourReviewService _tourReviewService;

        public TourReviewGuide(List<TourReview> allReviews, List<Tourists> allTourists,List<KeyPoint> keyPoints, List<TourReservation> allReservations, int currentTourId)
        {
            InitializeComponent();
            _tourReviewService = new TourReviewService(Injector.Injector.CreateInstance<ITourReviewRepository>());


            var reservationsForCurrentTour = allReservations
                .Where(r => r.TourId == currentTourId)
                .Select(r => r.TourReservationId)
                .ToList();

            Reviews = new ObservableCollection<TourReviewDTO>(
                from review in allReviews
                where reservationsForCurrentTour.Contains(review.TourReservationId)
                let tourist = allTourists
                    .Where(t => t.HasArrived && t.ReservationId == review.TourReservationId)
                    .FirstOrDefault()
                where tourist != null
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
                    IsReported = review.IsReported,
                    Images = review.Images?.Select(img => new Domain.Models.Image { Path = img.Path }).ToList()
                             ?? new List<Domain.Models.Image>()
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

            _tourReviewService.ReportReviews(selectedReviews.Select(r => r.Id).ToList());
            
            foreach (var reviewDTO in selectedReviews)
            {
                reviewDTO.IsReported = true;
            }

            MessageBox.Show("Review is reported");
        }



        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
