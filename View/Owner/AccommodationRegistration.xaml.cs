using System.Windows.Controls;
using BookingApp.Services;
using BookingApp.ViewModel.Owner;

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
    }
}
