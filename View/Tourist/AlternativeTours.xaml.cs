using System.Windows.Controls;
using BookingApp.ViewModel.Tourist;
using BookingApp.Domain.Models;
using BookingApp.Services;

namespace BookingApp.View.Tourist
{
    public partial class AlternativeTours : UserControl
    {
        public AlternativeTours(TourReservationViewService service, Location location, Tour originalTour, int numberOfPeople, NavigationWindowTouristViewModel navigationViewModel = null)
        {
            InitializeComponent();
            DataContext = new AlternativeToursViewModel(service, location, originalTour, numberOfPeople, navigationViewModel);
        }

        // Default konstruktor za design-time
        public AlternativeTours()
        {
            InitializeComponent();
        }
    }
}