using BookingApp.Domain.Models;
using BookingApp.Services;
using System.Windows.Controls;

namespace BookingApp.View.Guest
{
    public partial class GuestReservationsPage : Page
    {
        public GuestReservationsPage(
            User user,
            AccommodationReservationService reservationService,
            AccommodationRatingService ratingService,
            ReservationReschedulingRequestService reschedulingService,
            NotificationService notificationService) 
        {
            InitializeComponent();
            DataContext = new GuestReservationsViewModel(
                user,
                reservationService,
                ratingService,
                reschedulingService,
                notificationService, 
                this
            );
        }
    }

}
