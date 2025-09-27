using BookingApp.ViewModel.Tourist;
using BookingApp.ViewModel.Tourist.Wizard;
using System.Windows.Controls;

namespace BookingApp.View.Tourist.Wizard
{
    /// <summary>
    /// Interaction logic for TourWizardStartView.xaml
    /// </summary>
    public partial class TourWizardStartView : UserControl
    {
        public TourWizardStartView(NavigationWindowTouristViewModel parentViewModel)
        {
            InitializeComponent();
            // Postavljamo DataContext, prosledjujuci Parent ViewModel kako bi navigacija funkcionisala
            DataContext = new TourWizardViewModel(parentViewModel);
        }
    }
}