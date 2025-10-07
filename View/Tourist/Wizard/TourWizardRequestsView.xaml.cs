using System.Windows.Controls;
using BookingApp.ViewModel.Tourist;
using BookingApp.ViewModel.Tourist.Wizard;

namespace BookingApp.View.Tourist.Wizard
{
    public partial class TourWizardRequestsView : UserControl
    {
        public TourWizardRequestsView(NavigationWindowTouristViewModel parentViewModel)
        {
            InitializeComponent();
            DataContext = new TourWizardViewModel(parentViewModel);
        }
    }
}