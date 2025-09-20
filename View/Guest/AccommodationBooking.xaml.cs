using BookingApp.Domain.Models;
using BookingApp.Services;
using System;
using System.Windows;

namespace BookingApp.View.Guest
{
    public partial class AccommodationBooking : Window
    {
        public AccommodationBooking(Accommodation accommodation, User currentUser, AccommodationReservationService service)
        {
            InitializeComponent();
            DataContext = new AccommodationBookingViewModel(accommodation, currentUser, service, this);
        }
    }
}
