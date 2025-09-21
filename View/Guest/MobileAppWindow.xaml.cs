using System.Windows;
using BookingApp.Domain.Models;
using BookingApp.Services;

namespace BookingApp.View.Guest
{
    public partial class MobileAppWindow : Window
    {
        private readonly User _currentUser;
        private readonly AccommodationService _accommodationService;

        public MobileAppWindow(User user, AccommodationService accommodationService)
        {
            InitializeComponent();
            _currentUser = user;
            _accommodationService = accommodationService;

            MainFrame.Navigate(new AccommodationOverviewPage(_currentUser, _accommodationService));
        }
    }
}
