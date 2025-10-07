using BookingApp.Domain.Models;
using BookingApp.Services;
using System.Windows.Controls;

namespace BookingApp.View.Guest
{
    public partial class ReservationReschedulingRequestPage : Page
    {
        public ReservationReschedulingRequestPage(
            AccommodationReservation reservation,
            ReservationReschedulingRequestService service,
            AccommodationReservationService reservationService)
        {
            InitializeComponent();
            DataContext = new ReservationReschedulingRequestViewModel(reservation, service, reservationService, this);
        }
    }
}
