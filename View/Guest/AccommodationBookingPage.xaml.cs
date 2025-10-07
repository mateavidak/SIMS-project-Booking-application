using BookingApp.Domain.Models;
using BookingApp.Services;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View.Guest
{
    public partial class AccommodationBookingPage : Page
    {
        public AccommodationBookingPage(
            Accommodation accommodation,
            User currentUser,
            AccommodationReservationService reservationService,
            AccommodationService accommodationService)
        {
            InitializeComponent();
            var vm = new AccommodationBookingViewModel(accommodation, currentUser, reservationService, accommodationService, this);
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
            AccommodationReservationService reservationService,
            AccommodationService accommodationService,
            string selectedPeriod,
            int guestsNumber,
            int reservationDays)
        {
            InitializeComponent();
            var vm = new AccommodationBookingViewModel(
                accommodation, user, reservationService, accommodationService, this,
                selectedPeriod, guestsNumber, reservationDays);

            DataContext = vm;

            vm.DrawerRequested += () =>
            {
                var mainWindow = Window.GetWindow(this) as MobileAppWindow;
                mainWindow?.OpenDrawer();
            };
        }
    }
}
