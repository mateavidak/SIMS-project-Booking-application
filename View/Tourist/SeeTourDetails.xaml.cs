using BookingApp.Domain.Models;
using BookingApp.Services;
using BookingApp.ViewModel.Tourist;
using System.Windows.Controls;

namespace BookingApp.View.Tourist
{
    public partial class SeeTourDetails : UserControl
    {
        public SeeTourDetails()
        {
            InitializeComponent();
        }

        public SeeTourDetails(Tour tour, NavigationWindowTouristViewModel navigationViewModel, TourReservationViewService reservationService)
        {
            InitializeComponent();
            var vm = new SeeTourDetailsViewModel(tour, navigationViewModel, reservationService);
            DataContext = vm;
        }
    }
}