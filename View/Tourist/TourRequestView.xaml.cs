using System.Windows;
using BookingApp.ViewModels;
using BookingApp.ViewModel.Tourist;

namespace BookingApp.View.Tourist
{
    public partial class TourRequestView : Window
    {
        public TourRequestView()
        {
            InitializeComponent();

            var vm = new TourRequestViewModel();
            DataContext = vm;

        }

    }
}
