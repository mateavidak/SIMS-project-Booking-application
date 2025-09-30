using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Guest;
using System.Collections.ObjectModel;
using System.Windows.Controls;

namespace BookingApp.View.Guest
{
    public partial class FlexibleResultsPage : Page
    {
        public FlexibleResultsPage(User user,
                                   ObservableCollection<AccommodationCard> results,
                                   AccommodationService accommodationService,
                                   AccommodationReservationService reservationService)
        {
            InitializeComponent();
            var vm = new FlexibleResultsViewModel(user, results, accommodationService, reservationService);
            vm.DrawerRequested += () => ((MobileAppWindow)System.Windows.Application.Current.MainWindow).OpenDrawer();
            DataContext = vm;
        }
    }
}
