using BookingApp.Services;
using BookingApp.Services.DTO;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View.Owner
{
    public partial class GuestReviews : Window
    {
        private readonly int _ownerId;
        private readonly GuestReviewService _guestReviewService;

        public GuestReviews(int ownerId, GuestReviewService guestReviewService)
        {
            InitializeComponent();
            _ownerId = ownerId;
            _guestReviewService = guestReviewService;
            LoadGuestReviews();
        }

        private void LoadGuestReviews()
        {
            var displayList = _guestReviewService.GetReviewsForOwner(_ownerId);
            GuestReviewsList.ItemsSource = displayList;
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


