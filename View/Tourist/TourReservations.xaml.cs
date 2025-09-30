using System.Windows.Controls;
using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Tourist;

namespace BookingApp.View.Tourist
{
    public partial class TourReservations : UserControl
    {
        public TourReservations()
        {
            InitializeComponent();
        }

        public TourReservations(Tour tour, TourReservationViewService service, NavigationWindowTouristViewModel navigationViewModel = null)
        {
            InitializeComponent();
            var vm = new TourReservationsViewModel(tour, service, navigationViewModel);
            DataContext = vm;
        }
    }
}