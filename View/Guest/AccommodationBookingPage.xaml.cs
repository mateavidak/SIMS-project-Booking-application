using BookingApp.Domain.Models;
using BookingApp.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookingApp.View.Guest
{
    public partial class AccommodationBookingPage : Page
    {
        public AccommodationBookingPage(Accommodation accommodation, User currentUser, AccommodationReservationService service)
        {
            InitializeComponent();
            var vm = new AccommodationBookingViewModel(accommodation, currentUser, service, this);
            DataContext = vm;

            vm.DrawerRequested += () =>
            {
                var mainWindow = Window.GetWindow(this) as MobileAppWindow;
                mainWindow?.OpenDrawer();
            };
        }

        public AccommodationBookingPage(
                Accommodation accommodation,
                User user,
                AccommodationReservationService service,
                string selectedPeriod,
                int guestsNumber,
                int reservationDays)
        {
            InitializeComponent();
            DataContext = new AccommodationBookingViewModel(
                accommodation, user, service, this,
                selectedPeriod, guestsNumber, reservationDays);
        }


    }

}
