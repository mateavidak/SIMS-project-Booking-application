using BookingApp.Domain.Models;
using BookingApp.ViewModel.Tourist;
using System.Windows;

namespace BookingApp.View.Tourist
{
    public partial class TourSearchView : Window
    {
        public TourSearchView(User currentUser)
        {
            InitializeComponent();
            var vm = new TourSearchViewModel(currentUser);
            vm.CloseAction = Close;
            DataContext = vm;
        }
    }
}
