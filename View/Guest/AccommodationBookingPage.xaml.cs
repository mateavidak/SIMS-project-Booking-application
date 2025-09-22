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

        private void IntegerUpDown_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !int.TryParse(e.Text, out _);
        }

    }

}
