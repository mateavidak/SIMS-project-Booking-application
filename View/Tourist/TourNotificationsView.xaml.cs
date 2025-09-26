using BookingApp.Domain.Models;
using BookingApp.ViewModel.Tourist;
using System.Windows.Controls;

namespace BookingApp.View.Tourist
{
    public partial class TourNotificationsView : UserControl
    {
        public TourNotificationsView(NavigationWindowTouristViewModel navigationViewModel)
        {
            InitializeComponent();
            DataContext = new TourNotificationsViewModel(App.CurrentUser, navigationViewModel);
        }
    }
}