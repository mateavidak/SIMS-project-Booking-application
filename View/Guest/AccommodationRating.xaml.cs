using BookingApp.Domain.Models;
using BookingApp.Services;
using System;
using System.Windows;

namespace BookingApp.View.Guest
{
    public partial class AccommodationRating : Window
    {
        public AccommodationRating(AccommodationReservation reservation, AccommodationRatingService ratingService)
        {
            InitializeComponent();
            DataContext = new AccommodationRatingViewModel(reservation, ratingService, this);
        }
    }
}
