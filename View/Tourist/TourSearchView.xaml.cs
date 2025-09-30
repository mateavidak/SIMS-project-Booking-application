using BookingApp.Domain.Models;
using BookingApp.ViewModel.Tourist;
using System.Windows.Controls;

namespace BookingApp.View.Tourist
{
    public partial class TourSearchView : UserControl
    {
        public TourSearchView(User currentUser, NavigationWindowTouristViewModel navigationViewModel = null)
        {
            InitializeComponent();
            var vm = new TourSearchViewModel(currentUser, navigationViewModel);
            DataContext = vm;
        }
    }
}