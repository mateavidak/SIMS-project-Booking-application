using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Models;
using BookingApp.Services.DTO;
using BookingApp.Services;
using System.Windows;

namespace BookingApp.View.Guest
{
    public partial class GuestReviews : Window
    {
        private readonly User _currentUser;
        private readonly GuestReviewsService _guestReviewService;

        public GuestReviews(User user, GuestReviewsService service)
        {
            InitializeComponent();
            _currentUser = user ?? throw new ArgumentNullException(nameof(user));
            _guestReviewService = service ?? throw new ArgumentNullException(nameof(service));
            
            LoadGuestReviews();
        }

        private void LoadGuestReviews()
        {
            var displayList = _guestReviewService.GetGuestReviews(_currentUser);

            if (displayList.Count > 0)
            {
                ReviewsList.ItemsSource = displayList;
                InfoText.Visibility = Visibility.Collapsed;
            }
            else
            {
                InfoText.Visibility = Visibility.Visible;
                ReviewsList.ItemsSource = null;
            }
        }
    }
}
