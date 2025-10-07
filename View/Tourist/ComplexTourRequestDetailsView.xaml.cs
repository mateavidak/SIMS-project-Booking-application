using System.Windows.Controls;
using BookingApp.Services.DTO;
using BookingApp.ViewModel.Tourist;

namespace BookingApp.View.Tourist
{
    public partial class ComplexTourRequestDetailsView : UserControl
    {
        public ComplexTourRequestDetailsView(ComplexTourRequestDTO complexRequest, NavigationWindowTouristViewModel navigationViewModel)
        {
            InitializeComponent();
            DataContext = new ComplexTourRequestDetailsViewModel(complexRequest, navigationViewModel);
        }
    }
}