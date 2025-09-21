using BookingApp.Domain.Models;
using BookingApp.Services;
using System.Windows.Controls;

namespace BookingApp.View.Guest
{
    public partial class AccommodationBookingPage : Page
    {
        public AccommodationBookingPage(Accommodation accommodation, User currentUser, AccommodationReservationService service)
        {
            InitializeComponent();
            DataContext = new AccommodationBookingViewModel(accommodation, currentUser, service, this);
        }
    }
}
