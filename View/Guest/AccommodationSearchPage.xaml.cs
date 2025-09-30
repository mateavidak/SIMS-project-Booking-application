using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Guest;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View.Guest
{
    public partial class AccommodationSearchPage : Page
    {
        public AccommodationSearchPage(User user,
                                       AccommodationService accommodationService,
                                       string name,
                                       string city,
                                       string country,
                                       string type,
                                       int? guests,
                                       int? days)
        {
            InitializeComponent();
            var vm = new AccommodationSearchViewModel(user, accommodationService,
                                               name, city, country, type, guests, days);
            DataContext = vm;

            vm.DrawerRequested += () =>
            {
                var mainWindow = Window.GetWindow(this) as MobileAppWindow;
                mainWindow?.OpenDrawer();
            };
        }
    }
}
