using BookingApp.ViewModel.Guide;
using BookingApp.ViewModel.Tourist;
using System.Windows.Controls;

namespace BookingApp.View.Tourist
{
    public partial class TourRequestStatisticsView : UserControl
    {
        public TourRequestStatisticsView(NavigationWindowTouristViewModel navigationViewModel)
        {
            InitializeComponent();
            DataContext = new TourRequestStatisticsViewModel(navigationViewModel);
        }

        // Default konstruktor za design-time
        public TourRequestStatisticsView()
        {
            InitializeComponent();
        }
    }
}