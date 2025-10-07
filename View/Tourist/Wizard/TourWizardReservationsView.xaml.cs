using System.Windows.Controls;
using BookingApp.ViewModel.Tourist;
using BookingApp.ViewModel.Tourist.Wizard;

namespace BookingApp.View.Tourist.Wizard
{
    public partial class TourWizardReservationsView : UserControl
    {
        public TourWizardReservationsView(NavigationWindowTouristViewModel parentViewModel)
        {
            InitializeComponent();
            DataContext = new TourWizardViewModel(parentViewModel);
        }
    }
}