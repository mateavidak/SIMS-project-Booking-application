using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Guest;
using System.Windows.Controls;

namespace BookingApp.View.Guest
{
    public partial class FlexibleSearchPage : Page
    {
        public FlexibleSearchPage(User user, AccommodationService accommodationService, AccommodationReservationService reservationService)
        {
            InitializeComponent();

            var vm = new FlexibleSearchViewModel(user, accommodationService, reservationService);
            DataContext = vm;

            vm.DrawerRequested += () =>
            {
                var mainWindow = (MobileAppWindow)System.Windows.Application.Current.MainWindow;
                mainWindow.OpenDrawer();
            };
        }
    }
}
