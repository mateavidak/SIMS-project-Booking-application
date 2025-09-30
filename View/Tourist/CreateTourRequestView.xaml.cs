using System.Windows.Controls;
using BookingApp.ViewModel.Tourist;

namespace BookingApp.View.Tourist
{
    public partial class CreateTourRequestView : UserControl
    {
        public CreateTourRequestView(NavigationWindowTouristViewModel navigationViewModel)
        {
            InitializeComponent();
            DataContext = new CreateTourRequestViewModel(navigationViewModel);
        }
    }
}