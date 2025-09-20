using System.Windows;
using System.Windows.Controls;
using BookingApp.ViewModel.Guide;
using BookingApp.Domain.Models;

namespace BookingApp.View.Guide
{
    public partial class TourRequests : UserControl
    {
        private TourRequestsViewModel _vm;

        public TourRequests(User guide)
        {
            InitializeComponent();
            _vm = new TourRequestsViewModel(guide);
            DataContext = _vm;
        }
    }
}
