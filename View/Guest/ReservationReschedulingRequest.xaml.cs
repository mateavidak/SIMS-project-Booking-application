using BookingApp.Domain.Models;
using BookingApp.Services;
using System;
using System.Windows;

namespace BookingApp.View.Guest
{
    public partial class ReservationReschedulingRequest : Window
    {
        public ReservationReschedulingRequest(AccommodationReservation reservation,
                                              ReservationReschedulingRequestService service,
                                              AccommodationReservationService reservationService)
        {
            InitializeComponent();
            DataContext = new ReservationReschedulingRequestViewModel(reservation, service, reservationService, this);
        }
    }
}
