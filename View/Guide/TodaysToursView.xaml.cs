using System.Windows;
using System.Windows.Controls;
using BookingApp.Domain.Models;
using BookingApp.ViewModel.Guide;

namespace BookingApp.View.Guide
{
    public partial class TodaysToursView : UserControl
    {
        private TodaysToursViewModel _viewModel;

        public TodaysToursView(User guide)
        {
            InitializeComponent();
            _viewModel = new TodaysToursViewModel(guide);
            DataContext = _viewModel;
        }
    }
}

