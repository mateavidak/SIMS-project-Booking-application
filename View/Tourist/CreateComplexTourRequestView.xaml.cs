using System.Windows.Controls;
using BookingApp.ViewModel.Tourist;

namespace BookingApp.View.Tourist
{
    public partial class CreateComplexTourRequestView : UserControl
    {
        public CreateComplexTourRequestView(NavigationWindowTouristViewModel navigationViewModel)
        {
            InitializeComponent();
            DataContext = new CreateComplexTourRequestViewModel(navigationViewModel);
        }
    }
}