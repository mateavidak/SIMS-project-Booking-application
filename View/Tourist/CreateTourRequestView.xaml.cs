using BookingApp.ViewModel.Tourist;
using BookingApp.ViewModel;
using System.Windows;

namespace BookingApp.View.Tourist
{
    public partial class CreateTourRequestView : Window
    {
        public CreateTourRequestView()
        {
            InitializeComponent();

            var viewModel = new CreateTourRequestViewModel();
            DataContext = viewModel;

            viewModel.CloseAction = Close;
        }
    }
}
