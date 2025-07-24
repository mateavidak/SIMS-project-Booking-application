using BookingApp.DTO;
using BookingApp.Model;
using BookingApp.Repository;
using BookingApp.Repository.AccommodationRepositories;
using System;
using System.Collections.Generic;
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

namespace BookingApp.View.Owner
{
    public partial class GuestReviews : Window
    {
        private readonly int _ownerId;
        private readonly AccommodationRatingRepository _accommodationRatingRepo;
        private readonly AccommodationRepository _accommodationRepo;
        private readonly AccommodationReservationRepository _reservationRepo;

        public GuestReviews(int ownerId)
        {
            InitializeComponent();
            _ownerId = ownerId;
            _accommodationRatingRepo = new AccommodationRatingRepository();
            _accommodationRepo = new AccommodationRepository();
            _reservationRepo = new AccommodationReservationRepository();

            LoadGuestReviews();
        }

        private void LoadGuestReviews()
        {
            var allRatings = _accommodationRatingRepo.GetAll();
            var reviewsForOwner = allRatings
                .Where(r => r.Accommodation.OwnerId == _ownerId)
                .ToList();

            var displayList = new List<GuestReviewDisplayDTO>();

            foreach (var rating in reviewsForOwner)
            {
                var reservation = _reservationRepo.GetByGuestAndAccommodation(rating.Guest.Id, rating.Accommodation.Id);

                string period = reservation != null
                    ? $"{reservation.StartDate:dd.MM.yyyy} - {reservation.EndDate:dd.MM.yyyy}"
                    : "Unknown";

                displayList.Add(new GuestReviewDisplayDTO
                {
                    GuestUsername = rating.Guest.Username,
                    AccommodationName = rating.Accommodation.Name,
                    Period = period,
                    CleanlinessStars = StarsFromRating(rating.Cleanliness),
                    CorrectnessStars = StarsFromRating(rating.OwnerCorrectness),
                    Comment = rating.Comment,
                    Images = rating.ImagePaths
                });
            }

            GuestReviewsList.ItemsSource = displayList;
        }


        private string StarsFromRating(int rating)
        {
            return new string('★', rating) + new string('☆', 5 - rating);
        }
        private void LeftArrow_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var dto = button?.Tag as GuestReviewDisplayDTO;
            if (dto != null && dto.Images?.Count > 0)
            {
                dto.CurrentImageIndex = (dto.CurrentImageIndex - 1 + dto.Images.Count) % dto.Images.Count;
            }
        }

        private void RightArrow_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var dto = button?.Tag as GuestReviewDisplayDTO;
            if (dto != null && dto.Images?.Count > 0)
            {
                dto.CurrentImageIndex = (dto.CurrentImageIndex + 1) % dto.Images.Count;
            }
        }

    }
}

