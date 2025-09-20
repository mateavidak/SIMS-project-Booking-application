using BookingApp.Domain.Models;
using BookingApp.Services;
using System;
using System.Windows;

namespace BookingApp.View.Guest
{
    public partial class GuestReservations : Window
    {
        public GuestReservations(
            User user,
            AccommodationReservationService reservationService,
            AccommodationRatingService ratingService,
            ReservationReschedulingRequestService reschedulingService)
        {
            InitializeComponent();
            DataContext = new GuestReservationsViewModel(user, reservationService, ratingService, reschedulingService, this);
        }
    }
}
