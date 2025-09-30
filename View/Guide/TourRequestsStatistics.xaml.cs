using System.Windows.Controls;
using BookingApp.Domain.Models;
using BookingApp.ViewModel.Guide;

namespace BookingApp.View.Guide
{
    public partial class TourRequestsStatistics : UserControl
    {
        public TourRequestsStatistics(User guide)
        {
            InitializeComponent();
            DataContext = new TourRequestsStatisticsViewModel(guide);
        }
    }
}
