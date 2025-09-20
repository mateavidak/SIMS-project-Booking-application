using BookingApp.Domain.Models;
using BookingApp.Services;
using System;
using System.Windows;

namespace BookingApp.View.Guest
{
    public partial class GuestReviews : Window
    {
        public GuestReviews(User user, GuestReviewsService service)
        {
            InitializeComponent();
            DataContext = new GuestReviewsViewModel(user, service, this);
        }
    }
}
