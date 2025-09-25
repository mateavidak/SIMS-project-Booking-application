using System.Windows.Controls;
using System.Windows;
using BookingApp.ViewModels;

using BookingApp.ViewModel.Tourist;

namespace BookingApp.View.Tourist
{
    public partial class TourRequestView : UserControl
    {
        public TourRequestView(NavigationWindowTouristViewModel navigationViewModel)
        {
            InitializeComponent();
            DataContext = new TourRequestViewModel(navigationViewModel);
        }

        // Konstruktor bez parametara za slučaj da se koristi bez navigation-a
        public TourRequestView()
        {
            InitializeComponent();
            DataContext = new TourRequestViewModel();
        }
    }
}