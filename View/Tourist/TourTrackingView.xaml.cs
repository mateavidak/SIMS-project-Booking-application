using BookingApp.Domain.Models;
using BookingApp.ViewModel.Tourist;
using System.Windows.Controls;

namespace BookingApp.View.Tourist
{
    public partial class TourTrackingView : UserControl
    {
        private TourTrackingViewModel _viewModel;

        public TourTrackingView(Tour tour, NavigationWindowTouristViewModel navigationViewModel)
        {
            InitializeComponent();
            _viewModel = new TourTrackingViewModel(tour, navigationViewModel);
            DataContext = _viewModel;
        }

        // Clean up when the UserControl is unloaded
        private void UserControl_Unloaded(object sender, System.Windows.RoutedEventArgs e)
        {
            _viewModel?.StopTimer();
        }
    }
}