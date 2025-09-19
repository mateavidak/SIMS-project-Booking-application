using BookingApp.Domain.Models;
using BookingApp.ViewModel.Tourist;
using System.Windows;

namespace BookingApp.View.Tourist
{
    public partial class TourReviewView: Window
    {
        public TourReviewView(TourReservation reservation)
        {
            InitializeComponent();
            var vm = new TourReviewViewModel(reservation);
            vm.CloseAction = Close;
            DataContext = vm;
        }
    }
}
