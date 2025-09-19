using BookingApp.Domain.Models;
using BookingApp.ViewModel.Tourist;
using System.Windows;

namespace BookingApp.View.Tourist
{
    public partial class TourTrackingView : Window
    {
        public TourTrackingView(Tour tour)
        {
            InitializeComponent();

            var vm = new TourTrackingViewModel(tour);
            vm.CloseAction = Close;
            DataContext = vm;

            // Zatvori timer kada se prozor zatvori
            this.Closed += (_, _) => vm.StopTimer();
        }
    }
}
