using BookingApp.Domain.Models;
using BookingApp.Services;
using System.Windows.Controls;

namespace BookingApp.View.Guest
{
    public partial class ReservationCancellationPage : Page
    {
        public ReservationCancellationPage(AccommodationReservation reservation,
                                           AccommodationReservationService reservationService)
        {
            InitializeComponent();
            DataContext = new ReservationCancellationViewModel(reservation, reservationService, this);
        }
    }
}
