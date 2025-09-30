using BookingApp.Services;
using BookingApp.ViewModel.Owner;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookingApp.View.Owner
{
    public partial class AccommodationRegistration : UserControl
    {
        public AccommodationRegistration()
        {
            InitializeComponent();
        }

        public AccommodationRegistration(int ownerId,
                                         AccommodationService accommodationService,
                                         LocationService locationService,
                                         ImageService imageService)
        {
            InitializeComponent();
            DataContext = new AccommodationRegistrationViewModel(ownerId, accommodationService, locationService, imageService);
        }
        private void NumberOnly(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }
        private void BlockNumbers(object sender, TextCompositionEventArgs e)
        {
            e.Handled = e.Text.Any(ch => char.IsDigit(ch));
        }

    }
}
